using DocFlow.Application.Marcajes.Commands.RegistrarMarcaje;
using DocFlow.Application.Marcajes.DTOs;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentAssertions;
using FluentValidation;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.Marcajes.Commands.RegistrarMarcaje;

public class RegistrarMarcajeCommandHandlerTests
{
    private readonly Mock<IMarcajeRepository> _marcajeRepoMock = new();
    private readonly Mock<ICatalogosRepository> _catalogosMock = new();

    private RegistrarMarcajeCommandHandler CreateSut() => new(_marcajeRepoMock.Object, _catalogosMock.Object);

    [Fact]
    public async Task Handle_UsaEmpleadoActivoConSeUsuari()
    {
        var empleado = CreateEmpleado();
        _catalogosMock.Setup(x => x.GetUsuariosActivosAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new[] { empleado });
        _marcajeRepoMock.Setup(x => x.GetUltimoPorEmpleadoAsync(empleado.Id, It.IsAny<CancellationToken>())).ReturnsAsync((Marcaje?)null);

        var sut = CreateSut();

        var result = await sut.Handle(new RegistrarMarcajeCommand(empleado.Id, Guid.NewGuid(), TipoMarcaje.Entrada), CancellationToken.None);

        result.EmpleadoId.Should().Be(empleado.Id);
        _marcajeRepoMock.Verify(x => x.AddAsync(It.Is<Marcaje>(m => m.EmpleadoId == empleado.Id), It.IsAny<CancellationToken>()), Times.Once);
    }

    private static SeUsuari CreateEmpleado()
    {
        var personal = SePersonal.Crear("empleado1", "Empleado Uno", correo: "empleado@docflow.cl", estado: true);
        var usuario = SeUsuari.Crear(Guid.NewGuid(), "empleado1", "hash", null, Guid.NewGuid(), estadoCuenta: true);
        usuario.VincularPersonal(personal);
        return usuario;
    }
}
