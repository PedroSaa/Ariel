using DocFlow.Application.Proveedores.Queries.ListProveedores;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using DocFlow.Domain.ValueObjects;
using FluentAssertions;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.Proveedores.Queries.ListProveedores;

public class ListProveedoresHandlerTests
{
    private readonly Mock<IProveedorRepository> _repoMock = new();
    private readonly ListProveedoresHandler _handler;

    public ListProveedoresHandlerTests()
    {
        _handler = new ListProveedoresHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Should_Return_Empty_List_When_No_Results()
    {
        _repoMock.Setup(r => r.GetListAsync(
                It.IsAny<string?>(), It.IsAny<int>(), It.IsAny<int>(),
                It.IsAny<bool>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Array.Empty<Proveedor>(), 0));

        var query = new ListProveedoresQuery();
        var result = await _handler.Handle(query, CancellationToken.None);

        result.Items.Should().BeEmpty();
        result.TotalItems.Should().Be(0);
        result.Pagina.Should().Be(1);
        result.TotalPaginas.Should().Be(1);
    }

    [Fact]
    public async Task Should_Return_Items_With_Correct_Mapping()
    {
        var rut = Rut.Create("12345678-5");
        var proveedor = Proveedor.Crear(Guid.NewGuid(), rut, "Acme SA", "Construcción");

        _repoMock.Setup(r => r.GetListAsync(
                It.IsAny<string?>(), It.IsAny<int>(), It.IsAny<int>(),
                It.IsAny<bool>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((new List<Proveedor> { proveedor }, 1));

        var query = new ListProveedoresQuery();
        var result = await _handler.Handle(query, CancellationToken.None);

        result.Items.Should().HaveCount(1);
        result.TotalItems.Should().Be(1);

        var item = result.Items[0];
        item.Id.Should().Be(proveedor.Id);
        item.Rut.Should().Be("12345678-5");
        item.Nombre.Should().Be("Acme SA");
        item.Giro.Should().Be("Construcción");
        item.Estado.Should().Be("Activo");
    }

    [Fact]
    public async Task Should_Pass_Search_And_Pagination_To_Repository()
    {
        string? capturedSearch = null;
        int capturedPage = 0;
        int capturedPageSize = 0;

        _repoMock.Setup(r => r.GetListAsync(
                It.IsAny<string?>(), It.IsAny<int>(), It.IsAny<int>(),
                It.IsAny<bool>(), It.IsAny<CancellationToken>()))
            .Callback<string?, int, int, bool, CancellationToken>(
                (search, page, pageSize, incluirInactivos, ct) =>
                {
                    capturedSearch = search;
                    capturedPage = page;
                    capturedPageSize = pageSize;
                })
            .ReturnsAsync((Array.Empty<Proveedor>(), 0));

        var query = new ListProveedoresQuery(Search: "Acme", Page: 2, PageSize: 10, IncluirInactivos: true);
        await _handler.Handle(query, CancellationToken.None);

        capturedSearch.Should().Be("Acme");
        capturedPage.Should().Be(2);
        capturedPageSize.Should().Be(10);
    }

    [Fact]
    public async Task Should_Calculate_TotalPaginas_Correctly()
    {
        var rut = Rut.Create("12345678-5");
        var items = Enumerable.Range(1, 5)
            .Select(i => Proveedor.Crear(Guid.NewGuid(), Rut.Create("12345678-5"), $"Test {i}", "Giro"))
            .ToList();

        _repoMock.Setup(r => r.GetListAsync(
                It.IsAny<string?>(), It.IsAny<int>(), It.IsAny<int>(),
                It.IsAny<bool>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((items, 75));

        var query = new ListProveedoresQuery(PageSize: 25);
        var result = await _handler.Handle(query, CancellationToken.None);

        result.TotalItems.Should().Be(75);
        result.TotalPaginas.Should().Be(3);
    }
}
