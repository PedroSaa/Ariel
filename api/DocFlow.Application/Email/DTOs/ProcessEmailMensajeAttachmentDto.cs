namespace DocFlow.Application.Email.DTOs;

/// <summary>
/// Attachment data passed to the ProcessEmailMensaje command.
/// Collected during polling and passed for validation and persistence.
/// </summary>
public record ProcessEmailMensajeAttachmentDto(
    string FileName,
    string ContentType,
    long SizeBytes,
    byte[] Content);
