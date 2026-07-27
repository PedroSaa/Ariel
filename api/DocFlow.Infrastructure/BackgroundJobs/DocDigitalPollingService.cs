using DocFlow.Application.DocDigital.Commands.RegistrarDocDigital;
using DocFlow.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace DocFlow.Infrastructure.BackgroundJobs;

/// <summary>
/// Background service that polls the DocDigital inbox at a configurable interval
/// (default 15 minutes, via <c>DocDigital:PollingIntervalMinutes</c>) and
/// auto-registers new documents found in the bandeja.
///
/// <para>Resilience:</para>
/// <list type="bullet">
///   <item>3 retries with exponential backoff (1s, 2s, 4s) on auth failure per cycle</item>
///   <item>Circuit breaker opens after 3 consecutive auth failures across retries,
///         halting polling for a 5-minute cooldown before probing again</item>
///   <item>Non-auth errors are logged and the cycle is skipped — they do NOT
///         increment the circuit breaker</item>
///   <item>Idempotent: duplicate check by <c>DocDigitalId</c> before registering</item>
/// </list>
/// </summary>
public sealed class DocDigitalPollingService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IDocDigitalAuthService _authService;
    private readonly IConfiguration _configuration;
    private readonly ILogger<DocDigitalPollingService> _logger;
    private readonly IPollingDelayProvider _delayProvider;

    // ── Circuit breaker state ──────────────────────────────────────────
    private int _consecutiveAuthFailures;
    private DateTime? _circuitOpenedAtUtc;
    private readonly object _circuitLock = new();

    private const int MaxRetries = 3;
    private const int CircuitThreshold = 3;
    private static readonly TimeSpan CircuitCooldown = TimeSpan.FromMinutes(5);

    // Exponential backoff: attempt 0 → 1s, attempt 1 → 2s, attempt 2 → 4s
    private static readonly int[] BackoffDelaysSeconds = [1, 2, 4];

    public DocDigitalPollingService(
        IServiceScopeFactory scopeFactory,
        IDocDigitalAuthService authService,
        IConfiguration configuration,
        ILogger<DocDigitalPollingService> logger,
        IPollingDelayProvider? delayProvider = null)
    {
        _scopeFactory = scopeFactory;
        _authService = authService;
        _configuration = configuration;
        _logger = logger;
        _delayProvider = delayProvider ?? SystemPollingDelayProvider.Instance;
    }

    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var intervalMinutes = _configuration.GetValue("DocDigital:PollingIntervalMinutes", 15);
        _logger.LogInformation(
            "DocDigital polling service started. Interval: {Interval}min",
            intervalMinutes);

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
                _logger.LogError(ex,
                    "DocDigital polling cycle threw unhandled exception. " +
                    "Next attempt in {Minutes}min",
                    intervalMinutes);
            }

            try
            {
                await _delayProvider.DelayAsync(TimeSpan.FromMinutes(intervalMinutes), stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }

        _logger.LogInformation("DocDigital polling service stopped");
    }

    // ── Core polling cycle ────────────────────────────────────────────

    private async Task PollCycleAsync(CancellationToken ct)
    {
        var systemUserEmail = GetRequiredSystemUserEmail();

        // Check circuit breaker before any work
        if (IsCircuitOpen())
        {
            if (CooldownExpired())
            {
                _logger.LogInformation(
                    "DocDigital circuit cooldown ({CooldownMin}min) expired — probing",
                    CircuitCooldown.TotalMinutes);
            }
            else
            {
                var openedAt = CircuitOpenedAtUtc;
                _logger.LogWarning(
                    "DocDigital circuit OPEN — skipping poll cycle. " +
                    "Opened at {OpenedAt:O}, cooldown ends at {CooldownEnds:O}",
                    openedAt, openedAt?.Add(CircuitCooldown));
                return;
            }
        }

        using var scope = _scopeFactory.CreateScope();
        var docDigitalService = scope.ServiceProvider.GetRequiredService<IDocDigitalService>();
        var repository = scope.ServiceProvider.GetRequiredService<IDocDigitalDocumentoRepository>();
        var personalRepository = scope.ServiceProvider.GetRequiredService<ISePersonalRepository>();
        var usuarioRepository = scope.ServiceProvider.GetRequiredService<ISeUsuariRepository>();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

        // Retry loop with exponential backoff
        for (int attempt = 0; attempt <= MaxRetries; attempt++)
        {
            if (ct.IsCancellationRequested) return;

            try
            {
                // Step 1 — Authenticate (circuit breaker probe point)
                _logger.LogDebug(
                    "DocDigital auth attempt {Attempt}/{MaxAttempts}",
                    attempt + 1, MaxRetries + 1);

                await _authService.ObtenerTokenAsync(ct);

                // Auth succeeded — close circuit if it was half-open
                CloseCircuit();

                // Step 2 — Fetch inbox
                _logger.LogDebug("DocDigital fetching bandeja…");
                var bandeja = await docDigitalService.ObtenerBandejaAsync(ct);
                _logger.LogInformation(
                    "DocDigital bandeja fetched: {Count} items", bandeja.Count);

                // Step 3 — Process items
                var (registrados, skippeados) = await ProcessBandejaAsync(
                    bandeja,
                    repository,
                    personalRepository,
                    usuarioRepository,
                    mediator,
                    systemUserEmail,
                    ct);

                _logger.LogInformation(
                    "DocDigital poll complete: {Registrados} new, {Skippeados} already registered",
                    registrados, skippeados);

                return; // Success
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex) when (IsAuthFailure(ex))
            {
                RecordAuthFailure();

                if (attempt < MaxRetries)
                {
                    var delay = TimeSpan.FromSeconds(BackoffDelaysSeconds[attempt]);
                    _logger.LogWarning(ex,
                        "DocDigital auth failure (attempt {Attempt}/{MaxAttempts}). " +
                        "Retrying in {Delay}s",
                        attempt + 1, MaxRetries + 1, delay.TotalSeconds);

                    try { await _delayProvider.DelayAsync(delay, ct); }
                    catch (OperationCanceledException) { throw; }
                }
                else
                {
                    _logger.LogCritical(ex,
                        "DocDigital auth FAILED after {TotalAttempts} consecutive attempts. " +
                        "Circuit OPEN",
                        MaxRetries + 1);
                }
            }
            catch (Exception ex)
            {
                // Non-auth failure (DB, validation, etc.) — log and skip cycle
                _logger.LogWarning(ex,
                    "DocDigital non-auth error during poll cycle. " +
                    "Skipping — will retry next cycle");
                return;
            }
        }
    }

    // ── Document processing ───────────────────────────────────────────

    /// <summary>
    /// Iterates inbox items, registers any that are not yet known by DocDigitalId.
    /// Returns (new, already-registered) counts.
    /// </summary>
    private static async Task<(int Registrados, int Skippeados)> ProcessBandejaAsync(
        IReadOnlyList<DocDigitalBandejaItem> bandeja,
        IDocDigitalDocumentoRepository repository,
        ISePersonalRepository personalRepository,
        ISeUsuariRepository usuarioRepository,
        IMediator mediator,
        string systemUserEmail,
        CancellationToken ct)
    {
        var registrados = 0;
        var skippeados = 0;

        foreach (var item in bandeja)
        {
            ct.ThrowIfCancellationRequested();

            var existing = await repository.GetByDocDigitalIdAsync(item.DocDigitalId, ct);
            if (existing is not null)
            {
                skippeados++;
                continue;
            }

            await AutoRegisterAsync(item, personalRepository, usuarioRepository, mediator, systemUserEmail, ct);
            registrados++;
        }

        return (registrados, skippeados);
    }

    private static async Task AutoRegisterAsync(
        DocDigitalBandejaItem item,
        ISePersonalRepository personalRepository,
        ISeUsuariRepository usuarioRepository,
        IMediator mediator,
        string systemUserEmail,
        CancellationToken ct)
    {
        var systemPersonal = await personalRepository.GetByCorreoAsync(systemUserEmail, ct)
            ?? throw new InvalidOperationException(
                $"No se encontró el usuario del sistema configurado para DocDigital ('{systemUserEmail}').");

        var systemUser = await usuarioRepository.GetByUsucodAsync(systemPersonal.Usucod, ct)
            ?? throw new InvalidOperationException(
                $"No se encontró la cuenta de sistema para DocDigital asociada al correo '{systemUserEmail}'.");

        if (!systemUser.EstadoCuenta)
        {
            throw new InvalidOperationException(
                $"El usuario del sistema configurado para DocDigital ('{systemUserEmail}') está desactivado.");
        }

        var cmd = new RegistrarDocDigitalCommand(
            DocDigitalId: item.DocDigitalId,
            Cite: item.Cite,
            Remitente: item.Remitente,
            Materia: item.Cite, // Cite doubles as subject for auto-registered docs
            CreadoPor: systemUser.UsuarioId); // System user — automated registration

        await mediator.Send(cmd, ct);
    }

    private string GetRequiredSystemUserEmail()
    {
        var systemUserEmail = _configuration["DocDigital:SystemUserEmail"];

        if (string.IsNullOrWhiteSpace(systemUserEmail))
        {
            throw new InvalidOperationException(
                "La configuración requerida 'DocDigital:SystemUserEmail' falta o está vacía. " +
                "Configurá un usuario provisionado para el auto-registro de DocDigital.");
        }

        return systemUserEmail;
    }

    // ── Circuit breaker ───────────────────────────────────────────────

    private bool IsCircuitOpen()
    {
        lock (_circuitLock)
        {
            return _consecutiveAuthFailures >= CircuitThreshold;
        }
    }

    private bool CooldownExpired()
    {
        lock (_circuitLock)
        {
            if (_circuitOpenedAtUtc is null) return false;
            return _delayProvider.UtcNow - _circuitOpenedAtUtc.Value >= CircuitCooldown;
        }
    }

    private DateTime? CircuitOpenedAtUtc
    {
        get
        {
            lock (_circuitLock) return _circuitOpenedAtUtc;
        }
    }

    private void RecordAuthFailure()
    {
        lock (_circuitLock)
        {
            _consecutiveAuthFailures++;

            if (_consecutiveAuthFailures >= CircuitThreshold && _circuitOpenedAtUtc is null)
            {
                _circuitOpenedAtUtc = _delayProvider.UtcNow;
            }
        }
    }

    private void CloseCircuit()
    {
        lock (_circuitLock)
        {
            if (_consecutiveAuthFailures > 0)
            {
                _logger.LogInformation(
                    "DocDigital circuit CLOSED — {Count} previous auth failures reset",
                    _consecutiveAuthFailures);

                _consecutiveAuthFailures = 0;
                _circuitOpenedAtUtc = null;
            }
        }
    }

    // ── Auth failure detection ────────────────────────────────────────

    /// <summary>
    /// Determines whether an exception represents an authentication failure.
    /// In stub/dev mode the auth service never throws, so this path is only
    /// exercised in production when real HTTP calls are made.
    /// </summary>
    private static bool IsAuthFailure(Exception ex)
    {
        return ex switch
        {
            // Network-level failures to the OAuth endpoint
            HttpRequestException => true,

            // Auth indicator in message (e.g. "401 Unauthorized")
            _ => ex.Message.Contains("auth", StringComparison.OrdinalIgnoreCase)
                 || ex.Message.Contains("token", StringComparison.OrdinalIgnoreCase)
                 || ex.Message.Contains("unauthoriz", StringComparison.OrdinalIgnoreCase)
                 || ex.Message.Contains("forbidden", StringComparison.OrdinalIgnoreCase)
                 || (ex.InnerException is not null && IsAuthFailure(ex.InnerException))
        };
    }
}

public interface IPollingDelayProvider
{
    DateTime UtcNow { get; }

    Task DelayAsync(TimeSpan delay, CancellationToken cancellationToken);
}

public sealed class SystemPollingDelayProvider : IPollingDelayProvider
{
    public static SystemPollingDelayProvider Instance { get; } = new();

    private SystemPollingDelayProvider()
    {
    }

    public DateTime UtcNow => DateTime.UtcNow;

    public Task DelayAsync(TimeSpan delay, CancellationToken cancellationToken)
    {
        return Task.Delay(delay, cancellationToken);
    }
}
