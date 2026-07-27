namespace DocFlow.Domain.Entities;

public class Tarea
{
    public Guid Id { get; private set; }
    public Guid DocumentoId { get; private set; }
    public string Descripcion { get; private set; } = string.Empty;
    public Guid? AsignadoAId { get; private set; }
    public Guid MandanteId { get; private set; }
    public string? Observacion { get; private set; }
    public string? Respuesta { get; private set; }
    public DateTime? FechaRespuesta { get; private set; }
    public DateTime? FechaCumplimiento { get; private set; }
    public bool Completada { get; private set; }
    public bool Anulada { get; private set; }
    public DateTime CreadoEn { get; private set; }
    public DateTime ActualizadoEn { get; private set; }

    public Documento Documento { get; private set; } = null!;
    public Usuario? AsignadoA { get; private set; }
    public Usuario? Mandante { get; private set; }
    public ICollection<TareaRespuesta> Respuestas { get; private set; } = [];

    private Tarea() { }

    public static Tarea Crear(
        Guid documentoId,
        string descripcion,
        Guid mandanteId,
        Guid? asignadoAId = null,
        string? observacion = null,
        DateTime? fechaRespuesta = null,
        DateTime? fechaCumplimiento = null)
    {
        var tarea = new Tarea
        {
            Id = Guid.NewGuid(),
            DocumentoId = documentoId,
            Descripcion = descripcion,
            MandanteId = mandanteId,
            AsignadoAId = asignadoAId,
            Observacion = observacion,
            FechaRespuesta = NormalizeUtcOrNow(fechaRespuesta),
            FechaCumplimiento = NormalizeUtcOrNow(fechaCumplimiento),
            Completada = false,
            Anulada = false,
            CreadoEn = DateTime.UtcNow,
            ActualizadoEn = DateTime.UtcNow,
        };
        return tarea;
    }

    public void Actualizar(
        Guid usuarioId,
        string descripcion,
        Guid? asignadoAId,
        string? observacion,
        DateTime? fechaRespuesta,
        DateTime? fechaCumplimiento)
    {
        EnsureActive();

        if (MandanteId != usuarioId)
            throw new UnauthorizedAccessException("Solo el autor de la tarea puede modificarla.");

        Descripcion = descripcion;
        Observacion = observacion;
        FechaRespuesta = NormalizeUtcOrNow(fechaRespuesta);
        FechaCumplimiento = NormalizeUtcOrNow(fechaCumplimiento);
        ActualizadoEn = DateTime.UtcNow;
    }

    public void RegistrarRespuesta(
        Guid usuarioId,
        string respuesta,
        string? observacion = null,
        DateTime? fechaRespuesta = null,
        bool completar = false)
    {
        EnsureActive();

        if (!AsignadoAId.HasValue || AsignadoAId.Value != usuarioId)
            throw new InvalidOperationException("Solo el usuario responsable puede registrar avances en la tarea.");

        var moment = NormalizeUtcOrNow(fechaRespuesta);
        Respuestas.Add(TareaRespuesta.Crear(Id, usuarioId, respuesta, completar, moment));
        Respuesta = respuesta;
        if (!string.IsNullOrWhiteSpace(observacion))
            Observacion = observacion;
        FechaRespuesta = moment;
        ActualizadoEn = DateTime.UtcNow;

        if (completar)
        {
            Completada = true;
            FechaCumplimiento = moment;
        }
    }

    public void Completar(DateTime? fechaCumplimiento = null)
    {
        EnsureActive();

        if (Completada)
            throw new InvalidOperationException("La tarea ya está completada.");

        Completada = true;
        FechaCumplimiento = NormalizeUtcOrNow(fechaCumplimiento);
        ActualizadoEn = DateTime.UtcNow;
    }

    public void Anular()
    {
        if (Anulada)
            throw new InvalidOperationException("La tarea ya está anulada.");

        if (Completada)
            throw new InvalidOperationException("No se puede anular una tarea cumplida.");

        Anulada = true;
        ActualizadoEn = DateTime.UtcNow;
    }

    private static DateTime NormalizeUtcOrNow(DateTime? value)
    {
        if (!value.HasValue)
            return DateTime.UtcNow;

        var utc = value.Value.Kind switch
        {
            DateTimeKind.Utc => value.Value,
            DateTimeKind.Local => value.Value.ToUniversalTime(),
            DateTimeKind.Unspecified => DateTime.SpecifyKind(value.Value, DateTimeKind.Utc),
            _ => DateTime.SpecifyKind(value.Value, DateTimeKind.Utc),
        };

        if (utc.Date < DateTime.UtcNow.Date)
            throw new InvalidOperationException("La fecha no puede ser menor que la actual.");

        return utc;
    }

    private void EnsureActive()
    {
        if (Anulada)
            throw new InvalidOperationException("La tarea está anulada.");
    }
}
