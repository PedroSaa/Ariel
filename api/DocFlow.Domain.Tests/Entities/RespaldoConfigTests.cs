using DocFlow.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace DocFlow.Domain.Tests.Entities;

public class RespaldoConfigTests
{
    [Fact]
    public void Crear_Should_Set_All_Properties()
    {
        var id = Guid.NewGuid();
        var config = RespaldoConfig.Crear(
            id, intervalo: 60, habilitado: true,
            maxBackupCount: 10, retentionDays: 30,
            outputPath: "./Respaldos", timeoutMinutos: 30);

        config.Id.Should().Be(id);
        config.IntervaloMinutos.Should().Be(60);
        config.Habilitado.Should().BeTrue();
        config.MaxBackupCount.Should().Be(10);
        config.RetentionDays.Should().Be(30);
        config.OutputPath.Should().Be("./Respaldos");
        config.TimeoutMinutos.Should().Be(30);
        config.ActualizadoEn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Crear_Should_Use_Default_OutputPath_When_Empty()
    {
        var config = RespaldoConfig.Crear(
            Guid.NewGuid(), intervalo: 60, habilitado: true,
            maxBackupCount: 10, retentionDays: 30,
            outputPath: "", timeoutMinutos: 30);

        config.OutputPath.Should().Be("./Respaldos");
    }

    [Fact]
    public void Actualizar_Should_Update_All_Properties()
    {
        var config = RespaldoConfig.Crear(
            Guid.NewGuid(), intervalo: 60, habilitado: true,
            maxBackupCount: 10, retentionDays: 30,
            outputPath: "./Respaldos", timeoutMinutos: 30);

        config.Actualizar(
            intervalo: 120, habilitado: false,
            maxBackupCount: 5, retentionDays: 7,
            outputPath: "/backups", timeoutMinutos: 60);

        config.IntervaloMinutos.Should().Be(120);
        config.Habilitado.Should().BeFalse();
        config.MaxBackupCount.Should().Be(5);
        config.RetentionDays.Should().Be(7);
        config.OutputPath.Should().Be("/backups");
        config.TimeoutMinutos.Should().Be(60);
    }
}
