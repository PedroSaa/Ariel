using System.Threading.Channels;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace DocFlow.Infrastructure.BackgroundJobs;

/// <summary>
/// Periodic background service that evaluates backup scheduling based on
/// <see cref="RespaldoConfig"/>. Seeds config from <see cref="BackupSettings"/>
/// on first run if no config exists. Enqueues backup requests via Channel
/// when conditions are met: enabled, interval elapsed, no pending/running backup.
/// </summary>
public sealed class RespaldoSchedulerService : BackgroundService
{
    private static readonly TimeSpan PollingInterval = TimeSpan.FromSeconds(60);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ChannelWriter<Guid> _channelWriter;
    private readonly ILogger<RespaldoSchedulerService> _logger;
    private readonly BackupSettings _backupSettings;

    public RespaldoSchedulerService(
        IServiceScopeFactory scopeFactory,
        ChannelWriter<Guid> channelWriter,
        ILogger<RespaldoSchedulerService> logger,
        BackupSettings backupSettings)
    {
        _scopeFactory = scopeFactory;
        _channelWriter = channelWriter;
        _logger = logger;
        _backupSettings = backupSettings;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Respaldo scheduler service started");

        using var timer = new PeriodicTimer(PollingInterval);

        // Seed on first cycle
        await SeedIfNeededAsync(stoppingToken);

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                await CheckAndEnqueueAsync(stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled error in scheduler cycle");
            }
        }

        _logger.LogInformation("Respaldo scheduler service stopped");
    }

    /// <summary>
    /// Seeds or syncs RespaldoConfig from appsettings BackupSettings.
    /// Creates the config if it doesn't exist; always syncs OutputPath
    /// and Timeout from appsettings so config changes take effect without
    /// manual DB updates.
    /// </summary>
    public async Task SeedIfNeededAsync(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var repo = scope.ServiceProvider.GetRequiredService<IRespaldoRepository>();

        var existing = await repo.GetRespaldoConfigAsync();
        if (existing is null)
        {
            _logger.LogInformation("No RespaldoConfig found — seeding from BackupSettings");

            var config = RespaldoConfig.Crear(
                Guid.NewGuid(),
                intervalo: 60,
                habilitado: false,
                maxBackupCount: _backupSettings.MaxBackupCount,
                retentionDays: _backupSettings.RetentionDays,
                outputPath: _backupSettings.OutputPath,
                timeoutMinutos: _backupSettings.TimeoutSeconds / 60);

            await repo.UpsertRespaldoConfigAsync(config);
            _logger.LogInformation("RespaldoConfig seeded successfully (default: disabled)");
            return;
        }

        // Sync critical paths from appsettings in case they changed
        if (existing.OutputPath != _backupSettings.OutputPath ||
            existing.TimeoutMinutos != _backupSettings.TimeoutSeconds / 60 ||
            existing.MaxBackupCount != _backupSettings.MaxBackupCount ||
            existing.RetentionDays != _backupSettings.RetentionDays)
        {
            _logger.LogInformation(
                "RespaldoConfig differs from appsettings — syncing (path: {OldPath}→{NewPath}, timeout: {OldTimeout}→{NewTimeout})",
                existing.OutputPath, _backupSettings.OutputPath,
                existing.TimeoutMinutos, _backupSettings.TimeoutSeconds / 60);

            existing.Actualizar(
                existing.IntervaloMinutos,
                existing.Habilitado,
                _backupSettings.MaxBackupCount,
                _backupSettings.RetentionDays,
                _backupSettings.OutputPath,
                _backupSettings.TimeoutSeconds / 60);

            await repo.UpsertRespaldoConfigAsync(existing);
            _logger.LogInformation("RespaldoConfig synced from appsettings");
        }
    }

    /// <summary>
    /// Evaluates scheduling conditions and enqueues a backup if appropriate.
    /// Public for testability.
    /// </summary>
    public async Task CheckAndEnqueueAsync(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var repo = scope.ServiceProvider.GetRequiredService<IRespaldoRepository>();

        var config = await repo.GetRespaldoConfigAsync();
        if (config is null)
        {
            _logger.LogWarning("RespaldoConfig not found — skipping scheduler cycle");
            return;
        }

        if (!config.Habilitado)
        {
            _logger.LogDebug("Scheduler: respaldo automático deshabilitado");
            return;
        }

        // Check if enough time has elapsed since last backup
        var lastBackup = await repo.GetLastBackupAsync();
        if (lastBackup is not null)
        {
            var elapsed = DateTime.UtcNow - lastBackup.FechaCreacion;
            if (elapsed.TotalMinutes < config.IntervaloMinutos)
            {
                _logger.LogDebug(
                    "Scheduler: último respaldo fue hace {Elapsed:F1} min (intervalo: {Intervalo} min) — skipping",
                    elapsed.TotalMinutes, config.IntervaloMinutos);
                return;
            }
        }

        // Check there's no pending or in-progress backup
        if (lastBackup is not null &&
            (lastBackup.Estado == EstadoRespaldo.Pendiente || lastBackup.Estado == EstadoRespaldo.EnProceso))
        {
            _logger.LogDebug("Scheduler: ya existe un respaldo pendiente o en progreso — skipping");
            return;
        }

        // Create + persist pending backup before enqueueing, matching the manual trigger flow.
        var id = Guid.NewGuid();
        var nombre = $"Respaldo-{DateTime.UtcNow:yyyyMMdd-HHmmss}";
        var ruta = System.IO.Path.Combine(config.OutputPath, $"{nombre}.sql.gz");
        var respaldo = Respaldo.Crear(id, nombre, ruta);

        await repo.AddAsync(respaldo);

        _logger.LogInformation(
            "Scheduler: respaldo {Id} persistido y encolado (intervalo: {Intervalo} min)",
            id,
            config.IntervaloMinutos);
        await _channelWriter.WriteAsync(id, ct);
    }
}
