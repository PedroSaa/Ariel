using DocFlow.Domain.Entities;

namespace DocFlow.Domain.Interfaces;

public interface IAuditoriaRepository
{
    Task<(IReadOnlyList<AuditoriaQueryResult> Items, int Total)> GetPaginatedAsync(
        int page, int pageSize, Guid? usuarioId, string? entidad, string? accion,
        DateTime? desde, DateTime? hasta, string? usuarioNombre);
    Task<AuditoriaQueryResult?> GetByIdWithUserAsync(Guid id);
    Task<ValoresFiltro> GetValoresFiltroAsync();
    Task AddAsync(RegistroAuditoria registro);
    Task<RegistroAuditoria?> GetByIdAsync(Guid id);
}
