using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Infrastructure.Repositories;

public class DocumentoOnlineRepository : IDocumentoOnlineRepository
{
    private readonly DocFlowDbContext _db;

    public DocumentoOnlineRepository(DocFlowDbContext db) => _db = db;

    public async Task<DocumentoOnline?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await _db.DocumentosOnline
            .Include(d => d.Versiones)
            .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);

    public async Task<DocumentoOnline?> GetByDocumentoIdAsync(Guid documentoId, CancellationToken cancellationToken = default)
        => await _db.DocumentosOnline
            .Include(d => d.Versiones)
            .FirstOrDefaultAsync(d => d.DocumentoId == documentoId, cancellationToken);

    public async Task<IReadOnlyList<VersionDocumentoOnline>> GetVersionesAsync(
        Guid documentoOnlineId, CancellationToken cancellationToken = default)
        => await _db.VersionesDocumentoOnline
            .Where(v => v.DocumentoOnlineId == documentoOnlineId)
            .OrderByDescending(v => v.VersionNumero)
            .ToListAsync(cancellationToken);

    public async Task SaveAsync(DocumentoOnline documentoOnline, CancellationToken cancellationToken = default)
    {
        var exists = await _db.DocumentosOnline.AnyAsync(d => d.Id == documentoOnline.Id, cancellationToken);
        if (exists)
            _db.DocumentosOnline.Update(documentoOnline);
        else
            _db.DocumentosOnline.Add(documentoOnline);

        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task AddVersionAsync(VersionDocumentoOnline version, CancellationToken cancellationToken = default)
    {
        _db.VersionesDocumentoOnline.Add(version);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task AddAdjuntoAsync(Adjunto adjunto, CancellationToken cancellationToken = default)
    {
        _db.Adjuntos.Add(adjunto);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
