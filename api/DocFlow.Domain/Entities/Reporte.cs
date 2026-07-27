using DocFlow.Domain.Enums;

namespace DocFlow.Domain.Entities;

public class Reporte
{
    public Guid Id { get; private set; }
    public TipoReporte Tipo { get; private set; }
    public string Filtros { get; private set; } = "{}";
    public DateTime FechaGeneracion { get; private set; }
    public Guid GeneradoPorId { get; private set; }
    public FormatoExportacion FormatoExportacion { get; private set; }
    public string? ArchivoRuta { get; private set; }

    // Navigation
    public Usuario? GeneradoPor { get; private set; }

    private Reporte() { }

    public static Reporte Crear(
        Guid id,
        TipoReporte tipo,
        string filtrosJson,
        Guid generadoPorId,
        FormatoExportacion formatoExportacion)
    {
        return new Reporte
        {
            Id = id,
            Tipo = tipo,
            Filtros = filtrosJson,
            FechaGeneracion = DateTime.UtcNow,
            GeneradoPorId = generadoPorId,
            FormatoExportacion = formatoExportacion,
            ArchivoRuta = null,
        };
    }

    public void SetArchivoRuta(string ruta)
    {
        ArchivoRuta = ruta;
    }
}
