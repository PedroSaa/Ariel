namespace DocFlow.Application.Email.DTOs;

/// <summary>
/// DTO representing a polling execution log.
/// </summary>
public record EmailPollingLogDto(
    Guid Id,
    Guid CuentaId,
    DateTime IniciadoEn,
    DateTime? FinalizadoEn,
    int Recibidos,
    int Procesados,
    int Errores,
    string? ErrorMensaje);
