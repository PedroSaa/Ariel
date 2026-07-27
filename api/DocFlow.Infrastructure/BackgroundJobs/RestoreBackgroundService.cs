using System.Threading.Channels;
using DocFlow.Application.Admin.Respaldos.Commands.RestoreRespaldo;
using DocFlow.Application.Admin.Respaldos.Interfaces;
using DocFlow.Domain.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace DocFlow.Infrastructure.BackgroundJobs;

/// <summary>
/// Single-reader background service that consumes restore requests from an
/// unbounded <see cref="Channel{RestoreRequest}"/>.
/// Processes one restore at a time:
/// <c>Pendiente → EnProceso → Completado/Fallido</c>.
/// </summary>
public sealed class RestoreBackgroundService : BackgroundService
{
    private readonly Channel<RestoreRequest> _channel;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<RestoreBackgroundService> _logger;

    public RestoreBackgroundService(
        Channel<RestoreRequest> channel,
        IServiceScopeFactory scopeFactory,
        ILogger<RestoreBackgroundService> logger)
    {
        _channel = channel;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Restore background service started");

        await foreach (var request in _channel.Reader.ReadAllAsync(stoppingToken))
        {
            using var scope = _scopeFactory.CreateScope();
            await ProcessRestoreAsync(request, scope, stoppingToken);
        }

        _logger.LogInformation("Restore background service stopped");
    }

    private async Task ProcessRestoreAsync(
        RestoreRequest request, IServiceScope scope, CancellationToken ct)
    {
        var repo = scope.ServiceProvider.GetRequiredService<IRestoreLogRepository>();
        var engine = scope.ServiceProvider.GetRequiredService<IRestoreEngine>();
        var notification = scope.ServiceProvider.GetRequiredService<IBackupNotificationService>();
        var respaldoRepo = scope.ServiceProvider.GetRequiredService<IRespaldoRepository>();

        _logger.LogInformation(
            "Processing restore request for respaldo {RespaldoId} (log {LogId})",
            request.RespaldoId, request.RestoreLogId);

        try
        {
            // 1. Load restore log
            var restoreLog = await repo.GetByIdAsync(request.RestoreLogId);
            if (restoreLog is null)
            {
                _logger.LogWarning(
                    "RestoreLog {Id} not found — skipping", request.RestoreLogId);
                return;
            }

            // 2. Load respaldo for file path
            var respaldo = await respaldoRepo.GetByIdAsync(request.RespaldoId);
            if (respaldo is null)
            {
                _logger.LogWarning(
                    "Respaldo {Id} not found — skipping restore", request.RespaldoId);
                restoreLog.Fallar("Respaldo no encontrado");
                await repo.UpdateAsync(restoreLog);
                return;
            }

            // 3. Mark In Progress
            restoreLog.MarcarEnProceso();
            await repo.UpdateAsync(restoreLog);

            // 4. Run restore engine
            var result = await engine.ExecuteAsync(respaldo.Ruta, ct);

            if (result.Success)
            {
                // 5a. Mark completed
                restoreLog.Completar();
                await repo.UpdateAsync(restoreLog);

                _logger.LogInformation(
                    "Restore {LogId} completed for respaldo {RespaldoId}",
                    request.RestoreLogId, request.RespaldoId);

                await notification.NotifyRestoreCompletedAsync(respaldo.Nombre);
            }
            else
            {
                // 5b. Mark failed
                restoreLog.Fallar(result.ErrorMessage);
                await repo.UpdateAsync(restoreLog);

                _logger.LogError(
                    "Restore {LogId} failed for respaldo {RespaldoId}: {Error}",
                    request.RestoreLogId, request.RespaldoId, result.ErrorMessage);

                await notification.NotifyRestoreFailedAsync(
                    respaldo.Nombre, result.ErrorMessage ?? "Unknown error");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Unhandled error processing restore {LogId} for respaldo {RespaldoId}",
                request.RestoreLogId, request.RespaldoId);

            try
            {
                var restoreLog = await repo.GetByIdAsync(request.RestoreLogId);
                if (restoreLog is not null)
                {
                    restoreLog.Fallar(ex.Message);
                    await repo.UpdateAsync(restoreLog);
                }
            }
            catch (Exception innerEx)
            {
                _logger.LogError(innerEx,
                    "Could not mark restore {LogId} as Fallido after error",
                    request.RestoreLogId);
            }
        }
    }
}
