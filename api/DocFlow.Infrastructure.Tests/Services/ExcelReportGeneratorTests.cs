using ClosedXML.Excel;
using DocFlow.Application.Documentos.Interfaces;
using DocFlow.Infrastructure.Services;
using FluentAssertions;
using Xunit;

namespace DocFlow.Infrastructure.Tests.Services;

public class ExcelReportGeneratorTests
{
    private readonly ExcelReportGenerator _generator;

    public ExcelReportGeneratorTests()
    {
        var excelService = new ExcelExportService();
        _generator = new ExcelReportGenerator(excelService);
    }

    [Fact]
    public async Task Generate_ProducesValidXlsx_WithHeadersAndData()
    {
        // Arrange
        var meta = new ReportExportMetadata
        {
            Title = "Reporte de Prueba",
            GeneratedAt = new DateTime(2026, 5, 14, 10, 30, 0, DateTimeKind.Utc),
            FilterSummary = "Filtros: Correlativo 1-100",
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

        // Assert — verify output is valid XLSX via ClosedXML
        bytes.Should().NotBeNull();
        bytes.Should().NotBeEmpty();

        using var stream = new MemoryStream(bytes);
        using var workbook = new XLWorkbook(stream);
        var ws = workbook.Worksheet(1);

        // Title row
        ws.Cell(1, 1).GetValue<string>().Should().Be("Reporte de Prueba");

        // Timestamp row
        ws.Cell(2, 1).GetValue<string>().Should().Contain("Generado:");

        // Filter summary row
        ws.Cell(3, 1).GetValue<string>().Should().Be("Filtros: Correlativo 1-100");

        // Header row (row 4)
        ws.Cell(4, 1).GetValue<string>().Should().Be("N\u00B0");
        ws.Cell(4, 2).GetValue<string>().Should().Be("N\u00FAmero");
        ws.Cell(4, 3).GetValue<string>().Should().Be("Fecha");
        ws.Cell(4, 4).GetValue<string>().Should().Be("Formato");
        ws.Cell(4, 5).GetValue<string>().Should().Be("Estado");

        // Data rows
        ws.Cell(5, 1).GetValue<string>().Should().Be("1");
        ws.Cell(5, 2).GetValue<string>().Should().Be("DOC-001");

        ws.Cell(7, 1).GetValue<string>().Should().Be("3");
        ws.Cell(7, 2).GetValue<string>().Should().Be("DOC-003");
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
        bytes.Should().NotBeEmpty();

        using var stream = new MemoryStream(bytes);
        using var workbook = new XLWorkbook(stream);
        var ws = workbook.Worksheet(1);

        // Should have header row but no data rows
        ws.Cell(1, 1).GetValue<string>().Should().Be("Reporte Vac\u00EDo");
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
        bytes.Should().NotBeEmpty();
    }

    [Fact]
    public async Task Generate_ShouldNotIncludeFilterRow_WhenFilterSummaryIsEmpty()
    {
        // Arrange
        var meta = new ReportExportMetadata
        {
            Title = "Sin Filtros",
            FilterSummary = "",
            ColumnDefinitions = ["A", "B"]
        };

        var rows = new List<Dictionary<string, object>>
        {
            new() { ["A"] = 1, ["B"] = 2 }
        };

        // Act
        var bytes = await _generator.GenerateAsync(rows, meta);

        // Assert
        using var stream = new MemoryStream(bytes);
        using var workbook = new XLWorkbook(stream);
        var ws = workbook.Worksheet(1);

        // Header should be in row 3 directly after timestamp
        ws.Cell(3, 1).GetValue<string>().Should().Be("A");
    }
}
