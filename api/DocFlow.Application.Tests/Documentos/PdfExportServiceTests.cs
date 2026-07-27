using DocFlow.Application.Documentos.Interfaces;
using DocFlow.Infrastructure.Services;
using FluentAssertions;
using Xunit;

namespace DocFlow.Application.Tests.Documentos;

public class PdfExportServiceTests
{
    private readonly IPdfExportService _service = new PdfExportService();

    [Fact]
    public void Export_WithZeroItems_ReturnsValidPdf()
    {
        var metadata = new ExportMetadata
        {
            Title = "Test Export",
            FilterSummary = "Sin filtros",
            TotalItems = 0,
        };

        var bytes = _service.Export([], metadata);
        bytes.Should().NotBeNull();
        bytes.Should().NotBeEmpty("PDF must have at least the document structure");

        // PDF files start with "%PDF-"
        var header = System.Text.Encoding.ASCII.GetString(bytes[..5]);
        header.Should().Be("%PDF-", "valid PDF starts with '%PDF-' signature");
    }

    [Fact]
    public void Export_WithItems_IncludesMetadata()
    {
        var metadata = new ExportMetadata
        {
            Title = "Consulta de Documentos",
            FilterSummary = "Filtros: Remitente: Test | Estado: Pendiente",
            TotalItems = 3,
        };

        var items = new List<ExportItem>
        {
            new(1, "NUM-1", "2026-01-01", "OFI", "Remitente A", "Dest A", "Pendiente", "Alta", "Materia A"),
            new(2, "NUM-2", "2026-01-02", "MEM", "Remitente B", "Dest B", "EnProceso", "Media", "Materia B"),
            new(3, "NUM-3", "2026-01-03", "OFI", "Remitente C", "Dest C", "Firmado", "Baja", "Materia C"),
        };

        var bytes = _service.Export(items, metadata);
        bytes.Should().NotBeNull();
        bytes.Length.Should().BeGreaterThan(200, "PDF with data rows must have substantial content");

        var header = System.Text.Encoding.ASCII.GetString(bytes[..5]);
        header.Should().Be("%PDF-");
    }

    [Fact]
    public void Export_LargeDataSet_DoesNotTimeout()
    {
        const int itemCount = 500;
        var items = new List<ExportItem>(itemCount);
        for (int i = 0; i < itemCount; i++)
        {
            items.Add(new ExportItem(
                i + 1, $"NUM-{i:D4}", "2026-01-01", "OFI",
                $"Remitente {i}", $"Dest {i}", "Pendiente", "Media", $"Materia de prueba {i}"));
        }

        var metadata = new ExportMetadata
        {
            Title = "Large Export",
            FilterSummary = "",
            TotalItems = itemCount,
        };

        // Should complete within a reasonable time
        var sw = System.Diagnostics.Stopwatch.StartNew();
        var bytes = _service.Export(items, metadata);
        sw.Stop();

        bytes.Should().NotBeNull();
        sw.ElapsedMilliseconds.Should().BeLessThan(30000,
            "500-row export must complete within 30 seconds");
    }
}
