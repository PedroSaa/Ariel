using DocFlow.Api.Controllers;
using DocFlow.Application.Common.Interfaces;
using DocFlow.Application.Integraciones;
using DocFlow.Domain.DomainEvents;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Moq;
using System.Net;
using Xunit;

namespace DocFlow.Api.Tests.Controllers;

public class ClaveUnicaControllerTests
{
    private readonly Mock<IClaveUnicaService> _claveUnicaMock = new(MockBehavior.Strict);
    private readonly Mock<IJwtProvider> _jwtMock = new(MockBehavior.Strict);
    private readonly Mock<ISePersonalRepository> _personalRepoMock = new(MockBehavior.Strict);
    private readonly Mock<ISeUsuariRepository> _userRepoMock = new(MockBehavior.Strict);
    private readonly Mock<IPasswordHasher> _passwordHasherMock = new(MockBehavior.Strict);
    private readonly Mock<IConfiguration> _configMock = new();
    private readonly Mock<IMediator> _mediatorMock = new();
    private readonly Mock<IHttpContextAccessor> _httpContextAccessorMock = new();
    private readonly DefaultHttpContext _httpContext = new();
    private readonly ClaveUnicaController _controller;

    public ClaveUnicaControllerTests()
    {
        _httpContext.Connection.RemoteIpAddress = IPAddress.Parse("10.0.0.1");
        _httpContextAccessorMock.Setup(x => x.HttpContext).Returns(_httpContext);

        _controller = new ClaveUnicaController(
            _claveUnicaMock.Object,
            _jwtMock.Object,
            _personalRepoMock.Object,
            _userRepoMock.Object,
            _passwordHasherMock.Object,
            _configMock.Object,
            _mediatorMock.Object,
            _httpContextAccessorMock.Object);

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = _httpContext
        };
    }

    [Fact]
    public void Start_WhenConfigured_ReturnsRedirectResult()
    {
        var redirectUrl = "https://accounts.claveunica.gob.cl/authorize?client_id=xxx&response_type=code&redirect_uri=yyy&state=zzz";
        _claveUnicaMock.Setup(x => x.CreateStart("/portal"))
            .Returns(new ClaveUnicaStartResult(true, "Redirigiendo a ClaveÚnica.", redirectUrl));

        var result = _controller.Start("/portal");

        var redirect = result.Should().BeOfType<RedirectResult>().Subject;
        redirect.Url.Should().Be(redirectUrl);
    }

    [Fact]
    public void Start_WhenNotConfigured_ReturnsOkWithSuccessFalse()
    {
        _claveUnicaMock.Setup(x => x.CreateStart(It.IsAny<string?>()))
            .Returns(new ClaveUnicaStartResult(false, "ClaveÚnica todavía no está configurada."));

        var result = _controller.Start("/portal");

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(new
        {
            success = false,
            message = "ClaveÚnica todavía no está configurada."
        });
    }

    [Fact]
    public async Task Callback_WhenCodeMissing_ReturnsBadRequest()
    {
        _claveUnicaMock.Setup(x => x.CompleteCallback(null, "state"))
            .Returns(new ClaveUnicaCallbackResult(false, "El código de autorización es obligatorio."));

        var result = await _controller.Callback(null, "state", CancellationToken.None);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequest.Value.Should().BeEquivalentTo(new
        {
            success = false,
            message = "El código de autorización es obligatorio."
        });
    }

    [Fact]
    public async Task Callback_WhenExchangeFails_ReturnsBadRequest()
    {
        var code = "invalid-code";

        _claveUnicaMock.Setup(x => x.CompleteCallback(code, "state"))
            .Returns(new ClaveUnicaCallbackResult(true, "Autenticación completada.", "/portal"));

        _claveUnicaMock.Setup(x => x.ExchangeCodeAsync(code))
            .ReturnsAsync((ClaveUnicaUserResult?)null);

        var result = await _controller.Callback(code, "state", CancellationToken.None);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequest.Value.Should().BeEquivalentTo(new
        {
            success = false,
            message = "No se pudo autenticar con ClaveÚnica."
        });
    }

    [Fact]
    public async Task Callback_WithNewUserNoMfa_SetsCookieAndReturnsRedirectWithoutTokenParams()
    {
        var code = "valid-code";
        var rut = "12345678-5";
        var nombre = "Juan Perez";
        var email = "jperez@claveunica.cl";
        var userData = new ClaveUnicaUserResult(rut, nombre, email);
        var accessToken = "eyJhbGciOiJIUzI1NiJ9.eyJzdWIiOiIxMjM0NTY3ODkwIn0";
        var refreshToken = "dGhpcyBpcyBhIHJlZnJlc2ggdG9rZW4";
        var expiresAt = DateTime.UtcNow.AddMinutes(15);

        _claveUnicaMock.Setup(x => x.CompleteCallback(code, null))
            .Returns(new ClaveUnicaCallbackResult(true, "Autenticación completada.", "/portal"));
        _claveUnicaMock.Setup(x => x.ExchangeCodeAsync(code))
            .ReturnsAsync(userData);
        _passwordHasherMock.Setup(x => x.Hash(It.IsAny<string>()))
            .Returns("hashed-temp-password");
        _personalRepoMock.Setup(x => x.GetByRutAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((SePersonal?)null); // New user — not found
        _personalRepoMock.Setup(x => x.CreateAsync(It.Is<SePersonal>(p =>
            p.Rut == rut &&
            p.Nombres == nombre &&
            p.Correo == email), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _userRepoMock.Setup(x => x.GetByUsucodAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((SeUsuari?)null);
        _userRepoMock.Setup(x => x.CreateAsync(It.Is<SeUsuari>(u =>
            u.Usucod == "jperez" &&
            u.RolId == Guid.Parse("30000000-0000-0000-0000-000000000005") &&
            u.EstadoCuenta), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _jwtMock.Setup(x => x.GenerateTokens(It.IsAny<SeUsuari>(), It.IsAny<SePersonal>(), It.IsAny<bool>()))
            .Returns((accessToken, refreshToken, expiresAt));
        _jwtMock.SetupGet(x => x.RefreshTokenExpirationDays)
            .Returns(7);
        _userRepoMock.Setup(x => x.UpdateAsync(It.IsAny<SeUsuari>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _configMock.Setup(x => x["ClaveUnica:FrontendRedirectUrl"])
            .Returns("http://localhost:5173");

        var result = await _controller.Callback(code, null, CancellationToken.None);

        var redirect = result.Should().BeOfType<RedirectResult>().Subject;
        redirect.Url.Should().StartWith("http://localhost:5173/claveunica/callback");
        redirect.Url.Should().NotContain("accessToken", "tokens MUST NOT appear in redirect URL");
        redirect.Url.Should().NotContain("refreshToken", "tokens MUST NOT appear in redirect URL");
        redirect.Url.Should().Contain($"returnUrl={Uri.EscapeDataString("/portal")}");

        // Verify Set-Cookie header is present with the access token
        var setCookieHeader = _httpContext.Response.Headers["Set-Cookie"].ToString();
        setCookieHeader.Should().Contain("access_token=" + accessToken);
        setCookieHeader.Should().Contain("refresh_token=" + refreshToken);
        setCookieHeader.Should().Contain("httponly");
        setCookieHeader.Should().Contain("secure");

        _personalRepoMock.Verify(x => x.CreateAsync(It.IsAny<SePersonal>(), It.IsAny<CancellationToken>()), Times.Once);
        _userRepoMock.Verify(x => x.CreateAsync(It.IsAny<SeUsuari>(), It.IsAny<CancellationToken>()), Times.Once);
        _userRepoMock.Verify(x => x.UpdateAsync(It.IsAny<SeUsuari>(), It.IsAny<CancellationToken>()), Times.Once);

        // Verify event was published with real IP and metodo=claveunica
        _mediatorMock.Verify(x => x.Publish(
            It.Is<UsuarioAutenticadoEvent>(e =>
                e.Ip == "10.0.0.1" &&
                e.Metodo == "claveunica"),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Callback_WithExistingUserNoMfa_SetsCookieAndReturnsRedirectWithoutTokenParams()
    {
        var code = "valid-code";
        var rut = "12345678-5";
        var nombre = "Juan Perez";
        var email = "jperez@claveunica.cl";
        var userData = new ClaveUnicaUserResult(rut, nombre, email);
        var userId = Guid.NewGuid();
        var existingPersonal = SePersonal.Crear("olduser", "Old Name", correo: "old@email.cl", rut: rut);
        var existingUser = SeUsuari.Crear(userId, "olduser", "hash", Guid.Parse("30000000-0000-0000-0000-000000000005"), estadoCuenta: true);
        existingUser.VincularPersonal(existingPersonal);
        var accessToken = "eyJhbGciOiJIUzI1NiJ9.new-token";
        var refreshToken = "dGhpcyBpcyBhIHJlZnJlc2ggdG9rZW4y";
        var expiresAt = DateTime.UtcNow.AddMinutes(15);

        _claveUnicaMock.Setup(x => x.CompleteCallback(code, null))
            .Returns(new ClaveUnicaCallbackResult(true, "Autenticación completada.", "/portal"));
        _claveUnicaMock.Setup(x => x.ExchangeCodeAsync(code))
            .ReturnsAsync(userData);
        _personalRepoMock.Setup(x => x.GetByRutAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingPersonal); // Existing user found
        _userRepoMock.Setup(x => x.GetByUsucodAsync(existingPersonal.Usucod, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingUser);
        _jwtMock.Setup(x => x.GenerateTokens(It.IsAny<SeUsuari>(), It.IsAny<SePersonal>(), It.IsAny<bool>()))
            .Returns((accessToken, refreshToken, expiresAt));
        _jwtMock.SetupGet(x => x.RefreshTokenExpirationDays)
            .Returns(7);
        _userRepoMock.Setup(x => x.UpdateAsync(It.IsAny<SeUsuari>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _personalRepoMock.Setup(x => x.UpdateAsync(It.IsAny<SePersonal>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _configMock.Setup(x => x["ClaveUnica:FrontendRedirectUrl"])
            .Returns("http://localhost:5173");

        var result = await _controller.Callback(code, null, CancellationToken.None);

        var redirect = result.Should().BeOfType<RedirectResult>().Subject;
        redirect.Url.Should().StartWith("http://localhost:5173/claveunica/callback");
        redirect.Url.Should().NotContain("accessToken", "tokens MUST NOT appear in redirect URL");
        redirect.Url.Should().NotContain("refreshToken", "tokens MUST NOT appear in redirect URL");
        redirect.Url.Should().Contain($"returnUrl={Uri.EscapeDataString("/portal")}");

        // Verify Set-Cookie header is present with the access token
        var setCookieHeader = _httpContext.Response.Headers["Set-Cookie"].ToString();
        setCookieHeader.Should().Contain("access_token=" + accessToken);
        setCookieHeader.Should().Contain("refresh_token=" + refreshToken);
        setCookieHeader.Should().Contain("httponly");

        // Verify user was updated with new data
        existingUser.NombreCompleto.Should().Be(nombre);
        existingUser.Email.Should().Be(email);
        _personalRepoMock.Verify(x => x.CreateAsync(It.IsAny<SePersonal>(), It.IsAny<CancellationToken>()), Times.Never);
        _personalRepoMock.Verify(x => x.UpdateAsync(It.IsAny<SePersonal>(), It.IsAny<CancellationToken>()), Times.Once);
        _userRepoMock.Verify(x => x.UpdateAsync(It.IsAny<SeUsuari>(), It.IsAny<CancellationToken>()), Times.Exactly(2));

        // Verify event was published with real IP
        _mediatorMock.Verify(x => x.Publish(
            It.Is<UsuarioAutenticadoEvent>(e =>
                e.Ip == "10.0.0.1" &&
                e.Metodo == "claveunica"),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Callback_WithMfaEnabledUser_ReturnsMfaChallengeAndNoJwt()
    {
        // Arrange
        var code = "valid-code";
        var rut = "98765432-5";
        var nombre = "Maria Garcia";
        var email = "mgarcia@claveunica.cl";
        var userData = new ClaveUnicaUserResult(rut, nombre, email);
        var userId = Guid.NewGuid();
        var existingPersonal = SePersonal.Crear("mgarcia", "Maria Garcia", correo: "mgarcia@docflow.cl", rut: rut);
        var existingUser = SeUsuari.Crear(userId, "mgarcia", "hash", Guid.NewGuid(), estadoCuenta: true);
        existingUser.VincularPersonal(existingPersonal);
        existingUser.EstablecerMfa("secret"); // MfaEnabled = true
        var mfaToken = "mfa-challenge-token-xyz";

        _claveUnicaMock.Setup(x => x.CompleteCallback(code, null))
            .Returns(new ClaveUnicaCallbackResult(true, "Autenticación completada.", "/portal"));
        _claveUnicaMock.Setup(x => x.ExchangeCodeAsync(code))
            .ReturnsAsync(userData);
        _personalRepoMock.Setup(x => x.GetByRutAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingPersonal);
        _userRepoMock.Setup(x => x.GetByUsucodAsync(existingPersonal.Usucod, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingUser);
        _jwtMock.Setup(x => x.GenerateMfaToken(existingUser.Id))
            .Returns(mfaToken);
        _userRepoMock.Setup(x => x.UpdateAsync(It.IsAny<SeUsuari>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _personalRepoMock.Setup(x => x.UpdateAsync(It.IsAny<SePersonal>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _configMock.Setup(x => x["ClaveUnica:FrontendRedirectUrl"])
            .Returns("http://localhost:5173");

        // Act
        var result = await _controller.Callback(code, null, CancellationToken.None);

        // Assert - should return 302 with mfaToken, NOT JWT tokens
        var redirect = result.Should().BeOfType<RedirectResult>().Subject;
        redirect.Url.Should().StartWith("http://localhost:5173/claveunica/callback");
        redirect.Url.Should().Contain("requiresMfa=true");
        redirect.Url.Should().Contain($"mfaToken={Uri.EscapeDataString(mfaToken)}");
        redirect.Url.Should().Contain($"returnUrl={Uri.EscapeDataString("/portal")}");
        redirect.Url.Should().NotContain("accessToken");
        redirect.Url.Should().NotContain("refreshToken");

        // MFA flow should NOT set an access_token cookie (no full JWT issued)
        var setCookieHeader = _httpContext.Response.Headers["Set-Cookie"].ToString();
        setCookieHeader.Should().BeEmpty("MFA challenge should NOT set access_token cookie");

        // Verify MFA token was generated, NOT full JWT
        _jwtMock.Verify(x => x.GenerateMfaToken(existingUser.Id), Times.Once);
        _jwtMock.Verify(x => x.GenerateTokens(It.IsAny<SeUsuari>(), It.IsAny<SePersonal>(), It.IsAny<bool>()), Times.Never);

        // No refresh token should be stored for MFA-only flow
        _personalRepoMock.Verify(x => x.UpdateAsync(It.IsAny<SePersonal>(), It.IsAny<CancellationToken>()), Times.Once); // Only profile update
        _userRepoMock.Verify(x => x.UpdateAsync(It.IsAny<SeUsuari>(), It.IsAny<CancellationToken>()), Times.Once);

        // Verify event was published with real IP
        _mediatorMock.Verify(x => x.Publish(
            It.Is<UsuarioAutenticadoEvent>(e =>
                e.Ip == "10.0.0.1" &&
                e.Metodo == "claveunica"),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Callback_WithInvalidOrExpiredState_ReturnsBadRequest()
    {
        var code = "valid-code";
        var state = "expired-state";

        _claveUnicaMock.Setup(x => x.CompleteCallback(code, state))
            .Returns(new ClaveUnicaCallbackResult(false, "El estado recibido es inválido o expiró."));

        var result = await _controller.Callback(code, state, CancellationToken.None);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequest.Value.Should().BeEquivalentTo(new
        {
            success = false,
            message = "El estado recibido es inválido o expiró."
        });

        _claveUnicaMock.Verify(x => x.ExchangeCodeAsync(It.IsAny<string>()), Times.Never);
    }
}
