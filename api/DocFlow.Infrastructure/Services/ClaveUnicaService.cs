using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;
using System.Text.Json;
using DocFlow.Application.Integraciones;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace DocFlow.Infrastructure.Services;

public class ClaveUnicaService : IClaveUnicaService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ClaveUnicaOptions _options;
    private readonly IMemoryCache _cache;

    private const string StatePrefix = "claveunica-state:";

    public ClaveUnicaService(
        IHttpClientFactory httpClientFactory,
        IOptions<ClaveUnicaOptions> options,
        IMemoryCache cache)
    {
        _httpClientFactory = httpClientFactory;
        _options = options.Value;
        _cache = cache;
    }

    public bool IsConfigured =>
        _options.Enabled &&
        !string.IsNullOrWhiteSpace(_options.AuthorizationUrl) &&
        !string.IsNullOrWhiteSpace(_options.ClientId) &&
        !string.IsNullOrWhiteSpace(_options.RedirectUri);

    public ClaveUnicaStartResult CreateStart(string? returnUrl)
    {
        if (!IsConfigured)
        {
            return new ClaveUnicaStartResult(false, "ClaveÚnica todavía no está configurada.");
        }

        var normalizedReturnUrl = NormalizeReturnUrl(returnUrl);
        var state = CreateState();
        _cache.Set(StatePrefix + state, normalizedReturnUrl, TimeSpan.FromMinutes(10));

        var redirectUrl = AppendQueryParameters(_options.AuthorizationUrl, new Dictionary<string, string?>
        {
            ["client_id"] = _options.ClientId,
            ["response_type"] = "code",
            ["redirect_uri"] = _options.RedirectUri,
            ["state"] = state,
        });

        return new ClaveUnicaStartResult(true, "Redirigiendo a ClaveÚnica.", redirectUrl);
    }

    public ClaveUnicaCallbackResult CompleteCallback(string? code, string? state)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return new ClaveUnicaCallbackResult(false, "El código de autorización es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(state))
        {
            return new ClaveUnicaCallbackResult(false, "El estado de la sesión es obligatorio.");
        }

        if (!_cache.TryGetValue<string>(StatePrefix + state, out var returnUrl) || string.IsNullOrWhiteSpace(returnUrl))
        {
            return new ClaveUnicaCallbackResult(false, "El estado recibido es inválido o expiró.");
        }

        _cache.Remove(StatePrefix + state);
        return new ClaveUnicaCallbackResult(true, "Autenticación completada.", returnUrl);
    }

    public async Task<ClaveUnicaUserResult?> ExchangeCodeAsync(string code)
    {
        if (!_options.Enabled)
            throw new InvalidOperationException("ClaveÚnica no está habilitada.");

        if (string.IsNullOrWhiteSpace(code))
            return null;

        try
        {
            // Step 1: Exchange authorization code for tokens
            var tokenData = await ExchangeCodeForTokensAsync(code);
            if (tokenData is null || string.IsNullOrWhiteSpace(tokenData.IdToken))
                return null;

            // Step 2: Validate ID token via JWKS and extract claims
            var principal = await ValidateIdTokenAsync(tokenData.IdToken);
            if (principal is null)
                return null;

            // Step 3: Extract user claims
            var rut = principal.FindFirst("RUT_UNICO")?.Value;
            var nombre = principal.FindFirst("name")?.Value;
            var email = principal.FindFirst("email")?.Value;
            var sub = principal.FindFirst("sub")?.Value;

            if (string.IsNullOrWhiteSpace(rut) || string.IsNullOrWhiteSpace(nombre))
                return null;

            // Normalize RUT: remove dots and dash
            var rutNormalized = rut
                .Replace(".", "")
                .Replace("-", "")
                .ToUpperInvariant();

            return new ClaveUnicaUserResult(rutNormalized, nombre, email, sub);
        }
        catch
        {
            return null;
        }
    }

    private async Task<TokenResponseData?> ExchangeCodeForTokensAsync(string code)
    {
        var httpClient = _httpClientFactory.CreateClient();

        var parameters = new Dictionary<string, string>
        {
            ["grant_type"] = "authorization_code",
            ["code"] = code,
            ["client_id"] = _options.ClientId,
            ["client_secret"] = _options.ClientSecret,
            ["redirect_uri"] = _options.RedirectUri,
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, _options.TokenUrl)
        {
            Content = new FormUrlEncodedContent(parameters)
        };
        var response = await httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
            return null;

        var json = await response.Content.ReadAsStringAsync();
        var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        var idToken = root.TryGetProperty("id_token", out var idTokenProp) ? idTokenProp.GetString() : null;
        var accessToken = root.TryGetProperty("access_token", out var accessTokenProp) ? accessTokenProp.GetString() : null;

        return new TokenResponseData(idToken, accessToken);
    }

    protected virtual async Task<System.Security.Claims.ClaimsPrincipal?> ValidateIdTokenAsync(string idToken)
    {
        var httpClient = _httpClientFactory.CreateClient();
        var jwksJson = await httpClient.GetStringAsync(_options.JwksUrl);
        var jwks = new JsonWebKeySet(jwksJson);

        var validationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKeys = jwks.Keys,
            ValidateIssuer = true,
            ValidIssuer = _options.Issuer,
            ValidateAudience = true,
            ValidAudience = _options.ClientId,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(2),
        };

        try
        {
            var handler = new JwtSecurityTokenHandler();
            var principal = handler.ValidateToken(idToken, validationParameters, out _);
            return principal;
        }
        catch
        {
            return null;
        }
    }

    private static string NormalizeReturnUrl(string? returnUrl)
    {
        if (string.IsNullOrWhiteSpace(returnUrl))
        {
            return "/portal";
        }

        if (!returnUrl.StartsWith('/'))
        {
            return "/portal";
        }

        return returnUrl;
    }

    private static string CreateState()
    {
        var buffer = RandomNumberGenerator.GetBytes(16);
        return Convert.ToBase64String(buffer)
            .Replace('+', '-')
            .Replace('/', '_')
            .TrimEnd('=');
    }

    private static string AppendQueryParameters(string baseUrl, IReadOnlyDictionary<string, string?> values)
    {
        var query = string.Join(
            "&",
            values.Where(pair => !string.IsNullOrWhiteSpace(pair.Value))
                .Select(pair => $"{Uri.EscapeDataString(pair.Key)}={Uri.EscapeDataString(pair.Value!)}"));

        if (string.IsNullOrWhiteSpace(query))
        {
            return baseUrl;
        }

        return baseUrl.Contains('?') ? $"{baseUrl}&{query}" : $"{baseUrl}?{query}";
    }

    private sealed record TokenResponseData(string? IdToken, string? AccessToken);
}
