using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace DocFlow.Domain.Tests.Entities;

public class RestoreLogTests
{
    [Fact]
    public void Crear_Should_Set_Pendiente_Estado()
    {
        var respaldoId = Guid.NewGuid();
        var log = RestoreLog.Crear(respaldoId);

        log.Estado.Should().Be(EstadoRestore.Pendiente);
        log.RespaldoId.Should().Be(respaldoId);
        log.Id.Should().NotBe(Guid.Empty);
        log.FechaInicio.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        log.FechaFin.Should().BeNull();
        log.MensajeError.Should().BeNull();
    }

    [Fact]
    public void MarcarEnProceso_Should_Set_Estado_To_EnProceso()
    {
        var log = RestoreLog.Crear(Guid.NewGuid());
        log.MarcarEnProceso();
        log.Estado.Should().Be(EstadoRestore.EnProceso);
    }

    [Fact]
    public void Completar_Should_Set_Estado_And_FechaFin()
    {
        var log = RestoreLog.Crear(Guid.NewGuid());
        log.MarcarEnProceso();

        log.Completar();

        log.Estado.Should().Be(EstadoRestore.Completado);
        log.FechaFin.Should().NotBeNull();
        log.FechaFin.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Fallar_Should_Set_Estado_And_MensajeError_And_FechaFin()
    {
        var log = RestoreLog.Crear(Guid.NewGuid());
        log.MarcarEnProceso();

        log.Fallar("Algo salió mal");

        log.Estado.Should().Be(EstadoRestore.Fallido);
        log.MensajeError.Should().Be("Algo salió mal");
        log.FechaFin.Should().NotBeNull();
    }

    [Fact]
    public void Fallar_Should_Accept_Null_Error()
    {
        var log = RestoreLog.Crear(Guid.NewGuid());
        log.MarcarEnProceso();

        log.Fallar(null);

        log.Estado.Should().Be(EstadoRestore.Fallido);
        log.MensajeError.Should().BeNull();
    }
}
