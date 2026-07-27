using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace DocFlow.Infrastructure.Repositories;

public class ArchivadorRepository : IArchivadorRepository
{
    private readonly DocFlowDbContext _db;

    public ArchivadorRepository(DocFlowDbContext db) => _db = db;

    public async Task<Archivador?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await _db.Archivadores.FindAsync([id], cancellationToken);

    public async Task<Archivador?> GetWithPrestamosAsync(Guid id, CancellationToken cancellationToken = default)
        => await _db.Archivadores
            .Include(a => a.Prestamos.OrderByDescending(p => p.FechaPrestamo))
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

    public async Task<(IReadOnlyList<Archivador> Items, int Total)> SearchAsync(
        int? anio,
        int? mes,
        string? estado,
        string? busqueda,
        int pagina,
        int tamanoPagina,
        CancellationToken cancellationToken = default)
    {
        var query = _db.Archivadores.AsQueryable();

        if (anio.HasValue)
            query = query.Where(a => a.Anio == anio.Value);

        if (mes.HasValue)
            query = query.Where(a => a.Mes == mes.Value);

        if (!string.IsNullOrWhiteSpace(estado))
            query = query.Where(a => a.Estado.ToString() == estado);

        if (!string.IsNullOrWhiteSpace(busqueda))
            query = query.Where(a =>
                a.Caja.Contains(busqueda) ||
                (a.Descripcion != null && a.Descripcion.Contains(busqueda)));

        var total = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(a => a.Anio)
            .ThenByDescending(a => a.Mes)
            .ThenBy(a => a.Caja)
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync(cancellationToken);

        return (items, total);
    }

    public async Task SaveAsync(Archivador archivador, CancellationToken cancellationToken = default)
    {
        if (_db.Entry(archivador).State == EntityState.Detached)
            _db.Archivadores.Add(archivador);
        else
            _db.Archivadores.Update(archivador);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task AddPrestamoAsync(Prestamo prestamo, CancellationToken cancellationToken = default)
    {
        _db.Prestamos.Add(prestamo);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<Prestamo?> GetPrestamoActivoAsync(Guid archivadorId, CancellationToken cancellationToken = default)
        => await _db.Prestamos
            .Where(p => p.ArchivadorId == archivadorId && p.Estado == Domain.Enums.EstadoPrestamo.Activo)
            .OrderByDescending(p => p.FechaPrestamo)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<Prestamo>> GetPrestamosAsync(
        Guid archivadorId, CancellationToken cancellationToken = default)
        => await _db.Prestamos
            .Include(p => p.Usuario)
            .Where(p => p.ArchivadorId == archivadorId)
            .OrderByDescending(p => p.FechaPrestamo)
            .ToListAsync(cancellationToken);

    public async Task UpdatePrestamoAsync(Prestamo prestamo, CancellationToken cancellationToken = default)
    {
        _db.Prestamos.Update(prestamo);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
