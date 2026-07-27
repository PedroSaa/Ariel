using DocFlow.Application.Documentos.Interfaces;
using DocFlow.Domain.Entities;

namespace DocFlow.Application.Reportes.Interfaces;

/// <summary>
/// Strategy interface for generating report files (Excel, PDF).
/// Implementations delegate to format-specific export services.
/// </summary>
public interface IReportGenerator
{
    /// <summary>
    /// Generates a report file (Excel or PDF) from data rows and metadata.
    /// </summary>
    /// <param name="rows">Dynamic data rows where each key is a column name.</param>
    /// <param name="meta">Report title, timestamp, filter summary, and column definitions.</param>
    /// <returns>The generated file as a byte array.</returns>
    Task<byte[]> GenerateAsync(
        IReadOnlyList<Dictionary<string, object>> rows,
        ReportExportMetadata meta);
}
