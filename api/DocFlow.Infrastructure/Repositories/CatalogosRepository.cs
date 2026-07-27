using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Infrastructure.Repositories;

public class CatalogosRepository : ICatalogosRepository
{
    private readonly DocFlowDbContext _db;

    public CatalogosRepository(DocFlowDbContext db) => _db = db;

    public async Task<IReadOnlyList<SeUsuari>> GetUsuariosActivosAsync(CancellationToken ct)
        => await _db.SeUsuaris
            .Include(u => u.Personal)
            .Include(u => u.Rol)
            .Include(u => u.Departamento)
            .Where(u => u.EstadoCuenta && u.Personal != null && u.Personal.Estado)
            .OrderBy(u => u.Personal!.Nombres)
            .ThenBy(u => u.Personal!.ApellidoPaterno)
            .ThenBy(u => u.Personal!.ApellidoMaterno)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Departamento>> GetDepartamentosActivosAsync(CancellationToken ct)
        => await _db.Departamentos
            .Where(d => d.Activo)
            .OrderBy(d => d.Nombre)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<FormatoDocumento>> GetFormatosDocumentoAsync(CancellationToken ct)
        => await _db.FormatosDocumento
            .OrderBy(f => f.Nombre)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<EstadoCatalogo>> GetEstadosDocumentoAsync(CancellationToken ct)
        => await _db.EstadosDocumento
            .OrderBy(e => e.Nombre)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<CategoriaDocumento>> GetCategoriasDocumentoAsync(CancellationToken ct)
        => await _db.CategoriasDocumento
            .OrderBy(c => c.Nombre)
            .ToListAsync(ct);
}
