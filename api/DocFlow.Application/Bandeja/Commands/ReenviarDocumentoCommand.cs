using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Bandeja.Commands;

public record ReenviarDocumentoCommand(
    Guid DocumentoId,
    Guid UsuarioId,
    Guid DestinatarioId,
    string? Observacion) : IRequest;

public class ReenviarDocumentoValidator : AbstractValidator<ReenviarDocumentoCommand>
{
    public ReenviarDocumentoValidator()
    {
        RuleFor(x => x.DocumentoId).NotEmpty();
        RuleFor(x => x.DestinatarioId).NotEmpty().WithMessage("Debe indicar un destinatario para reenviar.");
    }
}

public class ReenviarDocumentoHandler : IRequestHandler<ReenviarDocumentoCommand>
{
    private readonly IBandejaRepository _repo;
    public ReenviarDocumentoHandler(IBandejaRepository repo) => _repo = repo;

    public async Task Handle(ReenviarDocumentoCommand cmd, CancellationToken ct)
    {
        var doc = await _repo.GetByIdAsync(cmd.DocumentoId, ct)
            ?? throw new KeyNotFoundException($"Documento {cmd.DocumentoId} no encontrado.");

        doc.Derivar(cmd.DestinatarioId);
        await _repo.SaveAsync(doc, ct);
        await _repo.AddMovimientoAsync(
            Movimiento.Crear(doc.Id, cmd.UsuarioId, "Reenviar", cmd.Observacion, cmd.DestinatarioId), ct);
    }
}
