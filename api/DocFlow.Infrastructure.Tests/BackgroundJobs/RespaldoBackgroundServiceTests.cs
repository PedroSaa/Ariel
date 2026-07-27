using System.Reflection;
using System.Threading.Channels;
using DocFlow.Application.Admin.Respaldos.Interfaces;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.BackgroundJobs;
using DocFlow.Infrastructure.Configuration;
using DocFlow.Infrastructure.Services;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace DocFlow.Infrastructure.Tests.BackgroundJobs;

public class RespaldoBackgroundServiceTests
{
    private readonly Channel<Guid> _channel = Channel.CreateUnbounded<Guid>();
    private readonly Mock<IServiceScopeFactory> _scopeFactoryMock = new(MockBehavior.Strict);
    private readonly Mock<IServiceScope> _scopeMock = new(MockBehavior.Strict);
    private readonly Mock<IServiceProvider> _serviceProviderMock = new(MockBehavior.Strict);
    private readonly Mock<IRespaldoRepository> _repoMock = new(MockBehavior.Strict);
    private readonly Mock<IBackupEngine> _engineMock = new(MockBehavior.Strict);
    private readonly Mock<IRetentionService> _retentionMock = new(MockBehavior.Loose);
    private readonly Mock<ILogger<RespaldoBackgroundService>> _loggerMock = new();

    public RespaldoBackgroundServiceTests()
    {
        _scopeFactoryMock
            .Setup(sf => sf.CreateScope())
            .Returns(_scopeMock.Object);

        _scopeMock
            .Setup(s => s.ServiceProvider)
            .Returns(_serviceProviderMock.Object);

        _scopeMock
            .Setup(s => s.Dispose());

        _serviceProviderMock
            .Setup(sp => sp.GetService(typeof(IRespaldoRepository)))
            .Returns(_repoMock.Object);

        _serviceProviderMock
            .Setup(sp => sp.GetService(typeof(IBackupEngine)))
            .Returns(_engineMock.Object);

        _serviceProviderMock
            .Setup(sp => sp.GetService(typeof(IRetentionService)))
            .Returns(_retentionMock.Object);

        _repoMock
            .Setup(r => r.GetRespaldoConfigAsync())
            .ReturnsAsync((RespaldoConfig?)null);
    }

    private static async Task InvokeExecuteAsync(RespaldoBackgroundService service, CancellationToken ct)
    {
        var method = typeof(RespaldoBackgroundService).GetMethod(
            "ExecuteAsync",
            BindingFlags.Instance | BindingFlags.NonPublic);

        method.Should().NotBeNull();
        var task = (Task)method!.Invoke(service, [ct])!;
        await task;
    }

    [Fact]
    public async Task ExecuteAsync_Should_Process_Backup_Successfully_Through_Full_Lifecycle()
    {
        // Arrange
        var respaldoId = Guid.NewGuid();
        var respaldo = Respaldo.Crear(respaldoId, "test", "/path/output.sql.gz");
        var updateStates = new List<EstadoRespaldo>();

        _repoMock
            .Setup(r => r.GetByIdAsync(respaldoId))
            .ReturnsAsync(respaldo);

        _repoMock
            .Setup(r => r.UpdateAsync(It.IsAny<Respaldo>()))
            .Callback<Respaldo>(r => updateStates.Add(r.Estado))
            .Returns(Task.CompletedTask);

        _engineMock
            .Setup(e => e.ExecuteAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new BackupResult(true, 4096, null));

        _retentionMock
            .Setup(r => r.EnforceAsync(It.IsAny<DateTime?>()))
            .Returns(Task.CompletedTask);

        var service = new RespaldoBackgroundService(
            _channel, _scopeFactoryMock.Object, _loggerMock.Object, new BackupSettings());

        // Act
        await _channel.Writer.WriteAsync(respaldoId);
        _channel.Writer.Complete();

        await InvokeExecuteAsync(service, CancellationToken.None);

        // Assert — capture-based (mutating entity reference problem)
        updateStates.Should().ContainInOrder(
            EstadoRespaldo.EnProceso,
            EstadoRespaldo.Completado);
        _repoMock.Verify(r => r.GetByIdAsync(respaldoId), Times.Once);
        _engineMock.Verify(e => e.ExecuteAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Once);
        _repoMock.Verify(r => r.UpdateAsync(It.IsAny<Respaldo>()), Times.Exactly(2));
    }

    [Fact]
    public async Task ExecuteAsync_Should_Set_Fallido_When_Engine_Fails()
    {
        // Arrange
        var respaldoId = Guid.NewGuid();
        var respaldo = Respaldo.Crear(respaldoId, "test", "/path/output.sql.gz");
        var updateStates = new List<EstadoRespaldo>();

        _repoMock
            .Setup(r => r.GetByIdAsync(respaldoId))
            .ReturnsAsync(respaldo);

        _repoMock
            .Setup(r => r.UpdateAsync(It.IsAny<Respaldo>()))
            .Callback<Respaldo>(r => updateStates.Add(r.Estado))
            .Returns(Task.CompletedTask);

        _engineMock
            .Setup(e => e.ExecuteAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new BackupResult(false, 0, "pg_dump: connection refused"));

        var service = new RespaldoBackgroundService(
            _channel, _scopeFactoryMock.Object, _loggerMock.Object, new BackupSettings());

        // Act
        await _channel.Writer.WriteAsync(respaldoId);
        _channel.Writer.Complete();

        await InvokeExecuteAsync(service, CancellationToken.None);

        // Assert
        updateStates.Should().ContainInOrder(
            EstadoRespaldo.EnProceso,
            EstadoRespaldo.Fallido);
        _repoMock.Verify(r => r.UpdateAsync(It.IsAny<Respaldo>()), Times.Exactly(2));
        _engineMock.Verify(e => e.ExecuteAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_Should_Handle_Missing_Backup_Gracefully()
    {
        // Arrange
        var respaldoId = Guid.NewGuid();

        _repoMock
            .Setup(r => r.GetByIdAsync(respaldoId))
            .ReturnsAsync((Respaldo?)null);

        var service = new RespaldoBackgroundService(
            _channel, _scopeFactoryMock.Object, _loggerMock.Object, new BackupSettings());

        // Act
        await _channel.Writer.WriteAsync(respaldoId);
        _channel.Writer.Complete();

        await InvokeExecuteAsync(service, CancellationToken.None);

        // Assert
        _repoMock.Verify(r => r.GetByIdAsync(respaldoId), Times.Once);
        _repoMock.Verify(r => r.UpdateAsync(It.IsAny<Respaldo>()), Times.Never);
        _engineMock.Verify(e => e.ExecuteAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
