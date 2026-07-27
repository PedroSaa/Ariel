using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Infrastructure.Repositories;

public class DocDigitalDocumentoRepository : IDocDigitalDocumentoRepository
{
    private readonly DocFlowDbContext _db;

    public DocDigitalDocumentoRepository(DocFlowDbContext db) => _db = db;

    public async Task AddAsync(DocDigitalDocumento entity, CancellationToken cancellationToken = default)
    {
        _db.DocDigitalDocumentos.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<DocDigitalDocumento?> GetByDocDigitalIdAsync(
        string docDigitalId,
        CancellationToken cancellationToken = default)
    {
        return await _db.DocDigitalDocumentos
            .FirstOrDefaultAsync(d => d.DocDigitalId == docDigitalId, cancellationToken);
    }

    public async Task<DocDigitalDocumento?> GetByDocumentoIdAsync(
        Guid documentoId,
        CancellationToken cancellationToken = default)
    {
        return await _db.DocDigitalDocumentos
            .FirstOrDefaultAsync(d => d.DocumentoId == documentoId, cancellationToken);
    }

    public async Task UpdateAsync(DocDigitalDocumento entity, CancellationToken cancellationToken = default)
    {
        _db.DocDigitalDocumentos.Update(entity);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<(IReadOnlyList<DocDigitalDocumento> Items, int Total)> GetAllAsync(
        EstadoSeguimiento? estado = null,
        DateOnly? fechaDesde = null,
        DateOnly? fechaHasta = null,
        int pagina = 1,
        int tamanoPagina = 20,
        CancellationToken cancellationToken = default)
    {
        var query = _db.DocDigitalDocumentos.AsQueryable();

        if (estado.HasValue)
            query = query.Where(d => d.Estado == estado.Value);

        if (fechaDesde.HasValue)
        {
            var desde = fechaDesde.Value.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            query = query.Where(d => d.FechaUltimaActualizacion >= desde);
        }

        if (fechaHasta.HasValue)
        {
            var hasta = fechaHasta.Value.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);
            query = query.Where(d => d.FechaUltimaActualizacion <= hasta);
        }

        var total = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(d => d.FechaUltimaActualizacion)
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync(cancellationToken);

        return (items, total);
    }

    public async Task<IReadOnlyList<DocDigitalDocumento>> GetPendientesEnviadosAsync(
        CancellationToken cancellationToken = default)
    {
        return await _db.DocDigitalDocumentos
            .Where(d => d.Estado != EstadoSeguimiento.Archivado)
            .ToListAsync(cancellationToken);
    }
}
