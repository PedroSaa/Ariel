using DocFlow.Domain.Entities;

namespace DocFlow.Domain.Interfaces;

public interface IFirmaTicketRepository
{
    Task<FirmaTicket?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<FirmaTicket?> GetByDocumentoIdAsync(Guid documentoId, CancellationToken cancellationToken = default);
    Task<bool> ExistePendienteAsync(Guid documentoId, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<FirmaTicket> Items, int Total)> GetPagedAsync(
        Guid? documentoId,
        string? estado,
        Guid? solicitadoPor,
        int pagina,
        int tamanoPagina,
        CancellationToken cancellationToken = default);
    Task AddAsync(FirmaTicket ticket, CancellationToken cancellationToken = default);
    Task UpdateAsync(FirmaTicket ticket, CancellationToken cancellationToken = default);
}
