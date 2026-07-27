using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Infrastructure.Repositories;

public class ConfiguracionRepository : IConfiguracionRepository
{
    private readonly DocFlowDbContext _db;

    public ConfiguracionRepository(DocFlowDbContext db) => _db = db;

    public async Task<IReadOnlyList<ConfiguracionSistema>> GetAllAsync()
        => await _db.ConfiguracionesSistema.OrderBy(c => c.Clave).ToListAsync();

    public async Task<ConfiguracionSistema?> GetByClaveAsync(string clave)
        => await _db.ConfiguracionesSistema.FirstOrDefaultAsync(c => c.Clave == clave);

    public async Task UpsertAsync(ConfiguracionSistema config)
    {
        var existing = await _db.ConfiguracionesSistema
            .AsTracking()
            .FirstOrDefaultAsync(c => c.Id == config.Id);

        if (existing is null)
            _db.ConfiguracionesSistema.Add(config);
        else
            _db.ConfiguracionesSistema.Update(config);

        await _db.SaveChangesAsync();
    }
}
