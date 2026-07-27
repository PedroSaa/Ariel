using DocFlow.Domain.Enums;

namespace DocFlow.Application.Email.DTOs;

/// <summary>
/// DTO representing an email message.
/// </summary>
public record EmailMensajeDto(
    Guid Id,
    Guid CuentaId,
    string MessageId,
    string Remitente,
    string Asunto,
    string BodyPreview,
    DateTime RecibidoEn,
    bool TieneAdjuntos,
    EstadoEmailMensaje Estado,
    TipoFormato? FormatoClasificado,
    Guid? DepartamentoDestinoId,
    Guid? DocumentoId,
    string? ErrorMensaje,
    DateTime CreadoEn);
