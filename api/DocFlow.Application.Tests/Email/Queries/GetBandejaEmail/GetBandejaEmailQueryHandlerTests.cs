using DocFlow.Application.Email.DTOs;
using DocFlow.Application.Email.Queries.GetBandejaEmail;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.Email.Queries.GetBandejaEmail;

public class GetBandejaEmailQueryHandlerTests
{
    private readonly Mock<IEmailRepository> _repoMock = new();
    private readonly Mock<IEmailClientService> _clientMock = new();
    private readonly GetBandejaEmailHandler _handler;

    public GetBandejaEmailQueryHandlerTests()
    {
        _handler = new GetBandejaEmailHandler(_repoMock.Object, _clientMock.Object);
    }

    [Fact]
    public async Task Should_Return_Unread_Items_For_Active_Account()
    {
        var cuentaId = Guid.NewGuid();
        var cuenta = EmailCuenta.Crear(
            cuentaId, "Correo", ProtocoloEmail.Imap,
            "mail.cl", 993, true, "user@cl", "secret");

        _repoMock.Setup(r => r.GetCuentaByIdAsync(cuentaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cuenta);

        var inboxItems = new List<EmailInboxItem>
        {
            new("msg-1", "remitente@cl", "Asunto 1", "Preview 1", DateTime.UtcNow, false, []),
            new("msg-2", "otro@cl", "Asunto 2", "Preview 2", DateTime.UtcNow, true, [])
        };

        _clientMock.Setup(c => c.GetUnreadAsync(cuenta, It.IsAny<CancellationToken>()))
            .ReturnsAsync(inboxItems);

        var query = new GetBandejaEmailQuery(cuentaId);
        var result = await _handler.Handle(query, CancellationToken.None);

        result.Should().NotBeNull();
        result.Should().HaveCount(2);

        var first = result[0];
        first.MessageId.Should().Be("msg-1");
        first.From.Should().Be("remitente@cl");
        first.Subject.Should().Be("Asunto 1");
        first.BodyPreview.Should().Be("Preview 1");
        first.HasAttachments.Should().BeFalse();

        var second = result[1];
        second.MessageId.Should().Be("msg-2");
        second.HasAttachments.Should().BeTrue();

        _clientMock.Verify(c => c.GetUnreadAsync(cuenta, It.IsAny<CancellationToken>()), Times.Once);
    }
}
