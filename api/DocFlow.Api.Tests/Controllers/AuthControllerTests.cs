using DocFlow.Api.Controllers;
using DocFlow.Application.Auth.Commands.ChangePassword;
using DocFlow.Application.Auth.Commands.Login;
using DocFlow.Application.Auth.Commands.Logout;
using DocFlow.Application.Auth.Commands.RefreshToken;
using DocFlow.Application.Auth.Commands.UpdateProfile;
using DocFlow.Application.Auth.DTOs;
using DocFlow.Application.Auth.Queries.GetCurrentUser;
using DocFlow.Application.Common.Exceptions;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace DocFlow.Api.Tests.Controllers;

public class AuthControllerTests
{
    private readonly Mock<IMediator> _mediatorMock = new();
    private readonly AuthController _controller;

    public AuthControllerTests()
    {
        _controller = new AuthController(_mediatorMock.Object);
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
    }

    [Fact]
    public async Task Login_Should_Return_200_WithCanonicalSessionContract()
    {
        var response = new LoginResultDto(
            "access-token",
            "refresh-token",
            28800,
            new UsuarioDto(
                Guid.NewGuid(), "Ada Lovelace", "ada@docflow.cl", null,
                "Administrador", null, null, true, 5,
                new PermisosDto(true, true, true, true, true, "ver"),
                false));

        _mediatorMock.Setup(x => x.Send(It.IsAny<LoginCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(response);

        var result = await _controller.Login(new LoginRequestDto("ada@docflow.cl", "super-secret"), CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task Login_Should_Return_401_WithErrorAndIntentosRestantes_WhenUnauthorized()
    {
        _mediatorMock
            .Setup(x => x.Send(It.IsAny<LoginCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new LoginFailedException("Identificador o contraseña incorrectos.", 4));

        var result = await _controller.Login(new LoginRequestDto("ada@docflow.cl", "bad"), CancellationToken.None);

        var unauthorized = result.Should().BeOfType<UnauthorizedObjectResult>().Subject;
        unauthorized.Value.Should().BeEquivalentTo(new { mensaje = "Identificador o contraseña incorrectos.", intentosRestantes = 4 });
    }

    [Fact]
    public async Task Login_Should_Return_401_WithErrorAndDefaultIntentos_WhenGenericUnauthorized()
    {
        _mediatorMock
            .Setup(x => x.Send(It.IsAny<LoginCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new UnauthorizedAccessException("Identificador o contraseña incorrectos."));

        var result = await _controller.Login(new LoginRequestDto("ada@docflow.cl", "bad"), CancellationToken.None);

        var unauthorized = result.Should().BeOfType<UnauthorizedObjectResult>().Subject;
        unauthorized.Value.Should().BeEquivalentTo(new { mensaje = "Identificador o contraseña incorrectos.", intentosRestantes = 5 });
    }

    [Fact]
    public async Task Refresh_Should_Return_200_WithCanonicalSessionContract()
    {
        var response = new LoginResultDto(
            "access-token",
            "refresh-token",
            28800,
            new UsuarioDto(
                Guid.NewGuid(), "Grace Hopper", "grace@docflow.cl", null,
                "Usuario", null, null, true, 5,
                new PermisosDto(true, true, true, false, false, "none"),
                false));

        _mediatorMock.Setup(x => x.Send(It.IsAny<RefreshTokenCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(response);

        var result = await _controller.Refresh(new RefreshTokenRequest("refresh-token"), CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task Refresh_Should_UseRefreshTokenCookie_WhenBodyTokenIsMissing()
    {
        _controller.ControllerContext.HttpContext!.Request.Headers["Cookie"] = "refresh_token=cookie-refresh-token";

        _mediatorMock
            .Setup(x => x.Send(It.Is<RefreshTokenCommand>(c => c.RefreshToken == "cookie-refresh-token"), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new LoginResultDto(
                "access-token",
                "refresh-token",
                28800,
                new UsuarioDto(Guid.NewGuid(), "Grace Hopper", "grace@docflow.cl", null, "Usuario", null, null, true, 5, new PermisosDto(true, true, true, false, false, "none"), false)));

        var result = await _controller.Refresh(null, CancellationToken.None);

        result.Should().BeOfType<OkObjectResult>();
        _mediatorMock.Verify(x => x.Send(It.Is<RefreshTokenCommand>(c => c.RefreshToken == "cookie-refresh-token"), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Refresh_Should_Return_401_WhenRefreshTokenIsMissing()
    {
        var result = await _controller.Refresh(null, CancellationToken.None);

        var unauthorized = result.Should().BeOfType<UnauthorizedObjectResult>().Subject;
        unauthorized.Value.Should().BeEquivalentTo(new { message = "Falta la información para renovar la sesión." });
    }

    [Fact]
    public async Task Logout_Should_Return_200_WhenMediatorCompletes()
    {
        _mediatorMock.Setup(x => x.Send(It.IsAny<LogoutCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(Unit.Value);

        var result = await _controller.Logout(new RefreshTokenRequest("refresh-token"), CancellationToken.None);

        result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task Logout_Should_UseRefreshTokenCookie_WhenBodyTokenIsMissing()
    {
        _controller.ControllerContext.HttpContext!.Request.Headers["Cookie"] = "refresh_token=cookie-refresh-token";

        _mediatorMock.Setup(x => x.Send(It.Is<LogoutCommand>(c => c.RefreshToken == "cookie-refresh-token"), It.IsAny<CancellationToken>())).ReturnsAsync(Unit.Value);

        var result = await _controller.Logout(null!, CancellationToken.None);

        result.Should().BeOfType<OkObjectResult>();
        _mediatorMock.Verify(x => x.Send(It.Is<LogoutCommand>(c => c.RefreshToken == "cookie-refresh-token"), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetCurrentUser_Should_Return_200_WithCanonicalUser()
    {
        var response = new UsuarioDto(
            Guid.NewGuid(), "Ada Lovelace", "ada@docflow.cl", null,
            "Administrador", null, null, true, 5,
            new PermisosDto(true, true, true, true, true, "ver"),
            false);
        _mediatorMock.Setup(x => x.Send(It.IsAny<GetCurrentUserQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(response);

        var result = await _controller.GetCurrentUser(CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task UpdateProfile_Should_Return_200_WithUpdatedCanonicalUser()
    {
        var response = new UsuarioDto(
            Guid.NewGuid(), "Nombre Final", "final@docflow.cl", null,
            "Usuario", null, null, true, 5,
            new PermisosDto(true, true, true, false, false, "none"),
            false);
        _mediatorMock.Setup(x => x.Send(It.IsAny<UpdateProfileCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(response);

        var result = await _controller.UpdateProfile(new UpdateProfileRequest("Nombre Final", "final@docflow.cl"), CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task ChangePassword_Should_Return_400_WhenCurrentPasswordIsInvalid()
    {
        _mediatorMock
            .Setup(x => x.Send(It.IsAny<ChangePasswordCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("La contraseña actual no es correcta."));

        var result = await _controller.ChangePassword(new ChangePasswordRequest("wrong", "NewPassword1"), CancellationToken.None);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequest.Value.Should().BeEquivalentTo(new { message = "La contraseña actual no es correcta." });
    }
}
