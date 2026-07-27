using DocFlow.Application.Proveedores.Commands.ActivarProveedor;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using DocFlow.Domain.ValueObjects;
using FluentAssertions;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.Proveedores.Commands.ActivarProveedor;

public class ActivarProveedorHandlerTests
{
    private readonly Mock<IProveedorRepository> _repoMock = new();
    private readonly ActivarProveedorHandler _handler;

    public ActivarProveedorHandlerTests()
    {
        _handler = new ActivarProveedorHandler(_repoMock.Object);
    }

    private static Proveedor CreateActivo() =>
        Proveedor.Crear(Guid.NewGuid(), Rut.Create("12345678-5"), "Test", "Test Giro");

    private static Proveedor CreateInactivo()
    {
        var p = CreateActivo();
        p.Desactivar();
        return p;
    }

    [Fact]
    public async Task Should_Activate_Inactive_Proveedor()
    {
        var proveedor = CreateInactivo();
        _repoMock.Setup(r => r.GetByIdAsync(proveedor.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(proveedor);

        var cmd = new ActivarProveedorCommand(proveedor.Id);
        await _handler.Handle(cmd, CancellationToken.None);

        proveedor.Estado.Should().Be(EstadoProveedor.Activo);
        _repoMock.Verify(r => r.UpdateAsync(proveedor, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Should_Be_Idempotent_When_Already_Active()
    {
        var proveedor = CreateActivo();
        _repoMock.Setup(r => r.GetByIdAsync(proveedor.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(proveedor);

        var cmd = new ActivarProveedorCommand(proveedor.Id);
        await _handler.Handle(cmd, CancellationToken.None);

        proveedor.Estado.Should().Be(EstadoProveedor.Activo);
        _repoMock.Verify(r => r.UpdateAsync(proveedor, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Should_Throw_When_Not_Found()
    {
        _repoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Proveedor?)null);

        var cmd = new ActivarProveedorCommand(Guid.NewGuid());
        var act = async () => await _handler.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }
}
