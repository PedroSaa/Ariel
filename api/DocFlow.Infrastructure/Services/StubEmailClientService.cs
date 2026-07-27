using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using Microsoft.Extensions.Options;

namespace DocFlow.Infrastructure.Services;

public class StubEmailClientService : IEmailClientService
{
    private readonly EmailOptions _options;

    public StubEmailClientService(IOptions<EmailOptions> options)
    {
        _options = options.Value;
    }

    public Task<EmailConnectionResult> TestConnectionAsync(
        EmailCuenta cuenta,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(cuenta.PuedeImportar()
            ? new EmailConnectionResult(true)
            : new EmailConnectionResult(false, "La cuenta email no está activa."));
    }

    public Task<IReadOnlyList<EmailInboxItem>> GetUnreadAsync(
        EmailCuenta cuenta,
        CancellationToken cancellationToken = default)
    {
        if (!cuenta.PuedeImportar())
            return Task.FromResult<IReadOnlyList<EmailInboxItem>>([]);

        var configured = _options.StubInbox.Count > 0
            ? _options.StubInbox.Select(i => new EmailInboxItem(
                i.MessageId,
                i.From,
                i.Subject,
                i.BodyPreview,
                i.ReceivedAt ?? DateTime.UtcNow,
                i.HasAttachments,
                [])).ToList()
            : new List<EmailInboxItem>
            {
                new(
                "stub-email-001",
                "mesa.partes@example.com",
                "Memo de prueba",
                "Mensaje de prueba para integración email corporativo.",
                DateTime.UtcNow,
                false,
                [])
            };

        return Task.FromResult<IReadOnlyList<EmailInboxItem>>(configured);
    }
}
