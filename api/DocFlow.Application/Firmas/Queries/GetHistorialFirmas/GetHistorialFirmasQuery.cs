using DocFlow.Application.Firmas.DTOs;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using MediatR;

namespace DocFlow.Application.Firmas.Queries.GetHistorialFirmas;

/// <summary>
/// Returns a paginated list of FirmaTickets filtered by documentoId, estado, and/or solicitadoPor.
/// Results are ordered by FechaSolicitud descending. Default page size is 20.
/// </summary>
public record GetHistorialFirmasQuery(
    Guid? DocumentoId,
    EstadoFirma? Estado,
    Guid? SolicitadoPor,
    int PageNumber,
    int PageSize) : IRequest<PagedResult<FirmaTicketResumenDto>>;

public class GetHistorialFirmasHandler : IRequestHandler<GetHistorialFirmasQuery, PagedResult<FirmaTicketResumenDto>>
{
    private readonly IFirmaTicketRepository _ticketRepo;
    private readonly IBandejaRepository _bandejaRepo;

    public GetHistorialFirmasHandler(
        IFirmaTicketRepository ticketRepo,
        IBandejaRepository bandejaRepo)
    {
        _ticketRepo = ticketRepo;
        _bandejaRepo = bandejaRepo;
    }

    public async Task<PagedResult<FirmaTicketResumenDto>> Handle(
        GetHistorialFirmasQuery query,
        CancellationToken ct)
    {
        var pageSize = query.PageSize > 0 ? query.PageSize : 20;
        var pageNumber = query.PageNumber > 0 ? query.PageNumber : 1;

        var (items, total) = await _ticketRepo.GetPagedAsync(
            query.DocumentoId,
            query.Estado?.ToString(),
            query.SolicitadoPor,
            pageNumber,
            pageSize,
            ct);

        // Resolve document numbers in batch
        var documentoIds = items.Select(t => t.DocumentoId).Distinct().ToList();
        var documentos = new Dictionary<Guid, string>();
        foreach (var docId in documentoIds)
        {
            var doc = await _bandejaRepo.GetByIdAsync(docId, ct);
            if (doc is not null)
                documentos[docId] = doc.Numero;
        }

        var dtos = items.Select(t => new FirmaTicketResumenDto(
            t.Id,
            t.DocumentoId,
            documentos.GetValueOrDefault(t.DocumentoId, string.Empty),
            t.Estado.ToString(),
            t.SolicitadoPor,
            t.FechaSolicitud,
            t.FechaValidacion)).ToList();

        return new PagedResult<FirmaTicketResumenDto>(dtos, total, pageNumber, pageSize);
    }
}
