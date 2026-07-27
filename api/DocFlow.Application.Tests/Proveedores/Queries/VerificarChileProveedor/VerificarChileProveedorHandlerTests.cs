using DocFlow.Application.Proveedores.Queries.VerificarChileProveedor;
using DocFlow.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.Proveedores.Queries.VerificarChileProveedor;

public class VerificarChileProveedorHandlerTests
{
    private readonly Mock<IChileProveedorService> _chileProveedorMock = new();
    private readonly VerificarChileProveedorHandler _handler;

    public VerificarChileProveedorHandlerTests()
    {
        _handler = new VerificarChileProveedorHandler(_chileProveedorMock.Object);
    }

    [Fact]
    public async Task Should_Return_Found_When_Service_Returns_Result()
    {
        _chileProveedorMock.Setup(s => s.ConsultarPorRutAsync("12345678-5", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ChileProveedorResult("Acme Chile SA", "Construcción Civil", "Av. Providencia 123"));

        var query = new VerificarChileProveedorQuery("12345678-5");
        var result = await _handler.Handle(query, CancellationToken.None);

        result.Encontrado.Should().BeTrue();
        result.RazonSocial.Should().Be("Acme Chile SA");
        result.Giro.Should().Be("Construcción Civil");
        result.Direccion.Should().Be("Av. Providencia 123");
        result.Advertencia.Should().BeNull();
    }

    [Fact]
    public async Task Should_Return_Not_Found_When_Service_Returns_Null()
    {
        _chileProveedorMock.Setup(s => s.ConsultarPorRutAsync("99999999-9", It.IsAny<CancellationToken>()))
            .ReturnsAsync((ChileProveedorResult?)null);

        var query = new VerificarChileProveedorQuery("99999999-9");
        var result = await _handler.Handle(query, CancellationToken.None);

        result.Encontrado.Should().BeFalse();
        result.Advertencia.Should().Be("No encontrado en ChileProveedor");
    }

    [Fact]
    public async Task Should_Return_Unavailable_When_Service_Throws()
    {
        _chileProveedorMock.Setup(s => s.ConsultarPorRutAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new HttpRequestException("Connection refused"));

        var query = new VerificarChileProveedorQuery("12345678-5");
        var result = await _handler.Handle(query, CancellationToken.None);

        result.Encontrado.Should().BeFalse();
        result.Advertencia.Should().Be("ChileProveedor no disponible");
    }

    [Fact]
    public async Task Should_Pass_Correct_Rut_To_Service()
    {
        string? capturedRut = null;
        _chileProveedorMock.Setup(s => s.ConsultarPorRutAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .Callback<string, CancellationToken>((rut, ct) => capturedRut = rut)
            .ReturnsAsync((ChileProveedorResult?)null);

        var query = new VerificarChileProveedorQuery("60803000-K");
        await _handler.Handle(query, CancellationToken.None);

        capturedRut.Should().Be("60803000-K");
    }
}
