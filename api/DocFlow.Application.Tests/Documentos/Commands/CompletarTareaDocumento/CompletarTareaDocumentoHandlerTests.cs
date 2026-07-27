using DocFlow.Application.Documentos.Commands.CompletarTareaDocumento;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.Documentos.Commands.CompletarTareaDocumento;

public class CompletarTareaDocumentoHandlerTests
{
    private readonly Mock<IDocumentoRepository> _repoMock = new();
    private readonly CompletarTareaDocumentoHandler _handler;

    public CompletarTareaDocumentoHandlerTests()
    {
        _handler = new CompletarTareaDocumentoHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Should_Complete_Task_And_Save()
    {
        var documentoId = Guid.NewGuid();
        var usuarioId = Guid.NewGuid();
        var tarea = Tarea.Crear(documentoId, "Original", usuarioId, usuarioId);
        var documento = Documento.Crear(documentoId, 1, "OFI-2026-0001", new DateOnly(2026, 5, 16), Domain.Enums.TipoFormato.OFI, "Remitente", "Materia", usuarioId);
        documento.Tareas.Add(tarea);

        _repoMock.Setup(r => r.GetDetalleAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(documento);

        var cmd = new CompletarTareaDocumentoCommand(
            documentoId,
            tarea.Id,
            usuarioId,
            DateTime.SpecifyKind(DateTime.UtcNow.Date.AddDays(1).AddHours(9), DateTimeKind.Unspecified));

        await _handler.Handle(cmd, CancellationToken.None);

        tarea.Completada.Should().BeTrue();
        tarea.FechaCumplimiento.Should().NotBeNull();
        _repoMock.Verify(r => r.SaveAsync(documento, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Should_Reject_Completion_When_Task_Is_Annulled()
    {
        var documentoId = Guid.NewGuid();
        var usuarioId = Guid.NewGuid();
        var tarea = Tarea.Crear(documentoId, "Original", usuarioId, usuarioId);
        tarea.Anular();
        var documento = Documento.Crear(documentoId, 1, "OFI-2026-0001", new DateOnly(2026, 5, 16), Domain.Enums.TipoFormato.OFI, "Remitente", "Materia", usuarioId);
        documento.Tareas.Add(tarea);

        _repoMock.Setup(r => r.GetDetalleAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(documento);

        var cmd = new CompletarTareaDocumentoCommand(
            documentoId,
            tarea.Id,
            usuarioId,
            DateTime.SpecifyKind(DateTime.UtcNow.Date.AddDays(1).AddHours(9), DateTimeKind.Unspecified));

        await Assert.ThrowsAsync<InvalidOperationException>(() => _handler.Handle(cmd, CancellationToken.None));
        _repoMock.Verify(r => r.SaveAsync(It.IsAny<Documento>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
