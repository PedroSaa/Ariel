using DocFlow.Application.DocDigital.Commands.RefreshTracking;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.DocDigital.Commands.RefreshTracking;

public class RefreshTrackingHandlerTests
{
    private readonly Mock<IDocDigitalService> _serviceMock = new();
    private readonly Mock<IDocDigitalDocumentoRepository> _ddRepoMock = new();
    private readonly RefreshTrackingHandler _handler;

    public RefreshTrackingHandlerTests()
    {
        _handler = new RefreshTrackingHandler(_serviceMock.Object, _ddRepoMock.Object);
    }

    [Fact]
    public async Task Should_Refresh_Single_Document_And_Update_Estado()
    {
        var documentoId = Guid.NewGuid();
        var dd = DocDigitalDocumento.Crear(Guid.NewGuid(), documentoId, "DD-001", "Cite");

        _ddRepoMock.Setup(r => r.GetByDocumentoIdAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(dd);
        _serviceMock.Setup(s => s.ObtenerEstadoAsync("DD-001", It.IsAny<CancellationToken>()))
            .ReturnsAsync(EstadoSeguimiento.Entregado);

        var cmd = new RefreshTrackingCommand(documentoId);
        var result = await _handler.Handle(cmd, CancellationToken.None);

        result.DocumentosActualizados.Should().Be(1);
        dd.Estado.Should().Be(EstadoSeguimiento.Entregado);
        _ddRepoMock.Verify(r => r.UpdateAsync(dd, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Should_Return_Zero_When_Document_Not_Found()
    {
        var documentoId = Guid.NewGuid();
        _ddRepoMock.Setup(r => r.GetByDocumentoIdAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((DocDigitalDocumento?)null);

        var cmd = new RefreshTrackingCommand(documentoId);
        var result = await _handler.Handle(cmd, CancellationToken.None);

        result.DocumentosActualizados.Should().Be(0);
    }

    [Fact]
    public async Task Should_Skip_When_Estado_Unchanged()
    {
        var documentoId = Guid.NewGuid();
        var dd = DocDigitalDocumento.Crear(Guid.NewGuid(), documentoId, "DD-002", "Cite");
        dd.ActualizarEstado(EstadoSeguimiento.Entregado);

        _ddRepoMock.Setup(r => r.GetByDocumentoIdAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(dd);
        _serviceMock.Setup(s => s.ObtenerEstadoAsync("DD-002", It.IsAny<CancellationToken>()))
            .ReturnsAsync(EstadoSeguimiento.Entregado);

        var cmd = new RefreshTrackingCommand(documentoId);
        var result = await _handler.Handle(cmd, CancellationToken.None);

        result.DocumentosActualizados.Should().Be(0);
        _ddRepoMock.Verify(r => r.UpdateAsync(It.IsAny<DocDigitalDocumento>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Should_Bulk_Refresh_All_Non_Archivado_Documents()
    {
        var dd1 = DocDigitalDocumento.Crear(Guid.NewGuid(), Guid.NewGuid(), "DD-A", "Cite A");
        var dd2 = DocDigitalDocumento.Crear(Guid.NewGuid(), Guid.NewGuid(), "DD-B", "Cite B");
        dd2.ActualizarEstado(EstadoSeguimiento.Entregado);

        _ddRepoMock.Setup(r => r.GetPendientesEnviadosAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<DocDigitalDocumento> { dd1, dd2 });
        _serviceMock.Setup(s => s.ObtenerEstadoAsync("DD-A", It.IsAny<CancellationToken>()))
            .ReturnsAsync(EstadoSeguimiento.Entregado);
        _serviceMock.Setup(s => s.ObtenerEstadoAsync("DD-B", It.IsAny<CancellationToken>()))
            .ReturnsAsync(EstadoSeguimiento.Lectura);

        var cmd = new RefreshTrackingCommand(); // bulk refresh
        var result = await _handler.Handle(cmd, CancellationToken.None);

        result.DocumentosActualizados.Should().Be(2);
        dd1.Estado.Should().Be(EstadoSeguimiento.Entregado);
        dd2.Estado.Should().Be(EstadoSeguimiento.Lectura);
    }

    [Fact]
    public async Task Should_Skip_Null_Estado_From_DocDigital()
    {
        var dd = DocDigitalDocumento.Crear(Guid.NewGuid(), Guid.NewGuid(), "DD-C", "Cite C");

        _ddRepoMock.Setup(r => r.GetPendientesEnviadosAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<DocDigitalDocumento> { dd });
        _serviceMock.Setup(s => s.ObtenerEstadoAsync("DD-C", It.IsAny<CancellationToken>()))
            .ReturnsAsync((EstadoSeguimiento?)null);

        var cmd = new RefreshTrackingCommand();
        var result = await _handler.Handle(cmd, CancellationToken.None);

        result.DocumentosActualizados.Should().Be(0);
    }

    [Fact]
    public async Task Should_Continue_Bulk_Refresh_When_One_Document_Fails()
    {
        var success = DocDigitalDocumento.Crear(Guid.NewGuid(), Guid.NewGuid(), "DD-SUCCESS", "Cite Success");
        var failure = DocDigitalDocumento.Crear(Guid.NewGuid(), Guid.NewGuid(), "DD-FAIL", "Cite Fail");
        var skipped = DocDigitalDocumento.Crear(Guid.NewGuid(), Guid.NewGuid(), "DD-SKIP", "Cite Skip");

        _ddRepoMock.Setup(r => r.GetPendientesEnviadosAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<DocDigitalDocumento> { success, failure, skipped });
        _serviceMock.Setup(s => s.ObtenerEstadoAsync("DD-SUCCESS", It.IsAny<CancellationToken>()))
            .ReturnsAsync(EstadoSeguimiento.Entregado);
        _serviceMock.Setup(s => s.ObtenerEstadoAsync("DD-FAIL", It.IsAny<CancellationToken>()))
            .ThrowsAsync(new TimeoutException("DocDigital timeout"));
        _serviceMock.Setup(s => s.ObtenerEstadoAsync("DD-SKIP", It.IsAny<CancellationToken>()))
            .ReturnsAsync((EstadoSeguimiento?)null);

        var result = await _handler.Handle(new RefreshTrackingCommand(), CancellationToken.None);

        result.DocumentosActualizados.Should().Be(1);
        result.Fallidos.Should().Be(1);
        result.Errores.Should().ContainSingle(e => e.Contains("DD-FAIL") && e.Contains("DocDigital timeout"));
        success.Estado.Should().Be(EstadoSeguimiento.Entregado);
        skipped.Estado.Should().Be(EstadoSeguimiento.Pendiente);
        _ddRepoMock.Verify(r => r.UpdateAsync(success, It.IsAny<CancellationToken>()), Times.Once);
        _ddRepoMock.Verify(r => r.UpdateAsync(failure, It.IsAny<CancellationToken>()), Times.Never);
        _ddRepoMock.Verify(r => r.UpdateAsync(skipped, It.IsAny<CancellationToken>()), Times.Never);
    }
}
