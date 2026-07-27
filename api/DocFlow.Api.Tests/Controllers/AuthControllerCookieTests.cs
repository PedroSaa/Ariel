using DocFlow.Api.Controllers;
using DocFlow.Api.Helpers;
using DocFlow.Application.Auth.Commands.Login;
using DocFlow.Application.Auth.Commands.Logout;
using DocFlow.Application.Auth.Commands.Mfa;
using DocFlow.Application.Auth.Commands.RefreshToken;
using DocFlow.Application.Auth.DTOs;
using DocFlow.Application.Common.Exceptions;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Text.Json;
using Xunit;

namespace DocFlow.Api.Tests.Controllers;

public class AuthControllerCookieTests
{
    private readonly Mock<IMediator> _mediatorMock = new();
    private readonly AuthController _controller;
    private readonly DefaultHttpContext _httpContext = new();

    public AuthControllerCookieTests()
    {
        _controller = new AuthController(_mediatorMock.Object);
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = _httpContext
        };
    }

    [Fact]
    public async Task Login_Should_SetAccessTokenCookie_WhenSuccessful()
    {
        // Arrange
        var response = new LoginResultDto(
            "access-token", "refresh-token", 28800,
            new UsuarioDto(Guid.NewGuid(), "Test", "test@docflow.cl", null,
                "Usuario", null, null, true, 5,
                new PermisosDto(true, true, true, false, false, "none"), false));

        _mediatorMock.Setup(x => x.Send(It.IsAny<LoginCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        // Act
        var result = await _controller.Login(new LoginRequestDto("test@docflow.cl", "password"), CancellationToken.None);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var json = JsonSerializer.Serialize(ok.Value, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        var setCookieHeader = _httpContext.Response.Headers["Set-Cookie"].ToString();
        json.Should().NotContain("accessToken");
        json.Should().NotContain("refreshToken");
        setCookieHeader.Should().Contain("access_token=access-token");
        setCookieHeader.Should().Contain("refresh_token=refresh-token");
        setCookieHeader.Should().Contain("httponly");
    }

    [Fact]
    public async Task Login_MfaChallenge_Should_NotSetCookie()
    {
        // Arrange
        _mediatorMock.Setup(x => x.Send(It.IsAny<LoginCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new MfaRequiredException("mfa-token-xyz"));

        // Act
        await _controller.Login(new LoginRequestDto("mfa@docflow.cl", "password"), CancellationToken.None);

        // Assert
        var setCookieHeader = _httpContext.Response.Headers["Set-Cookie"].ToString();
        setCookieHeader.Should().BeEmpty("MFA challenge should NOT set cookie");
    }

    [Fact]
    public async Task LoginMfa_Should_SetAccessTokenCookie_WhenSuccessful()
    {
        // Arrange
        var response = new LoginResultDto(
            "access-token-mfa", "refresh-token-mfa", 28800,
            new UsuarioDto(Guid.NewGuid(), "MFA User", "mfa@docflow.cl", null,
                "Usuario", null, null, true, 5,
                new PermisosDto(true, true, true, false, false, "none"), false));

        _mediatorMock.Setup(x => x.Send(It.IsAny<LoginMfaCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        // Act
        var result = await _controller.LoginMfa(new LoginMfaRequest("valid-mfa-token", "123456"), CancellationToken.None);

        // Assert
        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var json = JsonSerializer.Serialize(ok.Value, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        var setCookieHeader = _httpContext.Response.Headers["Set-Cookie"].ToString();
        json.Should().NotContain("accessToken");
        json.Should().NotContain("refreshToken");
        setCookieHeader.Should().Contain("access_token=access-token-mfa");
        setCookieHeader.Should().Contain("refresh_token=refresh-token-mfa");
        setCookieHeader.Should().Contain("httponly");
    }

    [Fact]
    public async Task Refresh_Should_SetAccessTokenCookie_WhenSuccessful()
    {
        // Arrange
        var response = new LoginResultDto(
            "new-access-token", "new-refresh-token", 28800,
            new UsuarioDto(Guid.NewGuid(), "Refresh User", "refresh@docflow.cl", null,
                "Usuario", null, null, true, 5,
                new PermisosDto(true, true, true, false, false, "none"), false));

        _mediatorMock.Setup(x => x.Send(It.IsAny<RefreshTokenCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        // Act
        var result = await _controller.Refresh(new RefreshTokenRequest("valid-refresh-token"), CancellationToken.None);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var json = JsonSerializer.Serialize(ok.Value, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        var setCookieHeader = _httpContext.Response.Headers["Set-Cookie"].ToString();
        json.Should().NotContain("accessToken");
        json.Should().NotContain("refreshToken");
        setCookieHeader.Should().Contain("access_token=new-access-token");
        setCookieHeader.Should().Contain("refresh_token=new-refresh-token");
        setCookieHeader.Should().Contain("httponly");
    }

    [Fact]
    public async Task Logout_Should_ClearAccessTokenCookie()
    {
        // Arrange
        _mediatorMock.Setup(x => x.Send(It.IsAny<LogoutCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Unit.Value);

        // Act
        await _controller.Logout(new RefreshTokenRequest("refresh-token"), CancellationToken.None);

        // Assert
        var setCookieHeader = _httpContext.Response.Headers["Set-Cookie"].ToString();
        setCookieHeader.Should().Contain("access_token=");
        setCookieHeader.Should().Contain("refresh_token=");
        setCookieHeader.Should().Contain("expires=");
        setCookieHeader.Should().Contain("httponly");
    }
}
