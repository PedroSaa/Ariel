using DocFlow.Application.Proveedores.Commands.ActualizarProveedor;
using FluentAssertions;
using FluentValidation.TestHelper;
using Xunit;

namespace DocFlow.Application.Tests.Proveedores.Commands.ActualizarProveedor;

public class ActualizarProveedorValidatorTests
{
    private readonly ActualizarProveedorValidator _validator = new();

    [Fact]
    public void Should_Fail_When_Id_Empty()
    {
        var cmd = new ActualizarProveedorCommand(Id: Guid.Empty, Nombre: "Nuevo Nombre");

        var result = _validator.TestValidate(cmd);
        result.ShouldHaveValidationErrorFor(x => x.Id);
    }

    [Fact]
    public void Should_Fail_When_Rut_Provided()
    {
        // RUT immutability per PRV-03
        var cmd = new ActualizarProveedorCommand(
            Id: Guid.NewGuid(),
            Nombre: "Nuevo Nombre",
            Rut: "12345678-5");

        var result = _validator.TestValidate(cmd);
        result.ShouldHaveValidationErrorFor(x => x.Rut);
    }

    [Fact]
    public void Should_Pass_When_Rut_Null()
    {
        var cmd = new ActualizarProveedorCommand(Id: Guid.NewGuid(), Nombre: "Nuevo Nombre");

        var result = _validator.TestValidate(cmd);
        result.ShouldNotHaveValidationErrorFor(x => x.Rut);
    }

    [Fact]
    public void Should_Pass_With_Valid_Fields()
    {
        var cmd = new ActualizarProveedorCommand(
            Id: Guid.NewGuid(),
            Nombre: "Nuevo Nombre",
            Giro: "Nuevo Giro",
            Direccion: "Nueva Dirección",
            Telefono: "+56987654321",
            Email: "nuevo@acme.cl",
            Contacto: "María García");

        var result = _validator.TestValidate(cmd);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_Fail_When_Email_Invalid()
    {
        var cmd = new ActualizarProveedorCommand(Id: Guid.NewGuid(), Email: "not-email");

        var result = _validator.TestValidate(cmd);
        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void Should_Fail_When_Nombre_Exceeds_Max_Length()
    {
        var cmd = new ActualizarProveedorCommand(Id: Guid.NewGuid(), Nombre: new string('X', 201));

        var result = _validator.TestValidate(cmd);
        result.ShouldHaveValidationErrorFor(x => x.Nombre);
    }
}
