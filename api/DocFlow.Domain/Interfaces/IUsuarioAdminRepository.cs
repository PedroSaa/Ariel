using DocFlow.Domain.Entities;

namespace DocFlow.Domain.Interfaces;

public interface IUsuarioAdminRepository
{
    Task<(IReadOnlyList<SeUsuari> Items, int Total)> GetPaginatedAsync(int page, int pageSize, string? rol, Guid? departamentoId, bool? activo, string? search, CancellationToken ct = default);
    Task<SeUsuari?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<int> CountActiveAdministratorsAsync(CancellationToken ct = default);
    Task CreateAsync(SePersonal personal, SeUsuari usuario, CancellationToken ct = default);
    Task UpdateAsync(SePersonal personal, SeUsuari usuario, CancellationToken ct = default);
    Task<bool> ExistsByCorreoAsync(string correo, CancellationToken ct = default);
    Task<bool> ExistsByRutAsync(string rut, CancellationToken ct = default);
    Task<bool> ExistsByUsucodAsync(string usucod, CancellationToken ct = default);
}
