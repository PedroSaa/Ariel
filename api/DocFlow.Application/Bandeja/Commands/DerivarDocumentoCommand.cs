using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Bandeja.Commands;

public record DerivarDocumentoCommand(
    Guid DocumentoId,
    Guid UsuarioId,
    Guid DestinatarioId,
    Guid? DepartamentoId,
    string? Observacion) : IRequest;

public class DerivarDocumentoValidator : AbstractValidator<DerivarDocumentoCommand>
{
    public DerivarDocumentoValidator()
    {
        RuleFor(x => x.DocumentoId).NotEmpty();
        RuleFor(x => x.DestinatarioId).NotEmpty().WithMessage("Debe indicar un destinatario.");
    }
}

public class DerivarDocumentoHandler : IRequestHandler<DerivarDocumentoCommand>
{
    private readonly IBandejaRepository _repo;
    public DerivarDocumentoHandler(IBandejaRepository repo) => _repo = repo;

    public async Task Handle(DerivarDocumentoCommand cmd, CancellationToken ct)
    {
        var doc = await _repo.GetByIdAsync(cmd.DocumentoId, ct)
            ?? throw new KeyNotFoundException($"Documento {cmd.DocumentoId} no encontrado.");

        doc.Derivar(cmd.DestinatarioId, cmd.DepartamentoId);
        await _repo.SaveAsync(doc, ct);
        await _repo.AddMovimientoAsync(
            Movimiento.Crear(doc.Id, cmd.UsuarioId, "Derivar", cmd.Observacion, cmd.DestinatarioId), ct);
    }
}
