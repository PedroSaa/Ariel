namespace DocFlow.Application.Email.DTOs;

/// <summary>
/// Generic paginated response wrapper for email queries.
/// </summary>
public record PaginatedEmailResponse<T>(
    IReadOnlyList<T> Items,
    int TotalItems,
    int Pagina,
    int TotalPaginas);
