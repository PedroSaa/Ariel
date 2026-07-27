using DocFlow.Domain.Enums;

namespace DocFlow.Domain.Entities;

public class Marcaje
{
    public Guid Id { get; private set; }
    public Guid EmpleadoId { get; private set; }
    public TipoMarcaje Tipo { get; private set; }
    public DateTime FechaHora { get; private set; }
    public DateOnly FechaLocal { get; private set; }
    public Guid DepartamentoId { get; private set; }
    public string? Ubicacion { get; private set; }
    public DateTime CreadoEn { get; private set; }
    public Guid RegistradoPor { get; private set; }

    private Marcaje() { }

    public static Marcaje Registrar(
        Guid id,
        Guid empleadoId,
        TipoMarcaje tipo,
        DateTime fechaHora,
        DateOnly fechaLocal,
        Guid departamentoId,
        Guid registradoPor,
        string? ubicacion = null)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("El identificador del marcaje es obligatorio.", nameof(id));

        if (empleadoId == Guid.Empty)
            throw new ArgumentException("El empleado del marcaje es obligatorio.", nameof(empleadoId));

        if (!Enum.IsDefined(tipo))
            throw new ArgumentOutOfRangeException(nameof(tipo), "El tipo de marcaje no es válido.");

        if (fechaHora == default)
            throw new ArgumentException("La fecha y hora del marcaje es obligatoria.", nameof(fechaHora));

        if (fechaHora.Kind != DateTimeKind.Utc)
            throw new ArgumentException("La fecha y hora del marcaje debe estar en UTC.", nameof(fechaHora));

        if (fechaLocal == default)
            throw new ArgumentException("La fecha local del marcaje es obligatoria.", nameof(fechaLocal));

        if (departamentoId == Guid.Empty)
            throw new ArgumentException("El departamento del marcaje es obligatorio.", nameof(departamentoId));

        if (registradoPor == Guid.Empty)
            throw new ArgumentException("El usuario que registra el marcaje es obligatorio.", nameof(registradoPor));

        return new Marcaje
        {
            Id = id,
            EmpleadoId = empleadoId,
            Tipo = tipo,
            FechaHora = fechaHora,
            FechaLocal = fechaLocal,
            DepartamentoId = departamentoId,
            Ubicacion = string.IsNullOrWhiteSpace(ubicacion) ? null : ubicacion.Trim(),
            CreadoEn = fechaHora,
            RegistradoPor = registradoPor,
        };
    }
}
