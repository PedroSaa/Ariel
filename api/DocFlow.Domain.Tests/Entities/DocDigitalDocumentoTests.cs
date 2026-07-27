using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace DocFlow.Domain.Tests.Entities;

public class DocDigitalDocumentoTests
{
    private static Guid NewId() => Guid.NewGuid();

    // ──────────────────────────────────────────────
    // Factory (Crear) invariants
    // ──────────────────────────────────────────────

    [Fact]
    public void Crear_ShouldSetAllProperties_WithCorrectValues()
    {
        var id = NewId();
        var documentoId = NewId();

        var entity = DocDigitalDocumento.Crear(
            id,
            documentoId,
            "DOC-2026-00123",
            "CITE-ABC-456");

        entity.Id.Should().Be(id);
        entity.DocumentoId.Should().Be(documentoId);
        entity.DocDigitalId.Should().Be("DOC-2026-00123");
        entity.Cite.Should().Be("CITE-ABC-456");
    }

    [Fact]
    public void Crear_ShouldSetEstadoToPendiente_ByDefault()
    {
        var entity = DocDigitalDocumento.Crear(
            NewId(), NewId(), "DOC-001", "CITE-001");

        entity.Estado.Should().Be(EstadoSeguimiento.Pendiente);
    }

    [Fact]
    public void Crear_ShouldSetFechaUltimaActualizacion_ToCurrentUtcTime()
    {
        var entity = DocDigitalDocumento.Crear(
            NewId(), NewId(), "DOC-001", "CITE-001");

        entity.FechaUltimaActualizacion.Should().BeCloseTo(
            DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    // ──────────────────────────────────────────────
    // Lifecycle: valid forward transitions
    // ──────────────────────────────────────────────

    [Fact]
    public void ActualizarEstado_ShouldTransition_PendienteToEntregado()
    {
        var entity = DocDigitalDocumento.Crear(
            NewId(), NewId(), "DOC-001", "CITE-001");

        entity.ActualizarEstado(EstadoSeguimiento.Entregado);

        entity.Estado.Should().Be(EstadoSeguimiento.Entregado);
    }

    [Fact]
    public void ActualizarEstado_ShouldTransition_EntregadoToLectura()
    {
        var entity = DocDigitalDocumento.Crear(
            NewId(), NewId(), "DOC-001", "CITE-001");
        entity.ActualizarEstado(EstadoSeguimiento.Entregado);

        entity.ActualizarEstado(EstadoSeguimiento.Lectura);

        entity.Estado.Should().Be(EstadoSeguimiento.Lectura);
    }

    [Fact]
    public void ActualizarEstado_ShouldTransition_LecturaToArchivado()
    {
        var entity = DocDigitalDocumento.Crear(
            NewId(), NewId(), "DOC-001", "CITE-001");
        entity.ActualizarEstado(EstadoSeguimiento.Entregado);
        entity.ActualizarEstado(EstadoSeguimiento.Lectura);

        entity.ActualizarEstado(EstadoSeguimiento.Archivado);

        entity.Estado.Should().Be(EstadoSeguimiento.Archivado);
    }

    [Fact]
    public void ActualizarEstado_ShouldFollowFullLifecycle()
    {
        var entity = DocDigitalDocumento.Crear(
            NewId(), NewId(), "DOC-001", "CITE-001");

        entity.ActualizarEstado(EstadoSeguimiento.Entregado);
        entity.Estado.Should().Be(EstadoSeguimiento.Entregado);

        entity.ActualizarEstado(EstadoSeguimiento.Lectura);
        entity.Estado.Should().Be(EstadoSeguimiento.Lectura);

        entity.ActualizarEstado(EstadoSeguimiento.Archivado);
        entity.Estado.Should().Be(EstadoSeguimiento.Archivado);
    }

    // ──────────────────────────────────────────────
    // Invalid transitions (skip states)
    // ──────────────────────────────────────────────

    [Fact]
    public void ActualizarEstado_ShouldReject_PendienteToLectura_Skip()
    {
        var entity = DocDigitalDocumento.Crear(
            NewId(), NewId(), "DOC-001", "CITE-001");

        var act = () => entity.ActualizarEstado(EstadoSeguimiento.Lectura);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*Pendiente*Lectura*");
    }

    [Fact]
    public void ActualizarEstado_ShouldReject_PendienteToArchivado_Skip()
    {
        var entity = DocDigitalDocumento.Crear(
            NewId(), NewId(), "DOC-001", "CITE-001");

        var act = () => entity.ActualizarEstado(EstadoSeguimiento.Archivado);

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void ActualizarEstado_ShouldReject_EntregadoToArchivado_Skip()
    {
        var entity = DocDigitalDocumento.Crear(
            NewId(), NewId(), "DOC-001", "CITE-001");
        entity.ActualizarEstado(EstadoSeguimiento.Entregado);

        var act = () => entity.ActualizarEstado(EstadoSeguimiento.Archivado);

        act.Should().Throw<InvalidOperationException>();
    }

    // ──────────────────────────────────────────────
    // Invalid transitions (backwards)
    // ──────────────────────────────────────────────

    [Fact]
    public void ActualizarEstado_ShouldReject_EntregadoToPendiente_Backwards()
    {
        var entity = DocDigitalDocumento.Crear(
            NewId(), NewId(), "DOC-001", "CITE-001");
        entity.ActualizarEstado(EstadoSeguimiento.Entregado);

        var act = () => entity.ActualizarEstado(EstadoSeguimiento.Pendiente);

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void ActualizarEstado_ShouldReject_LecturaToEntregado_Backwards()
    {
        var entity = DocDigitalDocumento.Crear(
            NewId(), NewId(), "DOC-001", "CITE-001");
        entity.ActualizarEstado(EstadoSeguimiento.Entregado);
        entity.ActualizarEstado(EstadoSeguimiento.Lectura);

        var act = () => entity.ActualizarEstado(EstadoSeguimiento.Entregado);

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void ActualizarEstado_ShouldReject_LecturaToPendiente_Backwards()
    {
        var entity = DocDigitalDocumento.Crear(
            NewId(), NewId(), "DOC-001", "CITE-001");
        entity.ActualizarEstado(EstadoSeguimiento.Entregado);
        entity.ActualizarEstado(EstadoSeguimiento.Lectura);

        var act = () => entity.ActualizarEstado(EstadoSeguimiento.Pendiente);

        act.Should().Throw<InvalidOperationException>();
    }

    // ──────────────────────────────────────────────
    // Terminal state (Archivado) — no exit
    // ──────────────────────────────────────────────

    [Fact]
    public void ActualizarEstado_ShouldReject_ArchivadoToEntregado_Terminal()
    {
        var entity = DocDigitalDocumento.Crear(
            NewId(), NewId(), "DOC-001", "CITE-001");
        entity.ActualizarEstado(EstadoSeguimiento.Entregado);
        entity.ActualizarEstado(EstadoSeguimiento.Lectura);
        entity.ActualizarEstado(EstadoSeguimiento.Archivado);

        var act = () => entity.ActualizarEstado(EstadoSeguimiento.Entregado);

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void ActualizarEstado_ShouldReject_ArchivadoToLectura_Terminal()
    {
        var entity = DocDigitalDocumento.Crear(
            NewId(), NewId(), "DOC-001", "CITE-001");
        entity.ActualizarEstado(EstadoSeguimiento.Entregado);
        entity.ActualizarEstado(EstadoSeguimiento.Lectura);
        entity.ActualizarEstado(EstadoSeguimiento.Archivado);

        var act = () => entity.ActualizarEstado(EstadoSeguimiento.Lectura);

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void ActualizarEstado_ShouldReject_ArchivadoToPendiente_Terminal()
    {
        var entity = DocDigitalDocumento.Crear(
            NewId(), NewId(), "DOC-001", "CITE-001");
        entity.ActualizarEstado(EstadoSeguimiento.Entregado);
        entity.ActualizarEstado(EstadoSeguimiento.Lectura);
        entity.ActualizarEstado(EstadoSeguimiento.Archivado);

        var act = () => entity.ActualizarEstado(EstadoSeguimiento.Pendiente);

        act.Should().Throw<InvalidOperationException>();
    }

    // ──────────────────────────────────────────────
    // Idempotency (same state)
    // ──────────────────────────────────────────────

    [Fact]
    public void ActualizarEstado_ShouldBeIdempotent_WhenAlreadyInEstado()
    {
        var entity = DocDigitalDocumento.Crear(
            NewId(), NewId(), "DOC-001", "CITE-001");

        entity.ActualizarEstado(EstadoSeguimiento.Pendiente); // same state

        entity.Estado.Should().Be(EstadoSeguimiento.Pendiente);
    }

    [Fact]
    public void ActualizarEstado_ShouldBeIdempotent_WhenCalledMultipleTimesSameState()
    {
        var entity = DocDigitalDocumento.Crear(
            NewId(), NewId(), "DOC-001", "CITE-001");
        entity.ActualizarEstado(EstadoSeguimiento.Entregado);

        entity.ActualizarEstado(EstadoSeguimiento.Entregado);
        entity.ActualizarEstado(EstadoSeguimiento.Entregado);
        entity.ActualizarEstado(EstadoSeguimiento.Entregado);

        entity.Estado.Should().Be(EstadoSeguimiento.Entregado);
    }

    // ──────────────────────────────────────────────
    // FechaUltimaActualizacion behavior
    // ──────────────────────────────────────────────

    [Fact]
    public void ActualizarEstado_ShouldUpdateFechaUltimaActualizacion_OnTransition()
    {
        var entity = DocDigitalDocumento.Crear(
            NewId(), NewId(), "DOC-001", "CITE-001");
        var before = entity.FechaUltimaActualizacion;

        // Small delay to ensure timestamp changes
        Thread.Sleep(10);
        entity.ActualizarEstado(EstadoSeguimiento.Entregado);

        entity.FechaUltimaActualizacion.Should().BeAfter(before);
    }

    [Fact]
    public void ActualizarEstado_ShouldNotUpdateFechaUltimaActualizacion_WhenSameState()
    {
        var entity = DocDigitalDocumento.Crear(
            NewId(), NewId(), "DOC-001", "CITE-001");
        var before = entity.FechaUltimaActualizacion;

        entity.ActualizarEstado(EstadoSeguimiento.Pendiente); // same state

        entity.FechaUltimaActualizacion.Should().Be(before);
    }
}
