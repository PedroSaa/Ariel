using ClosedXML.Excel;
using DocFlow.Application.Documentos.Interfaces;

namespace DocFlow.Infrastructure.Services;

public class ExcelExportService : IExcelExportService
{
    private static readonly string[] Headers =
    [
        "N\u00B0",
        "N\u00FAmero",
        "Fecha",
        "Formato",
        "Remitente",
        "Destinatario",
        "Estado",
        "Prioridad",
        "Materia"
    ];

    public byte[] Export(IReadOnlyList<ExportItem> items)
    {
        using var workbook = new XLWorkbook();
        var ws = workbook.Worksheets.Add("Documentos");

        // Header row
        for (int col = 0; col < Headers.Length; col++)
        {
            var cell = ws.Cell(1, col + 1);
            cell.Value = Headers[col];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.LightGray;
            cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        }

        // Data rows
        for (int row = 0; row < items.Count; row++)
        {
            var item = items[row];
            int r = row + 2;

            ws.Cell(r, 1).Value = item.Correlativo;
            ws.Cell(r, 2).Value = item.Numero;
            ws.Cell(r, 3).Value = item.Fecha;
            ws.Cell(r, 4).Value = item.Formato;
            ws.Cell(r, 5).Value = item.Remitente;
            ws.Cell(r, 6).Value = item.Destinatario;
            ws.Cell(r, 7).Value = item.Estado;
            ws.Cell(r, 8).Value = item.Prioridad;
            ws.Cell(r, 9).Value = item.Materia;

            for (int col = 1; col <= Headers.Length; col++)
                ws.Cell(r, col).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        }

        // Auto-fit columns
        ws.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    public byte[] Export(IReadOnlyList<Dictionary<string, object>> rows, ReportExportMetadata meta)
    {
        using var workbook = new XLWorkbook();
        var ws = workbook.Worksheets.Add("Reporte");

        // Title row
        var titleCell = ws.Cell(1, 1);
        titleCell.Value = meta.Title;
        titleCell.Style.Font.Bold = true;
        titleCell.Style.Font.FontSize = 14;
        if (meta.ColumnDefinitions.Count > 1)
            ws.Range(1, 1, 1, meta.ColumnDefinitions.Count).Merge();

        // Timestamp row
        var timeCell = ws.Cell(2, 1);
        timeCell.Value = $"Generado: {meta.GeneratedAt:dd/MM/yyyy HH:mm}";
        timeCell.Style.Font.Italic = true;
        timeCell.Style.Font.FontSize = 10;
        timeCell.Style.Font.FontColor = XLColor.Gray;
        if (meta.ColumnDefinitions.Count > 1)
            ws.Range(2, 1, 2, meta.ColumnDefinitions.Count).Merge();

        // Filter summary if present
        int headerRow = 3;
        if (!string.IsNullOrWhiteSpace(meta.FilterSummary))
        {
            var filterCell = ws.Cell(3, 1);
            filterCell.Value = meta.FilterSummary;
            filterCell.Style.Font.Italic = true;
            filterCell.Style.Font.FontSize = 10;
            filterCell.Style.Font.FontColor = XLColor.DarkGray;
            if (meta.ColumnDefinitions.Count > 1)
                ws.Range(3, 1, 3, meta.ColumnDefinitions.Count).Merge();
            headerRow = 4;
        }

        // Column headers
        for (int col = 0; col < meta.ColumnDefinitions.Count; col++)
        {
            var cell = ws.Cell(headerRow, col + 1);
            cell.Value = meta.ColumnDefinitions[col];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.LightGray;
            cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        }

        // Data rows
        for (int row = 0; row < rows.Count; row++)
        {
            var rowData = rows[row];
            int r = headerRow + 1 + row;

            for (int col = 0; col < meta.ColumnDefinitions.Count; col++)
            {
                var colName = meta.ColumnDefinitions[col];
                var value = rowData.TryGetValue(colName, out var v) ? v : null;
                var cell = ws.Cell(r, col + 1);
                cell.Value = value?.ToString() ?? "";
                cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            }
        }

        // Auto-fit columns
        ws.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }
}
