using DocFlow.Application.Reportes.Commands.GenerarReporte;
using DocFlow.Application.Reportes.DTOs;
using DocFlow.Domain.Enums;
using FluentValidation.TestHelper;

namespace DocFlow.Application.Tests.Reportes.Commands.GenerarReporte;

public class GenerarReporteCommandValidatorTests
{
    private readonly GenerarReporteValidator _sut = new();

    [Fact]
    public void Should_Pass_When_ValidCommand_WithAllRequiredFields()
    {
        var command = new GenerarReporteCommand(
            TipoReporte.Correlativo,
            new FiltrosReporteDto { CorrelativoInicio = 1, CorrelativoFin = 100 },
            FormatoExportacion.Pantalla,
            Guid.NewGuid());

        var result = _sut.TestValidate(command);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_Fail_When_NoFiltersProvided()
    {
        var command = new GenerarReporteCommand(
            TipoReporte.Correlativo,
            new FiltrosReporteDto(),
            FormatoExportacion.Pantalla,
            Guid.NewGuid());

        var result = _sut.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Filtros)
            .WithErrorMessage("Debe especificar al menos un filtro.");
    }

    [Fact]
    public void Should_Fail_When_DateRangeExceeds365Days()
    {
        var command = new GenerarReporteCommand(
            TipoReporte.RangoFechas,
            new FiltrosReporteDto
            {
                FechaInicio = DateTime.UtcNow.AddDays(-400),
                FechaFin = DateTime.UtcNow
            },
            FormatoExportacion.Pantalla,
            Guid.NewGuid());

        var result = _sut.TestValidate(command);
        Assert.Contains(result.Errors, e => e.ErrorMessage == "El rango de fechas no puede superar los 365 días.");
    }

    [Fact]
    public void Should_Fail_When_FechaInicio_After_FechaFin()
    {
        var command = new GenerarReporteCommand(
            TipoReporte.RangoFechas,
            new FiltrosReporteDto
            {
                FechaInicio = DateTime.UtcNow,
                FechaFin = DateTime.UtcNow.AddDays(-30)
            },
            FormatoExportacion.Pantalla,
            Guid.NewGuid());

        var result = _sut.TestValidate(command);
        Assert.Contains(result.Errors, e => e.ErrorMessage == "La fecha de inicio debe ser menor o igual a la fecha de fin.");
    }

    [Fact]
    public void Should_Pass_When_DateRange_Exactly365Days()
    {
        var command = new GenerarReporteCommand(
            TipoReporte.RangoFechas,
            new FiltrosReporteDto
            {
                FechaInicio = DateTime.UtcNow.AddDays(-365),
                FechaFin = DateTime.UtcNow
            },
            FormatoExportacion.Pantalla,
            Guid.NewGuid());

        var result = _sut.TestValidate(command);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_Fail_When_GeneradoPorId_Empty()
    {
        var command = new GenerarReporteCommand(
            TipoReporte.Correlativo,
            new FiltrosReporteDto { CorrelativoInicio = 1 },
            FormatoExportacion.Pantalla,
            Guid.Empty);

        var result = _sut.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.GeneradoPorId);
    }

    [Fact]
    public void Should_Pass_When_FechaFin_Only()
    {
        var command = new GenerarReporteCommand(
            TipoReporte.RangoFechas,
            new FiltrosReporteDto { FechaFin = DateTime.UtcNow },
            FormatoExportacion.Pantalla,
            Guid.NewGuid());

        var result = _sut.TestValidate(command);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
