namespace DocFlow.Application.Documentos.Interfaces;

/// <summary>
/// Flattened row for Excel/PDF export, matching search result columns.
/// </summary>
public record ExportItem(
    int Correlativo,
    string Numero,
    string Fecha,
    string Formato,
    string Remitente,
    string Destinatario,
    string Estado,
    string Prioridad,
    string Materia
);

/// <summary>
/// Metadata injected into PDF exports (title, timestamp, filter summary).
/// </summary>
public record ExportMetadata
{
    public string Title { get; init; } = "Resultados de búsqueda";
    public DateTime GeneratedAt { get; init; } = DateTime.UtcNow;
    public string FilterSummary { get; init; } = "";
    public int TotalItems { get; init; }
}

/// <summary>
/// Metadata for report exports (title, timestamp, filter summary, dynamic column definitions).
/// Used by <see cref="IReportGenerator"/> and the report-aware overloads of export services.
/// </summary>
public record ReportExportMetadata
{
    public string Title { get; init; } = "Reporte";
    public DateTime GeneratedAt { get; init; } = DateTime.UtcNow;
    public string FilterSummary { get; init; } = "";
    public IReadOnlyList<string> ColumnDefinitions { get; init; } = [];
}
