namespace DocFlow.Application.Documentos.Interfaces;

public interface IExcelExportService
{
    /// <summary>
    /// Exports structured document search results to Excel.
    /// Existing signature — unchanged.
    /// </summary>
    byte[] Export(IReadOnlyList<ExportItem> items);

    /// <summary>
    /// Exports dynamic report data to Excel with report-specific column layout.
    /// Additive overload — does not affect existing document export paths.
    /// </summary>
    byte[] Export(IReadOnlyList<Dictionary<string, object>> rows, ReportExportMetadata meta);
}
