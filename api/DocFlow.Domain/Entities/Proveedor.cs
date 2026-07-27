using DocFlow.Domain.Enums;
using DocFlow.Domain.ValueObjects;

namespace DocFlow.Domain.Entities;

public class Proveedor
{
    public Guid Id { get; private set; }
    public Rut Rut { get; private set; } = null!;
    public string Nombre { get; private set; } = string.Empty;
    public string Giro { get; private set; } = string.Empty;
    public string Direccion { get; private set; } = string.Empty;
    public string Telefono { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Contacto { get; private set; } = string.Empty;
    public EstadoProveedor Estado { get; private set; }
    public DateTime CreadoEn { get; private set; }

    private Proveedor() { }

    /// <summary>
    /// Creates a new Proveedor with Estado=Activo and CreadoEn=UtcNow.
    /// </summary>
    public static Proveedor Crear(
        Guid id,
        Rut rut,
        string nombre,
        string giro,
        string? direccion = null,
        string? telefono = null,
        string? email = null,
        string? contacto = null)
    {
        return new Proveedor
        {
            Id = id,
            Rut = rut,
            Nombre = nombre,
            Giro = giro,
            Direccion = direccion ?? string.Empty,
            Telefono = telefono ?? string.Empty,
            Email = email ?? string.Empty,
            Contacto = contacto ?? string.Empty,
            Estado = EstadoProveedor.Activo,
            CreadoEn = DateTime.UtcNow,
        };
    }

    /// <summary>
    /// Activates the provider. Idempotent — calling on an active provider is a no-op.
    /// </summary>
    public void Activar()
    {
        if (Estado == EstadoProveedor.Activo)
            return;

        Estado = EstadoProveedor.Activo;
    }

    /// <summary>
    /// Deactivates the provider. Idempotent — calling on an inactive provider is a no-op.
    /// </summary>
    public void Desactivar()
    {
        if (Estado == EstadoProveedor.Inactivo)
            return;

        Estado = EstadoProveedor.Inactivo;
    }
}
