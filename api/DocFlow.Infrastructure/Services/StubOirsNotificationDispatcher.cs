using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;

namespace DocFlow.Infrastructure.Services;

public class StubOirsNotificationDispatcher : IOirsNotificationDispatcher
{
    public Task NotificarCreacionAsync(SolicitudOirs solicitud, CancellationToken cancellationToken = default)
        => Task.CompletedTask;

    public Task NotificarRespuestaAsync(SolicitudOirs solicitud, CancellationToken cancellationToken = default)
        => Task.CompletedTask;

    public Task NotificarCierreAsync(SolicitudOirs solicitud, CancellationToken cancellationToken = default)
        => Task.CompletedTask;
}
