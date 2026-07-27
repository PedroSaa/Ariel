using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Infrastructure.Repositories;

public class SeUsuariRepository : ISeUsuariRepository
{
    private readonly DocFlowDbContext _db;

    public SeUsuariRepository(DocFlowDbContext db)
    {
        _db = db;
    }

    public Task<SeUsuari?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => BuildQuery().FirstOrDefaultAsync(x => x.UsuarioId == id, ct);

    public Task<SeUsuari?> GetByUsucodAsync(string usucod, CancellationToken ct = default)
        => BuildQuery().FirstOrDefaultAsync(x => x.Usucod == usucod, ct);

    public Task<SeUsuari?> GetByIdentifierAsync(string identifier, CancellationToken ct = default)
        => BuildQuery().FirstOrDefaultAsync(x => x.Usucod == identifier || (x.Personal != null && x.Personal.Correo == identifier), ct);

    public Task<SeUsuari?> GetByCorreoAsync(string correo, CancellationToken ct = default)
        => BuildQuery().FirstOrDefaultAsync(x => x.Personal != null && x.Personal.Correo == correo, ct);

    public Task<SeUsuari?> GetByRutAsync(string rut, CancellationToken ct = default)
    {
        var normalizedRut = rut.Replace(".", string.Empty).Replace("-", string.Empty).Replace(" ", string.Empty).ToUpper();
        return BuildQuery().FirstOrDefaultAsync(x => x.Personal != null && x.Personal.Rut != null && x.Personal.Rut.Replace(".", string.Empty).Replace("-", string.Empty).Replace(" ", string.Empty).ToUpper() == normalizedRut, ct);
    }

    public async Task<SeUsuari?> GetByRefreshTokenAsync(string refreshToken, CancellationToken ct = default)
    {
        var hash = SeUsuari.ComputeTokenHash(refreshToken);
        return await BuildQuery().FirstOrDefaultAsync(x => x.RefreshTokenHash == hash, ct);
    }

    public Task<SeUsuari?> GetFirstByRoleAsync(string roleName, CancellationToken ct = default)
        => BuildQuery().FirstOrDefaultAsync(x => x.Rol != null && x.Rol.Nombre == roleName && x.EstadoCuenta, ct);

    public async Task CreateAsync(SeUsuari usuario, CancellationToken ct = default)
    {
        _db.SeUsuaris.Add(usuario);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(SeUsuari usuario, CancellationToken ct = default)
    {
        _db.Entry(usuario).State = EntityState.Modified;
        await _db.SaveChangesAsync(ct);
    }

    private IQueryable<SeUsuari> BuildQuery()
        => _db.SeUsuaris
            .Include(x => x.Personal)
            .Include(x => x.Rol)
                .ThenInclude(x => x!.RolPermisos)
                .ThenInclude(x => x.Permiso)
            .Include(x => x.Departamento);

}
