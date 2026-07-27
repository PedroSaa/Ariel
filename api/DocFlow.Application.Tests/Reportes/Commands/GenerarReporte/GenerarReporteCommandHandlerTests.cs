using DocFlow.Application.Documentos.Interfaces;
using DocFlow.Application.Reportes.Commands.GenerarReporte;
using DocFlow.Application.Reportes.DTOs;
using DocFlow.Application.Reportes.Interfaces;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using Moq;

namespace DocFlow.Application.Tests.Reportes.Commands.GenerarReporte;

public class GenerarReporteCommandHandlerTests
{
    private readonly Mock<IReporteQueryService> _queryServiceMock = new();
    private readonly Mock<IReporteRepository> _reporteRepoMock = new();
    private readonly Mock<IServiceProvider> _serviceProviderMock = new();
    private readonly Mock<IReportGenerator> _reportGeneratorMock = new();

    private GenerarReporteCommandHandler CreateSut() =>
        new(_queryServiceMock.Object, _reporteRepoMock.Object, _serviceProviderMock.Object);

    [Fact]
    public async Task Should_Return_ReporteDto_WithInlineData_WhenPantallaFormat()
    {
        // Arrange
        var command = new GenerarReporteCommand(
            TipoReporte.Correlativo,
            new FiltrosReporteDto { CorrelativoInicio = 1, CorrelativoFin = 10 },
            FormatoExportacion.Pantalla,
            Guid.NewGuid());

        var mockData = new List<Dictionary<string, object>>
        {
            new() { ["Correlativo"] = 1, ["Numero"] = "DOC-001" }
        };

        _queryServiceMock
            .Setup(s => s.QueryAsync(command.Tipo, It.IsAny<Domain.ValueObjects.FiltrosReporte>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockData);

        _reporteRepoMock
            .Setup(r => r.AddAsync(It.IsAny<Reporte>()))
            .Returns(Task.CompletedTask);

        var sut = CreateSut();

        // Act
        var result = await sut.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(command.Tipo.ToString(), result.Tipo);
        Assert.Equal(command.Formato.ToString(), result.Formato);
        Assert.NotNull(result.Datos);
        Assert.Single(result.Datos);
        Assert.Null(result.ArchivoRuta);
    }

    [Fact]
    public async Task Should_CallReportGenerator_WhenExcelFormat()
    {
        // Arrange
        var command = new GenerarReporteCommand(
            TipoReporte.Correlativo,
            new FiltrosReporteDto { CorrelativoInicio = 1, CorrelativoFin = 10 },
            FormatoExportacion.Excel,
            Guid.NewGuid());

        var mockData = new List<Dictionary<string, object>>
        {
            new() { ["Correlativo"] = 1, ["Numero"] = "DOC-001" }
        };

        _queryServiceMock
            .Setup(s => s.QueryAsync(command.Tipo, It.IsAny<Domain.ValueObjects.FiltrosReporte>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockData);

        _reporteRepoMock
            .Setup(r => r.AddAsync(It.IsAny<Reporte>()))
            .Returns(Task.CompletedTask);

        _reportGeneratorMock
            .Setup(g => g.GenerateAsync(It.IsAny<IReadOnlyList<Dictionary<string, object>>>(), It.IsAny<ReportExportMetadata>()))
            .ReturnsAsync(new byte[] { 0x01, 0x02, 0x03 });

        _serviceProviderMock
            .Setup(sp => sp.GetService(typeof(IServiceProviderIsService)))
            .Returns(null!);

        _serviceProviderMock
            .Setup(sp => sp.GetRequiredKeyedService(typeof(IReportGenerator), command.Formato.ToString()))
            .Returns(_reportGeneratorMock.Object);

        var sut = CreateSut();

        // Act
        var result = await sut.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(command.Formato.ToString(), result.Formato);
        Assert.NotNull(result.ArchivoRuta);
        Assert.Null(result.Datos);
        _reportGeneratorMock.Verify(
            g => g.GenerateAsync(It.IsAny<IReadOnlyList<Dictionary<string, object>>>(), It.IsAny<ReportExportMetadata>()),
            Times.Once);
    }

    [Fact]
    public async Task Should_PersistReporte_WithCorrectData()
    {
        // Arrange
        var command = new GenerarReporteCommand(
            TipoReporte.NoRecibidos,
            new FiltrosReporteDto { DepartamentoId = Guid.NewGuid() },
            FormatoExportacion.Pantalla,
            Guid.NewGuid());

        Reporte? capturedReporte = null;
        _queryServiceMock
            .Setup(s => s.QueryAsync(command.Tipo, It.IsAny<Domain.ValueObjects.FiltrosReporte>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Dictionary<string, object>>());
        _reporteRepoMock
            .Setup(r => r.AddAsync(It.IsAny<Reporte>()))
            .Callback<Reporte>(r => capturedReporte = r)
            .Returns(Task.CompletedTask);

        var sut = CreateSut();

        // Act
        var result = await sut.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotNull(capturedReporte);
        Assert.Equal(command.Tipo, capturedReporte!.Tipo);
        Assert.Equal(command.GeneradoPorId, capturedReporte.GeneradoPorId);
        Assert.Equal(command.Formato, capturedReporte.FormatoExportacion);
        Assert.Contains(command.Filtros.DepartamentoId.ToString()!, capturedReporte.Filtros);
    }
}
