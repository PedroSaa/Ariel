using DocFlow.Application.Email.Commands.CreateEmailCuenta;
using DocFlow.Domain.Enums;
using FluentAssertions;
using FluentValidation.TestHelper;
using Xunit;

namespace DocFlow.Application.Tests.Email.Commands.CreateEmailCuenta;

public class CreateEmailCuentaCommandValidatorTests
{
    private readonly CreateEmailCuentaValidator _validator = new();

    [Fact]
    public void Should_Pass_With_Valid_Command()
    {
        var cmd = new CreateEmailCuentaCommand(
            "Correo Institucional",
            ProtocoloEmail.Imap,
            "mail.institucion.cl",
            993,
            true,
            "user@institucion.cl",
            "secret123");

        var result = _validator.TestValidate(cmd);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_Fail_When_Nombre_Empty()
    {
        var cmd = new CreateEmailCuentaCommand(
            "",
            ProtocoloEmail.Imap,
            "mail.institucion.cl",
            993,
            true,
            "user@institucion.cl",
            "secret123");

        var result = _validator.TestValidate(cmd);
        result.ShouldHaveValidationErrorFor(x => x.Nombre);
    }

    [Fact]
    public void Should_Fail_When_Host_Empty()
    {
        var cmd = new CreateEmailCuentaCommand(
            "Correo",
            ProtocoloEmail.Imap,
            "",
            993,
            true,
            "user@institucion.cl",
            "secret123");

        var result = _validator.TestValidate(cmd);
        result.ShouldHaveValidationErrorFor(x => x.Host);
    }

    [Fact]
    public void Should_Fail_When_Port_Out_Of_Range()
    {
        var cmd = new CreateEmailCuentaCommand(
            "Correo",
            ProtocoloEmail.Imap,
            "mail.cl",
            0,
            true,
            "user@cl",
            "secret");

        var result = _validator.TestValidate(cmd);
        result.ShouldHaveValidationErrorFor(x => x.Puerto);

        cmd = cmd with { Puerto = 65536 };
        result = _validator.TestValidate(cmd);
        result.ShouldHaveValidationErrorFor(x => x.Puerto);
    }

    [Fact]
    public void Should_Pass_When_Port_Is_Valid_Boundary()
    {
        var cmd = new CreateEmailCuentaCommand(
            "Correo",
            ProtocoloEmail.Imap,
            "mail.cl",
            1,
            false,
            "u@c.cl",
            "pass");

        var result = _validator.TestValidate(cmd);
        result.ShouldNotHaveValidationErrorFor(x => x.Puerto);

        cmd = cmd with { Puerto = 65535 };
        result = _validator.TestValidate(cmd);
        result.ShouldNotHaveValidationErrorFor(x => x.Puerto);
    }

    [Fact]
    public void Should_Fail_When_Usuario_Empty()
    {
        var cmd = new CreateEmailCuentaCommand(
            "Correo",
            ProtocoloEmail.Imap,
            "mail.cl",
            993,
            true,
            "",
            "secret");

        var result = _validator.TestValidate(cmd);
        result.ShouldHaveValidationErrorFor(x => x.Usuario);
    }

    [Fact]
    public void Should_Fail_When_Password_Empty()
    {
        var cmd = new CreateEmailCuentaCommand(
            "Correo",
            ProtocoloEmail.Imap,
            "mail.cl",
            993,
            true,
            "user@cl",
            "");

        var result = _validator.TestValidate(cmd);
        result.ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Fact]
    public void Should_Fail_When_Protocolo_Invalid()
    {
        var cmd = new CreateEmailCuentaCommand(
            "Correo",
            (ProtocoloEmail)999,
            "mail.cl",
            993,
            true,
            "user@cl",
            "pass");

        var result = _validator.TestValidate(cmd);
        result.ShouldHaveValidationErrorFor(x => x.Protocolo);
    }
}
