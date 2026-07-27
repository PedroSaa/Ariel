namespace DocFlow.Domain.Entities;

public class Hito
{
    public Guid Id { get; private set; }
    public Guid ExpedienteId { get; private set; }
    public string Titulo { get; private set; } = string.Empty;
    public string? Descripcion { get; private set; }
    public DateTime Fecha { get; private set; }
    public string Tipo { get; private set; } = "General";
    public int Orden { get; private set; }
    public bool Completado { get; private set; }
    public Guid? ParentHitoId { get; private set; }
    public DateTime CreadoEn { get; private set; }
    public DateTime ActualizadoEn { get; private set; }

    // Navigation
    public Expediente? Expediente { get; private set; }
    public Hito? ParentHito { get; private set; }
    public ICollection<Hito> HitosHijos { get; private set; } = new List<Hito>();

    private Hito() { }

    public static Hito Crear(
        Guid expedienteId,
        string titulo,
        string tipo,
        int orden,
        string? descripcion = null,
        DateTime? fecha = null,
        Guid? parentHitoId = null,
        DateTime? refTime = null)
    {
        var now = refTime ?? DateTime.UtcNow;
        return new Hito
        {
            Id = Guid.NewGuid(),
            ExpedienteId = expedienteId,
            Titulo = titulo,
            Tipo = tipo,
            Orden = orden,
            Descripcion = descripcion,
            Fecha = fecha ?? now,
            ParentHitoId = parentHitoId,
            Completado = false,
            CreadoEn = now,
            ActualizadoEn = now,
        };
    }

    public void MarcarPendiente()
    {
        if (!Completado)
            throw new InvalidOperationException("El hito ya está pendiente.");

        Completado = false;
        ActualizadoEn = DateTime.UtcNow;
    }
}
