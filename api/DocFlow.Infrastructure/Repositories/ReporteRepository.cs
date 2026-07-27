using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Infrastructure.Repositories;

public class ReporteRepository : IReporteRepository
{
    private readonly DocFlowDbContext _db;

    public ReporteRepository(DocFlowDbContext db) => _db = db;

    public async Task AddAsync(Reporte reporte)
    {
        _db.Reportes.Add(reporte);
        await _db.SaveChangesAsync();
    }

    public async Task<Reporte?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _db.Reportes
            .Include(r => r.GeneradoPor)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }
}
