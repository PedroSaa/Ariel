using DocFlow.Application.Documentos.Queries.SearchDocumentos;
using DocFlow.Application.Documentos.DTOs;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.Documentos;

public class SearchDocumentsQueryHandlerTests
{
    private readonly Mock<IDocumentoRepository> _repoMock = new();
    private readonly SearchDocumentsQueryHandler _handler;

    public SearchDocumentsQueryHandlerTests()
    {
        _handler = new SearchDocumentsQueryHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Should_Return_PaginatedResult_With_Empty_List_When_No_Results()
    {
        _repoMock.Setup(r => r.SearchAsync(
                It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>(),
                It.IsAny<Guid?>(), It.IsAny<DateOnly?>(), It.IsAny<DateOnly?>(),
                It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>(),
                It.IsAny<int?>(), It.IsAny<string?>(), It.IsAny<string?>(),
                It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Array.Empty<Documento>().ToList().AsReadOnly(), 0));

        var query = new SearchDocumentsQuery(null, null, null, null, null, null, null, null, null, null, null, null);

        var result = await _handler.Handle(query, CancellationToken.None);

        result.Items.Should().BeEmpty();
        result.TotalItems.Should().Be(0);
        result.Pagina.Should().Be(1);
        result.TotalPaginas.Should().Be(1);
    }

    [Fact]
    public async Task Should_Return_Items_With_Correct_Mapping()
    {
        var doc = Documento.Crear(
            Guid.NewGuid(), 42, "OFI-2026-001",
            new DateOnly(2026, 5, 10),
            Domain.Enums.TipoFormato.OFI,
            "Municipalidad de Santiago",
            "Informe Mensual",
            Guid.NewGuid());

        _repoMock.Setup(r => r.SearchAsync(
                It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>(),
                It.IsAny<Guid?>(), It.IsAny<DateOnly?>(), It.IsAny<DateOnly?>(),
                It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>(),
                It.IsAny<int?>(), It.IsAny<string?>(), It.IsAny<string?>(),
                It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((new List<Documento> { doc }.AsReadOnly(), 1));

        var query = new SearchDocumentsQuery(null, null, null, null, null, null, null, null, null, null, null, null);

        var result = await _handler.Handle(query, CancellationToken.None);

        result.Items.Should().HaveCount(1);
        result.TotalItems.Should().Be(1);
        result.Pagina.Should().Be(1);
        result.TotalPaginas.Should().Be(1);

        var item = result.Items[0];
        item.Id.Should().Be(doc.Id);
        item.Correlativo.Should().Be(42);
        item.Numero.Should().Be("OFI-2026-001");
        item.Fecha.Should().Be("2026-05-10");
        item.Formato.Should().Be("OFI");
        item.Materia.Should().Be("Informe Mensual");
        item.Estado.Should().Be("Pendiente");
    }

    [Fact]
    public async Task Should_Pass_All_Filters_To_Repository()
    {
        string? capturedRemitente = null;
        string? capturedDestinatario = null;
        string? capturedEstado = null;
        Guid? capturedDepartamentoId = null;
        DateOnly? capturedFechaDesde = null;
        DateOnly? capturedFechaHasta = null;
        string? capturedFormato = null;
        string? capturedMateria = null;
        string? capturedNumero = null;
        int? capturedCorrelativo = null;

        _repoMock.Setup(r => r.SearchAsync(
                It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>(),
                It.IsAny<Guid?>(), It.IsAny<DateOnly?>(), It.IsAny<DateOnly?>(),
                It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>(),
                It.IsAny<int?>(), It.IsAny<string?>(), It.IsAny<string?>(),
                It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .Callback<string?, string?, string?, Guid?, DateOnly?, DateOnly?, string?, string?, string?, int?, string?, string?, int, int, CancellationToken>(
                (rem, dest, est, depId, fd, fh, fmt, mat, num, corr, sortCol, sortDir, pag, tam, ct) =>
                {
                    capturedRemitente = rem;
                    capturedDestinatario = dest;
                    capturedEstado = est;
                    capturedDepartamentoId = depId;
                    capturedFechaDesde = fd;
                    capturedFechaHasta = fh;
                    capturedFormato = fmt;
                    capturedMateria = mat;
                    capturedNumero = num;
                    capturedCorrelativo = corr;
                })
            .ReturnsAsync((Array.Empty<Documento>().ToList().AsReadOnly(), 0));

        var departamentoId = Guid.NewGuid();
        var query = new SearchDocumentsQuery(
            "Municipalidad", "Juan", "Pendiente", departamentoId,
            new DateOnly(2026, 1, 1), new DateOnly(2026, 5, 1),
            "OFI", "informe", "123", 42,
            "fecha", "desc");

        await _handler.Handle(query, CancellationToken.None);

        capturedRemitente.Should().Be("Municipalidad");
        capturedDestinatario.Should().Be("Juan");
        capturedEstado.Should().Be("Pendiente");
        capturedDepartamentoId.Should().Be(departamentoId);
        capturedFechaDesde.Should().Be(new DateOnly(2026, 1, 1));
        capturedFechaHasta.Should().Be(new DateOnly(2026, 5, 1));
        capturedFormato.Should().Be("OFI");
        capturedMateria.Should().Be("informe");
        capturedNumero.Should().Be("123");
        capturedCorrelativo.Should().Be(42);
    }

    [Fact]
    public async Task Should_Calculate_TotalPaginas_Correctly()
    {
        var docs = Enumerable.Range(1, 25)
            .Select(i => Documento.Crear(
                Guid.NewGuid(), i, $"DOC-{i}",
                new DateOnly(2026, 5, 1),
                Domain.Enums.TipoFormato.OFI,
                "Remitente", "Materia", Guid.NewGuid()))
            .ToList();

        _repoMock.Setup(r => r.SearchAsync(
                It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>(),
                It.IsAny<Guid?>(), It.IsAny<DateOnly?>(), It.IsAny<DateOnly?>(),
                It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>(),
                It.IsAny<int?>(), It.IsAny<string?>(), It.IsAny<string?>(),
                It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((docs.AsReadOnly(), 75));

        var query = new SearchDocumentsQuery(null, null, null, null, null, null, null, null, null, null, null, null, Pagina: 1, TamanoPagina: 25);

        var result = await _handler.Handle(query, CancellationToken.None);

        result.TotalItems.Should().Be(75);
        result.TotalPaginas.Should().Be(3);
    }
}
