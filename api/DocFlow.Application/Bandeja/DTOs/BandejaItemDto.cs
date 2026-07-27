namespace DocFlow.Application.Bandeja.DTOs;

public record BandejaItemDto(
    Guid Id,
    int Correlativo,
    string Numero,
    string Fecha,
    string Formato,
    string Remitente,
    string Destinatario,
    string Estado,
    string Prioridad,
    string Materia,
    bool Destacado,
    IndicadoresDto Indicadores);

public record IndicadoresDto(
    bool TieneTareas,
    bool TieneImagen,
    bool TieneAdjuntos,
    bool TieneReferencias,
    bool TieneObservaciones,
    bool TieneFirma);

public record PaginatedBandejaResponse(
    IReadOnlyList<BandejaItemDto> Items,
    int TotalItems,
    int Pagina,
    int TotalPaginas);
