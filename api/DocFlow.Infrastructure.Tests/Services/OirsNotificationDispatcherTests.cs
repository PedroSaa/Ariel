using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using DocFlow.Domain.ValueObjects;
using DocFlow.Infrastructure.Services;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace DocFlow.Infrastructure.Tests.Services;

public sealed class OirsNotificationDispatcherTests
{
    private static readonly DateTime Ahora = new(2026, 7, 8, 12, 0, 0, DateTimeKind.Utc);

    private static SolicitudOirs CrearSolicitud(string? email)
        => SolicitudOirs.Crear(
            "Bache en la calle",
            "Descripción",
            new SolicitanteInfo("Juana Vecina", email, "+56911111111"),
            new CodigoSeguimientoOirs(2026, 42),
            creadoPor: Guid.Empty,
            Ahora);

    private static OirsNotificationDispatcher CreateSut(Mock<IEmailSender> sender)
        => new(sender.Object, NullLogger<OirsNotificationDispatcher>.Instance);

    [Fact]
    public async Task NotificarCreacion_WithEmail_SendsToCitizenWithTrackingCode()
    {
        var sender = new Mock<IEmailSender>();
        OutboundEmail? sent = null;
        sender.Setup(s => s.SendAsync(It.IsAny<OutboundEmail>(), It.IsAny<CancellationToken>()))
            .Callback<OutboundEmail, CancellationToken>((e, _) => sent = e)
            .Returns(Task.CompletedTask);

        await CreateSut(sender).NotificarCreacionAsync(CrearSolicitud("juana@example.cl"));

        sender.Verify(s => s.SendAsync(It.IsAny<OutboundEmail>(), It.IsAny<CancellationToken>()), Times.Once);
        sent!.To.Should().Be("juana@example.cl");
        sent.Subject.Should().Contain("OIRS-2026-0042");
        sent.Body.Should().Contain("OIRS-2026-0042");
    }

    [Fact]
    public async Task NotificarRespuesta_IncludesOfficialResponse()
    {
        var sender = new Mock<IEmailSender>();
        OutboundEmail? sent = null;
        sender.Setup(s => s.SendAsync(It.IsAny<OutboundEmail>(), It.IsAny<CancellationToken>()))
            .Callback<OutboundEmail, CancellationToken>((e, _) => sent = e)
            .Returns(Task.CompletedTask);

        var solicitud = CrearSolicitud("juana@example.cl");
        solicitud.Responder("Se reparó el bache.", null, Guid.NewGuid(), Ahora.AddHours(1));

        await CreateSut(sender).NotificarRespuestaAsync(solicitud);

        sent!.Body.Should().Contain("Se reparó el bache.");
    }

    [Fact]
    public async Task Notificar_WithoutEmail_DoesNotSend()
    {
        var sender = new Mock<IEmailSender>();

        await CreateSut(sender).NotificarCreacionAsync(CrearSolicitud(null));

        sender.Verify(s => s.SendAsync(It.IsAny<OutboundEmail>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Notificar_WhenSenderThrows_DoesNotPropagate()
    {
        var sender = new Mock<IEmailSender>();
        sender.Setup(s => s.SendAsync(It.IsAny<OutboundEmail>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("smtp down"));

        var act = () => CreateSut(sender).NotificarCierreAsync(CrearSolicitud("juana@example.cl"));

        await act.Should().NotThrowAsync();
    }
}
