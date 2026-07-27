using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Infrastructure.Repositories;

public class AuditoriaRepository : IAuditoriaRepository
{
    private readonly DocFlowDbContext _db;

    public AuditoriaRepository(DocFlowDbContext db) => _db = db;

    public async Task<(IReadOnlyList<AuditoriaQueryResult> Items, int Total)> GetPaginatedAsync(
        int page,
        int pageSize,
        Guid? usuarioId,
        string? entidad,
        string? accion,
        DateTime? desde,
        DateTime? hasta,
        string? usuarioNombre)
    {
        var query = from ra in _db.RegistrosAuditoria
                    join su in _db.SeUsuaris on ra.UsuarioId equals su.UsuarioId into suJoin
                    from su in suJoin.DefaultIfEmpty()
                    join sp in _db.SePersonales on su.Usucod equals sp.Usucod into spJoin
                    from sp in spJoin.DefaultIfEmpty()
                    select new { Registro = ra, Nombre = sp != null ? sp.Nombres + " " + sp.ApellidoPaterno : null };

        if (usuarioId.HasValue)
            query = query.Where(x => x.Registro.UsuarioId == usuarioId.Value);

        if (!string.IsNullOrWhiteSpace(entidad))
            query = query.Where(x => x.Registro.Entidad == entidad);

        if (!string.IsNullOrWhiteSpace(accion))
            query = query.Where(x => x.Registro.Accion == accion);

        if (desde.HasValue)
            query = query.Where(x => x.Registro.CreadoEn >= desde.Value);

        if (hasta.HasValue)
            query = query.Where(x => x.Registro.CreadoEn <= hasta.Value);

        if (!string.IsNullOrWhiteSpace(usuarioNombre))
            query = query.Where(x => x.Nombre != null && x.Nombre.Contains(usuarioNombre));

        var total = await query.CountAsync();

        var items = await query
            .OrderByDescending(x => x.Registro.CreadoEn)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var results = items
            .Select(x => new AuditoriaQueryResult(x.Registro, x.Nombre))
            .ToList();

        return (results, total);
    }

    public async Task<AuditoriaQueryResult?> GetByIdWithUserAsync(Guid id)
    {
        var query = from ra in _db.RegistrosAuditoria
                    join su in _db.SeUsuaris on ra.UsuarioId equals su.UsuarioId into suJoin
                    from su in suJoin.DefaultIfEmpty()
                    join sp in _db.SePersonales on su.Usucod equals sp.Usucod into spJoin
                    from sp in spJoin.DefaultIfEmpty()
                    where ra.Id == id
                    select new AuditoriaQueryResult(ra, sp != null ? sp.Nombres + " " + sp.ApellidoPaterno : null);

        return await query.FirstOrDefaultAsync();
    }

    public async Task<ValoresFiltro> GetValoresFiltroAsync()
    {
        var acciones = await _db.RegistrosAuditoria
            .Select(r => r.Accion)
            .Distinct()
            .OrderBy(a => a)
            .ToListAsync();

        var entidades = await _db.RegistrosAuditoria
            .Select(r => r.Entidad)
            .Distinct()
            .OrderBy(e => e)
            .ToListAsync();

        return new ValoresFiltro(acciones, entidades);
    }

    public async Task AddAsync(RegistroAuditoria registro)
    {
        _db.RegistrosAuditoria.Add(registro);
        await _db.SaveChangesAsync();
    }

    public async Task<RegistroAuditoria?> GetByIdAsync(Guid id)
        => await _db.RegistrosAuditoria.FindAsync(id);
}
