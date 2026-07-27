using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Bandeja.Commands;

public record DevolverDocumentoCommand(
    Guid DocumentoId,
    Guid UsuarioId,
    string? Observacion) : IRequest;

public class DevolverDocumentoValidator : AbstractValidator<DevolverDocumentoCommand>
{
    public DevolverDocumentoValidator()
    {
        RuleFor(x => x.DocumentoId).NotEmpty();
    }
}

public class DevolverDocumentoHandler : IRequestHandler<DevolverDocumentoCommand>
{
    private readonly IBandejaRepository _repo;
    public DevolverDocumentoHandler(IBandejaRepository repo) => _repo = repo;

    public async Task Handle(DevolverDocumentoCommand cmd, CancellationToken ct)
    {
        var doc = await _repo.GetByIdAsync(cmd.DocumentoId, ct)
            ?? throw new KeyNotFoundException($"Documento {cmd.DocumentoId} no encontrado.");

        // Devolver al originador: el CreadoPor es el destinatario original
        doc.Derivar(doc.CreadoPor);
        await _repo.SaveAsync(doc, ct);
        await _repo.AddMovimientoAsync(
            Movimiento.Crear(doc.Id, cmd.UsuarioId, "Devolver", cmd.Observacion, doc.CreadoPor), ct);
    }
}
