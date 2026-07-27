namespace DocFlow.Application.DocDigital.DTOs;

/// <summary>
/// DTO representing a DocDigital tracked document.
/// </summary>
public record DocDigitalDocumentoDto(
    Guid Id,
    Guid DocumentoId,
    string DocDigitalId,
    string Cite,
    string Estado,
    DateTime FechaUltimaActualizacion);

/// <summary>
/// Paginated response wrapper for DocDigital documents.
/// </summary>
public record PaginatedDocDigitalResponse(
    IReadOnlyList<DocDigitalDocumentoDto> Items,
    int TotalItems,
    int Pagina,
    int TotalPaginas);
