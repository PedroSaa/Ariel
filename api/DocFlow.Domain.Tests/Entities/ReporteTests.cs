using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace DocFlow.Domain.Tests.Entities;

public class ReporteTests
{
    [Fact]
    public void Crear_ShouldSetAllProperties_WhenCreated()
    {
        var id = Guid.NewGuid();
        var generadoPorId = Guid.NewGuid();
        var tipo = TipoReporte.Correlativo;
        var formato = FormatoExportacion.Pantalla;
        var filtrosJson = """{"CorrelativoInicio":100,"CorrelativoFin":200}""";

        var reporte = Reporte.Crear(id, tipo, filtrosJson, generadoPorId, formato);

        reporte.Id.Should().Be(id);
        reporte.Tipo.Should().Be(tipo);
        reporte.Filtros.Should().Be(filtrosJson);
        reporte.GeneradoPorId.Should().Be(generadoPorId);
        reporte.FormatoExportacion.Should().Be(formato);
    }

    [Fact]
    public void Crear_ShouldSetArchivoRutaToNull_ByDefault()
    {
        var reporte = Reporte.Crear(Guid.NewGuid(), TipoReporte.RangoFechas, "{}", Guid.NewGuid(), FormatoExportacion.Excel);

        reporte.ArchivoRuta.Should().BeNull();
    }

    [Fact]
    public void Crear_ShouldSetFechaGeneracion_ToCurrentUtcTime()
    {
        var reporte = Reporte.Crear(Guid.NewGuid(), TipoReporte.DiarioMensual, "{}", Guid.NewGuid(), FormatoExportacion.PDF);

        reporte.FechaGeneracion.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void SetArchivoRuta_ShouldUpdateArchivoRuta()
    {
        var reporte = Reporte.Crear(Guid.NewGuid(), TipoReporte.Correlativo, "{}", Guid.NewGuid(), FormatoExportacion.Excel);
        var ruta = "/exports/reporte-123.xlsx";

        reporte.SetArchivoRuta(ruta);

        reporte.ArchivoRuta.Should().Be(ruta);
    }

    [Fact]
    public void NavigationProperties_ShouldBeInitialized()
    {
        var reporte = Reporte.Crear(Guid.NewGuid(), TipoReporte.Correlativo, "{}", Guid.NewGuid(), FormatoExportacion.Pantalla);

        reporte.GeneradoPor.Should().BeNull();
    }

    [Theory]
    [InlineData(TipoReporte.Correlativo)]
    [InlineData(TipoReporte.RangoFechas)]
    [InlineData(TipoReporte.DespachoInterno)]
    [InlineData(TipoReporte.DiarioMensual)]
    [InlineData(TipoReporte.NoRecibidos)]
    public void Crear_ShouldSupportAllReportTypes(TipoReporte tipo)
    {
        var reporte = Reporte.Crear(Guid.NewGuid(), tipo, "{}", Guid.NewGuid(), FormatoExportacion.Pantalla);

        reporte.Tipo.Should().Be(tipo);
    }

    [Theory]
    [InlineData(FormatoExportacion.Pantalla)]
    [InlineData(FormatoExportacion.Excel)]
    [InlineData(FormatoExportacion.PDF)]
    public void Crear_ShouldSupportAllExportFormats(FormatoExportacion formato)
    {
        var reporte = Reporte.Crear(Guid.NewGuid(), TipoReporte.NoRecibidos, "{}", Guid.NewGuid(), formato);

        reporte.FormatoExportacion.Should().Be(formato);
    }
}
