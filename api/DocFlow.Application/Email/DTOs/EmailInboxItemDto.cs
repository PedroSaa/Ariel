namespace DocFlow.Application.Email.DTOs;

/// <summary>
/// DTO representing an unread inbox item from the email server.
/// </summary>
public record EmailInboxItemDto(
    string MessageId,
    string From,
    string Subject,
    string BodyPreview,
    DateTime ReceivedAt,
    bool HasAttachments);
