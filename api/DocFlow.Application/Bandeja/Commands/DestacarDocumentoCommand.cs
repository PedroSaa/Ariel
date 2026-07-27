using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Bandeja.Commands;

public record DestacarDocumentoCommand(Guid DocumentoId, Guid UsuarioId) : IRequest;

public class DestacarDocumentoValidator : AbstractValidator<DestacarDocumentoCommand>
{
    public DestacarDocumentoValidator()
    {
        RuleFor(x => x.DocumentoId).NotEmpty();
    }
}

public class DestacarDocumentoHandler : IRequestHandler<DestacarDocumentoCommand>
{
    private readonly IBandejaRepository _repo;
    public DestacarDocumentoHandler(IBandejaRepository repo) => _repo = repo;

    public async Task Handle(DestacarDocumentoCommand cmd, CancellationToken ct)
    {
        var doc = await _repo.GetByIdAsync(cmd.DocumentoId, ct)
            ?? throw new KeyNotFoundException($"Documento {cmd.DocumentoId} no encontrado.");

        doc.ToggleDestacado();
        await _repo.SaveAsync(doc, ct);
    }
}
