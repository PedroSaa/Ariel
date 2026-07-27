using DocFlow.Domain.Entities.NumeracionesDocumento;
using FluentAssertions;
using Xunit;

namespace DocFlow.Domain.Tests.Entities.NumeracionesDocumento;

public class ContadorNumeracionTests
{
    private static readonly Guid SampleId = Guid.NewGuid();

    private static ContadorNumeracion CreateDefaultCounter(string periodicidad = "CONTINUO", long ultimoValor = 0)
        => new(
            SampleId,
            "DOC",
            "ORG001",
            "",
            0,
            "",
            periodicidad,
            "",
            ultimoValor);

    [Fact]
    public void Constructor_WithValidParams_ShouldSetProperties()
    {
        var now = DateTime.UtcNow;
        var counter = new ContadorNumeracion(
            SampleId, "DOC", "ORG001", "N1", 1, "E", "ANUAL", "2026", 5);

        counter.Id.Should().Be(SampleId);
        counter.CodigoContador.Should().Be("DOC");
        counter.OrgDepCod.Should().Be("ORG001");
        counter.NivelCod.Should().Be("N1");
        counter.TipoCod.Should().Be(1);
        counter.DfTipo.Should().Be("E");
        counter.Periodicidad.Should().Be("ANUAL");
        counter.PeriodoRef.Should().Be("2026");
        counter.UltimoValor.Should().Be(5);
        counter.Activo.Should().BeTrue();
        counter.CreatedAt.Should().BeCloseTo(now, TimeSpan.FromSeconds(5));
        counter.UpdatedAt.Should().BeCloseTo(now, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Constructor_WithEmptyCodigoContador_ShouldThrow()
    {
        var act = () => new ContadorNumeracion(SampleId, "", "ORG001", "", 0, "", "CONTINUO", "", 0);
        act.Should().Throw<ArgumentException>().WithParameterName("codigoContador");
    }

    [Fact]
    public void Constructor_WithEmptyOrgDepCod_ShouldThrow()
    {
        var act = () => new ContadorNumeracion(SampleId, "DOC", "", "", 0, "", "CONTINUO", "", 0);
        act.Should().Throw<ArgumentException>().WithParameterName("orgDepCod");
    }

    [Fact]
    public void Constructor_WithInvalidPeriodicidad_ShouldThrow()
    {
        var act = () => new ContadorNumeracion(SampleId, "DOC", "ORG001", "", 0, "", "INVALIDA", "", 0);
        act.Should().Throw<ArgumentException>().WithParameterName("periodicidad");
    }

    [Fact]
    public void Constructor_WithNegativeUltimoValor_ShouldThrow()
    {
        var act = () => new ContadorNumeracion(SampleId, "DOC", "ORG001", "", 0, "", "CONTINUO", "", -1);
        act.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("ultimoValor");
    }

    [Fact]
    public void Constructor_ShouldDefaultSentinelValues()
    {
        var counter = new ContadorNumeracion(SampleId, "DOC", "ORG001", "", 0, "", "CONTINUO", "", 0);

        counter.NivelCod.Should().Be("");
        counter.TipoCod.Should().Be(0);
        counter.DfTipo.Should().Be("");
        counter.PeriodoRef.Should().Be("");
    }

    [Fact]
    public void ObtenerSiguienteValor_ShouldIncrementAndReturn()
    {
        var counter = CreateDefaultCounter(ultimoValor: 5);

        var result = counter.ObtenerSiguienteValor();

        result.Should().Be(6);
        counter.UltimoValor.Should().Be(6);
    }

    [Fact]
    public void ObtenerSiguienteValor_ShouldUpdateUpdatedAt()
    {
        var counter = CreateDefaultCounter();
        var before = DateTime.UtcNow;

        counter.ObtenerSiguienteValor();

        counter.UpdatedAt.Should().BeAfter(before);
    }

    [Fact]
    public void EstablecerValor_ShouldSetValue()
    {
        var counter = CreateDefaultCounter();
        counter.EstablecerValor(42);

        counter.UltimoValor.Should().Be(42);
    }

    [Fact]
    public void EstablecerValor_WithNegative_ShouldThrow()
    {
        var counter = CreateDefaultCounter();
        var act = () => counter.EstablecerValor(-1);

        act.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("valor");
    }

    [Fact]
    public void Desactivar_ShouldSetActivoFalse()
    {
        var counter = CreateDefaultCounter();
        counter.Desactivar();

        counter.Activo.Should().BeFalse();
    }

    [Fact]
    public void Activar_ShouldSetActivoTrue()
    {
        var counter = CreateDefaultCounter();
        counter.Desactivar();
        counter.Activar();

        counter.Activo.Should().BeTrue();
    }

    [Fact]
    public void CalcularPeriodoRef_ForAnual_ShouldReturnCurrentYear()
    {
        var counter = CreateDefaultCounter(periodicidad: "ANUAL");
        var expected = DateTime.UtcNow.Year.ToString();

        counter.CalcularPeriodoRef().Should().Be(expected);
    }

    [Fact]
    public void CalcularPeriodoRef_ForMensual_ShouldReturnYearMonth()
    {
        var counter = CreateDefaultCounter(periodicidad: "MENSUAL");
        var expected = $"{DateTime.UtcNow.Year}-{DateTime.UtcNow.Month:D2}";

        counter.CalcularPeriodoRef().Should().Be(expected);
    }

    [Fact]
    public void CalcularPeriodoRef_ForContinuo_ShouldReturnEmpty()
    {
        var counter = CreateDefaultCounter(periodicidad: "CONTINUO");

        counter.CalcularPeriodoRef().Should().Be("");
    }

    [Fact]
    public void DebeReiniciar_ForContinuo_ShouldReturnFalse()
    {
        var counter = CreateDefaultCounter(periodicidad: "CONTINUO");

        counter.DebeReiniciar("anything").Should().BeFalse();
    }

    [Fact]
    public void DebeReiniciar_ForAnualWithSamePeriod_ShouldReturnFalse()
    {
        var counter = new ContadorNumeracion(SampleId, "DOC", "ORG001", "", 0, "", "ANUAL", "2026", 0);

        counter.DebeReiniciar("2026").Should().BeFalse();
    }

    [Fact]
    public void DebeReiniciar_ForAnualWithDifferentPeriod_ShouldReturnTrue()
    {
        var counter = new ContadorNumeracion(SampleId, "DOC", "ORG001", "", 0, "", "ANUAL", "2025", 0);

        counter.DebeReiniciar("2026").Should().BeTrue();
    }

    [Fact]
    public void DebeReiniciar_ForMensualWithDifferentPeriod_ShouldReturnTrue()
    {
        var counter = new ContadorNumeracion(SampleId, "DOC", "ORG001", "", 0, "", "MENSUAL", "2026-04", 0);

        counter.DebeReiniciar("2026-05").Should().BeTrue();
    }
}
