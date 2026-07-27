using DocFlow.Application.Proveedores.Commands.DesactivarProveedor;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using DocFlow.Domain.ValueObjects;
using FluentAssertions;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.Proveedores.Commands.DesactivarProveedor;

public class DesactivarProveedorHandlerTests
{
    private readonly Mock<IProveedorRepository> _repoMock = new();
    private readonly DesactivarProveedorHandler _handler;

    public DesactivarProveedorHandlerTests()
    {
        _handler = new DesactivarProveedorHandler(_repoMock.Object);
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
    public async Task Should_Deactivate_Active_Proveedor()
    {
        var proveedor = CreateActivo();
        _repoMock.Setup(r => r.GetByIdAsync(proveedor.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(proveedor);

        var cmd = new DesactivarProveedorCommand(proveedor.Id);
        await _handler.Handle(cmd, CancellationToken.None);

        proveedor.Estado.Should().Be(EstadoProveedor.Inactivo);
        _repoMock.Verify(r => r.UpdateAsync(proveedor, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Should_Be_Idempotent_When_Already_Inactive()
    {
        var proveedor = CreateInactivo();
        _repoMock.Setup(r => r.GetByIdAsync(proveedor.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(proveedor);

        var cmd = new DesactivarProveedorCommand(proveedor.Id);
        await _handler.Handle(cmd, CancellationToken.None);

        proveedor.Estado.Should().Be(EstadoProveedor.Inactivo);
        _repoMock.Verify(r => r.UpdateAsync(proveedor, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Should_Throw_When_Not_Found()
    {
        _repoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Proveedor?)null);

        var cmd = new DesactivarProveedorCommand(Guid.NewGuid());
        var act = async () => await _handler.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }
}
