using DocFlow.Domain.Entities.RRHH;
using DocFlow.Domain.Enums.RRHH;
using FluentAssertions;
using Xunit;

namespace DocFlow.Domain.Tests.Entities.RRHH;

public class AsignacionJornadaTests
{
    private static readonly Guid SomeJornadaId = Guid.NewGuid();
    private static readonly Guid SomeDestinoId = Guid.NewGuid();
    private static readonly Guid SomeCreadoPor = Guid.NewGuid();

    private static AsignacionJornada CreateValid(
        NivelAsignacionJornada nivel = NivelAsignacionJornada.Trabajador,
        DateOnly? desde = null,
        DateOnly? hasta = null)
    {
        return AsignacionJornada.Crear(
            Guid.NewGuid(),
            SomeJornadaId,
            nivel,
            SomeDestinoId,
            desde ?? new DateOnly(2026, 1, 1),
            hasta,
            SomeCreadoPor);
    }

    // ─── Factory invariants ───────────────────────────────────────────────────

    [Fact]
    public void Crear_Should_Succeed_With_Valid_Values()
    {
        var asignacion = CreateValid();
        asignacion.Id.Should().NotBeEmpty();
        asignacion.JornadaId.Should().Be(SomeJornadaId);
        asignacion.DestinoId.Should().Be(SomeDestinoId);
        asignacion.CreadoPor.Should().Be(SomeCreadoPor);
        asignacion.FechaHasta.Should().BeNull();
    }

    [Fact]
    public void Crear_Should_Throw_When_Id_Empty()
    {
        var act = () => AsignacionJornada.Crear(
            Guid.Empty, SomeJornadaId, NivelAsignacionJornada.Trabajador,
            SomeDestinoId, new DateOnly(2026, 1, 1), null, SomeCreadoPor);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Crear_Should_Throw_When_JornadaId_Empty()
    {
        var act = () => AsignacionJornada.Crear(
            Guid.NewGuid(), Guid.Empty, NivelAsignacionJornada.Trabajador,
            SomeDestinoId, new DateOnly(2026, 1, 1), null, SomeCreadoPor);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Crear_Should_Throw_When_DestinoId_Empty()
    {
        var act = () => AsignacionJornada.Crear(
            Guid.NewGuid(), SomeJornadaId, NivelAsignacionJornada.Trabajador,
            Guid.Empty, new DateOnly(2026, 1, 1), null, SomeCreadoPor);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Crear_Should_Throw_When_CreadoPor_Empty()
    {
        var act = () => AsignacionJornada.Crear(
            Guid.NewGuid(), SomeJornadaId, NivelAsignacionJornada.Trabajador,
            SomeDestinoId, new DateOnly(2026, 1, 1), null, Guid.Empty);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Crear_Should_Throw_When_FechaHasta_Before_FechaDesde()
    {
        var act = () => AsignacionJornada.Crear(
            Guid.NewGuid(), SomeJornadaId, NivelAsignacionJornada.Trabajador,
            SomeDestinoId,
            new DateOnly(2026, 6, 1),
            new DateOnly(2026, 5, 31),  // before desde
            SomeCreadoPor);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Crear_Should_Succeed_When_FechaHasta_Equals_FechaDesde()
    {
        var fecha = new DateOnly(2026, 6, 15);
        var asignacion = AsignacionJornada.Crear(
            Guid.NewGuid(), SomeJornadaId, NivelAsignacionJornada.Trabajador,
            SomeDestinoId, fecha, fecha, SomeCreadoPor);
        asignacion.FechaHasta.Should().Be(fecha);
    }

    [Fact]
    public void Crear_Should_Succeed_With_Departamento_Nivel()
    {
        var asignacion = CreateValid(NivelAsignacionJornada.Departamento);
        asignacion.Nivel.Should().Be(NivelAsignacionJornada.Departamento);
    }

    // ─── EstaVigente ──────────────────────────────────────────────────────────

    [Fact]
    public void EstaVigente_Should_Return_True_On_FechaDesde()
    {
        var desde = new DateOnly(2026, 1, 1);
        var asignacion = CreateValid(desde: desde);
        asignacion.EstaVigente(desde).Should().BeTrue();
    }

    [Fact]
    public void EstaVigente_Should_Return_True_Within_Range()
    {
        var asignacion = CreateValid(
            desde: new DateOnly(2026, 1, 1),
            hasta: new DateOnly(2026, 12, 31));
        asignacion.EstaVigente(new DateOnly(2026, 6, 15)).Should().BeTrue();
    }

    [Fact]
    public void EstaVigente_Should_Return_True_On_FechaHasta()
    {
        var hasta = new DateOnly(2026, 12, 31);
        var asignacion = CreateValid(desde: new DateOnly(2026, 1, 1), hasta: hasta);
        asignacion.EstaVigente(hasta).Should().BeTrue();
    }

    [Fact]
    public void EstaVigente_Should_Return_False_Before_FechaDesde()
    {
        var asignacion = CreateValid(desde: new DateOnly(2026, 3, 1));
        asignacion.EstaVigente(new DateOnly(2026, 2, 28)).Should().BeFalse();
    }

    [Fact]
    public void EstaVigente_Should_Return_False_After_FechaHasta()
    {
        var asignacion = CreateValid(
            desde: new DateOnly(2026, 1, 1),
            hasta: new DateOnly(2026, 6, 30));
        asignacion.EstaVigente(new DateOnly(2026, 7, 1)).Should().BeFalse();
    }

    [Fact]
    public void EstaVigente_Should_Return_True_After_FechaDesde_When_NoFechaHasta()
    {
        var asignacion = CreateValid(desde: new DateOnly(2026, 1, 1));
        asignacion.EstaVigente(new DateOnly(2030, 12, 31)).Should().BeTrue();
    }

    // ─── Finalizar ────────────────────────────────────────────────────────────

    [Fact]
    public void Finalizar_Should_Set_FechaHasta()
    {
        var asignacion = CreateValid(desde: new DateOnly(2026, 1, 1));
        var hasta = new DateOnly(2026, 6, 30);
        asignacion.Finalizar(hasta);
        asignacion.FechaHasta.Should().Be(hasta);
    }

    [Fact]
    public void Finalizar_Should_Throw_When_FechaHasta_Before_FechaDesde()
    {
        var asignacion = CreateValid(desde: new DateOnly(2026, 6, 1));
        var act = () => asignacion.Finalizar(new DateOnly(2026, 5, 31));
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Finalizar_Should_Accept_Same_Date_As_FechaDesde()
    {
        var desde = new DateOnly(2026, 6, 15);
        var asignacion = CreateValid(desde: desde);
        asignacion.Finalizar(desde);
        asignacion.FechaHasta.Should().Be(desde);
    }
}
