using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;

namespace DocFlow.Domain.Interfaces;

/// <summary>
/// Repository contract for <see cref="DocDigitalDocumento"/> persistence.
/// </summary>
public interface IDocDigitalDocumentoRepository
{
    /// <summary>
    /// Persists a new DocDigitalDocumento.
    /// </summary>
    Task AddAsync(DocDigitalDocumento entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a DocDigitalDocumento by its external DocDigital identifier.
    /// </summary>
    Task<DocDigitalDocumento?> GetByDocDigitalIdAsync(string docDigitalId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a DocDigitalDocumento by its linked DocFlow Documento ID.
    /// </summary>
    Task<DocDigitalDocumento?> GetByDocumentoIdAsync(Guid documentoId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing DocDigitalDocumento (state transitions, metadata changes).
    /// </summary>
    Task UpdateAsync(DocDigitalDocumento entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns paginated results with optional filters.
    /// </summary>
    Task<(IReadOnlyList<DocDigitalDocumento> Items, int Total)> GetAllAsync(
        EstadoSeguimiento? estado = null,
        DateOnly? fechaDesde = null,
        DateOnly? fechaHasta = null,
        int pagina = 1,
        int tamanoPagina = 20,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns all documents whose tracking state is not terminal (Archivado).
    /// Used for bulk refresh operations.
    /// </summary>
    Task<IReadOnlyList<DocDigitalDocumento>> GetPendientesEnviadosAsync(
        CancellationToken cancellationToken = default);
}
