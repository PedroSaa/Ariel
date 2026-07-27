using System.Security.Cryptography;
using System.Text;
using DocFlow.Domain.Enums;

namespace DocFlow.Domain.Entities;

public class Usuario
{
    private static readonly IReadOnlyDictionary<RolUsuario, Guid> LegacyRoleIds = new Dictionary<RolUsuario, Guid>
    {
        [RolUsuario.Administrador] = Guid.Parse("30000000-0000-0000-0000-000000000001"),
        [RolUsuario.Usuario] = Guid.Parse("30000000-0000-0000-0000-000000000002"),
        [RolUsuario.Operador] = Guid.Parse("30000000-0000-0000-0000-000000000003"),
        [RolUsuario.MinistroDeFe] = Guid.Parse("30000000-0000-0000-0000-000000000004"),
        [RolUsuario.Receptor] = Guid.Parse("30000000-0000-0000-0000-000000000005"),
        [RolUsuario.Firmante] = Guid.Parse("30000000-0000-0000-0000-000000000006"),
        [RolUsuario.RRHH] = Guid.Parse("30000000-0000-0000-0000-000000000007"),
        [RolUsuario.Jefatura] = Guid.Parse("30000000-0000-0000-0000-000000000008"),
    };

    public Guid Id { get; private set; }
    public string NombreCompleto { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public Guid? DepartamentoId { get; private set; }
    public Guid? RolId { get; private set; }
    public bool Activo { get; private set; }
    public string PasswordHash { get; private set; } = string.Empty;
    public string? RefreshTokenHash { get; private set; }
    public DateTime? RefreshTokenExpiry { get; private set; }
    public int AuthSessionVersion { get; private set; }
    public DateTime CreadoEn { get; private set; }
    public DateTime ActualizadoEn { get; private set; }

    // Security & lockout fields
    public string? Rut { get; private set; }
    public int FailedLoginAttempts { get; private set; }
    public DateTime? LockedUntil { get; private set; }
    public DateTime? LastLogin { get; private set; }
    public bool MfaEnabled { get; private set; }
    public string? MfaSecretKey { get; private set; }

    // ClaveÚnica OIDC subject identifier
    public string? ClaveUnicaId { get; private set; }

    public Departamento? Departamento { get; private set; }
    public Rol? RolEntity { get; private set; }

    public RolUsuario Rol => InferLegacyRol();

    private Usuario() { }

    public void SetPassword(string passwordHash) => PasswordHash = passwordHash;

    public void SetRefreshToken(string token, DateTime expiry)
    {
        RefreshTokenHash = ComputeSha256Hash(token);
        RefreshTokenExpiry = expiry;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void ClearRefreshToken()
    {
        RefreshTokenHash = null;
        RefreshTokenExpiry = null;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void RevokeAuthSessions()
    {
        AuthSessionVersion++;
        ClearRefreshToken();
    }

    public void ActualizarPerfil(string? nombreCompleto, string? email)
    {
        if (!string.IsNullOrWhiteSpace(nombreCompleto))
            NombreCompleto = nombreCompleto;

        if (!string.IsNullOrWhiteSpace(email))
            Email = email;

        ActualizadoEn = DateTime.UtcNow;
    }

    public void Actualizar(string nombreCompleto, Guid? departamentoId, string? email = null, string? rut = null, Guid? rolId = null)
    {
        NombreCompleto = nombreCompleto;
        DepartamentoId = departamentoId;
        RolId = rolId;

        if (!string.IsNullOrWhiteSpace(email))
            Email = email;

        if (rut is not null)
            Rut = rut;

        ActualizadoEn = DateTime.UtcNow;
    }

    public void Activar()
    {
        Activo = true;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void Desactivar()
    {
        Activo = false;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void IncrementFailedLogin()
    {
        FailedLoginAttempts++;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void ResetFailedLogin()
    {
        FailedLoginAttempts = 0;
        LockedUntil = null;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void Bloquear(int lockoutDurationMinutes = 30)
    {
        LockedUntil = DateTime.UtcNow.AddMinutes(lockoutDurationMinutes);
        ActualizadoEn = DateTime.UtcNow;
    }

    public void SetLastLogin()
    {
        LastLogin = DateTime.UtcNow;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void SetRut(string? rut)
    {
        Rut = rut;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void SetClaveUnicaId(string? claveUnicaId)
    {
        ClaveUnicaId = claveUnicaId;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void SetMfaSecretKey(string secretKey)
    {
        MfaSecretKey = secretKey;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void ConfirmMfa()
    {
        MfaEnabled = true;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void DisableMfa()
    {
        MfaEnabled = false;
        MfaSecretKey = null;
        ActualizadoEn = DateTime.UtcNow;
    }

    public bool EstaBloqueado()
    {
        return LockedUntil.HasValue && LockedUntil.Value > DateTime.UtcNow;
    }

    public static Usuario Crear(Guid id, string nombreCompleto, string email, Guid? departamentoId = null, string passwordHash = "", Guid? rolId = null)
    {
        return new Usuario
        {
            Id = id,
            NombreCompleto = nombreCompleto,
            Email = email,
            DepartamentoId = departamentoId,
            RolId = rolId,
            Activo = true,
            PasswordHash = passwordHash,
            AuthSessionVersion = 0,
            CreadoEn = DateTime.UtcNow,
            ActualizadoEn = DateTime.UtcNow,
        };
    }

    public static Usuario Crear(Guid id, string nombreCompleto, string email, RolUsuario rol, Guid? departamentoId = null, string passwordHash = "", Guid? rolId = null)
    {
        var resolvedRolId = rolId ?? LegacyRoleIds[rol];
        return Crear(id, nombreCompleto, email, departamentoId, passwordHash, resolvedRolId);
    }

    public static string ComputeTokenHash(string rawData)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(rawData));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    private static string ComputeSha256Hash(string rawData) => ComputeTokenHash(rawData);

    private RolUsuario InferLegacyRol()
    {
        if (RolEntity is not null && Enum.TryParse<RolUsuario>(RolEntity.Nombre, ignoreCase: true, out var parsedByName))
            return parsedByName;

        if (RolId.HasValue)
        {
            var match = LegacyRoleIds.FirstOrDefault(kvp => kvp.Value == RolId.Value);
            if (!match.Equals(default(KeyValuePair<RolUsuario, Guid>)))
                return match.Key;
        }

        return RolUsuario.Usuario;
    }

}
