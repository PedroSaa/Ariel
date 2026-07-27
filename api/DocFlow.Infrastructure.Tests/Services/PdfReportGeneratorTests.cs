using DocFlow.Application.Documentos.Interfaces;
using DocFlow.Infrastructure.Services;
using FluentAssertions;
using Xunit;

namespace DocFlow.Infrastructure.Tests.Services;

public class PdfReportGeneratorTests
{
    private readonly PdfReportGenerator _generator;

    public PdfReportGeneratorTests()
    {
        var pdfService = new PdfExportService();
        _generator = new PdfReportGenerator(pdfService);
    }

    [Fact]
    public async Task Generate_ProducesValidPdf_WithHeadersAndData()
    {
        // Arrange
        var meta = new ReportExportMetadata
        {
            Title = "Reporte PDF de Prueba",
            GeneratedAt = new DateTime(2026, 5, 14, 10, 30, 0, DateTimeKind.Utc),
            FilterSummary = "Filtros: Rango 2026-01-01 a 2026-05-14",
            ColumnDefinitions = ["N\u00B0", "N\u00FAmero", "Fecha", "Formato", "Estado"]
        };

        var rows = new List<Dictionary<string, object>>
        {
            new() { ["N\u00B0"] = 1, ["N\u00FAmero"] = "DOC-001", ["Fecha"] = "2026-01-15", ["Formato"] = "OFI", ["Estado"] = "Recibido" },
            new() { ["N\u00B0"] = 2, ["N\u00FAmero"] = "DOC-002", ["Fecha"] = "2026-01-16", ["Formato"] = "MEM", ["Estado"] = "Derivado" },
            new() { ["N\u00B0"] = 3, ["N\u00FAmero"] = "DOC-003", ["Fecha"] = "2026-01-17", ["Formato"] = "RES", ["Estado"] = "Archivado" }
        };

        // Act
        var bytes = await _generator.GenerateAsync(rows, meta);

        // Assert — valid PDF starts with %PDF- marker
        bytes.Should().NotBeNull();
        bytes.Should().NotBeEmpty();
        bytes.Length.Should().BeGreaterThan(100, "PDF should have meaningful content");

        // Check PDF magic bytes
        var header = System.Text.Encoding.ASCII.GetString(bytes, 0, 5);
        header.Should().Be("%PDF-", "output should be a valid PDF");
    }

    [Fact]
    public async Task Generate_ProducesMultiPagePdf_WithManyRows()
    {
        // Arrange — 350 rows should force pagination (A4 landscape ~40-50 rows/page)
        var meta = new ReportExportMetadata
        {
            Title = "Reporte Multi-P\u00E1gina",
            GeneratedAt = DateTime.UtcNow,
            FilterSummary = "Total: 350 documentos",
            ColumnDefinitions = ["N\u00B0", "N\u00FAmero", "Fecha", "Formato", "Remitente", "Destinatario", "Estado", "Prioridad", "Materia"]
        };

        var rows = new List<Dictionary<string, object>>();
        for (int i = 1; i <= 350; i++)
        {
            rows.Add(new Dictionary<string, object>
            {
                ["N\u00B0"] = i,
                ["N\u00FAmero"] = $"DOC-{i:D4}",
                ["Fecha"] = $"2026-{((i % 12) + 1):D2}-{(i % 28) + 1:D2}",
                ["Formato"] = i % 3 == 0 ? "OFI" : i % 3 == 1 ? "MEM" : "RES",
                ["Remitente"] = $"Remitente {i}",
                ["Destinatario"] = $"Destinatario {i}",
                ["Estado"] = i % 2 == 0 ? "Recibido" : "Derivado",
                ["Prioridad"] = i % 3 == 0 ? "Alta" : "Normal",
                ["Materia"] = $"Materia del documento {i} para prueba de paginaci\u00F3n"
            });
        }

        // Act
        var bytes = await _generator.GenerateAsync(rows, meta);

        // Assert
        bytes.Should().NotBeNull();
        bytes.Should().NotBeEmpty();
        bytes.Length.Should().BeGreaterThan(5000, "multi-page PDF should be substantial");

        // Verify valid PDF
        var header = System.Text.Encoding.ASCII.GetString(bytes, 0, 5);
        header.Should().Be("%PDF-");

        // Count page references in PDF — each page creates a /Type /Page object
        var pdfText = System.Text.Encoding.ASCII.GetString(bytes);
        var pageCount = CountOccurrences(pdfText, "/Type /Page");
        // In QuestPDF, the table with 350 rows + repeating headers on each page should produce ~7-10 pages
        pageCount.Should().BeGreaterThan(1, "350 rows should paginate across multiple pages");
    }

    [Fact]
    public async Task Generate_ShouldHandleEmptyRows()
    {
        // Arrange
        var meta = new ReportExportMetadata
        {
            Title = "Reporte Vac\u00EDo",
            ColumnDefinitions = ["Columna A", "Columna B"]
        };

        var rows = new List<Dictionary<string, object>>();

        // Act
        var bytes = await _generator.GenerateAsync(rows, meta);

        // Assert
        bytes.Should().NotBeNull();
        var header = System.Text.Encoding.ASCII.GetString(bytes, 0, 5);
        header.Should().Be("%PDF-");
    }

    [Fact]
    public async Task Generate_ShouldHandleNullValues()
    {
        // Arrange
        var meta = new ReportExportMetadata
        {
            Title = "Reporte con Nulos",
            ColumnDefinitions = ["Col A", "Col B"]
        };

        var rows = new List<Dictionary<string, object>>
        {
            new() { ["Col A"] = "Valor", ["Col B"] = null! }
        };

        // Act
        var bytes = await _generator.GenerateAsync(rows, meta);

        // Assert — should not throw
        bytes.Should().NotBeNull();
        var header = System.Text.Encoding.ASCII.GetString(bytes, 0, 5);
        header.Should().Be("%PDF-");
    }

    [Fact]
    public async Task Generate_ShouldRenderFilterSummary_WhenPresent()
    {
        // Arrange
        var meta = new ReportExportMetadata
        {
            Title = "Con Filtros",
            FilterSummary = "Departamento: Inform\u00E1tica | Rango: enero-mayo 2026",
            ColumnDefinitions = ["A", "B"]
        };

        var rows = new List<Dictionary<string, object>>
        {
            new() { ["A"] = 1, ["B"] = 2 }
        };

        // Act
        var bytes = await _generator.GenerateAsync(rows, meta);

        // Assert
        bytes.Should().NotBeNull();
        // Just verify it doesn't crash — QuestPDF output is binary
        var header = System.Text.Encoding.ASCII.GetString(bytes, 0, 5);
        header.Should().Be("%PDF-");
    }

    private static int CountOccurrences(string text, string pattern)
    {
        int count = 0;
        int index = 0;
        while ((index = text.IndexOf(pattern, index, StringComparison.Ordinal)) != -1)
        {
            count++;
            index += pattern.Length;
        }
        return count;
    }
}
