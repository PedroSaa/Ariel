using DocFlow.Application.Documentos.Online.Commands.OpenDocumentoOnline;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.DocumentoOnline.Commands;

public class OpenDocumentoOnlineHandlerTests
{
    private readonly Mock<IDocumentoOnlineRepository> _onlineRepoMock = new();
    private readonly Mock<IDocumentoRepository> _docRepoMock = new();
    private readonly Mock<IPlantillaResolver> _resolverMock = new();
    private readonly OpenDocumentoOnlineHandler _handler;

    public OpenDocumentoOnlineHandlerTests()
    {
        _handler = new OpenDocumentoOnlineHandler(
            _onlineRepoMock.Object,
            _docRepoMock.Object,
            _resolverMock.Object);
    }

    [Fact]
    public async Task Should_Create_DocumentoOnline_When_Not_Exists_And_Template_Available()
    {
        var documentoId = Guid.NewGuid();
        var usuarioId = Guid.NewGuid();
        var doc = CreateTestDocumento(documentoId, TipoFormato.OFI);

        _docRepoMock.Setup(r => r.GetDetalleAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doc);

        _resolverMock.Setup(r => r.Resolve(TipoFormato.OFI))
            .Returns("Plantillas/OFI.docx");

        DocumentoOnline? capturedDocOnline = null;
        _onlineRepoMock.Setup(r => r.GetByDocumentoIdAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((DocumentoOnline?)null);

        _onlineRepoMock.Setup(r => r.SaveAsync(It.IsAny<DocumentoOnline>(), It.IsAny<CancellationToken>()))
            .Callback<DocumentoOnline, CancellationToken>((d, _) => capturedDocOnline = d)
            .Returns(Task.CompletedTask);

        var createdOnline = DocumentoOnline.Crear(Guid.NewGuid(), documentoId, "Plantillas/OFI.docx");
        _onlineRepoMock.SetupSequence(r => r.GetByDocumentoIdAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((DocumentoOnline?)null)
            .ReturnsAsync(createdOnline);

        var cmd = new OpenDocumentoOnlineCommand(documentoId, usuarioId);
        var result = await _handler.Handle(cmd, CancellationToken.None);

        result.Should().NotBeNull();
        result.DocumentoId.Should().Be(documentoId);
        result.DocumentoOnlineId.Should().Be(createdOnline.Id);
        result.VersionActual.Should().Be(0);
        result.Estado.Should().Be("Borrador");
        result.EditorKey.Should().Be($"{createdOnline.Id}_0");
    }

    [Fact]
    public async Task Should_Return_Existing_DocumentoOnline_When_Already_Exists()
    {
        var documentoId = Guid.NewGuid();
        var usuarioId = Guid.NewGuid();
        var doc = CreateTestDocumento(documentoId, TipoFormato.OFI);

        var existingOnline = DocumentoOnline.Crear(Guid.NewGuid(), documentoId, "Plantillas/OFI.docx");
        existingOnline.GetType().GetMethod("RegistrarGuardado")
            ?.Invoke(existingOnline, [usuarioId]);

        _docRepoMock.Setup(r => r.GetDetalleAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doc);

        _resolverMock.Setup(r => r.Resolve(TipoFormato.OFI))
            .Returns("Plantillas/OFI.docx");

        _onlineRepoMock.Setup(r => r.GetByDocumentoIdAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingOnline);

        var cmd = new OpenDocumentoOnlineCommand(documentoId, usuarioId);
        var result = await _handler.Handle(cmd, CancellationToken.None);

        result.Should().NotBeNull();
        result.DocumentoOnlineId.Should().Be(existingOnline.Id);
        result.VersionActual.Should().Be(1);
        result.Estado.Should().Be("Guardado");
        _onlineRepoMock.Verify(r => r.SaveAsync(It.IsAny<DocumentoOnline>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Should_Throw_When_Documento_Not_Found()
    {
        var documentoId = Guid.NewGuid();
        _docRepoMock.Setup(r => r.GetDetalleAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Documento?)null);

        var cmd = new OpenDocumentoOnlineCommand(documentoId, Guid.NewGuid());
        var act = () => _handler.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage($"Documento {documentoId} no encontrado.");
    }

    [Fact]
    public async Task Should_Throw_When_No_Template_For_Formato()
    {
        var documentoId = Guid.NewGuid();
        var doc = CreateTestDocumento(documentoId, TipoFormato.ORD);

        _docRepoMock.Setup(r => r.GetDetalleAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doc);

        _resolverMock.Setup(r => r.Resolve(TipoFormato.ORD))
            .Returns((string?)null);

        var cmd = new OpenDocumentoOnlineCommand(documentoId, Guid.NewGuid());
        var act = () => _handler.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage("No se encontró plantilla para el formato ORD.");
    }

    [Fact]
    public async Task Should_Generate_Correct_EditorKey_Format()
    {
        var documentoId = Guid.NewGuid();
        var usuarioId = Guid.NewGuid();
        var doc = CreateTestDocumento(documentoId, TipoFormato.MEMO);

        var online = DocumentoOnline.Crear(Guid.NewGuid(), documentoId, "Plantillas/MEMO.docx");

        _docRepoMock.Setup(r => r.GetDetalleAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doc);

        _resolverMock.Setup(r => r.Resolve(TipoFormato.MEMO))
            .Returns("Plantillas/MEMO.docx");

        _onlineRepoMock.Setup(r => r.GetByDocumentoIdAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(online);

        var cmd = new OpenDocumentoOnlineCommand(documentoId, usuarioId);
        var result = await _handler.Handle(cmd, CancellationToken.None);

        result.EditorKey.Should().Be($"{online.Id}_{online.VersionActual}");
    }

    private static Documento CreateTestDocumento(Guid id, TipoFormato formato)
    {
        return Documento.Crear(
            id, 42, $"DOC-{id.ToString()[..8]}",
            new DateOnly(2026, 5, 10),
            formato,
            "Test Remitente",
            "Test Materia",
            Guid.NewGuid());
    }
}
