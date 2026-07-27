using DocFlow.Domain.Entities;

namespace DocFlow.Domain.Interfaces;

public interface IProveedorRepository
{
    Task AddAsync(Proveedor proveedor, CancellationToken cancellationToken = default);
    Task<Proveedor?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Proveedor> Items, int TotalCount)> GetListAsync(
        string? search = null,
        int page = 1,
        int pageSize = 20,
        bool incluirInactivos = false,
        CancellationToken cancellationToken = default);
    Task UpdateAsync(Proveedor proveedor, CancellationToken cancellationToken = default);
    Task<bool> ExistsByRutAsync(int rutNumero, CancellationToken cancellationToken = default);
}
