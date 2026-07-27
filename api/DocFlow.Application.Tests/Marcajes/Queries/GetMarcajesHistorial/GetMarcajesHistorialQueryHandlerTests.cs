using DocFlow.Application.Marcajes.Queries.GetMarcajesHistorial;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.Marcajes.Queries.GetMarcajesHistorial;

public class GetMarcajesHistorialQueryHandlerTests
{
    private readonly Mock<IMarcajeRepository> _marcajeRepoMock = new();
    private readonly Mock<ICatalogosRepository> _catalogosMock = new();

    private GetMarcajesHistorialQueryHandler CreateSut() => new(_marcajeRepoMock.Object, _catalogosMock.Object);

    [Fact]
    public async Task Handle_DevuelveHistorialPaginado()
    {
        var empleado = CreateEmpleado();
        _catalogosMock.Setup(x => x.GetUsuariosActivosAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new[] { empleado });
        _marcajeRepoMock.Setup(x => x.GetHistorialPorEmpleadoAsync(empleado.Id, 1, 20, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Array.Empty<Marcaje>(), 0));

        var sut = CreateSut();

        var result = await sut.Handle(new GetMarcajesHistorialQuery(empleado.Id), CancellationToken.None);

        result.Items.Should().BeEmpty();
        result.TotalItems.Should().Be(0);
    }

    private static SeUsuari CreateEmpleado()
    {
        var personal = SePersonal.Crear("empleado1", "Empleado Uno", correo: "empleado@docflow.cl", estado: true);
        var usuario = SeUsuari.Crear(Guid.NewGuid(), "empleado1", "hash", null, Guid.NewGuid(), estadoCuenta: true);
        usuario.VincularPersonal(personal);
        return usuario;
    }
}
