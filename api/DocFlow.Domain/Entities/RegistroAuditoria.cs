namespace DocFlow.Domain.Entities;

public class RegistroAuditoria
{
    public Guid Id { get; private set; }
    public Guid UsuarioId { get; private set; }
    public string Accion { get; private set; } = string.Empty;
    public string Entidad { get; private set; } = string.Empty;
    public string EntidadId { get; private set; } = string.Empty;
    public string Detalle { get; private set; } = string.Empty;
    public string? DireccionIp { get; private set; }
    public string? UserAgent { get; private set; }
    public DateTime CreadoEn { get; private set; }

    private RegistroAuditoria() { }

    public static RegistroAuditoria Crear(Guid usuarioId, string accion, string entidad, string entidadId, string detalle)
    {
        return new RegistroAuditoria
        {
            Id = Guid.NewGuid(),
            UsuarioId = usuarioId,
            Accion = accion,
            Entidad = entidad,
            EntidadId = entidadId,
            Detalle = detalle,
            CreadoEn = DateTime.UtcNow
        };
    }

    public static RegistroAuditoria Crear(Guid usuarioId, string accion, string entidad, string entidadId, string detalle, string? direccionIp, string? userAgent)
    {
        var r = Crear(usuarioId, accion, entidad, entidadId, detalle);
        r.DireccionIp = direccionIp;
        r.UserAgent = userAgent;
        return r;
    }
}
