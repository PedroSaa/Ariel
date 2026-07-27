using DocFlow.Application.DocDigital.Queries.ListDocDigitalDocumentos;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.DocDigital.Queries.ListDocDigitalDocumentos;

public class ListDocDigitalDocumentosHandlerTests
{
    private readonly Mock<IDocDigitalDocumentoRepository> _repoMock = new();
    private readonly ListDocDigitalDocumentosHandler _handler;

    public ListDocDigitalDocumentosHandlerTests()
    {
        _handler = new ListDocDigitalDocumentosHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Should_Return_Empty_List_When_No_Results()
    {
        _repoMock.Setup(r => r.GetAllAsync(
                null, null, null, 1, 20, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Array.Empty<DocDigitalDocumento>(), 0));

        var result = await _handler.Handle(
            new ListDocDigitalDocumentosQuery(), CancellationToken.None);

        result.Items.Should().BeEmpty();
        result.TotalItems.Should().Be(0);
        result.Pagina.Should().Be(1);
        result.TotalPaginas.Should().Be(1);
    }

    [Fact]
    public async Task Should_Return_Items_With_Correct_Mapping()
    {
        var entity = DocDigitalDocumento.Crear(
            Guid.NewGuid(), Guid.NewGuid(), "DD-123", "Cite Test");

        _repoMock.Setup(r => r.GetAllAsync(
                null, null, null, 1, 20, It.IsAny<CancellationToken>()))
            .ReturnsAsync((new List<DocDigitalDocumento> { entity }, 1));

        var result = await _handler.Handle(
            new ListDocDigitalDocumentosQuery(), CancellationToken.None);

        result.Items.Should().HaveCount(1);
        result.TotalItems.Should().Be(1);
        var item = result.Items[0];
        item.Id.Should().Be(entity.Id);
        item.DocumentoId.Should().Be(entity.DocumentoId);
        item.DocDigitalId.Should().Be("DD-123");
        item.Cite.Should().Be("Cite Test");
        item.Estado.Should().Be("Pendiente");
    }

    [Fact]
    public async Task Should_Filter_By_Estado()
    {
        EstadoSeguimiento? capturedEstado = null;

        _repoMock.Setup(r => r.GetAllAsync(
                It.IsAny<EstadoSeguimiento?>(), null, null,
                1, 20, It.IsAny<CancellationToken>()))
            .Callback<EstadoSeguimiento?, DateOnly?, DateOnly?, int, int, CancellationToken>(
                (estado, _, _, _, _, _) => capturedEstado = estado)
            .ReturnsAsync((Array.Empty<DocDigitalDocumento>(), 0));

        var query = new ListDocDigitalDocumentosQuery(Estado: "Entregado");
        await _handler.Handle(query, CancellationToken.None);

        capturedEstado.Should().Be(EstadoSeguimiento.Entregado);
    }

    [Fact]
    public async Task Should_Calculate_TotalPaginas_Correctly()
    {
        var items = Enumerable.Range(1, 5)
            .Select(i => DocDigitalDocumento.Crear(
                Guid.NewGuid(), Guid.NewGuid(), $"DD-{i:000}", $"Cite {i}"))
            .ToList();

        _repoMock.Setup(r => r.GetAllAsync(
                null, null, null, 1, 20, It.IsAny<CancellationToken>()))
            .ReturnsAsync((items, 57));

        var result = await _handler.Handle(
            new ListDocDigitalDocumentosQuery(TamanoPagina: 20), CancellationToken.None);

        result.TotalItems.Should().Be(57);
        result.TotalPaginas.Should().Be(3);
    }
}
