namespace DocFlow.Application.Common;

/// <summary>
/// Security key data type for range validation.
/// </summary>
public enum SecurityKeyType { Int, Bool }

/// <summary>
/// Definition of a single security key including its type, bounds, and default value.
/// </summary>
public sealed record SecurityKeyDef(
    SecurityKeyType Type,
    int? MinValue,
    int? MaxValue,
    string DefaultValue);

/// <summary>
/// Single source of truth for all security policy keys.
/// Shared between SecurityPolicyService (Infrastructure) and
/// UpsertConfiguracionCommandValidator (Application).
/// </summary>
public static class SecurityKeyDefinitions
{
    public static readonly Dictionary<string, SecurityKeyDef> Keys = new(StringComparer.OrdinalIgnoreCase)
    {
        ["LockoutMaxIntentos"]     = new(SecurityKeyType.Int,  1,    10,   "5"),
        ["LockoutDuracionMinutos"] = new(SecurityKeyType.Int,  1,    1440, "30"),
        ["JwtExpirationMinutos"]   = new(SecurityKeyType.Int,  15,   1440, "480"),
        ["TotpWindowSegundos"]     = new(SecurityKeyType.Int,  90,   300,  "90"),
        ["PasswordMinLength"]      = new(SecurityKeyType.Int,  8,    32,   "8"),
        ["PasswordRequireUpper"]   = new(SecurityKeyType.Bool, null, null, "true"),
        ["PasswordRequireSpecial"] = new(SecurityKeyType.Bool, null, null, "true"),
        ["RequireMfaAdministradores"] = new(SecurityKeyType.Bool, null, null, "false"),
        ["RequireMfaOtrosUsuarios"] = new(SecurityKeyType.Bool, null, null, "false"),
    };

    public static bool IsSecurityKey(string clave)
        => Keys.ContainsKey(clave);
}
