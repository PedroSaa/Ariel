using System.Threading.Channels;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.BackgroundJobs;
using DocFlow.Infrastructure.Configuration;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace DocFlow.Infrastructure.Tests.BackgroundJobs;

public class RespaldoSchedulerServiceTests
{
    private readonly Mock<IRespaldoRepository> _repoMock = new(MockBehavior.Strict);
    private readonly Mock<ILogger<RespaldoSchedulerService>> _loggerMock = new();
    private readonly Channel<Guid> _channel = Channel.CreateUnbounded<Guid>();
    private readonly BackupSettings _settings = new()
    {
        OutputPath = "./Respaldos",
        TimeoutSeconds = 300,
        MaxBackupCount = 10,
        RetentionDays = 30,
        Provider = "PostgreSQL"
    };

    private RespaldoSchedulerService CreateService()
    {
        var services = new ServiceCollection();
        services.AddSingleton(_repoMock.Object);
        var scopeFactory = services.BuildServiceProvider().GetRequiredService<IServiceScopeFactory>();
        return new(scopeFactory, _channel.Writer, _loggerMock.Object, _settings);
    }

    [Fact]
    public async Task SeedIfNeededAsync_Should_Create_Config_When_Null()
    {
        _repoMock
            .Setup(r => r.GetRespaldoConfigAsync())
            .ReturnsAsync((RespaldoConfig?)null);

        RespaldoConfig? savedConfig = null;
        _repoMock
            .Setup(r => r.UpsertRespaldoConfigAsync(It.IsAny<RespaldoConfig>()))
            .Callback<RespaldoConfig>(c => savedConfig = c)
            .Returns(Task.CompletedTask);

        var service = CreateService();
        await service.SeedIfNeededAsync(CancellationToken.None);

        savedConfig.Should().NotBeNull();
        savedConfig!.Habilitado.Should().BeFalse();
        savedConfig.IntervaloMinutos.Should().Be(60);
        savedConfig.MaxBackupCount.Should().Be(_settings.MaxBackupCount);
        savedConfig.RetentionDays.Should().Be(_settings.RetentionDays);
        savedConfig.OutputPath.Should().Be(_settings.OutputPath);
    }

    [Fact]
    public async Task SeedIfNeededAsync_Should_Skip_When_Config_Exists()
    {
        var existing = RespaldoConfig.Crear(
            Guid.NewGuid(), intervalo: 60, habilitado: true,
            maxBackupCount: 10, retentionDays: 30,
            outputPath: "./Respaldos", timeoutMinutos: 5);

        _repoMock
            .Setup(r => r.GetRespaldoConfigAsync())
            .ReturnsAsync(existing);

        var service = CreateService();
        await service.SeedIfNeededAsync(CancellationToken.None);

        _repoMock.Verify(r => r.UpsertRespaldoConfigAsync(It.IsAny<RespaldoConfig>()), Times.Never);
    }

    [Fact]
    public async Task CheckAndEnqueueAsync_Should_Enqueue_When_Enabled_And_Due()
    {
        var config = RespaldoConfig.Crear(
            Guid.NewGuid(), intervalo: 60, habilitado: true,
            maxBackupCount: 10, retentionDays: 30,
            outputPath: "./Respaldos", timeoutMinutos: 30);

        _repoMock
            .Setup(r => r.GetRespaldoConfigAsync())
            .ReturnsAsync(config);

        _repoMock
            .Setup(r => r.GetLastBackupAsync())
            .ReturnsAsync((Respaldo?)null); // no previous backup → due

        Respaldo? persisted = null;
        _repoMock
            .Setup(r => r.AddAsync(It.IsAny<Respaldo>()))
            .Callback<Respaldo>(r => persisted = r)
            .Returns(Task.CompletedTask);

        var service = CreateService();
        await service.CheckAndEnqueueAsync(CancellationToken.None);

        var enqueued = await _channel.Reader.ReadAsync(CancellationToken.None);
        enqueued.Should().NotBe(Guid.Empty);
        persisted.Should().NotBeNull();
        persisted!.Id.Should().Be(enqueued);
        persisted.Estado.Should().Be(EstadoRespaldo.Pendiente);
        persisted.Ruta.Should().EndWith(".sql.gz");
    }

    [Fact]
    public async Task CheckAndEnqueueAsync_Should_Skip_When_Disabled()
    {
        var config = RespaldoConfig.Crear(
            Guid.NewGuid(), intervalo: 60, habilitado: false,
            maxBackupCount: 10, retentionDays: 30,
            outputPath: "./Respaldos", timeoutMinutos: 30);

        _repoMock
            .Setup(r => r.GetRespaldoConfigAsync())
            .ReturnsAsync(config);

        _repoMock
            .Setup(r => r.AddAsync(It.IsAny<Respaldo>()))
            .Returns(Task.CompletedTask);

        var service = CreateService();
        await service.CheckAndEnqueueAsync(CancellationToken.None);

        var reader = _channel.Reader;
        var hasItem = reader.TryRead(out _);
        hasItem.Should().BeFalse();
    }

    [Fact]
    public async Task CheckAndEnqueueAsync_Should_Skip_When_Within_Interval()
    {
        var config = RespaldoConfig.Crear(
            Guid.NewGuid(), intervalo: 60, habilitado: true,
            maxBackupCount: 10, retentionDays: 30,
            outputPath: "./Respaldos", timeoutMinutos: 30);

        var lastBackup = Respaldo.Crear(Guid.NewGuid(), "test", "/path");
        lastBackup.Completar("/path", 1024);
        var fechaField = typeof(Respaldo).GetProperty("FechaCreacion");
        fechaField!.SetValue(lastBackup, DateTime.UtcNow.AddMinutes(-30));

        _repoMock
            .Setup(r => r.GetRespaldoConfigAsync())
            .ReturnsAsync(config);

        _repoMock
            .Setup(r => r.GetLastBackupAsync())
            .ReturnsAsync(lastBackup);

        _repoMock
            .Setup(r => r.AddAsync(It.IsAny<Respaldo>()))
            .Returns(Task.CompletedTask);

        var service = CreateService();
        await service.CheckAndEnqueueAsync(CancellationToken.None);

        var reader = _channel.Reader;
        var hasItem = reader.TryRead(out _);
        hasItem.Should().BeFalse();
    }
}
