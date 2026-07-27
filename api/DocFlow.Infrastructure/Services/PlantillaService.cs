using DocFlow.Domain.Entities.NumeracionesDocumento;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Infrastructure.Services;

public class PlantillaService : IPlantillaService
{
    private readonly DocFlowDbContext _db;

    public PlantillaService(DocFlowDbContext db) => _db = db;

    public async Task<List<PlantillaNumeracion>> ListarAsync(bool? soloActivos = null, CancellationToken ct = default)
    {
        var query = _db.PlantillasNumeracion.AsQueryable();

        if (soloActivos == true)
            query = query.Where(p => p.Activo);

        return await query.OrderBy(p => p.Id).ToListAsync(ct);
    }

    public async Task<PlantillaNumeracion> CrearAsync(int id, string descripcion, string patron, CancellationToken ct = default)
    {
        var exists = await _db.PlantillasNumeracion.AnyAsync(p => p.Id == id, ct);
        if (exists)
            throw new InvalidOperationException($"Ya existe una plantilla con Id {id}.");

        var plantilla = new PlantillaNumeracion(id, descripcion, patron);
        _db.PlantillasNumeracion.Add(plantilla);
        await _db.SaveChangesAsync(ct);
        return plantilla;
    }

    public async Task<PlantillaNumeracion> ActualizarAsync(int id, string descripcion, string patron, CancellationToken ct = default)
    {
        var plantilla = await _db.PlantillasNumeracion.FindAsync([id], ct)
            ?? throw new KeyNotFoundException($"No existe plantilla con Id {id}.");

        plantilla.Actualizar(descripcion, patron);
        await _db.SaveChangesAsync(ct);
        return plantilla;
    }

    public async Task ToggleActivoAsync(int id, CancellationToken ct = default)
    {
        var plantilla = await _db.PlantillasNumeracion.FindAsync([id], ct)
            ?? throw new KeyNotFoundException($"No existe plantilla con Id {id}.");

        if (plantilla.Activo)
            plantilla.Desactivar();
        else
            plantilla.Activar();

        await _db.SaveChangesAsync(ct);
    }
}
