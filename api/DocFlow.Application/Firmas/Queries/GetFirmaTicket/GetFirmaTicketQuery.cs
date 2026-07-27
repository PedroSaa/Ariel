using DocFlow.Application.Firmas.DTOs;
using DocFlow.Domain.Interfaces;
using MediatR;

namespace DocFlow.Application.Firmas.Queries.GetFirmaTicket;

/// <summary>
/// Returns full detail for a FirmaTicket including document and user info.
/// </summary>
public record GetFirmaTicketQuery(Guid TicketId) : IRequest<FirmaTicketDetalleDto>;

public class GetFirmaTicketHandler : IRequestHandler<GetFirmaTicketQuery, FirmaTicketDetalleDto>
{
    private readonly IFirmaTicketRepository _ticketRepo;
    private readonly IBandejaRepository _bandejaRepo;

    public GetFirmaTicketHandler(
        IFirmaTicketRepository ticketRepo,
        IBandejaRepository bandejaRepo)
    {
        _ticketRepo = ticketRepo;
        _bandejaRepo = bandejaRepo;
    }

    public async Task<FirmaTicketDetalleDto> Handle(
        GetFirmaTicketQuery query,
        CancellationToken ct)
    {
        var ticket = await _ticketRepo.GetByIdAsync(query.TicketId, ct)
            ?? throw new KeyNotFoundException($"FirmaTicket {query.TicketId} no encontrado.");

        var documento = await _bandejaRepo.GetDetalleAsync(ticket.DocumentoId, ct);

        return new FirmaTicketDetalleDto(
            ticket.Id,
            ticket.DocumentoId,
            ticket.ExternalTicketId,
            ticket.Estado.ToString(),
            ticket.SolicitadoPor,
            string.Empty, // user name resolution deferred — no IUsuarioRepository in scope
            ticket.FechaSolicitud,
            ticket.FechaValidacion,
            ticket.Observacion,
            documento?.Numero ?? string.Empty,
            documento?.Estado.ToString() ?? string.Empty);
    }
}
