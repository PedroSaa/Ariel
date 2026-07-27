using DocFlow.Application.Marcajes.Queries.GetResumenDepartamentoMarcajes;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.Marcajes.Queries.GetResumenDepartamentoMarcajes;

public class GetResumenDepartamentoMarcajesQueryHandlerTests
{
    private readonly Mock<IMarcajeRepository> _repoMock = new();
    private readonly Mock<ICatalogosRepository> _catalogosMock = new();
    private readonly GetResumenDepartamentoMarcajesQueryHandler _handler;

    public GetResumenDepartamentoMarcajesQueryHandlerTests()
    {
        _handler = new GetResumenDepartamentoMarcajesQueryHandler(_repoMock.Object, _catalogosMock.Object);
    }

    [Fact]
    public async Task Should_Return_Department_Summary_For_Active_Department()
    {
        var departamento = Departamento.Crear(Guid.NewGuid(), "Operaciones", "OPE");
        var fecha = new DateOnly(2026, 5, 14);
        var resumen = new ResumenDepartamentoMarcaje(
            Guid.NewGuid(),
            departamento.Id,
            fecha,
            2,
            new DateTime(2026, 5, 14, 8, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 5, 14, 17, 0, 0, DateTimeKind.Utc),
            TipoMarcaje.Salida);

        _catalogosMock.Setup(x => x.GetDepartamentosActivosAsync(It.IsAny<CancellationToken>())).ReturnsAsync([departamento]);
        _repoMock
            .Setup(x => x.GetResumenDepartamentoAsync(departamento.Id, fecha, 1, 20, It.IsAny<CancellationToken>()))
            .ReturnsAsync(([resumen], 1));

        var result = await _handler.Handle(new GetResumenDepartamentoMarcajesQuery(departamento.Id, fecha), CancellationToken.None);

        result.Items.Should().ContainSingle();
        result.Items[0].DepartamentoId.Should().Be(departamento.Id);
        result.Items[0].UltimoTipo.Should().Be("salida");
        result.TotalItems.Should().Be(1);
    }

    [Fact]
    public async Task Should_Reject_Inactive_Or_Unknown_Department()
    {
        _catalogosMock.Setup(x => x.GetDepartamentosActivosAsync(It.IsAny<CancellationToken>())).ReturnsAsync([]);

        var act = () => _handler.Handle(
            new GetResumenDepartamentoMarcajesQuery(Guid.NewGuid(), new DateOnly(2026, 5, 14)),
            CancellationToken.None);

        await act.Should().ThrowAsync<FluentValidation.ValidationException>()
            .WithMessage("El departamento no existe o está inactivo.");
    }
}
