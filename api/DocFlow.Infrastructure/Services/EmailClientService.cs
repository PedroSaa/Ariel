using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace DocFlow.Infrastructure.Services;

/// <summary>
/// Production email adapter seam. It intentionally avoids a hard MailKit dependency
/// until deployment credentials and protocol requirements are finalized.
/// </summary>
public class EmailClientService : IEmailClientService
{
    private readonly ILogger<EmailClientService> _logger;

    public EmailClientService(ILogger<EmailClientService> logger)
    {
        _logger = logger;
    }

    public Task<EmailConnectionResult> TestConnectionAsync(
        EmailCuenta cuenta,
        CancellationToken cancellationToken = default)
    {
        _logger.LogWarning(
            "Real email client requested for CuentaId={CuentaId}, but MailKit adapter is not configured yet.",
            cuenta.Id);

        return Task.FromResult(new EmailConnectionResult(false,
            "El adaptador real de email no está configurado. Habilite Email:StubMode para desarrollo."));
    }

    public Task<IReadOnlyList<EmailInboxItem>> GetUnreadAsync(
        EmailCuenta cuenta,
        CancellationToken cancellationToken = default)
    {
        _logger.LogWarning(
            "Real email unread fetch requested for CuentaId={CuentaId}, but MailKit adapter is not configured yet.",
            cuenta.Id);

        return Task.FromResult<IReadOnlyList<EmailInboxItem>>([]);
    }
}
