namespace DocFlow.Domain.ValueObjects;

public class SolicitudOirsHistorialEntry
{
    public Guid Id { get; private set; }
    public string Accion { get; private set; } = string.Empty;
    public string? EstadoAnterior { get; private set; }
    public string EstadoNuevo { get; private set; } = string.Empty;
    public Guid UsuarioId { get; private set; }
    public DateTime OcurridoEn { get; private set; }
    public string? Detalle { get; private set; }

    private SolicitudOirsHistorialEntry() { }

    internal static SolicitudOirsHistorialEntry Crear(
        string accion,
        string? estadoAnterior,
        string estadoNuevo,
        Guid usuarioId,
        DateTime ocurridoEn,
        string? detalle = null)
        => new()
        {
            Id = Guid.NewGuid(),
            Accion = accion,
            EstadoAnterior = estadoAnterior,
            EstadoNuevo = estadoNuevo,
            UsuarioId = usuarioId,
            OcurridoEn = ocurridoEn,
            Detalle = detalle,
        };
}
