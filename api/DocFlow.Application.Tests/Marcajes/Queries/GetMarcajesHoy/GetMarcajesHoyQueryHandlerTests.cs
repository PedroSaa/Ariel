using DocFlow.Application.Marcajes.Queries.GetMarcajesHoy;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentAssertions;
using FluentValidation;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.Marcajes.Queries.GetMarcajesHoy;

public class GetMarcajesHoyQueryHandlerTests
{
    private readonly Mock<IMarcajeRepository> _marcajeRepoMock = new();
    private readonly Mock<ICatalogosRepository> _catalogosMock = new();

    private GetMarcajesHoyQueryHandler CreateSut() => new(_marcajeRepoMock.Object, _catalogosMock.Object);

    [Fact]
    public async Task Handle_DevuelveMarcajesDelDia()
    {
        var empleado = CreateEmpleado();
        _catalogosMock.Setup(x => x.GetUsuariosActivosAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new[] { empleado });
        _marcajeRepoMock.Setup(x => x.GetHoyPorEmpleadoAsync(empleado.Id, It.IsAny<DateOnly>(), It.IsAny<CancellationToken>())).ReturnsAsync(Array.Empty<Marcaje>());

        var sut = CreateSut();

        var result = await sut.Handle(new GetMarcajesHoyQuery(empleado.Id), CancellationToken.None);

        result.Should().BeEmpty();
    }

    private static SeUsuari CreateEmpleado()
    {
        var personal = SePersonal.Crear("empleado1", "Empleado Uno", correo: "empleado@docflow.cl", estado: true);
        var usuario = SeUsuari.Crear(Guid.NewGuid(), "empleado1", "hash", null, Guid.NewGuid(), estadoCuenta: true);
        usuario.VincularPersonal(personal);
        return usuario;
    }
}
