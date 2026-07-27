using DocFlow.Domain.Entities;

namespace DocFlow.Domain.Interfaces;

public sealed record EmailInboxItem(
    string MessageId,
    string From,
    string Subject,
    string BodyPreview,
    DateTime ReceivedAt,
    bool HasAttachments,
    IReadOnlyList<EmailAttachmentData> Attachments);

public sealed record EmailAttachmentData(
    string FileName,
    string ContentType,
    long SizeBytes,
    byte[] Content);

public sealed record EmailConnectionResult(
    bool Success,
    string? ErrorMessage = null);

public interface IEmailClientService
{
    Task<EmailConnectionResult> TestConnectionAsync(
        EmailCuenta cuenta,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EmailInboxItem>> GetUnreadAsync(
        EmailCuenta cuenta,
        CancellationToken cancellationToken = default);
}
