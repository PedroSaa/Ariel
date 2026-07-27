using DocFlow.Domain.Entities.RRHH;
using DocFlow.Domain.Enums.RRHH;
using FluentAssertions;
using Xunit;

namespace DocFlow.Domain.Tests.Entities.RRHH;

public class HorasExtraTests
{
    private static HorasExtra CreateHorasExtra() => HorasExtra.Crear(
        Guid.NewGuid(),
        Guid.NewGuid(),
        new DateOnly(2026, 6, 1),
        new TimeOnly(18, 0),
        new TimeOnly(21, 0),
        "Cierre mensual",
        Guid.NewGuid());

    [Fact]
    public void Crear_Should_Start_In_Borrador()
    {
        var horasExtra = CreateHorasExtra();
        horasExtra.Estado.Should().Be(EstadoSolicitudRrhh.Borrador);
    }

    [Fact]
    public void Crear_Should_Calculate_CantidadHoras()
    {
        var horasExtra = CreateHorasExtra();
        horasExtra.CantidadHoras.Should().Be(3m);
    }

    [Fact]
    public void Crear_Should_Register_Historial_Entry()
    {
        var horasExtra = CreateHorasExtra();
        horasExtra.Historial.Should().HaveCount(1);
        horasExtra.Historial.First().Accion.Should().Be("Crear");
    }

    [Fact]
    public void Crear_Should_Fail_When_HoraFin_Before_HoraInicio()
    {
        var act = () => HorasExtra.Crear(
            Guid.NewGuid(),
            Guid.NewGuid(),
            new DateOnly(2026, 6, 1),
            new TimeOnly(21, 0),
            new TimeOnly(18, 0),
            "Motivo",
            Guid.NewGuid());

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Enviar_Should_Move_To_Pendiente()
    {
        var horasExtra = CreateHorasExtra();
        horasExtra.Enviar(Guid.NewGuid());
        horasExtra.Estado.Should().Be(EstadoSolicitudRrhh.Pendiente);
    }

    [Fact]
    public void Enviar_Should_Fail_When_Not_Borrador()
    {
        var horasExtra = CreateHorasExtra();
        horasExtra.Enviar(Guid.NewGuid());

        var act = () => horasExtra.Enviar(Guid.NewGuid());
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Aprobar_Should_Move_To_Aprobado()
    {
        var horasExtra = CreateHorasExtra();
        horasExtra.Enviar(Guid.NewGuid());
        horasExtra.Aprobar(Guid.NewGuid());

        horasExtra.Estado.Should().Be(EstadoSolicitudRrhh.Aprobado);
        horasExtra.AprobadoPor.Should().NotBeNull();
        horasExtra.AprobadoEn.Should().NotBeNull();
    }

    [Fact]
    public void Aprobar_Should_Fail_When_Not_Pendiente()
    {
        var horasExtra = CreateHorasExtra();

        var act = () => horasExtra.Aprobar(Guid.NewGuid());
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Rechazar_Should_Move_To_Rechazado()
    {
        var horasExtra = CreateHorasExtra();
        horasExtra.Enviar(Guid.NewGuid());
        horasExtra.Rechazar(Guid.NewGuid(), "No corresponde");

        horasExtra.Estado.Should().Be(EstadoSolicitudRrhh.Rechazado);
        horasExtra.MotivoRechazo.Should().Be("No corresponde");
    }

    [Fact]
    public void Rechazar_Should_Require_Motivo()
    {
        var horasExtra = CreateHorasExtra();
        horasExtra.Enviar(Guid.NewGuid());

        var act = () => horasExtra.Rechazar(Guid.NewGuid(), "");
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Cancelar_Should_Work_From_Borrador()
    {
        var horasExtra = CreateHorasExtra();
        horasExtra.Cancelar(Guid.NewGuid());
        horasExtra.Estado.Should().Be(EstadoSolicitudRrhh.Cancelado);
    }

    [Fact]
    public void Cancelar_Should_Work_From_Pendiente()
    {
        var horasExtra = CreateHorasExtra();
        horasExtra.Enviar(Guid.NewGuid());
        horasExtra.Cancelar(Guid.NewGuid());
        horasExtra.Estado.Should().Be(EstadoSolicitudRrhh.Cancelado);
    }

    [Fact]
    public void Cancelar_Should_Fail_From_Aprobado()
    {
        var horasExtra = CreateHorasExtra();
        horasExtra.Enviar(Guid.NewGuid());
        horasExtra.Aprobar(Guid.NewGuid());

        var act = () => horasExtra.Cancelar(Guid.NewGuid());
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Historial_Should_Track_All_Transitions()
    {
        var horasExtra = CreateHorasExtra();
        horasExtra.Enviar(Guid.NewGuid());
        horasExtra.Aprobar(Guid.NewGuid());

        horasExtra.Historial.Should().HaveCount(3);
        horasExtra.Historial.Select(h => h.Accion).Should().Contain(["Crear", "Enviar", "Aprobar"]);
    }
}
