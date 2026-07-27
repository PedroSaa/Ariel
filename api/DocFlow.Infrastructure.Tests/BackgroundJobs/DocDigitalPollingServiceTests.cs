using System.Reflection;
using System.Net.Http;
using DocFlow.Application.DocDigital.Commands.RegistrarDocDigital;
using DocFlow.Application.DocDigital.DTOs;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.BackgroundJobs;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace DocFlow.Infrastructure.Tests.BackgroundJobs;

public class DocDigitalPollingServiceTests
{
    private readonly Mock<IDocDigitalService> _docDigitalServiceMock = new();
    private readonly Mock<IDocDigitalAuthService> _authServiceMock = new();
    private readonly Mock<IDocDigitalDocumentoRepository> _repositoryMock = new();
    private readonly Mock<ISePersonalRepository> _personalRepositoryMock = new();
    private readonly Mock<ISeUsuariRepository> _usuarioRepositoryMock = new();
    private readonly Mock<IMediator> _mediatorMock = new();
    private readonly Mock<ILogger<DocDigitalPollingService>> _loggerMock = new();
    private readonly FakePollingDelayProvider _delayProvider = new();
    private readonly IConfiguration _configuration = new ConfigurationBuilder()
        .AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["DocDigital:PollingIntervalMinutes"] = "15",
            ["DocDigital:SystemUserEmail"] = "system@docflow.cl",
        })
        .Build();

    private readonly SePersonal _systemPersonal;
    private readonly SeUsuari _systemUser;

    public DocDigitalPollingServiceTests()
    {
        _systemPersonal = SePersonal.Crear("systemdocdigital", "System DocDigital", correo: "system@docflow.cl");
        _systemUser = SeUsuari.Crear(Guid.NewGuid(), _systemPersonal.Usucod, "hash", rolId: null);
        _systemUser.VincularPersonal(_systemPersonal);

        _personalRepositoryMock.Setup(r => r.GetByCorreoAsync("system@docflow.cl", It.IsAny<CancellationToken>()))
            .ReturnsAsync(_systemPersonal);
        _usuarioRepositoryMock.Setup(r => r.GetByUsucodAsync(_systemPersonal.Usucod, It.IsAny<CancellationToken>()))
            .ReturnsAsync(_systemUser);
    }

    [Fact]
    public async Task PollCycle_Should_Read_Bandeja_And_Auto_Register_New_Items_Idempotently()
    {
        var knownDocDigitalIds = new HashSet<string>();
        var registeredCommands = new List<RegistrarDocDigitalCommand>();
        var inbox = new List<DocDigitalBandejaItem>
        {
            new("DD-NEW-001", "Cite 1", "Ministerio A", new DateTime(2026, 5, 1)),
            new("DD-NEW-002", "Cite 2", "Ministerio B", new DateTime(2026, 5, 2)),
        };

        _authServiceMock.Setup(a => a.ObtenerTokenAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync("token");
        _docDigitalServiceMock.Setup(s => s.ObtenerBandejaAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(inbox);
        _repositoryMock.Setup(r => r.GetByDocDigitalIdAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((string docDigitalId, CancellationToken _) =>
                knownDocDigitalIds.Contains(docDigitalId)
                    ? DocDigitalDocumento.Crear(Guid.NewGuid(), Guid.NewGuid(), docDigitalId, $"Cite {docDigitalId}")
                    : (DocDigitalDocumento?)null);
        _mediatorMock.Setup(m => m.Send(It.IsAny<IRequest<DocDigitalDocumentoDto>>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<DocDigitalDocumentoDto>, CancellationToken>((request, _) =>
            {
                var command = (RegistrarDocDigitalCommand)request;
                registeredCommands.Add(command);
                knownDocDigitalIds.Add(command.DocDigitalId);
            })
            .ReturnsAsync((IRequest<DocDigitalDocumentoDto> request, CancellationToken _) =>
            {
                var command = (RegistrarDocDigitalCommand)request;
                return new DocDigitalDocumentoDto(
                    Guid.NewGuid(), Guid.NewGuid(), command.DocDigitalId, command.Cite,
                    EstadoSeguimiento.Pendiente.ToString(), DateTime.UtcNow);
            });

        var service = CreateService();

        await InvokePollCycleAsync(service);
        await InvokePollCycleAsync(service);

        _docDigitalServiceMock.Verify(s => s.ObtenerBandejaAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));
        _mediatorMock.Verify(m => m.Send(It.Is<IRequest<DocDigitalDocumentoDto>>(request =>
            request.GetType() == typeof(RegistrarDocDigitalCommand)), It.IsAny<CancellationToken>()), Times.Exactly(2));
        registeredCommands.Should().ContainSingle(command => command.DocDigitalId == "DD-NEW-001");
        registeredCommands.Should().ContainSingle(command => command.DocDigitalId == "DD-NEW-002");
    }

    [Fact]
    public async Task ExecuteAsync_Should_Use_Configured_Polling_Interval_For_Loop_Delay()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["DocDigital:PollingIntervalMinutes"] = "2",
                ["DocDigital:SystemUserEmail"] = "system@docflow.cl",
            })
            .Build();
        using var cts = new CancellationTokenSource();

        _authServiceMock.Setup(a => a.ObtenerTokenAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync("token");
        _docDigitalServiceMock.Setup(s => s.ObtenerBandejaAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<DocDigitalBandejaItem>());

        _delayProvider.OnDelay = delay =>
        {
            if (delay == TimeSpan.FromMinutes(2))
            {
                cts.Cancel();
            }
        };

        var service = CreateService(configuration);

        await InvokeExecuteAsync(service, cts.Token);

        _delayProvider.Delays.Should().ContainSingle().Which.Should().Be(TimeSpan.FromMinutes(2));
        _docDigitalServiceMock.Verify(s => s.ObtenerBandejaAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task PollCycle_Should_Open_Circuit_Skip_Until_Cooldown_Then_Close_After_Successful_Probe()
    {
        _authServiceMock.SetupSequence(a => a.ObtenerTokenAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new HttpRequestException("401 Unauthorized"))
            .ThrowsAsync(new HttpRequestException("401 Unauthorized"))
            .ThrowsAsync(new HttpRequestException("401 Unauthorized"))
            .ThrowsAsync(new HttpRequestException("401 Unauthorized"))
            .ReturnsAsync("token");
        _docDigitalServiceMock.Setup(s => s.ObtenerBandejaAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<DocDigitalBandejaItem>());
        var service = CreateService();

        await InvokePollCycleAsync(service);

        _authServiceMock.Verify(a => a.ObtenerTokenAsync(It.IsAny<CancellationToken>()), Times.Exactly(4));
        GetPrivateField<int>(service, "_consecutiveAuthFailures").Should().BeGreaterThanOrEqualTo(3);
        GetPrivateField<DateTime?>(service, "_circuitOpenedAtUtc").Should().NotBeNull();
        _docDigitalServiceMock.Verify(s => s.ObtenerBandejaAsync(It.IsAny<CancellationToken>()), Times.Never);

        await InvokePollCycleAsync(service);

        _authServiceMock.Verify(a => a.ObtenerTokenAsync(It.IsAny<CancellationToken>()), Times.Exactly(4));
        _docDigitalServiceMock.Verify(s => s.ObtenerBandejaAsync(It.IsAny<CancellationToken>()), Times.Never);

        _delayProvider.Advance(TimeSpan.FromMinutes(5));
        await InvokePollCycleAsync(service);

        _authServiceMock.Verify(a => a.ObtenerTokenAsync(It.IsAny<CancellationToken>()), Times.Exactly(5));
        _docDigitalServiceMock.Verify(s => s.ObtenerBandejaAsync(It.IsAny<CancellationToken>()), Times.Once);
        GetPrivateField<int>(service, "_consecutiveAuthFailures").Should().Be(0);
        GetPrivateField<DateTime?>(service, "_circuitOpenedAtUtc").Should().BeNull();
    }

    [Fact]
    public async Task PollCycle_Should_Open_Circuit_After_Auth_Threshold_And_Skip_Subsequent_Poll()
    {
        _authServiceMock.Setup(a => a.ObtenerTokenAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new HttpRequestException("401 Unauthorized"));
        var service = CreateService();

        await InvokePollCycleAsync(service);
        await InvokePollCycleAsync(service);

        GetPrivateField<int>(service, "_consecutiveAuthFailures").Should().BeGreaterThanOrEqualTo(3);
        GetPrivateField<DateTime?>(service, "_circuitOpenedAtUtc").Should().NotBeNull();
        _authServiceMock.Verify(a => a.ObtenerTokenAsync(It.IsAny<CancellationToken>()), Times.Exactly(4));
        _docDigitalServiceMock.Verify(s => s.ObtenerBandejaAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task PollCycle_Should_Retry_With_Backoff_After_Transient_Auth_Failure()
    {
        _authServiceMock.SetupSequence(a => a.ObtenerTokenAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new HttpRequestException("token endpoint unavailable"))
            .ReturnsAsync("token");
        _docDigitalServiceMock.Setup(s => s.ObtenerBandejaAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<DocDigitalBandejaItem>());

        var service = CreateService();

        await InvokePollCycleAsync(service);

        _authServiceMock.Verify(a => a.ObtenerTokenAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));
        _docDigitalServiceMock.Verify(s => s.ObtenerBandejaAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    private DocDigitalPollingService CreateService(IConfiguration? configuration = null)
    {
        var serviceProviderMock = new Mock<IServiceProvider>();
        serviceProviderMock.Setup(sp => sp.GetService(typeof(IDocDigitalService))).Returns(_docDigitalServiceMock.Object);
        serviceProviderMock.Setup(sp => sp.GetService(typeof(IDocDigitalDocumentoRepository))).Returns(_repositoryMock.Object);
        serviceProviderMock.Setup(sp => sp.GetService(typeof(ISePersonalRepository))).Returns(_personalRepositoryMock.Object);
        serviceProviderMock.Setup(sp => sp.GetService(typeof(ISeUsuariRepository))).Returns(_usuarioRepositoryMock.Object);
        serviceProviderMock.Setup(sp => sp.GetService(typeof(IMediator))).Returns(_mediatorMock.Object);

        var scopeMock = new Mock<IServiceScope>();
        scopeMock.Setup(s => s.ServiceProvider).Returns(serviceProviderMock.Object);

        var scopeFactoryMock = new Mock<IServiceScopeFactory>();
        scopeFactoryMock.Setup(sf => sf.CreateScope()).Returns(scopeMock.Object);

        return new DocDigitalPollingService(
            scopeFactoryMock.Object,
            _authServiceMock.Object,
            configuration ?? _configuration,
            _loggerMock.Object,
            _delayProvider);
    }

    private static async Task InvokeExecuteAsync(DocDigitalPollingService service, CancellationToken cancellationToken)
    {
        var method = typeof(DocDigitalPollingService).GetMethod(
            "ExecuteAsync",
            BindingFlags.Instance | BindingFlags.NonPublic);

        method.Should().NotBeNull();
        var task = (Task)method!.Invoke(service, [cancellationToken])!;
        await task;
    }

    private static async Task InvokePollCycleAsync(DocDigitalPollingService service)
    {
        var method = typeof(DocDigitalPollingService).GetMethod(
            "PollCycleAsync",
            BindingFlags.Instance | BindingFlags.NonPublic);

        method.Should().NotBeNull();
        var task = (Task)method!.Invoke(service, [CancellationToken.None])!;
        await task;
    }

    private static T GetPrivateField<T>(DocDigitalPollingService service, string fieldName)
    {
        var field = typeof(DocDigitalPollingService).GetField(
            fieldName,
            BindingFlags.Instance | BindingFlags.NonPublic);

        field.Should().NotBeNull();
        return (T)field!.GetValue(service)!;
    }

    private sealed class FakePollingDelayProvider : IPollingDelayProvider
    {
        private DateTime _utcNow = new(2026, 5, 13, 12, 0, 0, DateTimeKind.Utc);

        public List<TimeSpan> Delays { get; } = [];

        public Action<TimeSpan>? OnDelay { get; set; }

        public DateTime UtcNow => _utcNow;

        public Task DelayAsync(TimeSpan delay, CancellationToken cancellationToken)
        {
            Delays.Add(delay);
            OnDelay?.Invoke(delay);
            return Task.CompletedTask;
        }

        public void Advance(TimeSpan value)
        {
            _utcNow = _utcNow.Add(value);
        }
    }
}
