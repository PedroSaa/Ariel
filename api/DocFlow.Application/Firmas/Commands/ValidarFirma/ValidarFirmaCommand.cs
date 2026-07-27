using DocFlow.Application.Firmas.DTOs;
using DocFlow.Application.Integraciones;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Firmas.Commands.ValidarFirma;

/// <summary>
/// Validates an electronic signature ticket via the FirmaGob service.
/// On success: ticket → Firmado, Documento.Firmar() called — all in one transaction.
/// On failure: ticket → Rechazado, Documento.Firmar() NOT called.
/// </summary>
public record ValidarFirmaCommand(
    Guid TicketId,
    Guid ValidadoPor) : IRequest<FirmaTicketDetalleDto>;

public class ValidarFirmaValidator : AbstractValidator<ValidarFirmaCommand>
{
    public ValidarFirmaValidator()
    {
        RuleFor(x => x.TicketId).NotEmpty()
            .WithMessage("El TicketId es obligatorio.");
        RuleFor(x => x.ValidadoPor).NotEmpty()
            .WithMessage("El usuario validador es obligatorio.");
    }
}

public class ValidarFirmaHandler : IRequestHandler<ValidarFirmaCommand, FirmaTicketDetalleDto>
{
    private readonly IFirmaTicketRepository _ticketRepo;
    private readonly IBandejaRepository _bandejaRepo;
    private readonly IFirmaGobService _firmaGobService;

    public ValidarFirmaHandler(
        IFirmaTicketRepository ticketRepo,
        IBandejaRepository bandejaRepo,
        IFirmaGobService firmaGobService)
    {
        _ticketRepo = ticketRepo;
        _bandejaRepo = bandejaRepo;
        _firmaGobService = firmaGobService;
    }

    public async Task<FirmaTicketDetalleDto> Handle(
        ValidarFirmaCommand cmd,
        CancellationToken ct)
    {
        // 1. Get the ticket
        var ticket = await _ticketRepo.GetByIdAsync(cmd.TicketId, ct)
            ?? throw new KeyNotFoundException($"FirmaTicket {cmd.TicketId} no encontrado.");

        // 2. Guard: must be in a signable state
        ticket.EnsureValidable();

        // 3. Call external validation service
        var validacionResult = await _firmaGobService.ValidarFirma(
            ticket.ExternalTicketId ?? string.Empty, ct);

        if (validacionResult.Firmado)
        {
            // 4a. Success path — update ticket AND document in same unit of work
            var fechaValidacion = DateTime.UtcNow;
            ticket.Firmar(fechaValidacion);

            var documento = await _bandejaRepo.GetByIdAsync(ticket.DocumentoId, ct)
                ?? throw new KeyNotFoundException($"Documento {ticket.DocumentoId} no encontrado.");

            documento.Firmar();
            await _bandejaRepo.SaveAsync(documento, ct);
        }
        else
        {
            // 4b. Rejection path — only update ticket
            ticket.Rechazar(validacionResult.Error ?? "Rechazado por el servicio de firma.");
        }

        await _ticketRepo.UpdateAsync(ticket, ct);

        return new FirmaTicketDetalleDto(
            ticket.Id,
            ticket.DocumentoId,
            ticket.ExternalTicketId,
            ticket.Estado.ToString(),
            ticket.SolicitadoPor,
            string.Empty, // resolved by query, not needed here
            ticket.FechaSolicitud,
            ticket.FechaValidacion,
            ticket.Observacion,
            string.Empty,
            string.Empty);
    }
}
