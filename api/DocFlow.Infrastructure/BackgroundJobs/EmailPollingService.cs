using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DocFlow.Infrastructure.BackgroundJobs;

public sealed class EmailPollingService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IOptions<EmailOptions> _options;
    private readonly ILogger<EmailPollingService> _logger;
    private readonly IPollingDelayProvider _delayProvider;

    private static readonly int[] BackoffDelaysSeconds = [1, 2, 4];

    public EmailPollingService(
        IServiceScopeFactory scopeFactory,
        IOptions<EmailOptions> options,
        ILogger<EmailPollingService> logger,
        IPollingDelayProvider? delayProvider = null)
    {
        _scopeFactory = scopeFactory;
        _options = options;
        _logger = logger;
        _delayProvider = delayProvider ?? SystemPollingDelayProvider.Instance;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var polling = _options.Value.Polling;
        if (!polling.Enabled)
        {
            _logger.LogInformation("Email polling service is disabled by configuration.");
            return;
        }

        var interval = TimeSpan.FromMinutes(Math.Max(1, polling.IntervalMinutes));
        _logger.LogInformation("Email polling service started. Interval: {Interval}min", interval.TotalMinutes);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await PollCycleAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Email polling cycle failed unexpectedly.");
            }

            try
            {
                await _delayProvider.DelayAsync(interval, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    private async Task PollCycleAsync(CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IEmailRepository>();
        var emailClient = scope.ServiceProvider.GetRequiredService<IEmailClientService>();

        var cuentas = await repository.GetCuentasAsync(incluirInactivas: false, cancellationToken);

        foreach (var cuenta in cuentas.Where(c => c.PuedeImportar()))
        {
            await PollCuentaWithRetryAsync(cuenta, repository, emailClient, cancellationToken);
        }
    }

    private async Task PollCuentaWithRetryAsync(
        EmailCuenta cuenta,
        IEmailRepository repository,
        IEmailClientService emailClient,
        CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var scopedRepo = scope.ServiceProvider.GetRequiredService<IEmailRepository>();
        var maxRetries = Math.Max(0, _options.Value.Polling.MaxRetries);

        for (var attempt = 0; attempt <= maxRetries; attempt++)
        {
            var log = EmailPollingLog.Iniciar(Guid.NewGuid(), cuenta.Id);

            try
            {
                var imported = await ImportUnreadAsync(cuenta, repository, emailClient, cancellationToken);
                log.Completar(imported.Received, imported.Imported, imported.Errors);
                await scopedRepo.AddPollingLogAsync(log, cancellationToken);
                return;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                var isFinal = attempt >= maxRetries;
                if (isFinal)
                {
                    log.Completar(0, 0, 1, ex.Message);
                    await scopedRepo.AddPollingLogAsync(log, cancellationToken);
                    _logger.LogError(ex, "Email polling failed for CuentaId={CuentaId} after {Attempts} attempts.",
                        cuenta.Id, attempt + 1);
                    return;
                }

                var delay = TimeSpan.FromSeconds(BackoffDelaysSeconds[Math.Min(attempt, BackoffDelaysSeconds.Length - 1)]);
                _logger.LogWarning(ex,
                    "Email polling failed for CuentaId={CuentaId}. Retrying in {Delay}s.",
                    cuenta.Id, delay.TotalSeconds);
                await _delayProvider.DelayAsync(delay, cancellationToken);
            }
        }
    }

    private static async Task<(int Received, int Imported, int Errors)> ImportUnreadAsync(
        EmailCuenta cuenta,
        IEmailRepository repository,
        IEmailClientService emailClient,
        CancellationToken cancellationToken)
    {
        var unread = await emailClient.GetUnreadAsync(cuenta, cancellationToken);
        var imported = 0;
        var errors = 0;

        foreach (var item in unread)
        {
            try
            {
                if (await repository.ExistsMensajeAsync(cuenta.Id, item.MessageId, cancellationToken))
                    continue;

                var mensaje = EmailMensaje.Crear(
                    Guid.NewGuid(),
                    cuenta.Id,
                    item.MessageId,
                    item.From,
                    item.Subject,
                    item.BodyPreview,
                    item.ReceivedAt,
                    item.HasAttachments);

                await repository.AddMensajeAsync(mensaje, cancellationToken);
                imported++;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                errors++;
            }
        }

        return (unread.Count, imported, errors);
    }
}
