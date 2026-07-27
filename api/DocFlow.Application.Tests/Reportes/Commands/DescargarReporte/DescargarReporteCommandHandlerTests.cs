using DocFlow.Application.Documentos.Interfaces;
using DocFlow.Application.Reportes.Commands.DescargarReporte;
using DocFlow.Application.Reportes.Interfaces;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using Moq;

namespace DocFlow.Application.Tests.Reportes.Commands.DescargarReporte;

public class DescargarReporteCommandHandlerTests
{
    private readonly Mock<IReporteRepository> _reporteRepoMock = new();
    private readonly Mock<IReporteQueryService> _queryServiceMock = new();
    private readonly Mock<IServiceProvider> _serviceProviderMock = new();
    private readonly Mock<IReportGenerator> _reportGeneratorMock = new();

    private DescargarReporteCommandHandler CreateSut() =>
        new(_reporteRepoMock.Object, _queryServiceMock.Object, _serviceProviderMock.Object);

    [Fact]
    public async Task Should_Return_Bytes_When_ReportExists_And_FormatExcel()
    {
        // Arrange
        var reporteId = Guid.NewGuid();
        var command = new DescargarReporteCommand(reporteId, FormatoExportacion.Excel);

        var reporte = Reporte.Crear(reporteId, TipoReporte.Correlativo, "{}", Guid.NewGuid(), FormatoExportacion.Pantalla);
        var mockData = new List<Dictionary<string, object>>
        {
            new() { ["Correlativo"] = 1, ["Numero"] = "DOC-001" }
        };

        _reporteRepoMock
            .Setup(r => r.GetByIdAsync(reporteId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(reporte);

        _queryServiceMock
            .Setup(s => s.QueryAsync(reporte.Tipo, It.IsAny<Domain.ValueObjects.FiltrosReporte>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockData);

        _reportGeneratorMock
            .Setup(g => g.GenerateAsync(It.IsAny<IReadOnlyList<Dictionary<string, object>>>(), It.IsAny<ReportExportMetadata>()))
            .ReturnsAsync(new byte[] { 0x10, 0x20, 0x30 });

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
        Assert.NotEmpty(result);
    }

    [Fact]
    public async Task Should_Throw_KeyNotFound_When_ReportNotExists()
    {
        // Arrange
        var command = new DescargarReporteCommand(Guid.NewGuid(), FormatoExportacion.Excel);

        _reporteRepoMock
            .Setup(r => r.GetByIdAsync(command.ReporteId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Reporte?)null);

        var sut = CreateSut();

        // Act & Assert
        var ex = await Assert.ThrowsAsync<KeyNotFoundException>(
            () => sut.Handle(command, CancellationToken.None));
        Assert.Contains(command.ReporteId.ToString(), ex.Message);
    }

    [Fact]
    public async Task Should_ReQuery_With_OriginalFilters()
    {
        // Arrange
        var reporteId = Guid.NewGuid();
        var command = new DescargarReporteCommand(reporteId, FormatoExportacion.PDF);

        var filtrosJson = """{"CorrelativoInicio":5,"CorrelativoFin":50}""";
        var reporte = Reporte.Crear(reporteId, TipoReporte.Correlativo, filtrosJson, Guid.NewGuid(), FormatoExportacion.Pantalla);

        _reporteRepoMock
            .Setup(r => r.GetByIdAsync(reporteId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(reporte);

        Domain.ValueObjects.FiltrosReporte? capturedFiltros = null;
        _queryServiceMock
            .Setup(s => s.QueryAsync(reporte.Tipo, It.IsAny<Domain.ValueObjects.FiltrosReporte>(), It.IsAny<CancellationToken>()))
            .Callback<TipoReporte, Domain.ValueObjects.FiltrosReporte, CancellationToken>((_, f, _) => capturedFiltros = f)
            .ReturnsAsync(new List<Dictionary<string, object>>());

        _reportGeneratorMock
            .Setup(g => g.GenerateAsync(It.IsAny<IReadOnlyList<Dictionary<string, object>>>(), It.IsAny<ReportExportMetadata>()))
            .ReturnsAsync(new byte[] { 0x01 });

        _serviceProviderMock
            .Setup(sp => sp.GetService(typeof(IServiceProviderIsService)))
            .Returns(null!);
        _serviceProviderMock
            .Setup(sp => sp.GetRequiredKeyedService(typeof(IReportGenerator), command.Formato.ToString()))
            .Returns(_reportGeneratorMock.Object);

        var sut = CreateSut();

        // Act
        await sut.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotNull(capturedFiltros);
        Assert.Equal(5, capturedFiltros!.CorrelativoInicio);
        Assert.Equal(50, capturedFiltros!.CorrelativoFin);
    }
}
