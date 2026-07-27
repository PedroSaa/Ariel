using DocFlow.Application.Proveedores.Queries.GetProveedor;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using DocFlow.Domain.ValueObjects;
using FluentAssertions;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.Proveedores.Queries.GetProveedor;

public class GetProveedorHandlerTests
{
    private readonly Mock<IProveedorRepository> _repoMock = new();
    private readonly GetProveedorHandler _handler;

    public GetProveedorHandlerTests()
    {
        _handler = new GetProveedorHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Should_Return_ProveedorDto_When_Found()
    {
        var rut = Rut.Create("12345678-5");
        var proveedor = Proveedor.Crear(Guid.NewGuid(), rut, "Acme SA", "Construcción",
            "Av. Siempre Viva 742", "+56912345678", "contacto@acme.cl", "Juan Pérez");

        _repoMock.Setup(r => r.GetByIdAsync(proveedor.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(proveedor);

        var query = new GetProveedorQuery(proveedor.Id);
        var result = await _handler.Handle(query, CancellationToken.None);

        result.Id.Should().Be(proveedor.Id);
        result.Rut.Should().Be("12345678-5");
        result.Nombre.Should().Be("Acme SA");
        result.Giro.Should().Be("Construcción");
        result.Direccion.Should().Be("Av. Siempre Viva 742");
        result.Telefono.Should().Be("+56912345678");
        result.Email.Should().Be("contacto@acme.cl");
        result.Contacto.Should().Be("Juan Pérez");
        result.Estado.Should().Be("Activo");
    }

    [Fact]
    public async Task Should_Throw_KeyNotFoundException_When_Not_Found()
    {
        _repoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Proveedor?)null);

        var query = new GetProveedorQuery(Guid.NewGuid());

        var act = async () => await _handler.Handle(query, CancellationToken.None);
        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage("*Proveedor*no encontrado*");
    }

    [Fact]
    public async Task Should_Return_Inactive_Proveedor()
    {
        var rut = Rut.Create("12345678-5");
        var proveedor = Proveedor.Crear(Guid.NewGuid(), rut, "Inactive Corp", "Servicios");
        proveedor.Desactivar();

        _repoMock.Setup(r => r.GetByIdAsync(proveedor.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(proveedor);

        var query = new GetProveedorQuery(proveedor.Id);
        var result = await _handler.Handle(query, CancellationToken.None);

        result.Estado.Should().Be("Inactivo");
    }
}
