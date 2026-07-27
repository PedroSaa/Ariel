using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Documentos.Commands.CompletarTareaDocumento;

public record CompletarTareaDocumentoCommand(
    Guid DocumentoId,
    Guid TareaId,
    Guid UsuarioId,
    DateTime? FechaCumplimiento) : IRequest;

public class CompletarTareaDocumentoValidator : AbstractValidator<CompletarTareaDocumentoCommand>
{
    public CompletarTareaDocumentoValidator()
    {
        RuleFor(x => x.DocumentoId).NotEmpty();
        RuleFor(x => x.TareaId).NotEmpty();
        RuleFor(x => x.UsuarioId).NotEmpty();
    }
}

public class CompletarTareaDocumentoHandler : IRequestHandler<CompletarTareaDocumentoCommand>
{
    private readonly IDocumentoRepository _repo;

    public CompletarTareaDocumentoHandler(IDocumentoRepository repo) => _repo = repo;

    public async Task Handle(CompletarTareaDocumentoCommand cmd, CancellationToken ct)
    {
        var documento = await _repo.GetDetalleAsync(cmd.DocumentoId, ct)
            ?? throw new KeyNotFoundException($"Documento {cmd.DocumentoId} no encontrado.");

        var tarea = documento.Tareas.FirstOrDefault(t => t.Id == cmd.TareaId)
            ?? throw new KeyNotFoundException($"Tarea {cmd.TareaId} no encontrada.");

        tarea.Completar(cmd.FechaCumplimiento);
        await _repo.SaveAsync(documento, ct);
    }
}
