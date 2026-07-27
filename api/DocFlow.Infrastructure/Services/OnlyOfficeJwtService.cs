using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using DocFlow.Domain.Interfaces;
using Microsoft.Extensions.Configuration;

namespace DocFlow.Infrastructure.Services;

public class OnlyOfficeJwtService : IOnlyOfficeJwtService
{
    private readonly byte[] _secretKey;

    public OnlyOfficeJwtService(IConfiguration configuration)
    {
        var secret = configuration.GetValue<string>("OnlyOffice:Secret")
                     ?? throw new InvalidOperationException(
                         "OnlyOffice:Secret no está configurado en appsettings.json.");

        _secretKey = Encoding.UTF8.GetBytes(secret);
    }

    public string CreateToken(Dictionary<string, object> payload)
    {
        // OnlyOffice uses a simplified JWT: HS256, standard header
        var header = new Dictionary<string, object>
        {
            ["alg"] = "HS256",
            ["typ"] = "JWT"
        };

        // Inyectar claims de tiempo si no vienen en el payload
        if (!payload.ContainsKey("iat"))
            payload["iat"] = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        if (!payload.ContainsKey("exp"))
            payload["exp"] = DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds();

        var headerJson = JsonSerializer.Serialize(header);
        var payloadJson = JsonSerializer.Serialize(payload);

        var headerBase64 = Base64UrlEncode(Encoding.UTF8.GetBytes(headerJson));
        var payloadBase64 = Base64UrlEncode(Encoding.UTF8.GetBytes(payloadJson));

        var signingInput = $"{headerBase64}.{payloadBase64}";
        var signature = ComputeSignature(signingInput);

        return $"{signingInput}.{signature}";
    }

    public bool ValidateToken(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
            return false;

        var parts = token.Split('.');
        if (parts.Length != 3)
            return false;

        var signingInput = $"{parts[0]}.{parts[1]}";
        var expectedSignature = ComputeSignature(signingInput);

        // Comparación en tiempo constante para evitar timing attacks
        var providedSignatureBytes = DecodeBase64Url(parts[2]);
        var expectedSignatureBytes = DecodeBase64Url(expectedSignature);

        if (providedSignatureBytes.Length != expectedSignatureBytes.Length)
            return false;

        return CryptographicOperations.FixedTimeEquals(
            providedSignatureBytes,
            expectedSignatureBytes);
    }

    public DateTimeOffset? GetTokenExpiry(string token)
    {
        try
        {
            var parts = token.Split('.');
            if (parts.Length != 3) return null;

            var payloadJson = Encoding.UTF8.GetString(DecodeBase64Url(parts[1]));
            using var doc = JsonDocument.Parse(payloadJson);

            if (doc.RootElement.TryGetProperty("exp", out var expEl))
            {
                return DateTimeOffset.FromUnixTimeSeconds(expEl.GetInt64());
            }
        }
        catch
        {
            // Si no se puede decodificar, retornar null
        }

        return null;
    }

    public bool IsTokenExpired(string token)
    {
        var expiry = GetTokenExpiry(token);
        return expiry is null || expiry.Value < DateTimeOffset.UtcNow;
    }

    private string ComputeSignature(string signingInput)
    {
        using var hmac = new HMACSHA256(_secretKey);
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(signingInput));
        return Base64UrlEncode(hash);
    }

    private static string Base64UrlEncode(byte[] data)
    {
        return Convert.ToBase64String(data)
            .Replace('+', '-')
            .Replace('/', '_')
            .TrimEnd('=');
    }

    private static byte[] DecodeBase64Url(string base64Url)
    {
        var base64 = base64Url
            .Replace('-', '+')
            .Replace('_', '/');

        // Reconstruir padding
        switch (base64.Length % 4)
        {
            case 2: base64 += "=="; break;
            case 3: base64 += "="; break;
        }

        return Convert.FromBase64String(base64);
    }
}
