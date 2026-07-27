using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace DocFlow.Infrastructure.Repositories;

public class ExpedienteRepository : IExpedienteRepository
{
    private readonly DocFlowDbContext _db;

    public ExpedienteRepository(DocFlowDbContext db) => _db = db;

    public async Task<Expediente?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await _db.Expedientes.FindAsync([id], cancellationToken);

    public async Task<Expediente?> GetWithDocumentsAsync(Guid id, CancellationToken cancellationToken = default)
        => await _db.Expedientes
            .Include(e => e.Documentos)
                .ThenInclude(ed => ed.Documento)
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    public async Task<Expediente?> GetWithHitosAsync(Guid id, CancellationToken cancellationToken = default)
        => await _db.Expedientes
            .Include(e => e.Hitos.OrderBy(h => h.Orden))
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    public async Task<Expediente?> GetWithBitacoraAsync(Guid id, CancellationToken cancellationToken = default)
        => await _db.Expedientes
            .Include(e => e.Bitacora.OrderByDescending(b => b.Fecha))
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Hito>> GetTreeAsync(Guid expedienteId, CancellationToken cancellationToken = default)
        => await _db.Hitos
            .Where(h => h.ExpedienteId == expedienteId)
            .OrderBy(h => h.Orden)
            .ToListAsync(cancellationToken);

    public async Task<(IReadOnlyList<Expediente> Items, int Total)> SearchAsync(
        string? busqueda,
        string? estado,
        string? tipo,
        Guid? departamentoId,
        Guid? responsableId,
        DateTime? fechaDesde,
        DateTime? fechaHasta,
        string? sortColumn,
        string? sortDirection,
        int pagina,
        int tamanoPagina,
        CancellationToken cancellationToken = default)
    {
        var query = _db.Expedientes
            .Include(e => e.Departamento)
            .Include(e => e.Responsable)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(busqueda))
            query = query.Where(e =>
                e.NumeroExpediente.Contains(busqueda) ||
                e.Titulo.Contains(busqueda) ||
                (e.Descripcion != null && e.Descripcion.Contains(busqueda)));

        if (!string.IsNullOrWhiteSpace(estado))
            query = query.Where(e => e.Estado.ToString() == estado);

        if (!string.IsNullOrWhiteSpace(tipo))
            query = query.Where(e => e.TipoExpediente == tipo);

        if (departamentoId.HasValue)
            query = query.Where(e => e.DepartamentoId == departamentoId.Value);

        if (responsableId.HasValue)
            query = query.Where(e => e.ResponsableId == responsableId.Value);

        if (fechaDesde.HasValue)
            query = query.Where(e => e.FechaCreacion >= fechaDesde.Value);

        if (fechaHasta.HasValue)
            query = query.Where(e => e.FechaCreacion <= fechaHasta.Value);

        var total = await query.CountAsync(cancellationToken);

        query = (sortColumn?.ToLowerInvariant(), sortDirection?.ToLowerInvariant()) switch
        {
            ("numero_expediente", "asc") => query.OrderBy(e => e.NumeroExpediente),
            ("numero_expediente", "desc") => query.OrderByDescending(e => e.NumeroExpediente),
            ("titulo", "asc") => query.OrderBy(e => e.Titulo),
            ("titulo", "desc") => query.OrderByDescending(e => e.Titulo),
            ("fecha_creacion", "asc") => query.OrderBy(e => e.FechaCreacion),
            ("fecha_creacion", "desc") => query.OrderByDescending(e => e.FechaCreacion),
            ("estado", "asc") => query.OrderBy(e => e.Estado),
            ("estado", "desc") => query.OrderByDescending(e => e.Estado),
            _ => query.OrderByDescending(e => e.FechaCreacion)
        };

        var items = await query
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync(cancellationToken);

        return (items, total);
    }

    public async Task SaveAsync(Expediente expediente, CancellationToken cancellationToken = default)
    {
        if (_db.Entry(expediente).State == EntityState.Detached)
            _db.Expedientes.Add(expediente);
        else
            _db.Expedientes.Update(expediente);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<ExpedienteDocumento?> GetDocumentoLinkAsync(
        Guid expedienteId, Guid documentoId, CancellationToken cancellationToken = default)
        => await _db.ExpedienteDocumentos
            .FirstOrDefaultAsync(ed => ed.ExpedienteId == expedienteId && ed.DocumentoId == documentoId, cancellationToken);

    public async Task AddDocumentoAsync(ExpedienteDocumento link, CancellationToken cancellationToken = default)
    {
        _db.ExpedienteDocumentos.Add(link);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveDocumentoAsync(ExpedienteDocumento link, CancellationToken cancellationToken = default)
    {
        _db.ExpedienteDocumentos.Remove(link);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Documento>> GetDocumentosAsync(
        Guid expedienteId, CancellationToken cancellationToken = default)
        => await _db.ExpedienteDocumentos
            .Where(ed => ed.ExpedienteId == expedienteId)
            .Include(ed => ed.Documento)
            .Where(ed => ed.Documento != null)
            .Select(ed => ed.Documento!)
            .ToListAsync(cancellationToken);

    public async Task AddHitoAsync(Hito hito, CancellationToken cancellationToken = default)
    {
        _db.Hitos.Add(hito);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Hito>> GetHitosAsync(
        Guid expedienteId, CancellationToken cancellationToken = default)
        => await _db.Hitos
            .Where(h => h.ExpedienteId == expedienteId)
            .OrderBy(h => h.Orden)
            .ToListAsync(cancellationToken);

    public async Task<Hito?> GetHitoByIdAsync(Guid hitoId, CancellationToken cancellationToken = default)
        => await _db.Hitos.FindAsync([hitoId], cancellationToken);

    public async Task AddBitacoraAsync(BitacoraExpediente entrada, CancellationToken cancellationToken = default)
    {
        _db.BitacoraExpedientes.Add(entrada);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<BitacoraExpediente>> GetBitacoraAsync(
        Guid expedienteId,
        DateTime? desde = null,
        DateTime? hasta = null,
        int pagina = 1,
        int tamanoPagina = 20,
        CancellationToken cancellationToken = default)
    {
        var query = _db.BitacoraExpedientes
            .Include(b => b.Usuario)
            .Where(b => b.ExpedienteId == expedienteId);

        if (desde.HasValue)
            query = query.Where(b => b.Fecha >= desde.Value);
        if (hasta.HasValue)
            query = query.Where(b => b.Fecha <= hasta.Value);

        return await query
            .OrderByDescending(b => b.Fecha)
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync(cancellationToken);
    }

    public async Task<TareaExpediente?> GetTareaByIdAsync(Guid tareaId, CancellationToken cancellationToken = default)
        => await _db.TareaExpedientes.FindAsync([tareaId], cancellationToken);

    public async Task<IReadOnlyList<TareaExpediente>> GetTareasByExpedienteIdAsync(
        Guid expedienteId, CancellationToken cancellationToken = default)
        => await _db.TareaExpedientes
            .Include(t => t.AsignadoA)
            .Include(t => t.CompletadoPor)
            .Where(t => t.ExpedienteId == expedienteId)
            .OrderBy(t => t.CreadoEn)
            .ToListAsync(cancellationToken);

    public async Task AddTareaAsync(TareaExpediente tarea, CancellationToken cancellationToken = default)
    {
        _db.TareaExpedientes.Add(tarea);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
