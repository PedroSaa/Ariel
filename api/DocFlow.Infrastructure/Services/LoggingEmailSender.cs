using DocFlow.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace DocFlow.Infrastructure.Services;

/// <summary>
/// Default <see cref="IEmailSender"/> seam. No SMTP adapter is configured yet, so it logs the
/// fully composed message (structured) instead of delivering it. Swap for a real SMTP sender
/// (e.g. MailKit) without touching callers.
/// </summary>
public sealed class LoggingEmailSender : IEmailSender
{
    private readonly ILogger<LoggingEmailSender> _logger;

    public LoggingEmailSender(ILogger<LoggingEmailSender> logger) => _logger = logger;

    public Task SendAsync(OutboundEmail email, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "[EMAIL:stub] SMTP adapter not configured — would send to {To}. Subject: {Subject}. Body: {Body}",
            email.To, email.Subject, email.Body);

        return Task.CompletedTask;
    }
}
