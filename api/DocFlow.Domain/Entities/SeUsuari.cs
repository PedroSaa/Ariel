namespace DocFlow.Domain.Entities;

public class SeUsuari
{
    public Guid UsuarioId { get; private set; }
    public Guid Id => UsuarioId;
    public string Usucod { get; private set; } = string.Empty;
    public Guid? RolId { get; private set; }
    public Guid? DepartamentoId { get; private set; }
    public string PasswordHash { get; private set; } = string.Empty;
    public string? RefreshTokenHash { get; private set; }
    public DateTime? RefreshTokenExpiry { get; private set; }
    public int AuthSessionVersion { get; private set; }
    public bool MfaEnabled { get; private set; }
    public string? MfaSecretKey { get; private set; }
    public string? ClaveUnicaId { get; private set; }
    public bool EstadoCuenta { get; private set; }
    public int IntentosFallidos { get; private set; }
    public DateTime? BloqueadoHasta { get; private set; }
    public DateTime? UltimoAcceso { get; private set; }
    public DateTime CreadoEn { get; private set; }
    public DateTime ActualizadoEn { get; private set; }

    public SePersonal? Personal { get; private set; }
    public Rol? Rol { get; private set; }
    public Departamento? Departamento { get; private set; }
    public string NombreCompleto => Personal is null
        ? string.Empty
        : string.Join(' ', new[] { Personal.Nombres, Personal.ApellidoPaterno, Personal.ApellidoMaterno }
            .Where(value => !string.IsNullOrWhiteSpace(value)));
    public string Email => Personal?.Correo ?? string.Empty;
    public string? Rut => Personal?.Rut;
    public bool Activo => EstadoCuenta && (Personal?.Estado ?? false);
    public string RolNombre => Rol?.Nombre ?? string.Empty;
    public string DepartamentoNombre => Departamento?.Nombre ?? string.Empty;

    private SeUsuari() { }

    public static SeUsuari Crear(
        Guid usuarioId,
        string usucod,
        string passwordHash,
        Guid? rolId = null,
        Guid? departamentoId = null,
        string? refreshTokenHash = null,
        DateTime? refreshTokenExpiry = null,
        bool estadoCuenta = true,
        string? mfaSecretKey = null,
        string? claveUnicaId = null)
    {
        if (usuarioId == Guid.Empty)
            throw new ArgumentException("El identificador del usuario es obligatorio.", nameof(usuarioId));

        if (string.IsNullOrWhiteSpace(usucod))
            throw new ArgumentException("El código de usuario es obligatorio.", nameof(usucod));

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("El hash de contraseña es obligatorio.", nameof(passwordHash));

        var now = DateTime.UtcNow;

        return new SeUsuari
        {
            UsuarioId = usuarioId,
            Usucod = usucod.Trim(),
            RolId = rolId,
            DepartamentoId = departamentoId,
            PasswordHash = passwordHash,
            RefreshTokenHash = TrimToNull(refreshTokenHash),
            RefreshTokenExpiry = refreshTokenExpiry,
            AuthSessionVersion = 0,
            MfaEnabled = false,
            MfaSecretKey = TrimToNull(mfaSecretKey),
            ClaveUnicaId = TrimToNull(claveUnicaId),
            EstadoCuenta = estadoCuenta,
            IntentosFallidos = 0,
            CreadoEn = now,
            ActualizadoEn = now,
        };
    }

    public void ActualizarAcceso(Guid? rolId = null, Guid? departamentoId = null, bool? estadoCuenta = null)
    {
        RolId = rolId;
        DepartamentoId = departamentoId;

        if (estadoCuenta.HasValue)
            EstadoCuenta = estadoCuenta.Value;

        ActualizadoEn = DateTime.UtcNow;
    }

    public void ActualizarCredenciales(
        string passwordHash,
        string? refreshTokenHash = null,
        DateTime? refreshTokenExpiry = null)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("El hash de contraseña es obligatorio.", nameof(passwordHash));

        PasswordHash = passwordHash;
        RefreshTokenHash = TrimToNull(refreshTokenHash);
        RefreshTokenExpiry = refreshTokenExpiry;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void SetPassword(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("El hash de contraseña es obligatorio.", nameof(passwordHash));

        PasswordHash = passwordHash;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void SetRefreshToken(string token, DateTime expiry)
    {
        RefreshTokenHash = ComputeTokenHash(token);
        RefreshTokenExpiry = expiry;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void ClearRefreshToken()
    {
        RefreshTokenHash = null;
        RefreshTokenExpiry = null;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void RegistrarAcceso()
    {
        UltimoAcceso = DateTime.UtcNow;
        IntentosFallidos = 0;
        BloqueadoHasta = null;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void RegistrarIntentoFallido(int maxIntentos = 5, int minutosBloqueo = 30)
    {
        if (maxIntentos <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxIntentos));

        if (minutosBloqueo <= 0)
            throw new ArgumentOutOfRangeException(nameof(minutosBloqueo));

        IntentosFallidos++;
        if (IntentosFallidos >= maxIntentos)
            BloqueadoHasta = DateTime.UtcNow.AddMinutes(minutosBloqueo);

        ActualizadoEn = DateTime.UtcNow;
    }

    public void Desbloquear()
    {
        IntentosFallidos = 0;
        BloqueadoHasta = null;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void EstablecerClaveUnicaId(string? claveUnicaId)
    {
        ClaveUnicaId = TrimToNull(claveUnicaId);
        ActualizadoEn = DateTime.UtcNow;
    }

    public void EstablecerMfa(string? mfaSecretKey)
    {
        MfaEnabled = !string.IsNullOrWhiteSpace(mfaSecretKey);
        MfaSecretKey = TrimToNull(mfaSecretKey);
        ActualizadoEn = DateTime.UtcNow;
    }

    public void RevokeAuthSessions()
    {
        AuthSessionVersion++;
        RefreshTokenHash = null;
        RefreshTokenExpiry = null;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void Activar()
    {
        EstadoCuenta = true;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void Desactivar()
    {
        EstadoCuenta = false;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void Bloquear(int lockoutDurationMinutes = 30)
    {
        if (lockoutDurationMinutes <= 0)
            throw new ArgumentOutOfRangeException(nameof(lockoutDurationMinutes));

        BloqueadoHasta = DateTime.UtcNow.AddMinutes(lockoutDurationMinutes);
        ActualizadoEn = DateTime.UtcNow;
    }

    public void VincularPersonal(SePersonal personal)
    {
        Personal = personal ?? throw new ArgumentNullException(nameof(personal));
    }

    public bool EstaBloqueado()
        => BloqueadoHasta.HasValue && BloqueadoHasta.Value > DateTime.UtcNow;

    private static string? TrimToNull(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    public static string ComputeTokenHash(string rawData)
    {
        var bytes = System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(rawData));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
