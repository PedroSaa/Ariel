using DocFlow.Application.Bandeja.DTOs;

namespace DocFlow.Application.Documentos.DTOs;

public record DocumentoSearchItemDto(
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
