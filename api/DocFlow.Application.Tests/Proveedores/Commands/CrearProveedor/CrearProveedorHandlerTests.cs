using DocFlow.Application.Proveedores.Commands.CrearProveedor;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using DocFlow.Domain.ValueObjects;
using FluentAssertions;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.Proveedores.Commands.CrearProveedor;

public class CrearProveedorHandlerTests
{
    private readonly Mock<IProveedorRepository> _repoMock = new();
    private readonly Mock<IChileProveedorService> _chileProveedorMock = new();
    private readonly CrearProveedorHandler _handler;

    public CrearProveedorHandlerTests()
    {
        _handler = new CrearProveedorHandler(_repoMock.Object, _chileProveedorMock.Object);
    }

    [Fact]
    public async Task Should_Create_Proveedor_And_Return_Dto()
    {
        _repoMock.Setup(r => r.ExistsByRutAsync(12345678, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var cmd = new CrearProveedorCommand(
            Rut: "12345678-5",
            Nombre: "Acme SA",
            Giro: "Construcción",
            Direccion: "Av. Siempre Viva 742",
            Telefono: "+56912345678",
            Email: "contacto@acme.cl",
            Contacto: "Juan Pérez");

        var result = await _handler.Handle(cmd, CancellationToken.None);

        result.Should().NotBeNull();
        result.Rut.Should().Be("12345678-5");
        result.Nombre.Should().Be("Acme SA");
        result.Giro.Should().Be("Construcción");
        result.Direccion.Should().Be("Av. Siempre Viva 742");
        result.Telefono.Should().Be("+56912345678");
        result.Email.Should().Be("contacto@acme.cl");
        result.Contacto.Should().Be("Juan Pérez");
        result.Estado.Should().Be("Activo");
        result.Id.Should().NotBe(Guid.Empty);

        _repoMock.Verify(r => r.AddAsync(
            It.Is<Proveedor>(p => p.Rut.Formatted == "12345678-5" && p.Nombre == "Acme SA"),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Should_Throw_When_Duplicate_Rut()
    {
        _repoMock.Setup(r => r.ExistsByRutAsync(12345678, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var cmd = new CrearProveedorCommand(
            Rut: "12345678-5",
            Nombre: "Acme SA",
            Giro: "Construcción");

        var act = async () => await _handler.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*RUT*");
    }

    [Fact]
    public async Task Should_Throw_When_Invalid_Rut()
    {
        _repoMock.Setup(r => r.ExistsByRutAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var cmd = new CrearProveedorCommand(
            Rut: "invalid-rut",
            Nombre: "Acme SA",
            Giro: "Construcción");

        var act = async () => await _handler.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<ArgumentException>();
    }

    [Fact]
    public async Task Should_AutoFill_From_ChileProveedor_When_Flag_True_And_Found()
    {
        _repoMock.Setup(r => r.ExistsByRutAsync(12345678, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _chileProveedorMock.Setup(s => s.ConsultarPorRutAsync("12345678-5", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ChileProveedorResult("Acme Chile SA", "Construcción Civil", "Av. Providencia 123"));

        var cmd = new CrearProveedorCommand(
            Rut: "12345678-5",
            Nombre: "Acme SA",
            Giro: "Construcción",
            VerificarChileProveedor: true);

        var result = await _handler.Handle(cmd, CancellationToken.None);

        result.Nombre.Should().Be("Acme Chile SA");
        result.Giro.Should().Be("Construcción Civil");
        result.Direccion.Should().Be("Av. Providencia 123");
    }

    [Fact]
    public async Task Should_Keep_Original_Values_When_ChileProveedor_Returns_Null()
    {
        _repoMock.Setup(r => r.ExistsByRutAsync(12345678, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _chileProveedorMock.Setup(s => s.ConsultarPorRutAsync("12345678-5", It.IsAny<CancellationToken>()))
            .ReturnsAsync((ChileProveedorResult?)null);

        var cmd = new CrearProveedorCommand(
            Rut: "12345678-5",
            Nombre: "Acme SA",
            Giro: "Construcción",
            VerificarChileProveedor: true);

        var result = await _handler.Handle(cmd, CancellationToken.None);

        result.Nombre.Should().Be("Acme SA");
        result.Giro.Should().Be("Construcción");
    }

    [Fact]
    public async Task Should_Not_Call_ChileProveedor_When_Flag_False()
    {
        _repoMock.Setup(r => r.ExistsByRutAsync(12345678, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var cmd = new CrearProveedorCommand(
            Rut: "12345678-5",
            Nombre: "Acme SA",
            Giro: "Construcción",
            VerificarChileProveedor: false);

        await _handler.Handle(cmd, CancellationToken.None);

        _chileProveedorMock.Verify(
            s => s.ConsultarPorRutAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Should_Default_Direccion_To_Empty_When_Null()
    {
        _repoMock.Setup(r => r.ExistsByRutAsync(12345678, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var cmd = new CrearProveedorCommand(
            Rut: "12345678-5",
            Nombre: "Acme SA",
            Giro: "Construcción",
            Direccion: null);

        var result = await _handler.Handle(cmd, CancellationToken.None);

        result.Direccion.Should().Be("");
    }
}
