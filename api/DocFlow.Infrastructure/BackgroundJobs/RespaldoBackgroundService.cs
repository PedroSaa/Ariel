using System.Threading.Channels;
using DocFlow.Application.Admin.Respaldos.Interfaces;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Configuration;
using DocFlow.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace DocFlow.Infrastructure.BackgroundJobs;

/// <summary>
/// Single-reader background service that consumes backup requests from an
/// unbounded <see cref="Channel{Guid}"/>. Processes one backup at a time:
/// <c>Pendiente → EnProceso → Completado/Fallido</c>, then runs retention.
/// </summary>
public sealed class RespaldoBackgroundService : BackgroundService
{
    private readonly Channel<Guid> _channel;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<RespaldoBackgroundService> _logger;
    private readonly BackupSettings _settings;

    public RespaldoBackgroundService(
        Channel<Guid> channel,
        IServiceScopeFactory scopeFactory,
        ILogger<RespaldoBackgroundService> logger,
        BackupSettings settings)
    {
        _channel = channel;
        _scopeFactory = scopeFactory;
        _logger = logger;
        _settings = settings;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Respaldo background service started");

        await foreach (var id in _channel.Reader.ReadAllAsync(stoppingToken))
        {
            using var scope = _scopeFactory.CreateScope();
            await ProcessBackupAsync(id, scope, stoppingToken);
        }

        _logger.LogInformation("Respaldo background service stopped");
    }

    private async Task ProcessBackupAsync(Guid id, IServiceScope scope, CancellationToken ct)
    {
        var repo = scope.ServiceProvider.GetRequiredService<IRespaldoRepository>();
        var engine = scope.ServiceProvider.GetRequiredService<IBackupEngine>();
        var retention = scope.ServiceProvider.GetRequiredService<IRetentionService>();

        _logger.LogInformation("Processing backup {Id}", id);

        try
        {
            // 1. Load
            var respaldo = await repo.GetByIdAsync(id);
            if (respaldo is null)
            {
                _logger.LogWarning("Backup {Id} not found in database — skipping", id);
                return;
            }

            // 2. Mark In Progress
            respaldo.MarcarEnProceso();
            await repo.UpdateAsync(respaldo);

            // 3. Run engine
            var outputPath = respaldo.Ruta;

            var result = await engine.ExecuteAsync(outputPath, ct);

            if (result.Success)
            {
                // 4a. Mark completed
                respaldo.Completar(outputPath, result.BytesEscritos);
                await repo.UpdateAsync(respaldo);

                _logger.LogInformation(
                    "Backup {Id} completed: {Bytes} bytes at {Path}",
                    id, result.BytesEscritos, outputPath);

                // 5. Run retention
                await retention.EnforceAsync();
            }
            else
            {
                // 4b. Mark failed
                respaldo.Fallar();
                await repo.UpdateAsync(respaldo);

                _logger.LogError(
                    "Backup {Id} failed: {Error}",
                    id, result.ErrorMessage);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled error processing backup {Id}", id);

            // Try to mark as failed if we can still get the entity
            try
            {
                var respaldo = await repo.GetByIdAsync(id);
                if (respaldo is not null)
                {
                    respaldo.Fallar();
                    await repo.UpdateAsync(respaldo);
                }
            }
            catch (Exception innerEx)
            {
                _logger.LogError(innerEx, "Could not mark backup {Id} as Fallido after error", id);
            }
        }
    }
}
