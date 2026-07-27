namespace DocFlow.Domain.Entities;

public class Movimiento
{
    public Guid Id { get; private set; }
    public Guid DocumentoId { get; private set; }
    public Guid UsuarioId { get; private set; }
    public string Accion { get; private set; } = string.Empty;
    public string? Observacion { get; private set; }
    public Guid? DestinatarioId { get; private set; }
    public DateTime FechaMovimiento { get; private set; }

    public Documento Documento { get; private set; } = null!;

    private Movimiento() { }

    public static Movimiento Crear(
        Guid documentoId,
        Guid usuarioId,
        string accion,
        string? observacion = null,
        Guid? destinatarioId = null)
    {
        return new Movimiento
        {
            Id = Guid.NewGuid(),
            DocumentoId = documentoId,
            UsuarioId = usuarioId,
            Accion = accion,
            Observacion = observacion,
            DestinatarioId = destinatarioId,
            FechaMovimiento = DateTime.UtcNow,
        };
    }
}
