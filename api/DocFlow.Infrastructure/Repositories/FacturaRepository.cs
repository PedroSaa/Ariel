using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Infrastructure.Repositories;

public class FacturaRepository : IFacturaRepository
{
    private readonly DocFlowDbContext _db;

    public FacturaRepository(DocFlowDbContext db) => _db = db;

    public async Task AddAsync(Factura factura, CancellationToken cancellationToken = default)
    {
        _db.Facturas.Add(factura);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<Factura?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _db.Facturas
            .Include(f => f.Historial.OrderByDescending(h => h.OcurridoEn))
            .FirstOrDefaultAsync(f => f.Id == id, cancellationToken);
    }

    public async Task<Factura?> GetByClaveDteAsync(Guid proveedorId, int tipoDte, long folio, CancellationToken cancellationToken = default)
    {
        return await _db.Facturas
            .FirstOrDefaultAsync(
                f => f.ProveedorId == proveedorId && f.TipoDte == (TipoDTE)tipoDte && f.Folio == folio,
                cancellationToken);
    }

    public async Task<(IReadOnlyList<Factura> Items, int TotalCount)> GetListAsync(
        FacturaFilters filters,
        CancellationToken cancellationToken = default)
    {
        var page = filters.Page <= 0 ? 1 : filters.Page;
        var pageSize = filters.PageSize <= 0 ? 20 : filters.PageSize;

        var query = _db.Facturas.AsQueryable();

        if (TryResolveSubBandeja(filters.SubBandeja, out var estadoSubBandeja))
            query = query.Where(f => f.Estado == estadoSubBandeja);

        if (!string.IsNullOrWhiteSpace(filters.Formato))
        {
            var formato = filters.Formato.Trim();
            query = query.Where(f => f.TipoDte.ToString() == formato);
        }

        if (!string.IsNullOrWhiteSpace(filters.Proveedor))
        {
            var proveedor = filters.Proveedor.Trim().ToLowerInvariant();
            query = query.Where(f => f.ProveedorNombre.ToLower().Contains(proveedor));
        }

        if (filters.ProveedorId.HasValue)
            query = query.Where(f => f.ProveedorId == filters.ProveedorId.Value);

        if (filters.FechaDesde.HasValue)
            query = query.Where(f => f.FechaRecepcion >= filters.FechaDesde.Value);

        if (filters.FechaHasta.HasValue)
            query = query.Where(f => f.FechaRecepcion <= filters.FechaHasta.Value);

        if (filters.Estado.HasValue)
            query = query.Where(f => f.Estado == filters.Estado.Value);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(f => f.FechaRecepcion)
            .ThenByDescending(f => f.CreadoEn)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task SaveAsync(Factura factura, CancellationToken cancellationToken = default)
    {
        var exists = await _db.Facturas.AnyAsync(f => f.Id == factura.Id, cancellationToken);

        if (exists)
            _db.Facturas.Update(factura);
        else
            _db.Facturas.Add(factura);

        await _db.SaveChangesAsync(cancellationToken);
    }

    private static bool TryResolveSubBandeja(string? subBandeja, out EstadoFactura estado)
    {
        estado = default;

        if (string.IsNullOrWhiteSpace(subBandeja))
            return false;

        switch (subBandeja.Trim().ToLowerInvariant())
        {
            case "recibidas":
            case "por-validar":
                estado = EstadoFactura.Recibido;
                return true;
            case "en-revision":
                estado = EstadoFactura.Revision;
                return true;
            case "aprobadas":
                estado = EstadoFactura.Aprobado;
                return true;
            case "rechazadas":
                estado = EstadoFactura.Rechazado;
                return true;
            case "pagadas":
                estado = EstadoFactura.Pagado;
                return true;
            default:
                return false;
        }
    }
}
