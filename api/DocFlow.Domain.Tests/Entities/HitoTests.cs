using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace DocFlow.Domain.Tests.Entities;

public class HitoTests
{
    [Fact]
    public void Crear_ShouldSetDefaultValues()
    {
        var expedienteId = Guid.NewGuid();

        var hito = Hito.Crear(expedienteId, "Hito Test", TipoHito.Inicio, 1);

        hito.ExpedienteId.Should().Be(expedienteId);
        hito.Titulo.Should().Be("Hito Test");
        hito.Tipo.Should().Be(TipoHito.Inicio);
        hito.Orden.Should().Be(1);
        hito.Completado.Should().BeFalse();
        hito.Fecha.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        hito.CreadoEn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        hito.ActualizadoEn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Crear_ShouldAcceptOptionalFields()
    {
        var fecha = new DateTime(2026, 5, 15);
        var parentId = Guid.NewGuid();

        var hito = Hito.Crear(Guid.NewGuid(), "Hito", TipoHito.Final, 2,
            descripcion: "Desc", fecha: fecha, parentHitoId: parentId);

        hito.Descripcion.Should().Be("Desc");
        hito.Fecha.Should().Be(fecha);
        hito.ParentHitoId.Should().Be(parentId);
    }

    [Fact]
    public void MarcarCompletado_ShouldSetCompletadoToTrue()
    {
        var hito = Hito.Crear(Guid.NewGuid(), "Hito", TipoHito.Intermedio, 1);
        hito.MarcarCompletado();

        hito.Completado.Should().BeTrue();
        hito.ActualizadoEn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void MarcarCompletado_ShouldThrow_WhenAlreadyCompletado()
    {
        var hito = Hito.Crear(Guid.NewGuid(), "Hito", TipoHito.Inicio, 1);
        hito.MarcarCompletado();

        var act = () => hito.MarcarCompletado();
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("El hito ya está completado.");
    }

    [Fact]
    public void MarcarPendiente_ShouldSetCompletadoToFalse()
    {
        var hito = Hito.Crear(Guid.NewGuid(), "Hito", TipoHito.Inicio, 1);
        hito.MarcarCompletado();
        hito.MarcarPendiente();

        hito.Completado.Should().BeFalse();
    }

    [Fact]
    public void MarcarPendiente_ShouldThrow_WhenAlreadyPendiente()
    {
        var hito = Hito.Crear(Guid.NewGuid(), "Hito", TipoHito.Inicio, 1);

        var act = () => hito.MarcarPendiente();
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("El hito ya está pendiente.");
    }

    [Fact]
    public void NavigationProperties_ShouldBeInitialized()
    {
        var hito = Hito.Crear(Guid.NewGuid(), "Hito", TipoHito.Inicio, 1);

        hito.HitosHijos.Should().NotBeNull();
    }
}
