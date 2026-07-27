using DocFlow.Application.RRHH.DTOs;
using DocFlow.Application.RRHH.Queries.GetJornada;
using DocFlow.Application.RRHH.Queries.ListJornadas;
using DocFlow.Domain.Entities.RRHH;
using DocFlow.Domain.Interfaces.RRHH;
using FluentAssertions;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.RRHH.Queries;

public class JornadaQueryHandlerTests
{
    private static Jornada CreateJornada(string nombre = "Jornada Test")
        => Jornada.Crear(Guid.NewGuid(), nombre, Guid.NewGuid());

    // ─── ListJornadas ─────────────────────────────────────────────────────────

    [Fact]
    public async Task ListJornadas_Should_Return_Paginated_Response()
    {
        var items = new List<Jornada> { CreateJornada("A"), CreateJornada("B") };
        var repo = new Mock<IJornadaRepository>();
        repo.Setup(r => r.GetListAsync(It.IsAny<JornadaFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(((IReadOnlyList<Jornada>)items, 2));

        var handler = new ListJornadasHandler(repo.Object);
        var result = await handler.Handle(new ListJornadasQuery(Page: 1, PageSize: 20), CancellationToken.None);

        result.Items.Should().HaveCount(2);
        result.TotalItems.Should().Be(2);
        result.Pagina.Should().Be(1);
    }

    [Fact]
    public async Task ListJornadas_Should_Pass_Filters_To_Repository()
    {
        var repo = new Mock<IJornadaRepository>();
        repo.Setup(r => r.GetListAsync(It.IsAny<JornadaFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(((IReadOnlyList<Jornada>)[], 0));

        var handler = new ListJornadasHandler(repo.Object);
        await handler.Handle(new ListJornadasQuery(Nombre: "Test", SoloActivas: true, Page: 2, PageSize: 5), CancellationToken.None);

        repo.Verify(r => r.GetListAsync(
            It.Is<JornadaFilters>(f => f.Nombre == "Test" && f.SoloActivas == true && f.Page == 2 && f.PageSize == 5),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ListJornadas_Should_Calculate_TotalPaginas_Correctly()
    {
        var items = Enumerable.Range(1, 3).Select(i => CreateJornada($"J{i}")).ToList();
        var repo = new Mock<IJornadaRepository>();
        repo.Setup(r => r.GetListAsync(It.IsAny<JornadaFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(((IReadOnlyList<Jornada>)items, 7));

        var handler = new ListJornadasHandler(repo.Object);
        var result = await handler.Handle(new ListJornadasQuery(PageSize: 3), CancellationToken.None);

        // ceil(7/3) = 3
        result.TotalPaginas.Should().Be(3);
    }

    // ─── GetJornada ───────────────────────────────────────────────────────────

    [Fact]
    public async Task GetJornada_Should_Return_Detail_Dto()
    {
        var jornada = CreateJornada("Mi Jornada");
        var repo = new Mock<IJornadaRepository>();
        repo.Setup(r => r.GetByIdAsync(jornada.Id, It.IsAny<CancellationToken>())).ReturnsAsync(jornada);

        var handler = new GetJornadaHandler(repo.Object);
        var result = await handler.Handle(new GetJornadaQuery(jornada.Id), CancellationToken.None);

        result.Id.Should().Be(jornada.Id);
        result.Nombre.Should().Be("Mi Jornada");
    }

    [Fact]
    public async Task GetJornada_Should_Throw_When_Not_Found()
    {
        var repo = new Mock<IJornadaRepository>();
        repo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Jornada?)null);

        var handler = new GetJornadaHandler(repo.Object);
        var act = async () => await handler.Handle(new GetJornadaQuery(Guid.NewGuid()), CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }
}
