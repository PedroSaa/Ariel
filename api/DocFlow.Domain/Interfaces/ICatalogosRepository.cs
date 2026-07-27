using DocFlow.Domain.Entities;

namespace DocFlow.Domain.Interfaces;

public interface ICatalogosRepository
{
    Task<IReadOnlyList<SeUsuari>> GetUsuariosActivosAsync(CancellationToken ct);
    Task<IReadOnlyList<Departamento>> GetDepartamentosActivosAsync(CancellationToken ct);
    Task<IReadOnlyList<FormatoDocumento>> GetFormatosDocumentoAsync(CancellationToken ct);
    Task<IReadOnlyList<EstadoCatalogo>> GetEstadosDocumentoAsync(CancellationToken ct);
    Task<IReadOnlyList<CategoriaDocumento>> GetCategoriasDocumentoAsync(CancellationToken ct);
}
