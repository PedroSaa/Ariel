using DocFlow.Application.Firmas.DTOs;
using DocFlow.Application.Integraciones;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Firmas.Commands.SolicitarFirma;

/// <summary>
/// Solicits an electronic signature ticket for a document.
/// Preconditions: document exists, estado is Recibido or EnProceso, no active ticket exists.
/// </summary>
public record SolicitarFirmaCommand(
    Guid DocumentoId,
    Guid SolicitadoPor) : IRequest<SolicitarFirmaResponse>;

public class SolicitarFirmaValidator : AbstractValidator<SolicitarFirmaCommand>
{
    public SolicitarFirmaValidator()
    {
        RuleFor(x => x.DocumentoId).NotEmpty()
            .WithMessage("El DocumentoId es obligatorio.");
        RuleFor(x => x.SolicitadoPor).NotEmpty()
            .WithMessage("El usuario solicitante es obligatorio.");
    }
}

public class SolicitarFirmaHandler : IRequestHandler<SolicitarFirmaCommand, SolicitarFirmaResponse>
{
    private readonly IBandejaRepository _bandejaRepo;
    private readonly IFirmaTicketRepository _ticketRepo;
    private readonly IFirmaGobService _firmaGobService;

    public SolicitarFirmaHandler(
        IBandejaRepository bandejaRepo,
        IFirmaTicketRepository ticketRepo,
        IFirmaGobService firmaGobService)
    {
        _bandejaRepo = bandejaRepo;
        _ticketRepo = ticketRepo;
        _firmaGobService = firmaGobService;
    }

    public async Task<SolicitarFirmaResponse> Handle(
        SolicitarFirmaCommand cmd,
        CancellationToken ct)
    {
        // 1. Verify document exists
        var documento = await _bandejaRepo.GetByIdAsync(cmd.DocumentoId, ct)
            ?? throw new KeyNotFoundException($"Documento {cmd.DocumentoId} no encontrado.");

        // 2. Verify document is in eligible state
        if (documento.Estado != EstadoDocumento.Recibido && documento.Estado != EstadoDocumento.EnProceso)
            throw new InvalidOperationException("Documento no elegible para firma.");

        // 3. Verify no active ticket exists
        var existePendiente = await _ticketRepo.ExistePendienteAsync(cmd.DocumentoId, ct);
        if (existePendiente)
            throw new InvalidOperationException("Ya existe un ticket de firma activo para este documento.");

        // 4. Call external service
        var externalResult = await _firmaGobService.SolicitarTicket(cmd.DocumentoId, cmd.SolicitadoPor, ct);

        // 5. Create and persist FirmaTicket
        var ticket = FirmaTicket.Crear(cmd.DocumentoId, cmd.SolicitadoPor, externalResult.ExternalTicketId);
        await _ticketRepo.AddAsync(ticket, ct);

        return new SolicitarFirmaResponse(
            ticket.Id,
            ticket.DocumentoId,
            ticket.ExternalTicketId ?? string.Empty,
            ticket.Estado.ToString(),
            ticket.FechaSolicitud);
    }
}
