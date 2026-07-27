using DocFlow.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace DocFlow.Domain.Tests.Entities;

public class TareaExpedienteTests
{
    [Fact]
    public void Crear_ShouldSetDefaultValues()
    {
        var expedienteId = Guid.NewGuid();

        var tarea = TareaExpediente.Crear(expedienteId, "Revisar documento");

        tarea.ExpedienteId.Should().Be(expedienteId);
        tarea.Descripcion.Should().Be("Revisar documento");
        tarea.Completada.Should().BeFalse();
        tarea.FechaCompletado.Should().BeNull();
        tarea.CompletadoPorId.Should().BeNull();
        tarea.CreadoEn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Crear_ShouldAcceptOptionalFields()
    {
        var asignadoAId = Guid.NewGuid();
        var fechaVencimiento = new DateTime(2026, 6, 1);

        var tarea = TareaExpediente.Crear(Guid.NewGuid(), "Tarea",
            asignadoAId: asignadoAId, fechaVencimiento: fechaVencimiento);

        tarea.AsignadoAId.Should().Be(asignadoAId);
        tarea.FechaVencimiento.Should().Be(fechaVencimiento);
    }

    [Fact]
    public void Completar_ShouldMarkAsComplete()
    {
        var tarea = TareaExpediente.Crear(Guid.NewGuid(), "Tarea");
        var userId = Guid.NewGuid();

        tarea.Completar(userId);

        tarea.Completada.Should().BeTrue();
        tarea.FechaCompletado.Should().NotBeNull();
        tarea.FechaCompletado.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        tarea.CompletadoPorId.Should().Be(userId);
    }

    [Fact]
    public void Completar_ShouldThrow_WhenAlreadyCompleted()
    {
        var tarea = TareaExpediente.Crear(Guid.NewGuid(), "Tarea");
        tarea.Completar(Guid.NewGuid());

        var act = () => tarea.Completar(Guid.NewGuid());
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("La tarea ya está completada.");
    }

    [Fact]
    public void Reabrir_ShouldMarkAsNotComplete()
    {
        var tarea = TareaExpediente.Crear(Guid.NewGuid(), "Tarea");
        tarea.Completar(Guid.NewGuid());

        tarea.Reabrir();

        tarea.Completada.Should().BeFalse();
        tarea.FechaCompletado.Should().BeNull();
        tarea.CompletadoPorId.Should().BeNull();
    }

    [Fact]
    public void Reabrir_ShouldThrow_WhenNotCompleted()
    {
        var tarea = TareaExpediente.Crear(Guid.NewGuid(), "Tarea");

        var act = () => tarea.Reabrir();
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("La tarea no está completada.");
    }
}
