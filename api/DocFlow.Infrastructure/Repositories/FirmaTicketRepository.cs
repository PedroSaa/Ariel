using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Infrastructure.Repositories;

public class FirmaTicketRepository : IFirmaTicketRepository
{
    private readonly DocFlowDbContext _db;

    public FirmaTicketRepository(DocFlowDbContext db) => _db = db;

    public async Task<FirmaTicket?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _db.FirmaTickets.FirstOrDefaultAsync(t => t.Id == id, ct);

    public async Task<FirmaTicket?> GetByDocumentoIdAsync(Guid documentoId, CancellationToken ct = default)
        => await _db.FirmaTickets
            .Where(t => t.DocumentoId == documentoId)
            .OrderByDescending(t => t.FechaSolicitud)
            .FirstOrDefaultAsync(ct);

    public async Task<bool> ExistePendienteAsync(Guid documentoId, CancellationToken ct = default)
        => await _db.FirmaTickets.AnyAsync(
            t => t.DocumentoId == documentoId
              && (t.Estado == EstadoFirma.Pendiente || t.Estado == EstadoFirma.EnProceso),
            ct);

    public async Task<(IReadOnlyList<FirmaTicket> Items, int Total)> GetPagedAsync(
        Guid? documentoId,
        string? estado,
        Guid? solicitadoPor,
        int pagina,
        int tamanoPagina,
        CancellationToken ct = default)
    {
        var query = _db.FirmaTickets.AsQueryable();

        if (documentoId.HasValue)
            query = query.Where(t => t.DocumentoId == documentoId.Value);

        if (!string.IsNullOrWhiteSpace(estado) && Enum.TryParse<EstadoFirma>(estado, true, out var estadoEnum))
            query = query.Where(t => t.Estado == estadoEnum);

        if (solicitadoPor.HasValue)
            query = query.Where(t => t.SolicitadoPor == solicitadoPor.Value);

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(t => t.FechaSolicitud)
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync(ct);

        return (items, total);
    }

    public async Task AddAsync(FirmaTicket ticket, CancellationToken ct = default)
    {
        await _db.FirmaTickets.AddAsync(ticket, ct);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(FirmaTicket ticket, CancellationToken ct = default)
    {
        _db.FirmaTickets.Update(ticket);
        await _db.SaveChangesAsync(ct);
    }
}
