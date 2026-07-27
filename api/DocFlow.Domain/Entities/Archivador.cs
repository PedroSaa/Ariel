using DocFlow.Domain.Enums;

namespace DocFlow.Domain.Entities;

public class Archivador
{
    public Guid Id { get; private set; }
    public int Anio { get; private set; }
    public int Mes { get; private set; }
    public string Caja { get; private set; } = string.Empty;
    public string? Descripcion { get; private set; }
    public EstadoArchivador Estado { get; private set; }
    public DateTime CreadoEn { get; private set; }
    public DateTime ActualizadoEn { get; private set; }

    // Navigation
    public ICollection<Prestamo> Prestamos { get; private set; } = new List<Prestamo>();

    private Archivador() { }

    public static Archivador Crear(
        Guid id,
        int anio,
        int mes,
        string caja,
        string? descripcion = null,
        DateTime? refTime = null)
    {
        var now = refTime ?? DateTime.UtcNow;
        return new Archivador
        {
            Id = id,
            Anio = anio,
            Mes = mes,
            Caja = caja,
            Descripcion = descripcion,
            Estado = EstadoArchivador.Activo,
            CreadoEn = now,
            ActualizadoEn = now,
        };
    }

    public void Prestar()
    {
        if (Estado != EstadoArchivador.Activo)
            throw new InvalidOperationException("Solo se puede prestar un archivador activo.");

        Estado = EstadoArchivador.EnPrestamo;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void Devolver()
    {
        if (Estado != EstadoArchivador.EnPrestamo)
            throw new InvalidOperationException("Solo se puede devolver un archivador en préstamo.");

        Estado = EstadoArchivador.Activo;
        ActualizadoEn = DateTime.UtcNow;
    }
}
