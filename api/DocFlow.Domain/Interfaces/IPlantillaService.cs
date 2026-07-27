using DocFlow.Domain.Entities.NumeracionesDocumento;

namespace DocFlow.Domain.Interfaces;

public interface IPlantillaService
{
    Task<List<PlantillaNumeracion>> ListarAsync(bool? soloActivos = null, CancellationToken ct = default);
    Task<PlantillaNumeracion> CrearAsync(int id, string descripcion, string patron, CancellationToken ct = default);
    Task<PlantillaNumeracion> ActualizarAsync(int id, string descripcion, string patron, CancellationToken ct = default);
    Task ToggleActivoAsync(int id, CancellationToken ct = default);
}
