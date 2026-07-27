namespace DocFlow.Domain.Entities;

public class SePersonal
{
    public string Usucod { get; private set; } = string.Empty;
    public string Nombres { get; private set; } = string.Empty;
    public string ApellidoPaterno { get; private set; } = string.Empty;
    public string ApellidoMaterno { get; private set; } = string.Empty;
    public string? Rut { get; private set; }
    public string Correo { get; private set; } = string.Empty;
    public string? Telefono { get; private set; }
    public string? Direccion { get; private set; }
    public bool Estado { get; private set; }
    public DateTime CreadoEn { get; private set; }
    public DateTime ActualizadoEn { get; private set; }

    public SeUsuari? Cuenta { get; private set; }

    private SePersonal() { }

    public static SePersonal Crear(
        string usucod,
        string nombres,
        string apellidoPaterno = "",
        string apellidoMaterno = "",
        string? rut = null,
        string correo = "",
        string? telefono = null,
        string? direccion = null,
        bool estado = true)
    {
        if (string.IsNullOrWhiteSpace(usucod))
            throw new ArgumentException("El código de usuario es obligatorio.", nameof(usucod));

        if (string.IsNullOrWhiteSpace(nombres))
            throw new ArgumentException("Los nombres son obligatorios.", nameof(nombres));

        if (string.IsNullOrWhiteSpace(correo))
            throw new ArgumentException("El correo es obligatorio.", nameof(correo));

        var now = DateTime.UtcNow;

        return new SePersonal
        {
            Usucod = usucod.Trim(),
            Nombres = nombres.Trim(),
            ApellidoPaterno = NormalizeOptional(apellidoPaterno),
            ApellidoMaterno = NormalizeOptional(apellidoMaterno),
            Rut = TrimToNull(rut),
            Correo = correo.Trim(),
            Telefono = TrimToNull(telefono),
            Direccion = TrimToNull(direccion),
            Estado = estado,
            CreadoEn = now,
            ActualizadoEn = now,
        };
    }

    public void Actualizar(
        string nombres,
        string? apellidoPaterno = null,
        string? apellidoMaterno = null,
        string? rut = null,
        string? correo = null,
        string? telefono = null,
        string? direccion = null)
    {
        if (string.IsNullOrWhiteSpace(nombres))
            throw new ArgumentException("Los nombres son obligatorios.", nameof(nombres));

        Nombres = nombres.Trim();
        if (apellidoPaterno is not null)
            ApellidoPaterno = NormalizeOptional(apellidoPaterno);
        if (apellidoMaterno is not null)
            ApellidoMaterno = NormalizeOptional(apellidoMaterno);
        if (rut is not null)
            Rut = TrimToNull(rut);
        if (correo is not null && !string.IsNullOrWhiteSpace(correo))
            Correo = correo.Trim();
        if (telefono is not null)
            Telefono = TrimToNull(telefono);
        if (direccion is not null)
            Direccion = TrimToNull(direccion);
        ActualizadoEn = DateTime.UtcNow;
    }

    public void Activar()
    {
        Estado = true;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void Desactivar()
    {
        Estado = false;
        ActualizadoEn = DateTime.UtcNow;
    }

    private static string? TrimToNull(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string NormalizeOptional(string? value)
        => string.IsNullOrWhiteSpace(value) ? string.Empty : value.Trim();
}
