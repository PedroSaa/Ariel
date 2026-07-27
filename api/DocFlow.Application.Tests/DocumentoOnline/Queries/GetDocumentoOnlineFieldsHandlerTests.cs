using DocFlow.Application.Documentos.Online.Queries.GetDocumentoOnlineFields;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.DocumentoOnline.Queries;

public class GetDocumentoOnlineFieldsHandlerTests
{
    private readonly Mock<IDocumentoRepository> _docRepoMock = new();
    private readonly GetDocumentoOnlineFieldsHandler _handler;

    public GetDocumentoOnlineFieldsHandlerTests()
    {
        _handler = new GetDocumentoOnlineFieldsHandler(_docRepoMock.Object);
    }

    [Fact]
    public async Task Should_Return_Populated_Fields_For_Existing_Documento()
    {
        var documentoId = Guid.NewGuid();
        var doc = Documento.Crear(
            documentoId, 42, "RES-001-2026",
            new DateOnly(2026, 5, 13),
            TipoFormato.RES,
            "Dirección de Administración",
            "Test Materia",
            Guid.NewGuid());

        _docRepoMock.Setup(r => r.GetDetalleAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doc);

        var query = new GetDocumentoOnlineFieldsQuery(documentoId);
        var result = await _handler.Handle(query, CancellationToken.None);

        result.Should().NotBeNull();
        result.Should().HaveCount(5);

        result.Should().ContainSingle(f => f.Nombre == "fecha"
            && f.Valor == "13/05/2026" && f.Tipo == "fecha");

        result.Should().ContainSingle(f => f.Nombre == "numeroDocumento"
            && f.Valor == "RES-001-2026" && f.Tipo == "texto");

        result.Should().ContainSingle(f => f.Nombre == "remitente"
            && f.Valor == "Dirección de Administración" && f.Tipo == "texto");

        result.Should().ContainSingle(f => f.Nombre == "formato"
            && f.Valor == "RES" && f.Tipo == "texto");
    }

    [Fact]
    public async Task Should_Throw_When_Documento_Not_Found()
    {
        var documentoId = Guid.NewGuid();

        _docRepoMock.Setup(r => r.GetDetalleAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Documento?)null);

        var query = new GetDocumentoOnlineFieldsQuery(documentoId);
        var act = () => _handler.Handle(query, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage($"Documento {documentoId} no encontrado.");
    }

    [Fact]
    public async Task Should_Use_Fallback_When_Destinatario_Is_Null()
    {
        var documentoId = Guid.NewGuid();
        var doc = Documento.Crear(
            documentoId, 42, "RES-001-2026",
            new DateOnly(2026, 5, 13),
            TipoFormato.RES,
            "Remitente Test",
            "Materia Test",
            Guid.NewGuid());

        _docRepoMock.Setup(r => r.GetDetalleAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doc);

        var query = new GetDocumentoOnlineFieldsQuery(documentoId);
        var result = await _handler.Handle(query, CancellationToken.None);

        result.Should().ContainSingle(f => f.Nombre == "destinatario"
            && f.Valor == "—");
    }
}
