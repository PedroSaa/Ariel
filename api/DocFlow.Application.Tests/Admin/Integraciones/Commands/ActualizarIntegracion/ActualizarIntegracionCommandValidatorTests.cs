using DocFlow.Application.Admin.Integraciones.Commands.ActualizarIntegracion;
using FluentAssertions;
using FluentValidation.TestHelper;
using Xunit;

namespace DocFlow.Application.Tests.Admin.Integraciones.Commands.ActualizarIntegracion;

public class ActualizarIntegracionCommandValidatorTests
{
    private readonly ActualizarIntegracionCommandValidator _validator = new();

    [Fact]
    public void Should_Not_Have_Errors_For_Valid_Command()
    {
        var cmd = new ActualizarIntegracionCommand(Guid.NewGuid(), "https://api.test.com", "key", true);
        var result = _validator.TestValidate(cmd);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_Have_Error_When_BaseUrl_Empty()
    {
        var cmd = new ActualizarIntegracionCommand(Guid.NewGuid(), "", "key", true);
        var result = _validator.TestValidate(cmd);
        result.ShouldHaveValidationErrorFor(x => x.BaseUrl);
    }
}
