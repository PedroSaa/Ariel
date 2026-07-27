using ClosedXML.Excel;
using DocFlow.Application.Documentos.Interfaces;
using DocFlow.Infrastructure.Services;
using FluentAssertions;
using Xunit;

namespace DocFlow.Application.Tests.Documentos;

public class ExcelExportServiceTests
{
    private readonly IExcelExportService _service = new ExcelExportService();

    [Fact]
    public void Export_WithZeroItems_ReturnsHeaderOnlyWorkbook()
    {
        var bytes = _service.Export([]);
        bytes.Should().NotBeNull();
        bytes.Should().NotBeEmpty("xlsx must have at least header row");

        // Valid xlsx is a ZIP archive starting with PK signature
        bytes[0].Should().Be(0x50, "xlsx starts with ZIP 'P'");
        bytes[1].Should().Be(0x4B, "xlsx starts with ZIP 'K'");

        using var ms = new MemoryStream(bytes);
        using var wb = new XLWorkbook(ms);
        var ws = wb.Worksheet(1);
        var lastRow = ws.LastRowUsed();
        ws.Cell(1, 1).GetString().Should().Be("N\u00B0", "first header");
        lastRow.Should().NotBeNull();
        lastRow!.RowNumber().Should().Be(1, "only header row when 0 items");
    }

    [Fact]
    public void Export_WithMultipleItems_ReturnsPopulatedWorkbook()
    {
        var items = new List<ExportItem>
        {
            new(1001, "OFI-2024-0001", "2024-03-15", "OFI", "Ministerio de Salud",
                "Oficina de Partes", "Pendiente", "Alta", "Solicitud de informe técnico"),
            new(1002, "MEM-2024-0002", "2024-03-16", "MEM", "Departamento Jurídico",
                "Dirección", "EnProceso", "Media", "Contrato de servicios"),
        };

        var bytes = _service.Export(items);
        bytes.Should().NotBeNull();
        bytes.Length.Should().BeGreaterThan(100, "multiple data rows plus header");

        using var ms = new MemoryStream(bytes);
        using var wb = new XLWorkbook(ms);
        var ws = wb.Worksheet(1);
        var lastRow = ws.LastRowUsed();
        lastRow.Should().NotBeNull();
        lastRow!.RowNumber().Should().Be(3, "header + 2 data rows");
        ws.Cell(2, 1).GetValue<int>().Should().Be(1001, "first data row correlativo");
        ws.Cell(3, 1).GetValue<int>().Should().Be(1002, "second data row correlativo");
    }

    [Fact]
    public void Export_ProducesConsistentOutput()
    {
        var items = new List<ExportItem>
        {
            new(1, "N-1", "2026-01-01", "OFI", "A", "B", "Pendiente", "Alta", "Test"),
        };

        var bytes = _service.Export(items);

        // Re-open the workbook to verify content is correct
        using var ms = new MemoryStream(bytes);
        using var wb = new XLWorkbook(ms);
        var ws = wb.Worksheet(1);

        ws.Cell(1, 1).GetString().Should().Be("N\u00B0");
        ws.Cell(1, 9).GetString().Should().Be("Materia");
        ws.Cell(2, 2).GetString().Should().Be("N-1", "data row value");
        ws.Cell(2, 7).GetString().Should().Be("Pendiente");
    }
}
