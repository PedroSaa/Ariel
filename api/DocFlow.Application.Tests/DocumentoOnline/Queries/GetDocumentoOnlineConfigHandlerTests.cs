using DocFlow.Application.Documentos.Online.Queries.GetDocumentoOnlineConfig;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.DocumentoOnline.Queries;

public class GetDocumentoOnlineConfigHandlerTests
{
    private readonly Mock<IDocumentoOnlineRepository> _onlineRepoMock = new();
    private readonly Mock<IDocumentoRepository> _docRepoMock = new();
    private readonly Mock<IPlantillaResolver> _resolverMock = new();
    private readonly GetDocumentoOnlineConfigHandler _handler;

    public GetDocumentoOnlineConfigHandlerTests()
    {
        _handler = new GetDocumentoOnlineConfigHandler(
            _onlineRepoMock.Object,
            _docRepoMock.Object,
            _resolverMock.Object);
    }

    [Fact]
    public async Task Should_Return_Config_When_DocumentoOnline_And_Template_Exist()
    {
        var documentoId = Guid.NewGuid();
        var usuarioId = Guid.NewGuid();
        var onlineId = Guid.NewGuid();

        var online = DocumentoOnline.Crear(onlineId, documentoId, "Plantillas/OFI.docx");
        var doc = CreateTestDocumento(documentoId, TipoFormato.OFI);

        _onlineRepoMock.Setup(r => r.GetByDocumentoIdAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(online);

        _docRepoMock.Setup(r => r.GetDetalleAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doc);

        _resolverMock.Setup(r => r.Resolve(TipoFormato.OFI))
            .Returns("Plantillas/OFI.docx");

        var query = new GetDocumentoOnlineConfigQuery(documentoId, usuarioId);
        var result = await _handler.Handle(query, CancellationToken.None);

        result.Should().NotBeNull();
        result.DocumentoId.Should().Be(documentoId);
        result.DocumentoOnlineId.Should().Be(onlineId);
        result.VersionActual.Should().Be(0);
        result.Estado.Should().Be("Borrador");
        result.EditorKey.Should().Be($"{onlineId}_0");
        result.Permissions.Should().Be("edit");
    }

    [Fact]
    public async Task Should_Throw_When_DocumentoOnline_Not_Found()
    {
        var documentoId = Guid.NewGuid();

        _onlineRepoMock.Setup(r => r.GetByDocumentoIdAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((DocumentoOnline?)null);

        var query = new GetDocumentoOnlineConfigQuery(documentoId, Guid.NewGuid());
        var act = () => _handler.Handle(query, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage($"No existe DocumentoOnline para el Documento {documentoId}.");
    }

    [Fact]
    public async Task Should_Throw_When_Documento_Not_Found()
    {
        var documentoId = Guid.NewGuid();
        var online = DocumentoOnline.Crear(Guid.NewGuid(), documentoId, "Plantillas/OFI.docx");

        _onlineRepoMock.Setup(r => r.GetByDocumentoIdAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(online);

        _docRepoMock.Setup(r => r.GetDetalleAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Documento?)null);

        var query = new GetDocumentoOnlineConfigQuery(documentoId, Guid.NewGuid());
        var act = () => _handler.Handle(query, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage($"Documento {documentoId} no encontrado.");
    }

    [Fact]
    public async Task Should_Throw_When_No_Template_For_Formato()
    {
        var documentoId = Guid.NewGuid();
        var online = DocumentoOnline.Crear(Guid.NewGuid(), documentoId, "Plantillas/ORD.docx");
        var doc = CreateTestDocumento(documentoId, TipoFormato.ORD);

        _onlineRepoMock.Setup(r => r.GetByDocumentoIdAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(online);

        _docRepoMock.Setup(r => r.GetDetalleAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doc);

        _resolverMock.Setup(r => r.Resolve(TipoFormato.ORD))
            .Returns((string?)null);

        var query = new GetDocumentoOnlineConfigQuery(documentoId, Guid.NewGuid());
        var act = () => _handler.Handle(query, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage("No se encontró plantilla para el formato ORD.");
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
