using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Expedientes.Commands;

public record AgregarDocumentoCommand(
    Guid ExpedienteId,
    Guid DocumentoId,
    Guid UsuarioId) : IRequest;

public class AgregarDocumentoValidator : AbstractValidator<AgregarDocumentoCommand>
{
    public AgregarDocumentoValidator()
    {
        RuleFor(x => x.ExpedienteId).NotEmpty();
        RuleFor(x => x.DocumentoId).NotEmpty();
        RuleFor(x => x.UsuarioId).NotEmpty();
    }
}

public class AgregarDocumentoHandler : IRequestHandler<AgregarDocumentoCommand>
{
    private readonly IExpedienteRepository _repo;

    public AgregarDocumentoHandler(IExpedienteRepository repo) => _repo = repo;

    public async Task Handle(AgregarDocumentoCommand cmd, CancellationToken ct)
    {
        // Verificar que el expediente existe
        var expediente = await _repo.GetByIdAsync(cmd.ExpedienteId, ct)
            ?? throw new KeyNotFoundException($"Expediente {cmd.ExpedienteId} no encontrado.");

        // Verificar si ya está vinculado
        var existente = await _repo.GetDocumentoLinkAsync(cmd.ExpedienteId, cmd.DocumentoId, ct);
        if (existente != null)
            throw new InvalidOperationException("El documento ya está vinculado a este expediente.");

        var link = ExpedienteDocumento.Crear(cmd.ExpedienteId, cmd.DocumentoId, cmd.UsuarioId);
        await _repo.AddDocumentoAsync(link, ct);

        // Registrar en bitácora
        await _repo.AddBitacoraAsync(
            BitacoraExpediente.Crear(
                cmd.ExpedienteId,
                cmd.UsuarioId,
                "AgregarDocumento",
                $"Documento {cmd.DocumentoId} agregado al expediente",
                "ExpedienteDocumento",
                cmd.ExpedienteId),
            ct);
    }
}
