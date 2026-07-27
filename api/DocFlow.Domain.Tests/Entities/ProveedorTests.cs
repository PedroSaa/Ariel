using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace DocFlow.Domain.Tests.Entities;

public class ProveedorTests
{
    private static Rut ValidRut() => Rut.Create("12345678-5");

    [Fact]
    public void Crear_ShouldSetAllProperties_WithCorrectValues()
    {
        var id = Guid.NewGuid();
        var rut = ValidRut();

        var proveedor = Proveedor.Crear(
            id,
            rut,
            "Acme SA",
            "Construcción",
            direccion: "Av. Siempre Viva 742",
            telefono: "+56912345678",
            email: "contacto@acme.cl",
            contacto: "Juan Pérez");

        proveedor.Id.Should().Be(id);
        proveedor.Rut.Should().Be(rut);
        proveedor.Nombre.Should().Be("Acme SA");
        proveedor.Giro.Should().Be("Construcción");
        proveedor.Direccion.Should().Be("Av. Siempre Viva 742");
        proveedor.Telefono.Should().Be("+56912345678");
        proveedor.Email.Should().Be("contacto@acme.cl");
        proveedor.Contacto.Should().Be("Juan Pérez");
    }

    [Fact]
    public void Crear_ShouldSetEstadoToActivo_ByDefault()
    {
        var proveedor = Proveedor.Crear(Guid.NewGuid(), ValidRut(), "Acme SA", "Construcción");

        proveedor.Estado.Should().Be(EstadoProveedor.Activo);
    }

    [Fact]
    public void Crear_ShouldSetCreadoEn_ToCurrentUtcTime()
    {
        var proveedor = Proveedor.Crear(Guid.NewGuid(), ValidRut(), "Acme SA", "Construcción");

        proveedor.CreadoEn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Crear_ShouldSetOptionalFieldsToEmpty_WhenNotProvided()
    {
        var proveedor = Proveedor.Crear(Guid.NewGuid(), ValidRut(), "Acme SA", "Construcción");

        proveedor.Direccion.Should().BeEmpty();
        proveedor.Telefono.Should().BeEmpty();
        proveedor.Email.Should().BeEmpty();
        proveedor.Contacto.Should().BeEmpty();
    }

    [Fact]
    public void Activar_ShouldSetEstadoToActivo_WhenInactivo()
    {
        var proveedor = Proveedor.Crear(Guid.NewGuid(), ValidRut(), "Acme SA", "Construcción");
        proveedor.Desactivar(); // First deactivate

        proveedor.Activar();

        proveedor.Estado.Should().Be(EstadoProveedor.Activo);
    }

    [Fact]
    public void Activar_ShouldBeIdempotent_WhenAlreadyActivo()
    {
        var proveedor = Proveedor.Crear(Guid.NewGuid(), ValidRut(), "Acme SA", "Construcción");
        // Already Activo from factory

        proveedor.Activar();

        proveedor.Estado.Should().Be(EstadoProveedor.Activo);
    }

    [Fact]
    public void Activar_ShouldBeIdempotent_WhenCalledMultipleTimes()
    {
        var proveedor = Proveedor.Crear(Guid.NewGuid(), ValidRut(), "Acme SA", "Construcción");

        proveedor.Activar();
        proveedor.Activar();
        proveedor.Activar();

        proveedor.Estado.Should().Be(EstadoProveedor.Activo);
    }

    [Fact]
    public void Desactivar_ShouldSetEstadoToInactivo_WhenActivo()
    {
        var proveedor = Proveedor.Crear(Guid.NewGuid(), ValidRut(), "Acme SA", "Construcción");

        proveedor.Desactivar();

        proveedor.Estado.Should().Be(EstadoProveedor.Inactivo);
    }

    [Fact]
    public void Desactivar_ShouldBeIdempotent_WhenAlreadyInactivo()
    {
        var proveedor = Proveedor.Crear(Guid.NewGuid(), ValidRut(), "Acme SA", "Construcción");
        proveedor.Desactivar(); // Now inactive

        proveedor.Desactivar();

        proveedor.Estado.Should().Be(EstadoProveedor.Inactivo);
    }

    [Fact]
    public void Desactivar_ShouldBeIdempotent_WhenCalledMultipleTimes()
    {
        var proveedor = Proveedor.Crear(Guid.NewGuid(), ValidRut(), "Acme SA", "Construcción");

        proveedor.Desactivar();
        proveedor.Desactivar();
        proveedor.Desactivar();

        proveedor.Estado.Should().Be(EstadoProveedor.Inactivo);
    }

    [Fact]
    public void ActivateThenDeactivate_ShouldToggleCorrectly()
    {
        var proveedor = Proveedor.Crear(Guid.NewGuid(), ValidRut(), "Acme SA", "Construcción");

        proveedor.Desactivar();
        proveedor.Estado.Should().Be(EstadoProveedor.Inactivo);

        proveedor.Activar();
        proveedor.Estado.Should().Be(EstadoProveedor.Activo);

        proveedor.Desactivar();
        proveedor.Estado.Should().Be(EstadoProveedor.Inactivo);
    }
}
