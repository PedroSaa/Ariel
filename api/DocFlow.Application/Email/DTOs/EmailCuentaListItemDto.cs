using DocFlow.Domain.Enums;

namespace DocFlow.Application.Email.DTOs;

/// <summary>
/// Compact DTO for email account list views.
/// </summary>
public record EmailCuentaListItemDto(
    Guid Id,
    string Nombre,
    ProtocoloEmail Protocolo,
    string Host,
    string Usuario,
    EstadoEmailCuenta Estado);
