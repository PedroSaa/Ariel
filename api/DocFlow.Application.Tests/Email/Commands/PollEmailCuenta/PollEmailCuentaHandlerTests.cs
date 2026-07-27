using DocFlow.Application.Email.Commands.PollEmailCuenta;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.Email.Commands.PollEmailCuenta;

public class PollEmailCuentaHandlerTests
{
    private readonly Mock<IEmailRepository> _repoMock = new();
    private readonly Mock<IEmailClientService> _clientMock = new();
    private readonly PollEmailCuentaHandler _handler;

    public PollEmailCuentaHandlerTests()
    {
        _handler = new PollEmailCuentaHandler(_repoMock.Object, _clientMock.Object);
    }

    [Fact]
    public async Task Should_Import_Unread_Messages_Idempotently()
    {
        var cuentaId = Guid.NewGuid();
        var cuenta = EmailCuenta.Crear(
            cuentaId, "Correo", ProtocoloEmail.Imap,
            "mail.cl", 993, true, "user@cl", "secret");

        _repoMock.Setup(r => r.GetCuentaByIdAsync(cuentaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cuenta);

        var inboxItems = new List<EmailInboxItem>
        {
            new("msg-new-1", "a@cl", "Subject A", "Preview A", DateTime.UtcNow, false, []),
            new("msg-new-2", "b@cl", "Subject B", "Preview B", DateTime.UtcNow, true, [])
        };

        _clientMock.Setup(c => c.GetUnreadAsync(cuenta, It.IsAny<CancellationToken>()))
            .ReturnsAsync(inboxItems);

        // No duplicates
        _repoMock.Setup(r => r.ExistsMensajeAsync(cuentaId, It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        EmailPollingLog? savedLog = null;
        _repoMock.Setup(r => r.AddPollingLogAsync(It.IsAny<EmailPollingLog>(), It.IsAny<CancellationToken>()))
            .Callback<EmailPollingLog, CancellationToken>((log, _) => savedLog = log);

        var cmd = new PollEmailCuentaCommand(cuentaId);
        var result = await _handler.Handle(cmd, CancellationToken.None);

        result.Should().NotBeNull();
        result.CuentaId.Should().Be(cuentaId);
        result.IniciadoEn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        result.FinalizadoEn.Should().NotBeNull();

        savedLog.Should().NotBeNull();
        savedLog!.Recibidos.Should().Be(2); // both new
        savedLog.Procesados.Should().Be(0);
        savedLog.Errores.Should().Be(0);

        _repoMock.Verify(r => r.AddMensajeAsync(It.IsAny<EmailMensaje>(), It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    [Fact]
    public async Task Should_Skip_Duplicates_During_Import()
    {
        var cuentaId = Guid.NewGuid();
        var cuenta = EmailCuenta.Crear(
            cuentaId, "Correo", ProtocoloEmail.Imap,
            "mail.cl", 993, true, "user@cl", "secret");

        _repoMock.Setup(r => r.GetCuentaByIdAsync(cuentaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cuenta);

        var inboxItems = new List<EmailInboxItem>
        {
            new("msg-existing", "a@cl", "Existing", "Preview", DateTime.UtcNow, false, []),
            new("msg-new", "b@cl", "New", "Preview", DateTime.UtcNow, false, [])
        };

        _clientMock.Setup(c => c.GetUnreadAsync(cuenta, It.IsAny<CancellationToken>()))
            .ReturnsAsync(inboxItems);

        // First message already exists
        _repoMock.Setup(r => r.ExistsMensajeAsync(cuentaId, "msg-existing", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _repoMock.Setup(r => r.ExistsMensajeAsync(cuentaId, "msg-new", It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        EmailPollingLog? savedLog = null;
        _repoMock.Setup(r => r.AddPollingLogAsync(It.IsAny<EmailPollingLog>(), It.IsAny<CancellationToken>()))
            .Callback<EmailPollingLog, CancellationToken>((log, _) => savedLog = log);

        var cmd = new PollEmailCuentaCommand(cuentaId);
        var result = await _handler.Handle(cmd, CancellationToken.None);

        result.Should().NotBeNull();
        savedLog!.Recibidos.Should().Be(1); // only new one counted as received
        savedLog.Procesados.Should().Be(1); // existing counted as processed (idempotent)

        _repoMock.Verify(r => r.AddMensajeAsync(It.IsAny<EmailMensaje>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Should_Create_PollingLog_With_Error_When_Client_Fails()
    {
        var cuentaId = Guid.NewGuid();
        var cuenta = EmailCuenta.Crear(
            cuentaId, "Correo", ProtocoloEmail.Imap,
            "mail.cl", 993, true, "user@cl", "secret");

        _repoMock.Setup(r => r.GetCuentaByIdAsync(cuentaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cuenta);

        _clientMock.Setup(c => c.GetUnreadAsync(cuenta, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Connection refused"));

        EmailPollingLog? savedLog = null;
        _repoMock.Setup(r => r.AddPollingLogAsync(It.IsAny<EmailPollingLog>(), It.IsAny<CancellationToken>()))
            .Callback<EmailPollingLog, CancellationToken>((log, _) => savedLog = log);

        var cmd = new PollEmailCuentaCommand(cuentaId);
        var result = await _handler.Handle(cmd, CancellationToken.None);

        result.Should().NotBeNull();
        savedLog!.Errores.Should().Be(1);
        savedLog.ErrorMensaje.Should().Contain("Connection refused");
    }

    [Fact]
    public async Task Should_Throw_When_Account_Not_Found()
    {
        var cuentaId = Guid.NewGuid();

        _repoMock.Setup(r => r.GetCuentaByIdAsync(cuentaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((EmailCuenta?)null);

        var cmd = new PollEmailCuentaCommand(cuentaId);
        var act = async () => await _handler.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }

    [Fact]
    public async Task Should_Throw_When_Account_Inactive()
    {
        var cuentaId = Guid.NewGuid();
        var cuenta = EmailCuenta.Crear(
            cuentaId, "Inactiva", ProtocoloEmail.Imap,
            "mail.cl", 993, true, "user@cl", "secret");
        cuenta.Desactivar();

        _repoMock.Setup(r => r.GetCuentaByIdAsync(cuentaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cuenta);

        var cmd = new PollEmailCuentaCommand(cuentaId);
        var act = async () => await _handler.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*no está activa*");
    }
}
