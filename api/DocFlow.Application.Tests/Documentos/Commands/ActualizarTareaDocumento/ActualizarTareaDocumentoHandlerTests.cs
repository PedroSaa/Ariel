using DocFlow.Application.Documentos.Commands.ActualizarTareaDocumento;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.Documentos.Commands.ActualizarTareaDocumento;

public class ActualizarTareaDocumentoHandlerTests
{
    private readonly Mock<IDocumentoRepository> _repoMock = new();
    private readonly ActualizarTareaDocumentoHandler _handler;

    public ActualizarTareaDocumentoHandlerTests()
    {
        _handler = new ActualizarTareaDocumentoHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Should_Update_Task_And_Save_Document()
    {
        var documentoId = Guid.NewGuid();
        var usuarioId = Guid.NewGuid();
        var tarea = Tarea.Crear(documentoId, "Original", usuarioId, usuarioId);
        var documento = Documento.Crear(documentoId, 1, "OFI-2026-0001", new DateOnly(2026, 5, 16), Domain.Enums.TipoFormato.OFI, "Remitente", "Materia", usuarioId);
        documento.Tareas.Add(tarea);

        _repoMock.Setup(r => r.GetDetalleAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(documento);

        var tomorrow = DateTime.UtcNow.Date.AddDays(1);
        var cmd = new ActualizarTareaDocumentoCommand(
            documentoId,
            tarea.Id,
            usuarioId,
            "Actualizada",
            usuarioId,
            "Nueva observación",
            DateTime.SpecifyKind(tomorrow.AddHours(8), DateTimeKind.Unspecified),
            DateTime.SpecifyKind(tomorrow.AddHours(12), DateTimeKind.Unspecified));

        await _handler.Handle(cmd, CancellationToken.None);

        tarea.Descripcion.Should().Be("Actualizada");
        tarea.Observacion.Should().Be("Nueva observación");
        _repoMock.Verify(r => r.SaveAsync(documento, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Should_Reject_Update_When_Task_Is_Annulled()
    {
        var documentoId = Guid.NewGuid();
        var usuarioId = Guid.NewGuid();
        var tarea = Tarea.Crear(documentoId, "Original", usuarioId, usuarioId);
        tarea.Anular();
        var documento = Documento.Crear(documentoId, 1, "OFI-2026-0001", new DateOnly(2026, 5, 16), Domain.Enums.TipoFormato.OFI, "Remitente", "Materia", usuarioId);
        documento.Tareas.Add(tarea);

        _repoMock.Setup(r => r.GetDetalleAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(documento);

        var cmd = new ActualizarTareaDocumentoCommand(
            documentoId,
            tarea.Id,
            usuarioId,
            "Actualizada",
            usuarioId,
            null,
            null,
            null);

        var act = await Assert.ThrowsAsync<InvalidOperationException>(() => _handler.Handle(cmd, CancellationToken.None));

        act.Message.Should().Contain("anulada");
        _repoMock.Verify(r => r.SaveAsync(It.IsAny<Documento>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
