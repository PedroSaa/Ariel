namespace DocFlow.Application.Marcajes.DTOs;

public record MarcajeDto(
    Guid Id,
    Guid EmpleadoId,
    string Tipo,
    DateTime FechaHora,
    DateOnly FechaLocal,
    Guid DepartamentoId,
    string? Ubicacion,
    Guid RegistradoPor);

public record PaginatedMarcajesResponse(
    IReadOnlyList<MarcajeDto> Items,
    int TotalItems,
    int Pagina,
    int TotalPaginas);

public record ResumenDepartamentoMarcajeDto(
    Guid EmpleadoId,
    Guid DepartamentoId,
    DateOnly FechaLocal,
    int TotalMarcajes,
    DateTime? PrimerMarcaje,
    DateTime? UltimoMarcaje,
    string? UltimoTipo);

public record PaginatedResumenDepartamentoMarcajesResponse(
    IReadOnlyList<ResumenDepartamentoMarcajeDto> Items,
    int TotalItems,
    int Pagina,
    int TotalPaginas);
