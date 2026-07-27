using DocFlow.Application.Reportes.DTOs;
using DocFlow.Application.Reportes.Queries.GetReporte;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using Moq;

namespace DocFlow.Application.Tests.Reportes.Queries.GetReporte;

public class GetReporteQueryHandlerTests
{
    private readonly Mock<IReporteRepository> _repoMock = new();

    private GetReporteQueryHandler CreateSut() => new(_repoMock.Object);

    [Fact]
    public async Task Should_Return_ReporteDto_When_ReportExists()
    {
        // Arrange
        var reporteId = Guid.NewGuid();
        var generadoPorId = Guid.NewGuid();
        var reporte = Reporte.Crear(
            reporteId,
            TipoReporte.RangoFechas,
            """{"FechaInicio":"2025-01-01","FechaFin":"2025-06-30"}""",
            generadoPorId,
            FormatoExportacion.Excel);
        reporte.SetArchivoRuta("/tmp/report.xlsx");

        _repoMock
            .Setup(r => r.GetByIdAsync(reporteId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(reporte);

        var sut = CreateSut();

        // Act
        var result = await sut.Handle(new GetReporteQuery(reporteId), CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(reporteId, result.Id);
        Assert.Equal(TipoReporte.RangoFechas.ToString(), result.Tipo);
        Assert.Equal(reporte.Filtros, result.Filtros);
        Assert.Equal(generadoPorId, result.GeneradoPorId);
        Assert.Equal(FormatoExportacion.Excel.ToString(), result.Formato);
        Assert.Equal("/tmp/report.xlsx", result.ArchivoRuta);
        Assert.Null(result.Datos);
    }

    [Fact]
    public async Task Should_Throw_KeyNotFound_When_ReportNotExists()
    {
        // Arrange
        var reporteId = Guid.NewGuid();

        _repoMock
            .Setup(r => r.GetByIdAsync(reporteId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Reporte?)null);

        var sut = CreateSut();

        // Act & Assert
        var ex = await Assert.ThrowsAsync<KeyNotFoundException>(
            () => sut.Handle(new GetReporteQuery(reporteId), CancellationToken.None));
        Assert.Contains(reporteId.ToString(), ex.Message);
    }
}
