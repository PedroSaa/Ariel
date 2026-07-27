using DocFlow.Application.Documentos.Interfaces;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace DocFlow.Infrastructure.Services;

public class PdfExportService : IPdfExportService
{
    static PdfExportService()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public byte[] Export(IReadOnlyList<ExportItem> items, ExportMetadata metadata)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(30);
                page.DefaultTextStyle(x => x.FontSize(9));

                page.Header().Element(c => ComposeHeader(c, metadata));
                page.Content().Element(c => ComposeTable(c, items));
                page.Footer().AlignCenter().Text(t =>
                {
                    t.Span("P\u00E1gina ");
                    t.CurrentPageNumber();
                    t.Span(" / ");
                    t.TotalPages();
                });
            });
        });

        return document.GeneratePdf();
    }

    private static void ComposeHeader(IContainer container, ExportMetadata metadata)
    {
        container.Column(col =>
        {
            col.Item().Row(row =>
            {
                row.RelativeItem().Text(metadata.Title)
                    .Bold().FontSize(14);

                row.ConstantItem(200).AlignRight().Text(t =>
                {
                    t.Span("Generado: ");
                    t.Span(metadata.GeneratedAt.ToString("dd/MM/yyyy HH:mm"));
                });
            });

            if (!string.IsNullOrWhiteSpace(metadata.FilterSummary))
            {
                col.Item().PaddingTop(4).Text(metadata.FilterSummary)
                    .FontSize(8).Italic().FontColor(Colors.Grey.Darken1);
            }

            col.Item().PaddingTop(4).Text($"Total: {metadata.TotalItems} documento(s)")
                .FontSize(9);
        });
    }

    private static void ComposeTable(IContainer container, IReadOnlyList<ExportItem> items)
    {
        container.PaddingTop(10).Table(table =>
        {
            table.ColumnsDefinition(cols =>
            {
                cols.RelativeColumn(0.6f);  // N°
                cols.RelativeColumn(1.2f);  // Número
                cols.RelativeColumn(1.0f);  // Fecha
                cols.RelativeColumn(0.8f);  // Formato
                cols.RelativeColumn(2.0f);  // Remitente
                cols.RelativeColumn(1.8f);  // Destinatario
                cols.RelativeColumn(1.2f);  // Estado
                cols.RelativeColumn(0.8f);  // Prioridad
                cols.RelativeColumn(2.0f);  // Materia
            });

            // Header
            table.Header(header =>
            {
                header.Cell().Background(Colors.Grey.Lighten2).Padding(4)
                    .Text("N\u00B0").Bold();
                header.Cell().Background(Colors.Grey.Lighten2).Padding(4)
                    .Text("N\u00FAmero").Bold();
                header.Cell().Background(Colors.Grey.Lighten2).Padding(4)
                    .Text("Fecha").Bold();
                header.Cell().Background(Colors.Grey.Lighten2).Padding(4)
                    .Text("Fmt").Bold();
                header.Cell().Background(Colors.Grey.Lighten2).Padding(4)
                    .Text("Remitente").Bold();
                header.Cell().Background(Colors.Grey.Lighten2).Padding(4)
                    .Text("Destinatario").Bold();
                header.Cell().Background(Colors.Grey.Lighten2).Padding(4)
                    .Text("Estado").Bold();
                header.Cell().Background(Colors.Grey.Lighten2).Padding(4)
                    .Text("Prioridad").Bold();
                header.Cell().Background(Colors.Grey.Lighten2).Padding(4)
                    .Text("Materia").Bold();
            });

            // Data rows
            bool alternate = false;
            foreach (var item in items)
            {
                var bgColor = alternate ? Colors.Grey.Lighten4 : Colors.White;
                alternate = !alternate;

                table.Cell().Background(bgColor).Padding(3)
                    .Text(item.Correlativo.ToString());
                table.Cell().Background(bgColor).Padding(3)
                    .Text(item.Numero);
                table.Cell().Background(bgColor).Padding(3)
                    .Text(item.Fecha);
                table.Cell().Background(bgColor).Padding(3)
                    .Text(item.Formato);
                table.Cell().Background(bgColor).Padding(3)
                    .Text(item.Remitente);
                table.Cell().Background(bgColor).Padding(3)
                    .Text(item.Destinatario);
                table.Cell().Background(bgColor).Padding(3)
                    .Text(item.Estado);
                table.Cell().Background(bgColor).Padding(3)
                    .Text(item.Prioridad);
                table.Cell().Background(bgColor).Padding(3)
                    .Text(item.Materia);
            }
        });
    }

    public byte[] Export(IReadOnlyList<Dictionary<string, object>> rows, ReportExportMetadata meta)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(30);
                page.DefaultTextStyle(x => x.FontSize(9));

                page.Header().Element(c => ComposeReportHeader(c, meta));
                page.Content().Element(c => ComposeReportTable(c, rows, meta));
                page.Footer().AlignCenter().Text(t =>
                {
                    t.Span("P\u00E1gina ");
                    t.CurrentPageNumber();
                    t.Span(" / ");
                    t.TotalPages();
                });
            });
        });

        return document.GeneratePdf();
    }

    private static void ComposeReportHeader(IContainer container, ReportExportMetadata meta)
    {
        container.Column(col =>
        {
            col.Item().Row(row =>
            {
                row.RelativeItem().Text(meta.Title)
                    .Bold().FontSize(14);

                row.ConstantItem(200).AlignRight().Text(t =>
                {
                    t.Span("Generado: ");
                    t.Span(meta.GeneratedAt.ToString("dd/MM/yyyy HH:mm"));
                });
            });

            if (!string.IsNullOrWhiteSpace(meta.FilterSummary))
            {
                col.Item().PaddingTop(4).Text(meta.FilterSummary)
                    .FontSize(8).Italic().FontColor(Colors.Grey.Darken1);
            }
        });
    }

    private static void ComposeReportTable(IContainer container, IReadOnlyList<Dictionary<string, object>> rows, ReportExportMetadata meta)
    {
        container.PaddingTop(10).Table(table =>
        {
            // Dynamic columns — equal width per column
            table.ColumnsDefinition(cols =>
            {
                foreach (var _ in meta.ColumnDefinitions)
                    cols.RelativeColumn();
            });

            // Header row (repeats on every page)
            table.Header(header =>
            {
                foreach (var col in meta.ColumnDefinitions)
                    header.Cell().Background(Colors.Grey.Lighten2).Padding(4)
                        .Text(col).Bold();
            });

            // Data rows
            bool alternate = false;
            foreach (var row in rows)
            {
                var bgColor = alternate ? Colors.Grey.Lighten4 : Colors.White;
                alternate = !alternate;

                foreach (var col in meta.ColumnDefinitions)
                {
                    var value = row.TryGetValue(col, out var v) ? v : null;
                    table.Cell().Background(bgColor).Padding(3)
                        .Text(value?.ToString() ?? "");
                }
            }
        });
    }
}
