using DocFlow.Infrastructure.Services;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace DocFlow.Infrastructure.Tests.Services;

public class StubFirmaGobServiceTests
{
    private static StubFirmaGobService BuildService(bool rejectFirma = false)
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["FirmaGob:StubRejectFirma"] = rejectFirma.ToString().ToLower()
            })
            .Build();

        return new StubFirmaGobService(config);
    }

    [Fact]
    public async Task SolicitarTicket_Returns_Success_With_ExternalId()
    {
        var service = BuildService();

        var result = await service.SolicitarTicket(Guid.NewGuid(), Guid.NewGuid());

        result.Success.Should().BeTrue();
        result.Error.Should().BeNull();
        result.ExternalTicketId.Should().StartWith("FGOB-");
    }

    [Fact]
    public async Task SolicitarTicket_Generates_Unique_ExternalId_Each_Call()
    {
        var service = BuildService();

        var result1 = await service.SolicitarTicket(Guid.NewGuid(), Guid.NewGuid());
        var result2 = await service.SolicitarTicket(Guid.NewGuid(), Guid.NewGuid());

        result1.ExternalTicketId.Should().NotBe(result2.ExternalTicketId);
    }

    [Fact]
    public async Task ValidarFirma_Returns_Firmado_True_When_StubRejectFirma_Is_False()
    {
        var service = BuildService(rejectFirma: false);

        var result = await service.ValidarFirma("FGOB-test");

        result.Firmado.Should().BeTrue();
        result.Success.Should().BeTrue();
        result.Error.Should().BeNull();
    }

    [Fact]
    public async Task ValidarFirma_Returns_Firmado_False_When_StubRejectFirma_Is_True()
    {
        var service = BuildService(rejectFirma: true);

        var result = await service.ValidarFirma("FGOB-test");

        result.Firmado.Should().BeFalse();
        result.Success.Should().BeTrue();
        result.Error.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task ConsultarEstado_Returns_Pendiente_By_Default()
    {
        var service = BuildService();

        var result = await service.ConsultarEstado("FGOB-test");

        result.Estado.Should().Be("Pendiente");
        result.Success.Should().BeTrue();
    }
}
