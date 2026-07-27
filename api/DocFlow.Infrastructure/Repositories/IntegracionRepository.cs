using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Infrastructure.Repositories;

public class IntegracionRepository : IIntegracionRepository
{
    private readonly DocFlowDbContext _db;

    public IntegracionRepository(DocFlowDbContext db) => _db = db;

    // TODO: Seed stub entries for DocDigital, FirmaGob, SII, Email via DataSeeder once EF migration is applied.
    public async Task<IReadOnlyList<ConfiguracionIntegracion>> GetAllAsync()
        => await _db.ConfiguracionesIntegracion.OrderBy(i => i.Nombre).ToListAsync();

    public async Task<ConfiguracionIntegracion?> GetByIdAsync(Guid id)
        => await _db.ConfiguracionesIntegracion.FirstOrDefaultAsync(i => i.Id == id);

    public async Task<ConfiguracionIntegracion?> GetByNombreAsync(string nombre)
        => await _db.ConfiguracionesIntegracion.FirstOrDefaultAsync(i => i.Nombre == nombre);

    public async Task UpdateAsync(ConfiguracionIntegracion integracion)
    {
        _db.ConfiguracionesIntegracion.Update(integracion);
        await _db.SaveChangesAsync();
    }
}
