namespace DocFlow.Application.Proveedores.DTOs;

// ── Summary for list ──
public record ProveedorListItemDto(
    Guid Id,
    string Rut,
    string Nombre,
    string Giro,
    string Estado);

// ── Paginated response ──
public record PaginatedProveedoresResponse(
    IReadOnlyList<ProveedorListItemDto> Items,
    int TotalItems,
    int Pagina,
    int TotalPaginas);
