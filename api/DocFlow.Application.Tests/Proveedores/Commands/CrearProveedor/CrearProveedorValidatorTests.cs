using DocFlow.Application.Proveedores.Commands.CrearProveedor;
using FluentAssertions;
using FluentValidation.TestHelper;
using Xunit;

namespace DocFlow.Application.Tests.Proveedores.Commands.CrearProveedor;

public class CrearProveedorValidatorTests
{
    private readonly CrearProveedorValidator _validator = new();

    [Fact]
    public void Should_Pass_With_Valid_Command()
    {
        var cmd = new CrearProveedorCommand(
            Rut: "12345678-5",
            Nombre: "Acme SA",
            Giro: "Construcción");

        var result = _validator.TestValidate(cmd);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_Pass_With_Valid_K_Digit_Rut()
    {
        var cmd = new CrearProveedorCommand(
            Rut: "60803000-K",
            Nombre: "Empresa K",
            Giro: "Servicios");

        var result = _validator.TestValidate(cmd);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_Fail_When_Rut_Empty()
    {
        var cmd = new CrearProveedorCommand(
            Rut: "",
            Nombre: "Acme SA",
            Giro: "Construcción");

        var result = _validator.TestValidate(cmd);
        result.ShouldHaveValidationErrorFor(x => x.Rut);
    }

    [Fact]
    public void Should_Fail_When_Rut_Invalid_Checksum()
    {
        var cmd = new CrearProveedorCommand(
            Rut: "12345678-9",
            Nombre: "Acme SA",
            Giro: "Construcción");

        var result = _validator.TestValidate(cmd);
        result.ShouldHaveValidationErrorFor(x => x.Rut);
    }

    [Fact]
    public void Should_Fail_When_Nombre_Empty()
    {
        var cmd = new CrearProveedorCommand(
            Rut: "12345678-5",
            Nombre: "",
            Giro: "Construcción");

        var result = _validator.TestValidate(cmd);
        result.ShouldHaveValidationErrorFor(x => x.Nombre);
    }

    [Fact]
    public void Should_Fail_When_Giro_Empty()
    {
        var cmd = new CrearProveedorCommand(
            Rut: "12345678-5",
            Nombre: "Acme SA",
            Giro: "");

        var result = _validator.TestValidate(cmd);
        result.ShouldHaveValidationErrorFor(x => x.Giro);
    }

    [Fact]
    public void Should_Fail_When_Nombre_Exceeds_Max_Length()
    {
        var cmd = new CrearProveedorCommand(
            Rut: "12345678-5",
            Nombre: new string('X', 201),
            Giro: "Construcción");

        var result = _validator.TestValidate(cmd);
        result.ShouldHaveValidationErrorFor(x => x.Nombre);
    }

    [Fact]
    public void Should_Fail_When_Email_Invalid_Format()
    {
        var cmd = new CrearProveedorCommand(
            Rut: "12345678-5",
            Nombre: "Acme SA",
            Giro: "Construcción",
            Email: "not-an-email");

        var result = _validator.TestValidate(cmd);
        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void Should_Pass_When_Email_Empty()
    {
        var cmd = new CrearProveedorCommand(
            Rut: "12345678-5",
            Nombre: "Acme SA",
            Giro: "Construcción",
            Email: "");

        var result = _validator.TestValidate(cmd);
        result.ShouldNotHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void Should_Pass_With_All_Optional_Fields()
    {
        var cmd = new CrearProveedorCommand(
            Rut: "12345678-5",
            Nombre: "Acme SA",
            Giro: "Construcción",
            Direccion: "Av. Siempre Viva 742",
            Telefono: "+56912345678",
            Email: "contacto@acme.cl",
            Contacto: "Juan Pérez",
            VerificarChileProveedor: true);

        var result = _validator.TestValidate(cmd);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
