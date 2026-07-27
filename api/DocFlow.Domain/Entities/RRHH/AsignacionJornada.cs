using DocFlow.Domain.Enums.RRHH;

namespace DocFlow.Domain.Entities.RRHH;

public class AsignacionJornada
{
    public Guid Id { get; private set; }
    public Guid JornadaId { get; private set; }
    public NivelAsignacionJornada Nivel { get; private set; }

    /// <summary>
    /// The target entity: either a trabajador (SePersonal.Id) or a Departamento.Id,
    /// depending on <see cref="Nivel"/>.
    /// </summary>
    public Guid DestinoId { get; private set; }

    public DateOnly FechaDesde { get; private set; }
    public DateOnly? FechaHasta { get; private set; }
    public Guid CreadoPor { get; private set; }
    public DateTime CreadoEn { get; private set; }
    public DateTime ActualizadoEn { get; private set; }

    // Required by EF Core
    private AsignacionJornada() { }

    /// <summary>
    /// Factory method. Creates a new AsignacionJornada.
    /// </summary>
    public static AsignacionJornada Crear(
        Guid id,
        Guid jornadaId,
        NivelAsignacionJornada nivel,
        Guid destinoId,
        DateOnly fechaDesde,
        DateOnly? fechaHasta,
        Guid creadoPor,
        DateTime? referenciaTemporal = null)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("El identificador de la asignación es obligatorio.", nameof(id));

        if (jornadaId == Guid.Empty)
            throw new ArgumentException("La jornada es obligatoria.", nameof(jornadaId));

        if (destinoId == Guid.Empty)
            throw new ArgumentException("El destino de la asignación es obligatorio.", nameof(destinoId));

        if (creadoPor == Guid.Empty)
            throw new ArgumentException("El usuario que crea la asignación es obligatorio.", nameof(creadoPor));

        if (fechaHasta.HasValue && fechaHasta.Value < fechaDesde)
            throw new ArgumentException(
                "La fecha de término no puede ser anterior a la fecha de inicio.", nameof(fechaHasta));

        var now = referenciaTemporal ?? DateTime.UtcNow;
        return new AsignacionJornada
        {
            Id = id,
            JornadaId = jornadaId,
            Nivel = nivel,
            DestinoId = destinoId,
            FechaDesde = fechaDesde,
            FechaHasta = fechaHasta,
            CreadoPor = creadoPor,
            CreadoEn = now,
            ActualizadoEn = now,
        };
    }

    /// <summary>
    /// Returns true when <paramref name="fecha"/> falls within [FechaDesde, FechaHasta ?? DateOnly.MaxValue].
    /// </summary>
    public bool EstaVigente(DateOnly fecha)
        => fecha >= FechaDesde && fecha <= (FechaHasta ?? DateOnly.MaxValue);

    /// <summary>
    /// Sets FechaHasta, closing the assignment from that date onward.
    /// </summary>
    public void Finalizar(DateOnly fechaHasta)
    {
        if (fechaHasta < FechaDesde)
            throw new ArgumentException(
                "La fecha de término no puede ser anterior a la fecha de inicio.", nameof(fechaHasta));

        FechaHasta = fechaHasta;
        ActualizadoEn = DateTime.UtcNow;
    }
}
