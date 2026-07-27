using DocFlow.Application.DocDigital.Queries.GetDocDigitalPdf;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.DocDigital.Queries.GetDocDigitalPdf;

public class GetDocDigitalPdfHandlerTests
{
    private readonly Mock<IDocDigitalService> _serviceMock = new();
    private readonly Mock<IDocDigitalDocumentoRepository> _ddRepoMock = new();
    private readonly Mock<IBandejaRepository> _bandejaRepoMock = new();
    private readonly GetDocDigitalPdfHandler _handler;

    public GetDocDigitalPdfHandlerTests()
    {
        _handler = new GetDocDigitalPdfHandler(
            _serviceMock.Object, _ddRepoMock.Object, _bandejaRepoMock.Object);
    }

    [Fact]
    public async Task Should_Return_Null_When_DocDigitalDocumento_Not_Found()
    {
        var documentoId = Guid.NewGuid();
        _ddRepoMock.Setup(r => r.GetByDocumentoIdAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((DocDigitalDocumento?)null);

        var result = await _handler.Handle(
            new GetDocDigitalPdfQuery(documentoId), CancellationToken.None);

        result.Should().BeNull();
    }

    [Fact]
    public async Task Should_Download_And_Cache_Pdf_As_Adjunto()
    {
        var documentoId = Guid.NewGuid();
        var dd = DocDigitalDocumento.Crear(Guid.NewGuid(), documentoId, "DD-001", "Cite");

        _ddRepoMock.Setup(r => r.GetByDocumentoIdAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(dd);

        var pdfBytes = "%PDF-1.4\nfake pdf\n"u8.ToArray();
        _serviceMock.Setup(s => s.DescargarPdfAsync("DD-001", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new MemoryStream(pdfBytes));

        var documento = Documento.Crear(
            documentoId, 1, "DD-001", DateOnly.FromDateTime(DateTime.UtcNow),
            TipoFormato.REC, "Remitente", "Materia", Guid.NewGuid());

        _bandejaRepoMock.Setup(r => r.GetByIdAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(documento);

        var result = await _handler.Handle(
            new GetDocDigitalPdfQuery(documentoId), CancellationToken.None);

        result.Should().NotBeNull();
        documento.Adjuntos.Should().HaveCount(1);
        documento.Adjuntos.First().NombreArchivo.Should().Be("docdigital-DD-001.pdf");
        _bandejaRepoMock.Verify(r => r.SaveAsync(documento, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Should_Return_Cached_Pdf_When_Adjunto_Exists()
    {
        var documentoId = Guid.NewGuid();
        var dd = DocDigitalDocumento.Crear(Guid.NewGuid(), documentoId, "DD-002", "Cite");

        _ddRepoMock.Setup(r => r.GetByDocumentoIdAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(dd);

        var cachedBytes = "cached pdf content"u8.ToArray();
        var documento = Documento.Crear(
            documentoId, 1, "DD-002", DateOnly.FromDateTime(DateTime.UtcNow),
            TipoFormato.REC, "Remitente", "Materia", Guid.NewGuid());

        var adjunto = Adjunto.Crear(
            documentoId, "docdigital-DD-002.pdf",
            "docdigital://DD-002", cachedBytes.Length, cachedBytes);
        documento.Adjuntos.Add(adjunto);

        _bandejaRepoMock.Setup(r => r.GetByIdAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(documento);

        // Service should NOT be called for cached PDF
        var result = await _handler.Handle(
            new GetDocDigitalPdfQuery(documentoId), CancellationToken.None);

        result.Should().NotBeNull();
        _serviceMock.Verify(
            s => s.DescargarPdfAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
