using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Infrastructure.Repositories;

public class BandejaRepository : IBandejaRepository
{
    private readonly DocFlowDbContext _db;

    public BandejaRepository(DocFlowDbContext db) => _db = db;

    public async Task<(IReadOnlyList<Documento> Items, int Total)> GetBandejaAsync(
        Guid usuarioId,
        SubBandeja subBandeja,
        DateOnly? fechaDesde,
        DateOnly? fechaHasta,
        string? busqueda,
        string? formato,
        string? numero,
        int? correlativo,
        DateOnly? fechaDocumento,
        string? remitente,
        string? destinatario,
        string? materia,
        string? destinoInterno,
        string? estado,
        string? sortColumn,
        string? sortDirection,
        int pagina,
        int tamanoPagina,
        CancellationToken ct)
    {
        var baseQuery = _db.Documentos
            .Include(d => d.Destinatario)
            .Include(d => d.Creador).ThenInclude(u => u.Departamento)
            .Include(d => d.Responsable).ThenInclude(u => u.Departamento)
            .Include(d => d.DepartamentoOriginador)
            .Include(d => d.Tareas).ThenInclude(t => t.AsignadoA)
            .Include(d => d.Tareas).ThenInclude(t => t.Mandante)
            .Include(d => d.Tareas).ThenInclude(t => t.Respuestas).ThenInclude(r => r.Usuario)
            .Include(d => d.Adjuntos)
            .Include(d => d.Referencias)
            .Include(d => d.Observaciones);

        // Principal: todos los documentos enviados al usuario logueado, todos los estados
        IQueryable<Documento> query = subBandeja == SubBandeja.Principal
            ? baseQuery.Where(d => d.DestinatarioId == usuarioId)
            : baseQuery
                .Where(d => d.DestinatarioId == usuarioId)
                .Where(d => d.Estado != EstadoDocumento.Archivado
                         && d.Estado != EstadoDocumento.Anulado
                         && d.Estado != EstadoDocumento.Cerrado);

        if (fechaDesde.HasValue)
            query = query.Where(d => d.FechaDocumento >= fechaDesde.Value);
        if (fechaHasta.HasValue)
            query = query.Where(d => d.FechaDocumento <= fechaHasta.Value);
        if (!string.IsNullOrWhiteSpace(busqueda))
            query = query.Where(d =>
                d.Materia.Contains(busqueda) ||
                d.Remitente.Contains(busqueda) ||
                d.Numero.Contains(busqueda));
        if (!string.IsNullOrWhiteSpace(formato))
            query = query.Where(d => d.Formato.ToString() == formato);
        if (!string.IsNullOrWhiteSpace(numero))
            query = query.Where(d => d.Numero.Contains(numero));
        if (correlativo.HasValue)
            query = query.Where(d => d.Correlativo == correlativo.Value);
        if (fechaDocumento.HasValue)
            query = query.Where(d => d.FechaDocumento == fechaDocumento.Value);
        if (!string.IsNullOrWhiteSpace(remitente))
            query = query.Where(d => d.Remitente.Contains(remitente));
        if (!string.IsNullOrWhiteSpace(destinatario))
            query = query.Where(d => d.Destinatario != null && d.Destinatario.NombreCompleto.Contains(destinatario));
        if (!string.IsNullOrWhiteSpace(materia))
            query = query.Where(d => d.Materia.Contains(materia));
        if (!string.IsNullOrWhiteSpace(destinoInterno))
            query = query.Where(d => d.DepartamentoDestinoId.HasValue &&
                _db.Departamentos
                    .Where(dep => dep.Id == d.DepartamentoDestinoId)
                    .Any(dep => dep.Nombre.Contains(destinoInterno) || dep.Codigo.Contains(destinoInterno)));
        if (!string.IsNullOrWhiteSpace(estado) && Enum.TryParse<EstadoDocumento>(estado, true, out var estadoEnum))
            query = query.Where(d => d.Estado == estadoEnum);

        var total = await query.CountAsync(ct);

        bool desc = string.Equals(sortDirection, "desc", StringComparison.OrdinalIgnoreCase);
        var orderedQuery = (sortColumn?.ToLowerInvariant()) switch
        {
            "correlativo" => desc ? query.OrderByDescending(d => d.Correlativo) : query.OrderBy(d => d.Correlativo),
            "fecha" or "fechadocumento" => desc ? query.OrderByDescending(d => d.FechaDocumento) : query.OrderBy(d => d.FechaDocumento),
            "formato" => desc ? query.OrderByDescending(d => d.Formato) : query.OrderBy(d => d.Formato),
            "numero" => desc ? query.OrderByDescending(d => d.Numero) : query.OrderBy(d => d.Numero),
            "remitente" => desc ? query.OrderByDescending(d => d.Remitente) : query.OrderBy(d => d.Remitente),
            "destinatario" => desc ? query.OrderByDescending(d => d.Destinatario != null ? d.Destinatario.NombreCompleto : "") : query.OrderBy(d => d.Destinatario != null ? d.Destinatario.NombreCompleto : ""),
            "materia" => desc ? query.OrderByDescending(d => d.Materia) : query.OrderBy(d => d.Materia),
            "estado" => desc ? query.OrderByDescending(d => d.Estado) : query.OrderBy(d => d.Estado),
            _ => query.OrderByDescending(d => d.FechaDocumento)
        };

        var items = await (sortColumn is null
                ? orderedQuery.ThenBy(d => d.Estado == EstadoDocumento.Pendiente ? 0 : 1).ThenByDescending(d => d.FechaDocumento)
                : orderedQuery)
            .ThenByDescending(d => d.CreadoEn)
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync(ct);

        return (items, total);
    }

    public async Task<Documento?> GetByIdAsync(Guid id, CancellationToken ct)
        => await _db.Documentos.FindAsync([id], ct);

    public async Task<Documento?> GetDetalleAsync(Guid id, CancellationToken ct)
        => await _db.Documentos
            .Include(d => d.Destinatario)
            .Include(d => d.Creador).ThenInclude(u => u.Departamento)
            .Include(d => d.Responsable).ThenInclude(u => u.Departamento)
            .Include(d => d.DepartamentoOriginador)
            .Include(d => d.DepartamentoDestino)
            .Include(d => d.Movimientos)
            .Include(d => d.Tareas).ThenInclude(t => t.AsignadoA)
            .Include(d => d.Tareas).ThenInclude(t => t.Mandante)
            .Include(d => d.Tareas).ThenInclude(t => t.Respuestas).ThenInclude(r => r.Usuario)
            .Include(d => d.Adjuntos)
            .Include(d => d.Referencias)
            .Include(d => d.Observaciones)
            .FirstOrDefaultAsync(d => d.Id == id, ct);

    public async Task<int> GetNextCorrelativoAsync(CancellationToken ct)
    {
        var lastCorrelativo = await _db.Documentos
            .IgnoreQueryFilters()
            .Select(d => (int?)d.Correlativo)
            .MaxAsync(ct);

        return (lastCorrelativo ?? 0) + 1;
    }

    public async Task SaveAsync(Documento documento, CancellationToken ct)
    {
        var exists = await _db.Documentos.AnyAsync(d => d.Id == documento.Id, ct);

        if (exists)
            _db.Documentos.Update(documento);
        else
            _db.Documentos.Add(documento);

        await _db.SaveChangesAsync(ct);
    }

    public async Task AddMovimientoAsync(Movimiento movimiento, CancellationToken ct)
    {
        _db.Movimientos.Add(movimiento);
        await _db.SaveChangesAsync(ct);
    }
}
