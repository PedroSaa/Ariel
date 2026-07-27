using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Infrastructure.Services;
using FluentAssertions;
using Microsoft.Extensions.Options;
using Xunit;

namespace DocFlow.Infrastructure.Tests.Services;

public class StubEmailClientServiceTests
{
    [Fact]
    public async Task TestConnectionAsync_Should_Fail_For_Inactive_Account()
    {
        var cuenta = CreateCuenta();
        cuenta.Desactivar();
        var service = new StubEmailClientService(Options.Create(new EmailOptions()));

        var result = await service.TestConnectionAsync(cuenta);

        result.Success.Should().BeFalse();
    }

    [Fact]
    public async Task GetUnreadAsync_Should_Return_Configured_Items()
    {
        var service = new StubEmailClientService(Options.Create(new EmailOptions
        {
            StubInbox =
            [
                new StubInboxItemOptions
                {
                    MessageId = "configured-1",
                    From = "a@example.com",
                    Subject = "Asunto",
                    BodyPreview = "Preview",
                    HasAttachments = true,
                }
            ]
        }));

        var result = await service.GetUnreadAsync(CreateCuenta());

        result.Should().ContainSingle();
        result[0].MessageId.Should().Be("configured-1");
        result[0].HasAttachments.Should().BeTrue();
    }

    private static EmailCuenta CreateCuenta()
    {
        return EmailCuenta.Crear(
            Guid.NewGuid(), "Mesa de partes", ProtocoloEmail.Imap, "imap.example.com",
            993, true, "mesa@example.com", "secret-ref");
    }
}
