using DocFlow.Application.Proveedores.Commands.ActualizarProveedor;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using DocFlow.Domain.ValueObjects;
using FluentAssertions;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.Proveedores.Commands.ActualizarProveedor;

public class ActualizarProveedorHandlerTests
{
    private readonly Mock<IProveedorRepository> _repoMock = new();
    private readonly ActualizarProveedorHandler _handler;

    public ActualizarProveedorHandlerTests()
    {
        _handler = new ActualizarProveedorHandler(_repoMock.Object);
    }

    private static Proveedor CreateTestProveedor()
    {
        var rut = Rut.Create("12345678-5");
        return Proveedor.Crear(Guid.NewGuid(), rut, "Acme SA", "Construcción",
            "Dirección Original", "+56911111111", "old@acme.cl", "Juan Pérez");
    }

    [Fact]
    public async Task Should_Update_Mutable_Fields()
    {
        var proveedor = CreateTestProveedor();
        _repoMock.Setup(r => r.GetByIdAsync(proveedor.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(proveedor);

        var cmd = new ActualizarProveedorCommand(
            Id: proveedor.Id,
            Nombre: "Nuevo Nombre",
            Giro: "Nuevo Giro",
            Direccion: "Nueva Dirección");

        await _handler.Handle(cmd, CancellationToken.None);

        proveedor.Nombre.Should().Be("Nuevo Nombre");
        proveedor.Giro.Should().Be("Nuevo Giro");
        proveedor.Direccion.Should().Be("Nueva Dirección");
        _repoMock.Verify(r => r.UpdateAsync(proveedor, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Should_Throw_When_Proveedor_Not_Found()
    {
        _repoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Proveedor?)null);

        var cmd = new ActualizarProveedorCommand(Id: Guid.NewGuid(), Nombre: "Test");

        var act = async () => await _handler.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }

    [Fact]
    public async Task Should_Not_Update_Unchanged_Fields()
    {
        var proveedor = CreateTestProveedor();
        _repoMock.Setup(r => r.GetByIdAsync(proveedor.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(proveedor);

        // Send same values — should not change anything
        var cmd = new ActualizarProveedorCommand(
            Id: proveedor.Id,
            Nombre: "Acme SA",
            Giro: "Construcción");

        await _handler.Handle(cmd, CancellationToken.None);

        proveedor.Nombre.Should().Be("Acme SA");
        _repoMock.Verify(r => r.UpdateAsync(proveedor, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Should_Update_Telefono_Email_Contacto()
    {
        var proveedor = CreateTestProveedor();
        _repoMock.Setup(r => r.GetByIdAsync(proveedor.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(proveedor);

        var cmd = new ActualizarProveedorCommand(
            Id: proveedor.Id,
            Telefono: "+56999999999",
            Email: "new@acme.cl",
            Contacto: "María García");

        await _handler.Handle(cmd, CancellationToken.None);

        proveedor.Telefono.Should().Be("+56999999999");
        proveedor.Email.Should().Be("new@acme.cl");
        proveedor.Contacto.Should().Be("María García");
    }

    [Fact]
    public async Task Should_Not_Update_Null_Fields()
    {
        var proveedor = CreateTestProveedor();
        _repoMock.Setup(r => r.GetByIdAsync(proveedor.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(proveedor);

        var originalNombre = proveedor.Nombre;
        var originalGiro = proveedor.Giro;

        // Only update telefono
        var cmd = new ActualizarProveedorCommand(
            Id: proveedor.Id,
            Telefono: "+56999999999");

        await _handler.Handle(cmd, CancellationToken.None);

        proveedor.Nombre.Should().Be(originalNombre);
        proveedor.Giro.Should().Be(originalGiro);
        proveedor.Telefono.Should().Be("+56999999999");
    }
}
