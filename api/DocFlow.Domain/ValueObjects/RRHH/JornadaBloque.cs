using DocFlow.Domain.Enums.RRHH;

namespace DocFlow.Domain.ValueObjects.RRHH;

public class JornadaBloque
{
    public DiaSemana DiaSemana { get; private set; }
    public TimeOnly HoraInicio { get; private set; }
    public TimeOnly HoraFin { get; private set; }
    public int MinutosColacion { get; private set; }

    /// <summary>
    /// Computed: total span minus colacion break, in minutes.
    /// </summary>
    public int MinutosLaborales =>
        (int)(HoraFin - HoraInicio).TotalMinutes - MinutosColacion;

    // Required by EF Core owned-entity convention
    private JornadaBloque() { }

    public JornadaBloque(DiaSemana diaSemana, TimeOnly horaInicio, TimeOnly horaFin, int minutosColacion)
    {
        if (horaFin <= horaInicio)
            throw new ArgumentException("La hora de fin debe ser posterior a la hora de inicio.", nameof(horaFin));

        if (minutosColacion < 0)
            throw new ArgumentException("Los minutos de colación no pueden ser negativos.", nameof(minutosColacion));

        var spanMinutos = (int)(horaFin - horaInicio).TotalMinutes;
        if (minutosColacion >= spanMinutos)
            throw new ArgumentException(
                "Los minutos de colación deben ser menores a la duración del bloque.", nameof(minutosColacion));

        DiaSemana = diaSemana;
        HoraInicio = horaInicio;
        HoraFin = horaFin;
        MinutosColacion = minutosColacion;
    }
}
