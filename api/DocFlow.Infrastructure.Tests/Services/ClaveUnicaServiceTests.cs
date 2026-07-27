using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using DocFlow.Application.Integraciones;
using DocFlow.Infrastructure.Services;
using FluentAssertions;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Moq;
using Moq.Protected;
using Xunit;

namespace DocFlow.Infrastructure.Tests.Services;

/// <summary>
/// Test subclass that bypasses JWKS validation for unit testing.
/// </summary>
public class TestClaveUnicaService : ClaveUnicaService
{
    private readonly ClaimsPrincipal? _validationResult;

    public TestClaveUnicaService(
        IHttpClientFactory httpClientFactory,
        IOptions<ClaveUnicaOptions> options,
        IMemoryCache cache,
        ClaimsPrincipal? validationResult)
        : base(httpClientFactory, options, cache)
    {
        _validationResult = validationResult;
    }

    protected override Task<ClaimsPrincipal?> ValidateIdTokenAsync(string idToken)
    {
        return Task.FromResult(_validationResult);
    }
}

public class ClaveUnicaServiceExchangeCodeTests
{
    private readonly Mock<IOptions<ClaveUnicaOptions>> _optionsMock = new();
    private readonly Mock<IHttpClientFactory> _httpClientFactoryMock = new();
    private readonly Mock<HttpMessageHandler> _handlerMock = new(MockBehavior.Loose);

    private ClaveUnicaOptions CreateOptions(bool enabled = true)
    {
        return new ClaveUnicaOptions
        {
            Enabled = enabled,
            ClientId = "test-client-id",
            ClientSecret = "test-client-secret",
            RedirectUri = "https://localhost/callback",
            TokenUrl = "https://accounts.claveunica.gob.cl/openid/token",
            JwksUrl = "https://accounts.claveunica.gob.cl/openid/jwks",
            AuthorizationUrl = "https://accounts.claveunica.gob.cl/openid/authorize",
            Issuer = "https://accounts.claveunica.gob.cl",
            FrontendRedirectUrl = "https://localhost:5173"
        };
    }

    private HttpClient CreateHttpClient()
    {
        return new HttpClient(_handlerMock.Object);
    }

    [Fact]
    public async Task ExchangeCodeAsync_WhenDisabled_ThrowsInvalidOperationException()
    {
        var options = CreateOptions(enabled: false);
        _optionsMock.Setup(x => x.Value).Returns(options);
        _httpClientFactoryMock
            .Setup(x => x.CreateClient(It.IsAny<string>()))
            .Returns(CreateHttpClient());

        var sut = new ClaveUnicaService(_httpClientFactoryMock.Object, _optionsMock.Object,
            new MemoryCache(new MemoryCacheOptions()));

        var act = () => sut.ExchangeCodeAsync("some-code");

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*ClaveÚnica*");
    }

    [Fact]
    public async Task ExchangeCodeAsync_WithValidCode_ReturnsUserData()
    {
        // Arrange
        var code = "valid-auth-code";
        var idToken = "mock-id-token";
        var accessToken = "mock-access-token";
        var tokenResponseJson = $"{{\"access_token\":\"{accessToken}\",\"id_token\":\"{idToken}\",\"token_type\":\"Bearer\"}}";

        var options = CreateOptions();
        _optionsMock.Setup(x => x.Value).Returns(options);
        _httpClientFactoryMock
            .Setup(x => x.CreateClient(It.IsAny<string>()))
            .Returns(CreateHttpClient());

        // Mock the token endpoint
        _handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(tokenResponseJson)
            });

        // Create test user claims
        var claimsIdentity = new ClaimsIdentity(new[]
        {
            new Claim("RUT_UNICO", "12.345.678-9"),
            new Claim("name", "Juan Perez"),
            new Claim("email", "jperez@claveunica.cl"),
        }, "TestAuth");
        var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

        var sut = new TestClaveUnicaService(
            _httpClientFactoryMock.Object,
            _optionsMock.Object,
            new MemoryCache(new MemoryCacheOptions()),
            claimsPrincipal);

        // Act
        var result = await sut.ExchangeCodeAsync(code);

        // Assert
        result.Should().NotBeNull();
        result!.Rut.Should().Be("123456789"); // Normalized: dots and dash removed
        result.Nombre.Should().Be("Juan Perez");
        result.Email.Should().Be("jperez@claveunica.cl");
    }

    [Fact]
    public async Task ExchangeCodeAsync_WhenTokenEndpointFails_ReturnsNull()
    {
        var code = "invalid-code";

        var options = CreateOptions();
        _optionsMock.Setup(x => x.Value).Returns(options);
        _httpClientFactoryMock
            .Setup(x => x.CreateClient(It.IsAny<string>()))
            .Returns(CreateHttpClient());

        _handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.BadRequest));

        var sut = new ClaveUnicaService(_httpClientFactoryMock.Object, _optionsMock.Object,
            new MemoryCache(new MemoryCacheOptions()));

        var result = await sut.ExchangeCodeAsync(code);

        result.Should().BeNull();
    }

    [Fact]
    public async Task ExchangeCodeAsync_WhenValidationReturnsNull_ReturnsNull()
    {
        var code = "code-with-bad-validation";
        var idToken = "some-id-token";
        var tokenResponseJson = $"{{\"access_token\":\"x\",\"id_token\":\"{idToken}\",\"token_type\":\"Bearer\"}}";

        var options = CreateOptions();
        _optionsMock.Setup(x => x.Value).Returns(options);
        _httpClientFactoryMock
            .Setup(x => x.CreateClient(It.IsAny<string>()))
            .Returns(CreateHttpClient());

        _handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(tokenResponseJson)
            });

        var sut = new TestClaveUnicaService(
            _httpClientFactoryMock.Object,
            _optionsMock.Object,
            new MemoryCache(new MemoryCacheOptions()),
            null); // validation returns null

        var result = await sut.ExchangeCodeAsync(code);

        result.Should().BeNull();
    }

    [Fact]
    public async Task ExchangeCodeAsync_ShouldSendCorrectTokenRequest()
    {
        // Arrange
        var code = "test-auth-code";
        var idToken = "mock-id-token";
        var accessToken = "mock-access-token";
        var tokenResponseJson = $"{{\"access_token\":\"{accessToken}\",\"id_token\":\"{idToken}\",\"token_type\":\"Bearer\"}}";

        var options = CreateOptions();
        _optionsMock.Setup(x => x.Value).Returns(options);
        _httpClientFactoryMock
            .Setup(x => x.CreateClient(It.IsAny<string>()))
            .Returns(CreateHttpClient());

        string? capturedRequestBody = null;
        Uri? capturedRequestUri = null;
        _handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .Returns((HttpRequestMessage request, CancellationToken _) =>
            {
                capturedRequestUri = request.RequestUri;
                capturedRequestBody = request.Content?.ReadAsStringAsync().GetAwaiter().GetResult();
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(tokenResponseJson)
                });
            });

        var claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim("RUT_UNICO", "1-9"),
            new Claim("name", "Test"),
        }, "TestAuth"));

        var sut = new TestClaveUnicaService(
            _httpClientFactoryMock.Object,
            _optionsMock.Object,
            new MemoryCache(new MemoryCacheOptions()),
            claimsPrincipal);

        // Act
        await sut.ExchangeCodeAsync(code);

        // Assert
        capturedRequestUri.Should().NotBeNull();
        capturedRequestUri!.AbsoluteUri.Should().Be(options.TokenUrl);

        capturedRequestBody.Should().NotBeNull();
        capturedRequestBody.Should().Contain($"code={code}");
        capturedRequestBody.Should().Contain($"client_id={options.ClientId}");
        capturedRequestBody.Should().Contain($"client_secret={options.ClientSecret}");
        capturedRequestBody.Should().Contain("redirect_uri=https%3A%2F%2Flocalhost%2Fcallback");
        capturedRequestBody.Should().Contain("grant_type=authorization_code");
    }
}
