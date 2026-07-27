using DocFlow.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace DocFlow.Domain.Tests.Enums;

public class EnumTests
{
    [Fact]
    public void EstadoExpediente_ShouldHaveExpectedValues()
    {
        Enum.GetNames(typeof(EstadoExpediente)).Should().BeEquivalentTo(
            "Pendiente", "EnProceso", "Cerrado", "Suspendido");
    }

    [Fact]
    public void TipoHito_ShouldHaveExpectedValues()
    {
        Enum.GetNames(typeof(TipoHito)).Should().BeEquivalentTo(
            "Inicio", "Intermedio", "Final");
    }

    [Fact]
    public void EstadoPrestamo_ShouldHaveExpectedValues()
    {
        Enum.GetNames(typeof(EstadoPrestamo)).Should().BeEquivalentTo(
            "Activo", "Devuelto", "Vencido");
    }

    [Fact]
    public void EstadoArchivador_ShouldHaveExpectedValues()
    {
        Enum.GetNames(typeof(EstadoArchivador)).Should().BeEquivalentTo(
            "Activo", "EnPrestamo", "Inactivo");
    }

    [Fact]
    public void TipoReporte_ShouldHaveExpectedValues()
    {
        Enum.GetNames(typeof(TipoReporte)).Should().BeEquivalentTo(
            "Correlativo", "RangoFechas", "DespachoInterno", "DiarioMensual", "NoRecibidos");
    }

    [Fact]
    public void FormatoExportacion_ShouldHaveExpectedValues()
    {
        Enum.GetNames(typeof(FormatoExportacion)).Should().BeEquivalentTo(
            "Pantalla", "Excel", "PDF");
    }
}
