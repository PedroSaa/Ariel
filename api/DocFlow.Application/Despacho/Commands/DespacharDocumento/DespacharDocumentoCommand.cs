using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Despacho.Commands.DespacharDocumento;

public record DespacharDocumentoCommand(
    Guid DocumentoId,
    Guid UsuarioId,
    string? Observacion = null) : IRequest;

public class DespacharDocumentoValidator : AbstractValidator<DespacharDocumentoCommand>
{
    public DespacharDocumentoValidator()
    {
        RuleFor(x => x.DocumentoId).NotEmpty();
        RuleFor(x => x.UsuarioId).NotEmpty();
    }
}

public class DespacharDocumentoHandler : IRequestHandler<DespacharDocumentoCommand>
{
    private readonly IBandejaRepository _repo;

    public DespacharDocumentoHandler(IBandejaRepository repo) => _repo = repo;

    public async Task Handle(DespacharDocumentoCommand cmd, CancellationToken ct)
    {
        var doc = await _repo.GetByIdAsync(cmd.DocumentoId, ct)
            ?? throw new KeyNotFoundException($"Documento {cmd.DocumentoId} no encontrado.");

        // Validar que el documento esté en estado Firmado
        if (doc.Estado != Domain.Enums.EstadoDocumento.Firmado)
            throw new ValidationException(
                $"No se puede despachar un documento en estado {doc.Estado}. Solo se permite Firmado.");

        doc.Despachar();
        await _repo.SaveAsync(doc, ct);

        await _repo.AddMovimientoAsync(
            Movimiento.Crear(
                doc.Id,
                cmd.UsuarioId,
                "Despachar",
                cmd.Observacion ?? "Documento despachado"),
            ct);
    }
}
