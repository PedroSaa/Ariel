namespace DocFlow.Application.Documentos.Interfaces;

public interface IPdfExportService
{
    /// <summary>
    /// Exports structured document search results to PDF.
    /// Existing signature — unchanged.
    /// </summary>
    byte[] Export(IReadOnlyList<ExportItem> items, ExportMetadata metadata);

    /// <summary>
    /// Exports dynamic report data to PDF with report-specific layout, filter summary,
    /// multi-page support, and repeating headers.
    /// Additive overload — does not affect existing document export paths.
    /// </summary>
    byte[] Export(IReadOnlyList<Dictionary<string, object>> rows, ReportExportMetadata meta);
}
