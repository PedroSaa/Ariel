using System.Reflection;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.BackgroundJobs;
using DocFlow.Infrastructure.Services;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

namespace DocFlow.Infrastructure.Tests.BackgroundJobs;

public class EmailPollingServiceTests
{
    private readonly Mock<IEmailRepository> _repositoryMock = new();
    private readonly Mock<IEmailClientService> _clientMock = new();
    private readonly Mock<ILogger<EmailPollingService>> _loggerMock = new();
    private readonly FakePollingDelayProvider _delayProvider = new();

    [Fact]
    public async Task PollCycleAsync_Should_Import_Unread_Messages_Idempotently_And_Log_Counts()
    {
        var cuenta = CreateCuenta();
        var known = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "msg-known" };
        var logs = new List<EmailPollingLog>();

        _repositoryMock.Setup(r => r.GetCuentasAsync(false, It.IsAny<CancellationToken>()))
            .ReturnsAsync([cuenta]);
        _repositoryMock.Setup(r => r.ExistsMensajeAsync(cuenta.Id, It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Guid _, string messageId, CancellationToken _) => known.Contains(messageId));
        _repositoryMock.Setup(r => r.AddMensajeAsync(It.IsAny<EmailMensaje>(), It.IsAny<CancellationToken>()))
            .Callback<EmailMensaje, CancellationToken>((mensaje, _) => known.Add(mensaje.MessageId))
            .Returns(Task.CompletedTask);
        _repositoryMock.Setup(r => r.AddPollingLogAsync(It.IsAny<EmailPollingLog>(), It.IsAny<CancellationToken>()))
            .Callback<EmailPollingLog, CancellationToken>((log, _) => logs.Add(log))
            .Returns(Task.CompletedTask);
        _clientMock.Setup(c => c.GetUnreadAsync(cuenta, It.IsAny<CancellationToken>()))
            .ReturnsAsync([
                CreateInboxItem("msg-known"),
                CreateInboxItem("msg-new")
            ]);
        var service = CreateService();

        await InvokePollCycleAsync(service);
        await InvokePollCycleAsync(service);

        _repositoryMock.Verify(r => r.AddMensajeAsync(It.Is<EmailMensaje>(m => m.MessageId == "msg-new"), It.IsAny<CancellationToken>()), Times.Once);
        logs.Should().HaveCount(2);
        logs[0].Recibidos.Should().Be(2);
        logs[0].Procesados.Should().Be(1);
        logs[0].Errores.Should().Be(0);
    }

    [Fact]
    public async Task PollCycleAsync_Should_Retry_With_Backoff_And_Write_Final_Error_Log()
    {
        var cuenta = CreateCuenta();
        var logs = new List<EmailPollingLog>();
        _repositoryMock.Setup(r => r.GetCuentasAsync(false, It.IsAny<CancellationToken>()))
            .ReturnsAsync([cuenta]);
        _repositoryMock.Setup(r => r.AddPollingLogAsync(It.IsAny<EmailPollingLog>(), It.IsAny<CancellationToken>()))
            .Callback<EmailPollingLog, CancellationToken>((log, _) => logs.Add(log))
            .Returns(Task.CompletedTask);
        _clientMock.Setup(c => c.GetUnreadAsync(cuenta, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("mailbox unavailable"));
        var service = CreateService(new EmailOptions { Polling = new PollingOptions { MaxRetries = 2 } });

        await InvokePollCycleAsync(service);

        _clientMock.Verify(c => c.GetUnreadAsync(cuenta, It.IsAny<CancellationToken>()), Times.Exactly(3));
        _delayProvider.Delays.Should().Equal(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(2));
        logs.Should().ContainSingle();
        logs[0].Errores.Should().Be(1);
        logs[0].ErrorMensaje.Should().Contain("mailbox unavailable");
    }

    private EmailPollingService CreateService(EmailOptions? options = null)
    {
        var serviceProviderMock = new Mock<IServiceProvider>();
        serviceProviderMock.Setup(sp => sp.GetService(typeof(IEmailRepository))).Returns(_repositoryMock.Object);
        serviceProviderMock.Setup(sp => sp.GetService(typeof(IEmailClientService))).Returns(_clientMock.Object);

        var scopeMock = new Mock<IServiceScope>();
        scopeMock.Setup(s => s.ServiceProvider).Returns(serviceProviderMock.Object);

        var scopeFactoryMock = new Mock<IServiceScopeFactory>();
        scopeFactoryMock.Setup(sf => sf.CreateScope()).Returns(scopeMock.Object);

        return new EmailPollingService(
            scopeFactoryMock.Object,
            Options.Create(options ?? new EmailOptions()),
            _loggerMock.Object,
            _delayProvider);
    }

    private static async Task InvokePollCycleAsync(EmailPollingService service)
    {
        var method = typeof(EmailPollingService).GetMethod(
            "PollCycleAsync",
            BindingFlags.Instance | BindingFlags.NonPublic);

        method.Should().NotBeNull();
        var task = (Task)method!.Invoke(service, [CancellationToken.None])!;
        await task;
    }

    private static EmailCuenta CreateCuenta()
    {
        return EmailCuenta.Crear(
            Guid.NewGuid(), "Mesa", ProtocoloEmail.Imap, "imap.example.com",
            993, true, "mesa@example.com", "secret-ref");
    }

    private static EmailInboxItem CreateInboxItem(string messageId)
    {
        return new EmailInboxItem(
            messageId, "a@example.com", "Asunto", "Preview", DateTime.UtcNow, false, []);
    }

    private sealed class FakePollingDelayProvider : IPollingDelayProvider
    {
        public DateTime UtcNow { get; } = new(2026, 5, 13, 12, 0, 0, DateTimeKind.Utc);
        public List<TimeSpan> Delays { get; } = [];

        public Task DelayAsync(TimeSpan delay, CancellationToken cancellationToken)
        {
            Delays.Add(delay);
            return Task.CompletedTask;
        }
    }
}
