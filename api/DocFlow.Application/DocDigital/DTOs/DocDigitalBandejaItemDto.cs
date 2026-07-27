namespace DocFlow.Application.DocDigital.DTOs;

/// <summary>
/// DTO representing an item from the DocDigital inbox.
/// </summary>
public record DocDigitalBandejaItemDto(
    string DocDigitalId,
    string Cite,
    string Remitente,
    string FechaRecepcion);
