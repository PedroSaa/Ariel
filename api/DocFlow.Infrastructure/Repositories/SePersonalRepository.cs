using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Infrastructure.Repositories;

public class SePersonalRepository : ISePersonalRepository
{
    private readonly DocFlowDbContext _db;

    public SePersonalRepository(DocFlowDbContext db)
    {
        _db = db;
    }

    public async Task<SePersonal?> GetByRutAsync(string rut, CancellationToken ct = default)
    {
        var normalizedRut = rut.Replace(".", string.Empty).Replace("-", string.Empty).Replace(" ", string.Empty).ToUpper();
        return await _db.SePersonales.FirstOrDefaultAsync(x => x.Rut != null && x.Rut.Replace(".", string.Empty).Replace("-", string.Empty).Replace(" ", string.Empty).ToUpper() == normalizedRut, ct);
    }

    public async Task<SePersonal?> GetByCorreoAsync(string correo, CancellationToken ct = default)
        => await _db.SePersonales.FirstOrDefaultAsync(x => x.Correo == correo, ct);

    public async Task<SePersonal?> GetByUsucodAsync(string usucod, CancellationToken ct = default)
        => await _db.SePersonales.FirstOrDefaultAsync(x => x.Usucod == usucod, ct);

    public async Task CreateAsync(SePersonal personal, CancellationToken ct = default)
    {
        _db.SePersonales.Add(personal);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(SePersonal personal, CancellationToken ct = default)
    {
        _db.Entry(personal).State = EntityState.Modified;
        await _db.SaveChangesAsync(ct);
    }

}
