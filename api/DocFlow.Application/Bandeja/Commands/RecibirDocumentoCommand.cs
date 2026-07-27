using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Bandeja.Commands;

public record RecibirDocumentoCommand(Guid DocumentoId, Guid UsuarioId) : IRequest;

public class RecibirDocumentoValidator : AbstractValidator<RecibirDocumentoCommand>
{
    public RecibirDocumentoValidator()
    {
        RuleFor(x => x.DocumentoId).NotEmpty();
        RuleFor(x => x.UsuarioId).NotEmpty();
    }
}

public class RecibirDocumentoHandler : IRequestHandler<RecibirDocumentoCommand>
{
    private readonly IBandejaRepository _repo;
    public RecibirDocumentoHandler(IBandejaRepository repo) => _repo = repo;

    public async Task Handle(RecibirDocumentoCommand cmd, CancellationToken ct)
    {
        var doc = await _repo.GetByIdAsync(cmd.DocumentoId, ct)
            ?? throw new KeyNotFoundException($"Documento {cmd.DocumentoId} no encontrado.");

        if (doc.DestinatarioId != cmd.UsuarioId)
            throw new UnauthorizedAccessException("Solo el destinatario puede recibir este documento.");

        doc.Recibir();
        await _repo.SaveAsync(doc, ct);
        await _repo.AddMovimientoAsync(
            Movimiento.Crear(doc.Id, cmd.UsuarioId, "Recibir"), ct);
    }
}
