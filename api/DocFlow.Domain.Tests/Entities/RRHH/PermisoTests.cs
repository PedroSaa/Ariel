using DocFlow.Domain.Entities.RRHH;
using DocFlow.Domain.Enums.RRHH;
using FluentAssertions;
using Xunit;

namespace DocFlow.Domain.Tests.Entities.RRHH;

public class PermisoTests
{
    private static Permiso CreatePermiso() => Permiso.Crear(
        Guid.NewGuid(),
        Guid.NewGuid(),
        TipoPermiso.Administrativo,
        "Gestión personal",
        new DateOnly(2026, 6, 1),
        new DateOnly(2026, 6, 2),
        Guid.NewGuid());

    [Fact]
    public void Crear_Should_Start_In_Borrador()
    {
        var permiso = CreatePermiso();
        permiso.Estado.Should().Be(EstadoSolicitudRrhh.Borrador);
    }

    [Fact]
    public void Crear_Should_Register_Historial_Entry()
    {
        var permiso = CreatePermiso();
        permiso.Historial.Should().HaveCount(1);
        permiso.Historial.First().Accion.Should().Be("Crear");
    }

    [Fact]
    public void Enviar_Should_Move_To_Pendiente()
    {
        var permiso = CreatePermiso();
        permiso.Enviar(Guid.NewGuid());
        permiso.Estado.Should().Be(EstadoSolicitudRrhh.Pendiente);
    }

    [Fact]
    public void Enviar_Should_Fail_When_Not_Borrador()
    {
        var permiso = CreatePermiso();
        permiso.Enviar(Guid.NewGuid());

        var act = () => permiso.Enviar(Guid.NewGuid());
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Aprobar_Should_Move_To_Aprobado()
    {
        var permiso = CreatePermiso();
        permiso.Enviar(Guid.NewGuid());
        permiso.Aprobar(Guid.NewGuid());

        permiso.Estado.Should().Be(EstadoSolicitudRrhh.Aprobado);
        permiso.AprobadoPor.Should().NotBeNull();
        permiso.AprobadoEn.Should().NotBeNull();
    }

    [Fact]
    public void Aprobar_Should_Fail_When_Not_Pendiente()
    {
        var permiso = CreatePermiso();

        var act = () => permiso.Aprobar(Guid.NewGuid());
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Rechazar_Should_Move_To_Rechazado()
    {
        var permiso = CreatePermiso();
        permiso.Enviar(Guid.NewGuid());
        permiso.Rechazar(Guid.NewGuid(), "Sin presupuesto");

        permiso.Estado.Should().Be(EstadoSolicitudRrhh.Rechazado);
        permiso.MotivoRechazo.Should().Be("Sin presupuesto");
    }

    [Fact]
    public void Rechazar_Should_Require_Motivo()
    {
        var permiso = CreatePermiso();
        permiso.Enviar(Guid.NewGuid());

        var act = () => permiso.Rechazar(Guid.NewGuid(), "");
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Cancelar_Should_Work_From_Borrador()
    {
        var permiso = CreatePermiso();
        permiso.Cancelar(Guid.NewGuid());
        permiso.Estado.Should().Be(EstadoSolicitudRrhh.Cancelado);
    }

    [Fact]
    public void Cancelar_Should_Work_From_Pendiente()
    {
        var permiso = CreatePermiso();
        permiso.Enviar(Guid.NewGuid());
        permiso.Cancelar(Guid.NewGuid());
        permiso.Estado.Should().Be(EstadoSolicitudRrhh.Cancelado);
    }

    [Fact]
    public void Cancelar_Should_Fail_From_Aprobado()
    {
        var permiso = CreatePermiso();
        permiso.Enviar(Guid.NewGuid());
        permiso.Aprobar(Guid.NewGuid());

        var act = () => permiso.Cancelar(Guid.NewGuid());
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Historial_Should_Track_All_Transitions()
    {
        var permiso = CreatePermiso();
        permiso.Enviar(Guid.NewGuid());
        permiso.Aprobar(Guid.NewGuid());

        permiso.Historial.Should().HaveCount(3);
        permiso.Historial.Select(h => h.Accion).Should().Contain(["Crear", "Enviar", "Aprobar"]);
    }

    [Fact]
    public void Crear_Parcial_Should_Require_Horas()
    {
        var act = () => Permiso.Crear(
            Guid.NewGuid(),
            Guid.NewGuid(),
            TipoPermiso.Personal,
            "Hora médico",
            new DateOnly(2026, 6, 1),
            new DateOnly(2026, 6, 1),
            Guid.NewGuid(),
            esJornadaCompleta: false,
            horaInicio: null,
            horaFin: null);

        act.Should().Throw<ArgumentException>();
    }
}
