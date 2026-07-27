namespace DocFlow.Domain.Entities;

public class BitacoraExpediente
{
    public Guid Id { get; private set; }
    public Guid ExpedienteId { get; private set; }
    public DateTime Fecha { get; private set; }
    public Guid UsuarioId { get; private set; }
    public string Accion { get; private set; } = string.Empty;
    public string? Detalle { get; private set; }
    public string? EntidadAfectada { get; private set; }
    public Guid? EntidadId { get; private set; }
    public DateTime CreadoEn { get; private set; }

    // Navigation
    public Expediente? Expediente { get; private set; }
    public Usuario? Usuario { get; private set; }

    private BitacoraExpediente() { }

    public static BitacoraExpediente Crear(
        Guid expedienteId,
        Guid usuarioId,
        string accion,
        string? detalle = null,
        string? entidadAfectada = null,
        Guid? entidadId = null,
        DateTime? refTime = null)
    {
        var now = refTime ?? DateTime.UtcNow;
        return new BitacoraExpediente
        {
            Id = Guid.NewGuid(),
            ExpedienteId = expedienteId,
            Fecha = now,
            UsuarioId = usuarioId,
            Accion = accion,
            Detalle = detalle,
            EntidadAfectada = entidadAfectada,
            EntidadId = entidadId,
            CreadoEn = now,
        };
    }
}
