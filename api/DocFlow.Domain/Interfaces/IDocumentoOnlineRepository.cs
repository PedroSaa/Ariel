using DocFlow.Domain.Entities;

namespace DocFlow.Domain.Interfaces;

public interface IDocumentoOnlineRepository
{
    Task<DocumentoOnline?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<DocumentoOnline?> GetByDocumentoIdAsync(Guid documentoId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<VersionDocumentoOnline>> GetVersionesAsync(Guid documentoOnlineId, CancellationToken cancellationToken = default);
    Task SaveAsync(DocumentoOnline documentoOnline, CancellationToken cancellationToken = default);
    Task AddVersionAsync(VersionDocumentoOnline version, CancellationToken cancellationToken = default);
    Task AddAdjuntoAsync(Adjunto adjunto, CancellationToken cancellationToken = default);
}
