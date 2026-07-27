using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Services;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace DocFlow.Infrastructure.Tests.Services;

/// <summary>
/// Tests for RetentionService when it reads MaxBackupCount and RetentionDays
/// from RespaldoConfig (the phase 2 behavior).
/// </summary>
public class RetentionServiceConfigTests
{
    private readonly Mock<IRespaldoRepository> _repoMock = new(MockBehavior.Strict);
    private readonly Mock<ILogger<RetentionService>> _loggerMock = new();

    private RetentionService CreateService(RespaldoConfig config)
    {
        _repoMock
            .Setup(r => r.GetRespaldoConfigAsync())
            .ReturnsAsync(config);

        return new RetentionService(_repoMock.Object, _loggerMock.Object);
    }

    private static Respaldo CreateCompletedRespaldo(DateTime fecha, string ruta = "/respaldos/file.sql.gz")
    {
        var r = Respaldo.Crear(Guid.NewGuid(), "test", ruta);
        r.Completar(ruta, 1024);
        var field = typeof(Respaldo).GetProperty("FechaCreacion");
        field!.SetValue(r, fecha);
        return r;
    }

    [Fact]
    public async Task EnforceAsync_Should_Use_MaxBackupCount_From_RespaldoConfig()
    {
        var now = new DateTime(2026, 5, 17, 12, 0, 0, DateTimeKind.Utc);
        var config = RespaldoConfig.Crear(
            Guid.NewGuid(), intervalo: 60, habilitado: true,
            maxBackupCount: 2, retentionDays: 30,
            outputPath: "./Respaldos", timeoutMinutos: 30);

        var respaldos = new List<Respaldo>
        {
            CreateCompletedRespaldo(now.AddDays(-1)),
            CreateCompletedRespaldo(now.AddDays(-2)),
            CreateCompletedRespaldo(now.AddDays(-3)), // excess (only 2 retained)
        };

        _repoMock
            .Setup(r => r.GetExpiredAsync(config.MaxBackupCount, It.IsAny<DateTime>()))
            .ReturnsAsync((int max, DateTime cutoff) =>
                respaldos
                    .OrderByDescending(x => x.FechaCreacion)
                    .Skip(max)
                    .Concat(respaldos.Where(x => x.FechaCreacion < cutoff))
                    .Distinct()
                    .ToList());

        _repoMock
            .Setup(r => r.DeleteRangeAsync(It.IsAny<IEnumerable<Respaldo>>()))
            .Returns(Task.CompletedTask);

        var service = CreateService(config);
        await service.EnforceAsync(now);

        _repoMock.Verify(r => r.DeleteRangeAsync(It.Is<IEnumerable<Respaldo>>(items =>
            items.Count() == 1)), Times.Once);
    }

    [Fact]
    public async Task EnforceAsync_Should_Use_RetentionDays_From_RespaldoConfig()
    {
        var now = new DateTime(2026, 5, 17, 12, 0, 0, DateTimeKind.Utc);
        var config = RespaldoConfig.Crear(
            Guid.NewGuid(), intervalo: 60, habilitado: true,
            maxBackupCount: 10, retentionDays: 7,
            outputPath: "./Respaldos", timeoutMinutos: 30);

        var cutoff = now.AddDays(-config.RetentionDays);

        var expired1 = CreateCompletedRespaldo(cutoff.AddDays(-1));
        var expired2 = CreateCompletedRespaldo(cutoff.AddDays(-10));
        var recent = CreateCompletedRespaldo(cutoff.AddDays(1));

        var respaldos = new List<Respaldo> { expired1, expired2, recent };

        _repoMock
            .Setup(r => r.GetExpiredAsync(config.MaxBackupCount, It.IsAny<DateTime>()))
            .ReturnsAsync((int max, DateTime c) =>
                respaldos
                    .OrderByDescending(x => x.FechaCreacion)
                    .Skip(max)
                    .Concat(respaldos.Where(x => x.FechaCreacion < c))
                    .Distinct()
                    .ToList());

        _repoMock
            .Setup(r => r.DeleteRangeAsync(It.IsAny<IEnumerable<Respaldo>>()))
            .Returns(Task.CompletedTask);

        var service = CreateService(config);
        await service.EnforceAsync(now);

        _repoMock.Verify(r => r.DeleteRangeAsync(It.Is<IEnumerable<Respaldo>>(items =>
            items.Count() == 2)), Times.Once);
    }
}
