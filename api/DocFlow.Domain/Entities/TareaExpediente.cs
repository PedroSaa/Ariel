namespace DocFlow.Domain.Entities;

public class TareaExpediente
{
    public Guid Id { get; private set; }
    public Guid ExpedienteId { get; private set; }
    public string Descripcion { get; private set; } = string.Empty;
    public Guid? AsignadoAId { get; private set; }
    public DateTime? FechaVencimiento { get; private set; }
    public bool Completada { get; private set; }
    public DateTime? FechaCompletado { get; private set; }
    public Guid? CompletadoPorId { get; private set; }
    public DateTime CreadoEn { get; private set; }
    public DateTime ActualizadoEn { get; private set; }

    // Navigation
    public Expediente? Expediente { get; private set; }
    public Usuario? AsignadoA { get; private set; }
    public Usuario? CompletadoPor { get; private set; }

    private TareaExpediente() { }

    public static TareaExpediente Crear(
        Guid expedienteId,
        string descripcion,
        Guid? asignadoAId = null,
        DateTime? fechaVencimiento = null,
        DateTime? refTime = null)
    {
        var now = refTime ?? DateTime.UtcNow;
        return new TareaExpediente
        {
            Id = Guid.NewGuid(),
            ExpedienteId = expedienteId,
            Descripcion = descripcion,
            AsignadoAId = asignadoAId,
            FechaVencimiento = fechaVencimiento,
            Completada = false,
            CreadoEn = now,
            ActualizadoEn = now,
        };
    }

    public void Completar(Guid usuarioId)
    {
        if (Completada)
            throw new InvalidOperationException("La tarea ya está completada.");

        Completada = true;
        FechaCompletado = DateTime.UtcNow;
        CompletadoPorId = usuarioId;
        ActualizadoEn = DateTime.UtcNow;
    }
}
