namespace DocFlow.Domain.Interfaces;

public sealed record OutboundEmail(string To, string Subject, string Body);

/// <summary>
/// Outbound email seam. The default implementation composes and logs the message;
/// a real SMTP adapter can be plugged in later without touching callers.
/// </summary>
public interface IEmailSender
{
    Task SendAsync(OutboundEmail email, CancellationToken cancellationToken = default);
}
