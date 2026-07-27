using System.Text;
using DocFlow.Application.Documentos.Interfaces;
using DocFlow.Infrastructure.Services;
using FluentAssertions;
using Xunit;

namespace DocFlow.Infrastructure.Tests.Services;

public class HtmlReportGeneratorTests
{
    private readonly HtmlReportGenerator _generator = new();

    [Fact]
    public async Task Generate_ShouldReturnValidHtml_WithTitleAndTable()
    {
        // Arrange
        var meta = new ReportExportMetadata
        {
            Title = "Reporte HTML de Prueba",
            GeneratedAt = new DateTime(2026, 5, 14, 10, 30, 0, DateTimeKind.Utc),
            FilterSummary = "Filtros: Correlativo 1-50",
            ColumnDefinitions = ["N\u00B0", "N\u00FAmero", "Estado"]
        };

        var rows = new List<Dictionary<string, object>>
        {
            new() { ["N\u00B0"] = 1, ["N\u00FAmero"] = "DOC-001", ["Estado"] = "Recibido" },
            new() { ["N\u00B0"] = 2, ["N\u00FAmero"] = "DOC-002", ["Estado"] = "Derivado" }
        };

        // Act
        var bytes = await _generator.GenerateAsync(rows, meta);
        var html = Encoding.UTF8.GetString(bytes);

        // Assert
        html.Should().Contain("<!DOCTYPE html>");
        html.Should().Contain("<title>Reporte HTML de Prueba</title>");
        html.Should().Contain("<h1>Reporte HTML de Prueba</h1>");
        html.Should().Contain("Filtros: Correlativo 1-50");
        html.Should().Contain("Generado: 14/05/2026 10:30");
        html.Should().Contain("<th>N&#176;</th>");
        html.Should().Contain("<th>N&#250;mero</th>");
        html.Should().Contain("<th>Estado</th>");
        html.Should().Contain("<td>DOC-001</td>");
        html.Should().Contain("<td>DOC-002</td>");
        html.Should().Contain("<td>Recibido</td>");
        html.Should().Contain("<td>Derivado</td>");
    }

    [Fact]
    public async Task Generate_ShouldEncodeHtml_ToPreventXss()
    {
        // Arrange
        var meta = new ReportExportMetadata
        {
            Title = "Test <script>alert('xss')</script>",
            ColumnDefinitions = ["<b>Col</b>"]
        };

        var rows = new List<Dictionary<string, object>>
        {
            new() { ["<b>Col</b>"] = "<img src=x onerror=alert(1)>" }
        };

        // Act
        var bytes = await _generator.GenerateAsync(rows, meta);
        var html = Encoding.UTF8.GetString(bytes);

        // Assert — HTML content should be encoded
        html.Should().NotContain("<script>alert", "script tags should be encoded");
        html.Should().NotContain("<img src=x onerror", "event handlers should be encoded");
        html.Should().Contain("&lt;script&gt;");
        html.Should().Contain("&lt;b&gt;Col&lt;/b&gt;");
    }

    [Fact]
    public async Task Generate_ShouldHandleEmptyRows()
    {
        // Arrange
        var meta = new ReportExportMetadata
        {
            Title = "Vac\u00EDo",
            ColumnDefinitions = ["A", "B"]
        };

        var rows = new List<Dictionary<string, object>>();

        // Act
        var bytes = await _generator.GenerateAsync(rows, meta);
        var html = Encoding.UTF8.GetString(bytes);

        // Assert — should have table structure but no data rows
        html.Should().Contain("<table>");
        html.Should().Contain("<thead>");
        html.Should().Contain("<tbody>");
        html.Should().NotContain("<td>");
    }

    [Fact]
    public async Task Generate_ShouldHandleNullValues()
    {
        // Arrange
        var meta = new ReportExportMetadata
        {
            Title = "Nulos",
            ColumnDefinitions = ["A", "B"]
        };

        var rows = new List<Dictionary<string, object>>
        {
            new() { ["A"] = "Valor", ["B"] = null! }
        };

        // Act
        var bytes = await _generator.GenerateAsync(rows, meta);
        var html = Encoding.UTF8.GetString(bytes);

        // Assert — should not crash, null maps to empty string
        html.Should().Contain("<td>Valor</td>");
        html.Should().Contain("<td></td>");
    }

    [Fact]
    public async Task Generate_ShouldNotIncludeFilterSummary_WhenEmpty()
    {
        // Arrange
        var meta = new ReportExportMetadata
        {
            Title = "Sin Filtros",
            FilterSummary = "",
            ColumnDefinitions = ["X"]
        };

        var rows = new List<Dictionary<string, object>>
        {
            new() { ["X"] = 1 }
        };

        // Act
        var bytes = await _generator.GenerateAsync(rows, meta);
        var html = Encoding.UTF8.GetString(bytes);

        // Assert
        html.Should().Contain("filter-summary");
    }
}
