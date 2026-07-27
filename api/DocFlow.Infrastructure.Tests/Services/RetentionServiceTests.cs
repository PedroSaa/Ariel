using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Services;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace DocFlow.Infrastructure.Tests.Services;

public class RetentionServiceTests
{
    private readonly Mock<IRespaldoRepository> _repoMock = new(MockBehavior.Strict);
    private readonly Mock<ILogger<RetentionService>> _loggerMock = new();
    private readonly RespaldoConfig _defaultConfig = RespaldoConfig.Crear(
        Guid.NewGuid(), intervalo: 60, habilitado: true,
        maxBackupCount: 3, retentionDays: 30,
        outputPath: "./Respaldos", timeoutMinutos: 30);

    private RetentionService CreateService()
    {
        _repoMock
            .Setup(r => r.GetRespaldoConfigAsync())
            .ReturnsAsync(_defaultConfig);
        return new(_repoMock.Object, _loggerMock.Object);
    }

    private static Respaldo CreateCompletedRespaldo(DateTime fecha, string ruta = "/respaldos/file.sql.gz")
    {
        var r = Respaldo.Crear(Guid.NewGuid(), "test", ruta);
        r.Completar(ruta, 1024);
        // Use reflection to set FechaCreacion since it's private set
        var field = typeof(Respaldo).GetProperty("FechaCreacion");
        field!.SetValue(r, fecha);
        return r;
    }

    [Fact]
    public async Task EnforceAsync_Should_Delete_Excess_Backups_When_Count_Exceeds_MaxBackupCount()
    {
        var now = new DateTime(2026, 5, 17, 12, 0, 0, DateTimeKind.Utc);
        var respaldos = new List<Respaldo>
        {
            CreateCompletedRespaldo(now.AddDays(-1)),  // newest
            CreateCompletedRespaldo(now.AddDays(-2)),
            CreateCompletedRespaldo(now.AddDays(-3)),  // retained = 3
            CreateCompletedRespaldo(now.AddDays(-4)),  // excess
            CreateCompletedRespaldo(now.AddDays(-5)),  // excess
        };

        _repoMock
            .Setup(r => r.GetExpiredAsync(_defaultConfig.MaxBackupCount, It.IsAny<DateTime>()))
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

        await CreateService().EnforceAsync(now);

        _repoMock.Verify(r => r.DeleteRangeAsync(It.Is<IEnumerable<Respaldo>>(items =>
            items.Count() == 2)), Times.Once);
    }

    [Fact]
    public async Task EnforceAsync_Should_Delete_Expired_Backups_Older_Than_RetentionDays()
    {
        var now = new DateTime(2026, 5, 17, 12, 0, 0, DateTimeKind.Utc);
        var cutoff = now.AddDays(-_defaultConfig.RetentionDays);

        var expired1 = CreateCompletedRespaldo(cutoff.AddDays(-1));
        var expired2 = CreateCompletedRespaldo(cutoff.AddDays(-10));
        var recent = CreateCompletedRespaldo(cutoff.AddDays(1));

        var respaldos = new List<Respaldo> { expired1, expired2, recent };

        _repoMock
            .Setup(r => r.GetExpiredAsync(_defaultConfig.MaxBackupCount, It.IsAny<DateTime>()))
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

        await CreateService().EnforceAsync(now);

        _repoMock.Verify(r => r.DeleteRangeAsync(It.Is<IEnumerable<Respaldo>>(items =>
            items.Count() == 2)), Times.Once);
    }

    [Fact]
    public async Task EnforceAsync_Should_Not_Delete_When_Under_Limit_And_Nothing_Expired()
    {
        var now = new DateTime(2026, 5, 17, 12, 0, 0, DateTimeKind.Utc);
        var respaldos = new List<Respaldo>
        {
            CreateCompletedRespaldo(now.AddDays(-1)),
            CreateCompletedRespaldo(now.AddDays(-2)),
        };

        _repoMock
            .Setup(r => r.GetExpiredAsync(_defaultConfig.MaxBackupCount, It.IsAny<DateTime>()))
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

        await CreateService().EnforceAsync(now);

        _repoMock.Verify(r => r.DeleteRangeAsync(It.IsAny<IEnumerable<Respaldo>>()), Times.Never);
    }
}
