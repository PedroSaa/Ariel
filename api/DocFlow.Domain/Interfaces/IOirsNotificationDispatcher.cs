using DocFlow.Domain.Entities;

namespace DocFlow.Domain.Interfaces;

/// <summary>
/// Dispatches citizen-facing notifications across the OIRS lifecycle.
/// Best-effort: a notification failure must never fail the underlying operation.
/// </summary>
public interface IOirsNotificationDispatcher
{
    Task NotificarCreacionAsync(SolicitudOirs solicitud, CancellationToken cancellationToken = default);
    Task NotificarRespuestaAsync(SolicitudOirs solicitud, CancellationToken cancellationToken = default);
    Task NotificarCierreAsync(SolicitudOirs solicitud, CancellationToken cancellationToken = default);
}
