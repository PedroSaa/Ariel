using System.Net.Http;
using DocFlow.Application.DocDigital.Queries.GetDocDigitalBandeja;
using DocFlow.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.DocDigital.Queries.GetDocDigitalBandeja;

public class GetDocDigitalBandejaHandlerTests
{
    private readonly Mock<IDocDigitalService> _serviceMock = new();
    private readonly GetDocDigitalBandejaHandler _handler;

    public GetDocDigitalBandejaHandlerTests()
    {
        _handler = new GetDocDigitalBandejaHandler(_serviceMock.Object);
    }

    [Fact]
    public async Task Should_Return_Mapped_Items_From_Service()
    {
        var items = new List<DocDigitalBandejaItem>
        {
            new("DD-001", "Cite 1", "Ministerio A", new DateTime(2026, 5, 1)),
            new("DD-002", "Cite 2", "Ministerio B", new DateTime(2026, 5, 3)),
        };

        _serviceMock.Setup(s => s.ObtenerBandejaAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(items);

        var result = await _handler.Handle(new GetDocDigitalBandejaQuery(), CancellationToken.None);

        result.Should().HaveCount(2);
        result[0].DocDigitalId.Should().Be("DD-001");
        result[0].Cite.Should().Be("Cite 1");
        result[0].Remitente.Should().Be("Ministerio A");
        result[0].FechaRecepcion.Should().Be("2026-05-01");
        result[1].DocDigitalId.Should().Be("DD-002");
        result[1].FechaRecepcion.Should().Be("2026-05-03");
    }

    [Fact]
    public async Task Should_Return_Empty_List_When_Service_Returns_Empty()
    {
        _serviceMock.Setup(s => s.ObtenerBandejaAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<DocDigitalBandejaItem>());

        var result = await _handler.Handle(new GetDocDigitalBandejaQuery(), CancellationToken.None);

        result.Should().BeEmpty();
    }

    [Fact]
    public async Task Should_Map_Auth_Failure_To_Clear_Error()
    {
        _serviceMock.Setup(s => s.ObtenerBandejaAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new HttpRequestException("401 Unauthorized"));

        var act = () => _handler.Handle(new GetDocDigitalBandejaQuery(), CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("DocDigital authentication failed");
    }

    [Fact]
    public async Task Should_Map_Timeout_To_Gateway_Timeout_Style_Exception()
    {
        _serviceMock.Setup(s => s.ObtenerBandejaAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new TaskCanceledException("request timed out"));

        var act = () => _handler.Handle(new GetDocDigitalBandejaQuery(), CancellationToken.None);

        await act.Should().ThrowAsync<TimeoutException>()
            .WithMessage("DocDigital API timeout");
    }
}
