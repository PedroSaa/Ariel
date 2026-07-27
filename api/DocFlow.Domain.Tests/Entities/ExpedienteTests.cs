using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace DocFlow.Domain.Tests.Entities;

public class ExpedienteTests
{
    [Fact]
    public void Crear_ShouldSetDefaultValues_WhenCreated()
    {
        var id = Guid.NewGuid();
        var creadoPor = Guid.NewGuid();

        var expediente = Expediente.Crear(id, "EXP-2026-001", "Expediente Test", creadoPor);

        expediente.Id.Should().Be(id);
        expediente.NumeroExpediente.Should().Be("EXP-2026-001");
        expediente.Titulo.Should().Be("Expediente Test");
        expediente.Estado.Should().Be(EstadoExpediente.Pendiente);
        expediente.FechaCreacion.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        expediente.CreadoPor.Should().Be(creadoPor);
        expediente.CreadoEn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        expediente.ActualizadoEn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Crear_ShouldAcceptOptionalFields()
    {
        var departamentoId = Guid.NewGuid();
        var responsableId = Guid.NewGuid();

        var expediente = Expediente.Crear(Guid.NewGuid(), "EXP-001", "T", Guid.NewGuid(),
            descripcion: "Desc",
            tipoExpediente: "Judicial",
            departamentoId: departamentoId,
            responsableId: responsableId);

        expediente.Descripcion.Should().Be("Desc");
        expediente.TipoExpediente.Should().Be("Judicial");
        expediente.DepartamentoId.Should().Be(departamentoId);
        expediente.ResponsableId.Should().Be(responsableId);
    }

    [Fact]
    public void Cerrar_ShouldSetEstadoToCerrado_WhenInPendiente()
    {
        var expediente = Expediente.Crear(Guid.NewGuid(), "EXP-001", "T", Guid.NewGuid());
        expediente.Cerrar();

        expediente.Estado.Should().Be(EstadoExpediente.Cerrado);
        expediente.FechaCierre.Should().NotBeNull();
    }

    [Fact]
    public void Cerrar_ShouldSetEstadoToCerrado_WhenInEnProceso()
    {
        var expediente = Expediente.Crear(Guid.NewGuid(), "EXP-001", "T", Guid.NewGuid(),
            tipoExpediente: "Test");
        // Manual force EnProceso via reanudar after suspender — we need to get to EnProceso first
        // Expediente starts as Pendiente, so we need to work around state machine.
        // Use reflection or a helper to set EnProceso.
        typeof(Expediente).GetProperty("Estado")!
            .SetValue(expediente, EstadoExpediente.EnProceso);

        expediente.Cerrar();

        expediente.Estado.Should().Be(EstadoExpediente.Cerrado);
    }

    [Fact]
    public void Cerrar_ShouldThrow_WhenAlreadyCerrado()
    {
        var expediente = Expediente.Crear(Guid.NewGuid(), "EXP-001", "T", Guid.NewGuid());
        expediente.Cerrar();

        var act = () => expediente.Cerrar();
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("Solo se pueden cerrar expedientes en estado Pendiente o EnProceso.");
    }

    [Fact]
    public void Cerrar_ShouldThrow_WhenSuspendido()
    {
        var expediente = Expediente.Crear(Guid.NewGuid(), "EXP-001", "T", Guid.NewGuid());
        typeof(Expediente).GetProperty("Estado")!
            .SetValue(expediente, EstadoExpediente.Suspendido);

        var act = () => expediente.Cerrar();
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Suspender_ShouldSetEstadoToSuspendido_WhenInEnProceso()
    {
        var expediente = Expediente.Crear(Guid.NewGuid(), "EXP-001", "T", Guid.NewGuid());
        typeof(Expediente).GetProperty("Estado")!
            .SetValue(expediente, EstadoExpediente.EnProceso);

        expediente.Suspender();

        expediente.Estado.Should().Be(EstadoExpediente.Suspendido);
    }

    [Fact]
    public void Suspender_ShouldThrow_WhenNotInEnProceso()
    {
        var expediente = Expediente.Crear(Guid.NewGuid(), "EXP-001", "T", Guid.NewGuid());

        var act = () => expediente.Suspender();
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("Solo se pueden suspender expedientes en estado EnProceso.");
    }

    [Fact]
    public void Reanudar_ShouldSetEstadoToEnProceso_WhenSuspendido()
    {
        var expediente = Expediente.Crear(Guid.NewGuid(), "EXP-001", "T", Guid.NewGuid());
        typeof(Expediente).GetProperty("Estado")!
            .SetValue(expediente, EstadoExpediente.Suspendido);

        expediente.Reanudar();

        expediente.Estado.Should().Be(EstadoExpediente.EnProceso);
    }

    [Fact]
    public void Reanudar_ShouldThrow_WhenNotSuspendido()
    {
        var expediente = Expediente.Crear(Guid.NewGuid(), "EXP-001", "T", Guid.NewGuid());

        var act = () => expediente.Reanudar();
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("Solo se pueden reanudar expedientes suspendidos.");
    }

    [Fact]
    public void NavigationCollections_ShouldBeInitialized()
    {
        var expediente = Expediente.Crear(Guid.NewGuid(), "EXP-001", "T", Guid.NewGuid());

        expediente.Documentos.Should().NotBeNull();
        expediente.Hitos.Should().NotBeNull();
        expediente.Bitacora.Should().NotBeNull();
        expediente.Tareas.Should().NotBeNull();
    }
}
