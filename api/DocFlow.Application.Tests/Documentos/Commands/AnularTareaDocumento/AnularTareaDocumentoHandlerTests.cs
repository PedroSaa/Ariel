using DocFlow.Application.Documentos.Commands.AnularTareaDocumento;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.Documentos.Commands.AnularTareaDocumento;

public class AnularTareaDocumentoHandlerTests
{
    private readonly Mock<IDocumentoRepository> _repoMock = new();
    private readonly AnularTareaDocumentoHandler _handler;

    public AnularTareaDocumentoHandlerTests()
    {
        _handler = new AnularTareaDocumentoHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Should_Annul_Task_And_Save_Document()
    {
        var documentoId = Guid.NewGuid();
        var usuarioId = Guid.NewGuid();
        var tarea = Tarea.Crear(documentoId, "Original", usuarioId, usuarioId);
        var documento = Documento.Crear(documentoId, 1, "OFI-2026-0001", new DateOnly(2026, 5, 16), Domain.Enums.TipoFormato.OFI, "Remitente", "Materia", usuarioId);
        documento.Tareas.Add(tarea);

        _repoMock.Setup(r => r.GetDetalleAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(documento);

        var cmd = new AnularTareaDocumentoCommand(documentoId, tarea.Id, usuarioId);

        await _handler.Handle(cmd, CancellationToken.None);

        tarea.Anulada.Should().BeTrue();
        _repoMock.Verify(r => r.SaveAsync(documento, It.IsAny<CancellationToken>()), Times.Once);
    }
}
