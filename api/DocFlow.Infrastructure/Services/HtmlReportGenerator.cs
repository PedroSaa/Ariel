using System.Net;
using System.Text;
using DocFlow.Application.Documentos.Interfaces;
using DocFlow.Application.Reportes.Interfaces;

namespace DocFlow.Infrastructure.Services;

public class HtmlReportGenerator : IReportGenerator
{
    public Task<byte[]> GenerateAsync(
        IReadOnlyList<Dictionary<string, object>> rows,
        ReportExportMetadata meta)
    {
        var sb = new StringBuilder();
        sb.AppendLine("<!DOCTYPE html>");
        sb.AppendLine("<html><head><meta charset=\"utf-8\">");
        sb.AppendLine($"<title>{WebUtility.HtmlEncode(meta.Title)}</title>");
        sb.AppendLine("<style>");
        sb.AppendLine("body { font-family: Arial, sans-serif; margin: 20px; }");
        sb.AppendLine("h1 { color: #333; }");
        sb.AppendLine(".filter-summary { color: #666; font-size: 14px; margin-bottom: 10px; }");
        sb.AppendLine(".generated { color: #999; font-size: 12px; margin-bottom: 20px; }");
        sb.AppendLine("table { border-collapse: collapse; width: 100%; }");
        sb.AppendLine("th { background-color: #f0f0f0; text-align: left; padding: 8px; border: 1px solid #ddd; }");
        sb.AppendLine("td { padding: 8px; border: 1px solid #ddd; }");
        sb.AppendLine("tr:nth-child(even) { background-color: #fafafa; }");
        sb.AppendLine("</style></head><body>");

        sb.AppendLine($"<h1>{WebUtility.HtmlEncode(meta.Title)}</h1>");

        if (!string.IsNullOrWhiteSpace(meta.FilterSummary))
            sb.AppendLine($"<div class=\"filter-summary\">{WebUtility.HtmlEncode(meta.FilterSummary)}</div>");

        sb.AppendLine($"<div class=\"generated\">Generado: {meta.GeneratedAt:dd/MM/yyyy HH:mm}</div>");

        sb.AppendLine("<table>");

        // Header
        sb.AppendLine("<thead><tr>");
        foreach (var col in meta.ColumnDefinitions)
            sb.AppendLine($"<th>{WebUtility.HtmlEncode(col)}</th>");
        sb.AppendLine("</tr></thead>");

        // Body
        sb.AppendLine("<tbody>");
        foreach (var row in rows)
        {
            sb.AppendLine("<tr>");
            foreach (var col in meta.ColumnDefinitions)
            {
                var value = row.TryGetValue(col, out var v) ? v : null;
                sb.AppendLine($"<td>{WebUtility.HtmlEncode(value?.ToString() ?? "")}</td>");
            }
            sb.AppendLine("</tr>");
        }
        sb.AppendLine("</tbody></table>");

        sb.AppendLine("</body></html>");

        return Task.FromResult(Encoding.UTF8.GetBytes(sb.ToString()));
    }
}
