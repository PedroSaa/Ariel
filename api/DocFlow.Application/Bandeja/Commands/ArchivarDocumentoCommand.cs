using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Bandeja.Commands;

public record ArchivarDocumentoCommand(Guid DocumentoId, Guid UsuarioId) : IRequest;

public class ArchivarDocumentoValidator : AbstractValidator<ArchivarDocumentoCommand>
{
    public ArchivarDocumentoValidator()
    {
        RuleFor(x => x.DocumentoId).NotEmpty();
    }
}

public class ArchivarDocumentoHandler : IRequestHandler<ArchivarDocumentoCommand>
{
    private readonly IBandejaRepository _repo;
    public ArchivarDocumentoHandler(IBandejaRepository repo) => _repo = repo;

    public async Task Handle(ArchivarDocumentoCommand cmd, CancellationToken ct)
    {
        var doc = await _repo.GetByIdAsync(cmd.DocumentoId, ct)
            ?? throw new KeyNotFoundException($"Documento {cmd.DocumentoId} no encontrado.");

        doc.Archivar();
        await _repo.SaveAsync(doc, ct);
        await _repo.AddMovimientoAsync(
            Movimiento.Crear(doc.Id, cmd.UsuarioId, "Archivar"), ct);
    }
}
