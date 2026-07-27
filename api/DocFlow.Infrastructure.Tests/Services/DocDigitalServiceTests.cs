using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Services;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace DocFlow.Infrastructure.Tests.Services;

public class DocDigitalServiceTests
{
    private readonly DocDigitalService _service;
    private readonly Mock<IDocDigitalAuthService> _authMock;
    private readonly Mock<ILogger<DocDigitalService>> _loggerMock;

    public DocDigitalServiceTests()
    {
        _authMock = new Mock<IDocDigitalAuthService>();
        _authMock.Setup(a => a.ObtenerTokenAsync(It.IsAny<CancellationToken>()))
                 .ReturnsAsync("stub-token-12345");

        _loggerMock = new Mock<ILogger<DocDigitalService>>();
        _service = new DocDigitalService(_authMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task ObtenerBandeja_ShouldReturnSampleItems()
    {
        var items = await _service.ObtenerBandejaAsync();

        items.Should().NotBeNull();
        items.Should().HaveCount(2);
        items[0].DocDigitalId.Should().Be("DD-SAMPLE-001");
        items[0].Cite.Should().Contain("Solicitud de Informe");
        items[0].Remitente.Should().Be("Ministerio de Hacienda");
        items[1].DocDigitalId.Should().Be("DD-SAMPLE-002");
    }

    [Fact]
    public async Task ObtenerBandeja_ShouldAuthenticateFirst()
    {
        await _service.ObtenerBandejaAsync();

        _authMock.Verify(a => a.ObtenerTokenAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RegistrarAsync_ShouldReturnResult()
    {
        var request = new DocDigitalRegistroRequest("DD-NEW-001", "Cite Test 001");

        var result = await _service.RegistrarAsync(request);

        result.Should().NotBeNull();
        result.DocDigitalId.Should().Be("DD-NEW-001");
        result.DocumentoId.Should().NotBeEmpty();
    }

    [Fact]
    public async Task RegistrarAsync_ShouldAuthenticate()
    {
        var request = new DocDigitalRegistroRequest("DD-NEW-002", "Cite Test 002");

        await _service.RegistrarAsync(request);

        _authMock.Verify(a => a.ObtenerTokenAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task EnviarAsync_ShouldNotThrow()
    {
        var pdfContent = new byte[] { 1, 2, 3, 4, 5 };

        var act = () => _service.EnviarAsync(Guid.NewGuid(), pdfContent);

        await act.Should().NotThrowAsync();
    }

    [Fact]
    public async Task EnviarAsync_ShouldAuthenticate()
    {
        await _service.EnviarAsync(Guid.NewGuid(), new byte[] { 1, 2, 3 });

        _authMock.Verify(a => a.ObtenerTokenAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ObtenerEstadoAsync_WithSampleId_ShouldReturnEntregado()
    {
        var estado = await _service.ObtenerEstadoAsync("DD-SAMPLE-001");

        estado.Should().Be(EstadoSeguimiento.Entregado);
    }

    [Fact]
    public async Task ObtenerEstadoAsync_WithUnknownId_ShouldReturnNull()
    {
        var estado = await _service.ObtenerEstadoAsync("DD-UNKNOWN-999");

        estado.Should().BeNull();
    }

    [Fact]
    public async Task DescargarPdfAsync_WithSampleId_ShouldReturnStream()
    {
        var stream = await _service.DescargarPdfAsync("DD-SAMPLE-001");

        stream.Should().NotBeNull();

        using var reader = new StreamReader(stream!);
        var content = await reader.ReadToEndAsync();
        content.Should().StartWith("%PDF-1.4");
    }

    [Fact]
    public async Task DescargarPdfAsync_WithUnknownId_ShouldReturnNull()
    {
        var stream = await _service.DescargarPdfAsync("DD-UNKNOWN-999");

        stream.Should().BeNull();
    }

    [Fact]
    public async Task DescargarPdfAsync_ShouldAuthenticate()
    {
        await _service.DescargarPdfAsync("DD-SAMPLE-001");

        _authMock.Verify(a => a.ObtenerTokenAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AllMethods_ShouldSupportCancellationToken()
    {
        using var cts = new CancellationTokenSource();

        var bandejaTask = _service.ObtenerBandejaAsync(cts.Token);
        var estadoTask = _service.ObtenerEstadoAsync("DD-SAMPLE-001", cts.Token);
        var pdfTask = _service.DescargarPdfAsync("DD-SAMPLE-001", cts.Token);
        var registrarTask = _service.RegistrarAsync(
            new DocDigitalRegistroRequest("DD-SAMPLE-003", "Cite"), cts.Token);
        var enviarTask = _service.EnviarAsync(Guid.NewGuid(), new byte[] { 1 }, cts.Token);

        await Task.WhenAll(bandejaTask, estadoTask, registrarTask, enviarTask, pdfTask);

        var bandejaResult = await bandejaTask;
        var estadoResult = await estadoTask;
        var registrarResult = await registrarTask;

        bandejaResult.Should().NotBeNull();
        estadoResult.Should().Be(EstadoSeguimiento.Entregado);
        registrarResult.Should().NotBeNull();
    }
}
