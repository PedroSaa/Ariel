using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Infrastructure.Repositories;

public class UsuarioAdminRepository : IUsuarioAdminRepository
{
    private readonly DocFlowDbContext _db;

    public UsuarioAdminRepository(DocFlowDbContext db) => _db = db;

    public async Task<(IReadOnlyList<SeUsuari> Items, int Total)> GetPaginatedAsync(
        int page,
        int pageSize,
        string? rol,
        Guid? departamentoId,
        bool? activo,
        string? search,
        CancellationToken ct = default)
    {
        var query = BuildQuery().AsNoTracking();

        if (!string.IsNullOrWhiteSpace(rol))
        {
            query = query.Where(u => u.Rol != null && u.Rol.Nombre == rol);
        }

        if (departamentoId.HasValue)
            query = query.Where(u => u.DepartamentoId == departamentoId.Value);

        if (activo.HasValue)
            query = activo.Value
                ? query.Where(u => u.EstadoCuenta && u.Personal != null && u.Personal.Estado)
                : query.Where(u => !u.EstadoCuenta || u.Personal == null || !u.Personal.Estado);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var normalizedSearch = search.Trim().ToLower();
            query = query.Where(u =>
                u.Personal != null && (
                    (u.Personal.Nombres ?? string.Empty).ToLower().Contains(normalizedSearch)
                    || (u.Personal.ApellidoPaterno ?? string.Empty).ToLower().Contains(normalizedSearch)
                    || (u.Personal.ApellidoMaterno ?? string.Empty).ToLower().Contains(normalizedSearch)
                    || (u.Personal.Correo ?? string.Empty).ToLower().Contains(normalizedSearch)
                    || (u.Personal.Rut ?? string.Empty).ToLower().Contains(normalizedSearch)
                    || (u.Usucod ?? string.Empty).ToLower().Contains(normalizedSearch)));
        }

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderBy(u => u.Personal!.Nombres)
            .ThenBy(u => u.Personal!.ApellidoPaterno)
            .ThenBy(u => u.Personal!.ApellidoMaterno)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items, total);
    }

    public Task<SeUsuari?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => BuildQuery().FirstOrDefaultAsync(u => u.UsuarioId == id, ct);

    public Task<int> CountActiveAdministratorsAsync(CancellationToken ct = default)
        => BuildQuery().CountAsync(u =>
            u.EstadoCuenta && u.Personal != null && u.Personal.Estado && u.Rol != null && u.Rol.Nombre == "Administrador", ct);

    public async Task CreateAsync(SePersonal personal, SeUsuari usuario, CancellationToken ct = default)
    {
        _db.SePersonales.Add(personal);
        _db.SeUsuaris.Add(usuario);
        await _db.SaveChangesAsync(ct);
    }

    public Task UpdateAsync(SePersonal personal, SeUsuari usuario, CancellationToken ct = default)
    {
        _db.Entry(personal).State = EntityState.Modified;
        _db.Entry(usuario).State = EntityState.Modified;
        return _db.SaveChangesAsync(ct);
    }

    public Task<bool> ExistsByCorreoAsync(string correo, CancellationToken ct = default)
        => _db.SePersonales.AnyAsync(u => u.Correo == correo, ct);

    public Task<bool> ExistsByRutAsync(string rut, CancellationToken ct = default)
    {
        var normalizedRut = rut.Replace(".", string.Empty).Replace("-", string.Empty).Replace(" ", string.Empty).ToUpper();
        return _db.SePersonales.AnyAsync(u => u.Rut != null && u.Rut.Replace(".", string.Empty).Replace("-", string.Empty).Replace(" ", string.Empty).ToUpper() == normalizedRut, ct);
    }

    public Task<bool> ExistsByUsucodAsync(string usucod, CancellationToken ct = default)
        => _db.SePersonales.AnyAsync(u => u.Usucod == usucod, ct);

    private IQueryable<SeUsuari> BuildQuery()
        => _db.SeUsuaris
            .Include(x => x.Personal)
            .Include(x => x.Rol)
            .Include(x => x.Departamento);

}
