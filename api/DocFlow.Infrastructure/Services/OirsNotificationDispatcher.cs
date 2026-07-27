using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace DocFlow.Infrastructure.Services;

/// <summary>
/// Composes citizen-facing OIRS notifications and dispatches them through <see cref="IEmailSender"/>.
/// Best-effort: a delivery failure is logged but never propagated to the caller.
/// </summary>
public sealed class OirsNotificationDispatcher : IOirsNotificationDispatcher
{
    private const string Firma = "Municipalidad de Cabildo — Oficina de Información, Reclamos y Sugerencias (OIRS).";

    private readonly IEmailSender _emailSender;
    private readonly ILogger<OirsNotificationDispatcher> _logger;

    public OirsNotificationDispatcher(IEmailSender emailSender, ILogger<OirsNotificationDispatcher> logger)
    {
        _emailSender = emailSender;
        _logger = logger;
    }

    public Task NotificarCreacionAsync(SolicitudOirs solicitud, CancellationToken cancellationToken = default)
    {
        var subject = $"{Codigo(solicitud)} — Solicitud recibida";
        var body =
            $"Estimado/a {Nombre(solicitud)}:\n\n" +
            $"Recibimos su solicitud sobre \"{solicitud.Materia}\".\n" +
            $"Su código de seguimiento es {Codigo(solicitud)}. Consérvelo para consultar el avance en el portal ciudadano.\n\n" +
            Firma;

        return DespacharAsync(solicitud, subject, body, "creación", cancellationToken);
    }

    public Task NotificarRespuestaAsync(SolicitudOirs solicitud, CancellationToken cancellationToken = default)
    {
        var subject = $"{Codigo(solicitud)} — Respuesta a su solicitud";
        var body =
            $"Estimado/a {Nombre(solicitud)}:\n\n" +
            $"Su solicitud \"{solicitud.Materia}\" (código {Codigo(solicitud)}) ha sido respondida:\n\n" +
            $"{solicitud.RespuestaOficial}\n\n" +
            "Puede revisar el detalle en el portal ciudadano.\n\n" +
            Firma;

        return DespacharAsync(solicitud, subject, body, "respuesta", cancellationToken);
    }

    public Task NotificarCierreAsync(SolicitudOirs solicitud, CancellationToken cancellationToken = default)
    {
        var subject = $"{Codigo(solicitud)} — Solicitud cerrada";
        var body =
            $"Estimado/a {Nombre(solicitud)}:\n\n" +
            $"Su solicitud \"{solicitud.Materia}\" (código {Codigo(solicitud)}) fue cerrada.\n" +
            "Gracias por comunicarse con la Municipalidad de Cabildo.\n\n" +
            Firma;

        return DespacharAsync(solicitud, subject, body, "cierre", cancellationToken);
    }

    private async Task DespacharAsync(
        SolicitudOirs solicitud, string subject, string body, string evento, CancellationToken ct)
    {
        var email = solicitud.Solicitante?.Email;
        if (string.IsNullOrWhiteSpace(email))
        {
            _logger.LogInformation(
                "OIRS {Codigo}: el solicitante no dejó email; se omite la notificación de {Evento}.",
                Codigo(solicitud), evento);
            return;
        }

        try
        {
            await _emailSender.SendAsync(new OutboundEmail(email, subject, body), ct);
        }
        catch (Exception ex)
        {
            // Best-effort: a notification failure must never fail the OIRS operation.
            _logger.LogWarning(ex,
                "OIRS {Codigo}: fallo al notificar {Evento} a {Email}.",
                Codigo(solicitud), evento, email);
        }
    }

    private static string Codigo(SolicitudOirs solicitud) => solicitud.CodigoSeguimiento?.Formatear() ?? "(sin código)";
    private static string Nombre(SolicitudOirs solicitud) => solicitud.Solicitante?.Nombre ?? "vecino/a";
}
