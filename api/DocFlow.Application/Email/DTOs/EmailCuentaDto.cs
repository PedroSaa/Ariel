using DocFlow.Domain.Enums;

namespace DocFlow.Application.Email.DTOs;

/// <summary>
/// DTO representing an email account (excludes secrets).
/// </summary>
public record EmailCuentaDto(
    Guid Id,
    string Nombre,
    ProtocoloEmail Protocolo,
    string Host,
    int Puerto,
    bool UsarSsl,
    string Usuario,
    EstadoEmailCuenta Estado,
    DateTime CreadoEn,
    DateTime ActualizadoEn);
