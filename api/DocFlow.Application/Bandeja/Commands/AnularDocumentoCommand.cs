using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Bandeja.Commands;

public record AnularDocumentoCommand(Guid DocumentoId, Guid UsuarioId) : IRequest;

public class AnularDocumentoValidator : AbstractValidator<AnularDocumentoCommand>
{
    public AnularDocumentoValidator()
    {
        RuleFor(x => x.DocumentoId).NotEmpty();
    }
}

public class AnularDocumentoHandler : IRequestHandler<AnularDocumentoCommand>
{
    private readonly IBandejaRepository _repo;
    public AnularDocumentoHandler(IBandejaRepository repo) => _repo = repo;

    public async Task Handle(AnularDocumentoCommand cmd, CancellationToken ct)
    {
        var doc = await _repo.GetByIdAsync(cmd.DocumentoId, ct)
            ?? throw new KeyNotFoundException($"Documento {cmd.DocumentoId} no encontrado.");

        doc.Anular();
        await _repo.SaveAsync(doc, ct);
        await _repo.AddMovimientoAsync(
            Movimiento.Crear(doc.Id, cmd.UsuarioId, "Anular"), ct);
    }
}
