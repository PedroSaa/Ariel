using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Infrastructure.Repositories;

public class MarcajeRepository : IMarcajeRepository
{
    private readonly DocFlowDbContext _db;

    public MarcajeRepository(DocFlowDbContext db) => _db = db;

    public async Task AddAsync(Marcaje marcaje, CancellationToken cancellationToken = default)
    {
        await _db.Marcajes.AddAsync(marcaje, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<Marcaje?> GetUltimoPorEmpleadoAsync(Guid empleadoId, CancellationToken cancellationToken = default)
        => await _db.Marcajes
            .AsNoTracking()
            .Where(m => m.EmpleadoId == empleadoId)
            .OrderByDescending(m => m.FechaHora)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<Marcaje>> GetHoyPorEmpleadoAsync(
        Guid empleadoId,
        DateOnly fechaLocal,
        CancellationToken cancellationToken = default)
        => await _db.Marcajes
            .AsNoTracking()
            .Where(m => m.EmpleadoId == empleadoId && m.FechaLocal == fechaLocal)
            .OrderBy(m => m.FechaHora)
            .ToListAsync(cancellationToken);

    public async Task<(IReadOnlyList<Marcaje> Items, int Total)> GetHistorialPorEmpleadoAsync(
        Guid empleadoId,
        int pagina,
        int tamanoPagina,
        CancellationToken cancellationToken = default)
    {
        var query = _db.Marcajes
            .AsNoTracking()
            .Where(m => m.EmpleadoId == empleadoId);

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(m => m.FechaHora)
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync(cancellationToken);

        return (items, total);
    }

    public async Task<(IReadOnlyList<ResumenDepartamentoMarcaje> Items, int Total)> GetResumenDepartamentoAsync(
        Guid departamentoId,
        DateOnly fechaLocal,
        int pagina,
        int tamanoPagina,
        CancellationToken cancellationToken = default)
    {
        var baseQuery = _db.Marcajes
            .AsNoTracking()
            .Where(m => m.DepartamentoId == departamentoId && m.FechaLocal == fechaLocal);

        var groupedQuery = baseQuery
            .GroupBy(m => new { m.EmpleadoId, m.DepartamentoId, m.FechaLocal })
            .Select(group => new
            {
                group.Key.EmpleadoId,
                group.Key.DepartamentoId,
                group.Key.FechaLocal,
                TotalMarcajes = group.Count(),
                PrimerMarcaje = group.Min(m => (DateTime?)m.FechaHora),
                UltimoMarcaje = group.Max(m => (DateTime?)m.FechaHora)
            });

        var total = await groupedQuery.CountAsync(cancellationToken);

        var resumenes = await groupedQuery
            .OrderBy(item => item.EmpleadoId)
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync(cancellationToken);

        var empleadoIds = resumenes
            .Select(resumen => resumen.EmpleadoId)
            .Distinct()
            .ToList();

        var ultimosTipos = await baseQuery
            .Where(m => empleadoIds.Contains(m.EmpleadoId))
            .OrderBy(m => m.EmpleadoId)
            .ThenByDescending(m => m.FechaHora)
            .ThenByDescending(m => m.Id)
            .Select(m => new
            {
                m.EmpleadoId,
                m.DepartamentoId,
                m.FechaLocal,
                m.Tipo
            })
            .ToListAsync(cancellationToken);

        var ultimoTipoPorEmpleado = ultimosTipos
            .GroupBy(m => (m.EmpleadoId, m.DepartamentoId, m.FechaLocal))
            .ToDictionary(group => group.Key, group => (DocFlow.Domain.Enums.TipoMarcaje?)group.First().Tipo);

        var items = resumenes
            .Select(resumen => new ResumenDepartamentoMarcaje(
                resumen.EmpleadoId,
                resumen.DepartamentoId,
                resumen.FechaLocal,
                resumen.TotalMarcajes,
                resumen.PrimerMarcaje,
                resumen.UltimoMarcaje,
                ultimoTipoPorEmpleado.GetValueOrDefault((resumen.EmpleadoId, resumen.DepartamentoId, resumen.FechaLocal))))
            .ToList();

        return (items, total);
    }
}
