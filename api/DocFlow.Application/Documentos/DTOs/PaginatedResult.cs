namespace DocFlow.Application.Documentos.DTOs;

public record PaginatedResult<T>(
    IReadOnlyList<T> Items,
    int TotalItems,
    int Pagina,
    int TotalPaginas);
