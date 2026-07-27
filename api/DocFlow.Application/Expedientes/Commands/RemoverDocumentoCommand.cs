using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Expedientes.Commands;

public record RemoverDocumentoCommand(
    Guid ExpedienteId,
    Guid DocumentoId,
    Guid UsuarioId) : IRequest;

public class RemoverDocumentoValidator : AbstractValidator<RemoverDocumentoCommand>
{
    public RemoverDocumentoValidator()
    {
        RuleFor(x => x.ExpedienteId).NotEmpty();
        RuleFor(x => x.DocumentoId).NotEmpty();
        RuleFor(x => x.UsuarioId).NotEmpty();
    }
}

public class RemoverDocumentoHandler : IRequestHandler<RemoverDocumentoCommand>
{
    private readonly IExpedienteRepository _repo;

    public RemoverDocumentoHandler(IExpedienteRepository repo) => _repo = repo;

    public async Task Handle(RemoverDocumentoCommand cmd, CancellationToken ct)
    {
        var link = await _repo.GetDocumentoLinkAsync(cmd.ExpedienteId, cmd.DocumentoId, ct)
            ?? throw new KeyNotFoundException($"El documento {cmd.DocumentoId} no está vinculado al expediente {cmd.ExpedienteId}.");

        await _repo.RemoveDocumentoAsync(link, ct);

        // Registrar en bitácora
        await _repo.AddBitacoraAsync(
            BitacoraExpediente.Crear(
                cmd.ExpedienteId,
                cmd.UsuarioId,
                "RemoverDocumento",
                $"Documento {cmd.DocumentoId} removido del expediente",
                "ExpedienteDocumento",
                cmd.ExpedienteId),
            ct);
    }
}
