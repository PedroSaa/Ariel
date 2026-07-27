namespace DocFlow.Application.Documentos.DTOs;

public record DocumentoSearchFilters(
    string? Remitente,
    string? Destinatario,
    string? Estado,
    Guid? DepartamentoId,
    DateOnly? FechaDesde,
    DateOnly? FechaHasta,
    string? Formato,
    string? Materia,
    string? Numero,
    int? Correlativo);
