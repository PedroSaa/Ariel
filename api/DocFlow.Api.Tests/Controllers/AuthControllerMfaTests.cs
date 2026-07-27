using DocFlow.Api.Controllers;
using DocFlow.Application.Auth.Commands.Login;
using DocFlow.Application.Auth.Commands.Mfa;
using DocFlow.Application.Auth.DTOs;
using DocFlow.Application.Common.Exceptions;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace DocFlow.Api.Tests.Controllers;

public class AuthControllerMfaTests
{
    private readonly Mock<IMediator> _mediatorMock = new();
    private readonly AuthController _controller;

    public AuthControllerMfaTests()
    {
        _controller = new AuthController(_mediatorMock.Object);
    }

    [Fact]
    public async Task PostLogin_WithMfaEnabledUser_ReturnsOkWithRequiresMfa()
    {
        // Arrange
        _mediatorMock
            .Setup(x => x.Send(It.IsAny<LoginCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new MfaRequiredException("mfa-token-xyz"));

        // Act
        var result = await _controller.Login(new LoginRequestDto("test@docflow.cl", "password"), CancellationToken.None);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(new { requiresMfa = true, mfaToken = "mfa-token-xyz" });
    }

    [Fact]
    public async Task PostMfaEnable_WithoutAuth_PropagatesUnauthorized()
    {
        // Arrange — handler throws when user is not authenticated
        _mediatorMock
            .Setup(x => x.Send(It.IsAny<EnableMfaCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new UnauthorizedAccessException());

        // Act & Assert
        var act = () => _controller.EnableMfa(CancellationToken.None);
        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }

    [Fact]
    public async Task PostMfaVerify_WithoutAuth_PropagatesUnauthorized()
    {
        // Arrange
        _mediatorMock
            .Setup(x => x.Send(It.IsAny<VerifyMfaCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new UnauthorizedAccessException());

        // Act & Assert
        var act = () => _controller.VerifyMfa(new VerifyMfaRequest("123456"), CancellationToken.None);
        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }

    [Fact]
    public async Task PostMfaDisable_WithoutAuth_PropagatesUnauthorized()
    {
        // Arrange
        _mediatorMock
            .Setup(x => x.Send(It.IsAny<DisableMfaCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new UnauthorizedAccessException());

        // Act & Assert
        var act = () => _controller.DisableMfa(new DisableMfaRequest("current-password"), CancellationToken.None);
        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }

    [Fact]
    public async Task PostMfaDisable_WithWrongPassword_ReturnsBadRequest()
    {
        // Arrange
        _mediatorMock
            .Setup(x => x.Send(It.IsAny<DisableMfaCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("La contraseña actual ingresada no es correcta."));

        // Act
        var result = await _controller.DisableMfa(new DisableMfaRequest("wrong-password"), CancellationToken.None);

        // Assert
        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequest.Value.Should().BeEquivalentTo(new { message = "La contraseña actual ingresada no es correcta." });
    }

    [Fact]
    public async Task PostLoginMfa_WithInvalidToken_ReturnsUnauthorized()
    {
        // Arrange
        _mediatorMock
            .Setup(x => x.Send(It.IsAny<LoginMfaCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new UnauthorizedAccessException("Token MFA inválido."));

        // Act
        var result = await _controller.LoginMfa(new LoginMfaRequest("invalid-token", "123456"), CancellationToken.None);

        // Assert
        var unauthorized = result.Result.Should().BeOfType<UnauthorizedObjectResult>().Subject;
        unauthorized.Value.Should().BeEquivalentTo(new { mensaje = "Token MFA inválido." });
    }
}
