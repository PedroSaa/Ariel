using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Documentos.Commands.AnularTareaDocumento;

public record AnularTareaDocumentoCommand(
    Guid DocumentoId,
    Guid TareaId,
    Guid UsuarioId) : IRequest;

public class AnularTareaDocumentoValidator : AbstractValidator<AnularTareaDocumentoCommand>
{
    public AnularTareaDocumentoValidator()
    {
        RuleFor(x => x.DocumentoId).NotEmpty();
        RuleFor(x => x.TareaId).NotEmpty();
        RuleFor(x => x.UsuarioId).NotEmpty();
    }
}

public class AnularTareaDocumentoHandler : IRequestHandler<AnularTareaDocumentoCommand>
{
    private readonly IDocumentoRepository _repo;

    public AnularTareaDocumentoHandler(IDocumentoRepository repo) => _repo = repo;

    public async Task Handle(AnularTareaDocumentoCommand cmd, CancellationToken ct)
    {
        var documento = await _repo.GetDetalleAsync(cmd.DocumentoId, ct)
            ?? throw new KeyNotFoundException($"Documento {cmd.DocumentoId} no encontrado.");

        var tarea = documento.Tareas.FirstOrDefault(t => t.Id == cmd.TareaId)
            ?? throw new KeyNotFoundException($"Tarea {cmd.TareaId} no encontrada.");

        if (tarea.MandanteId != cmd.UsuarioId)
            throw new UnauthorizedAccessException("Solo el mandante puede anular la tarea.");

        tarea.Anular();
        await _repo.SaveAsync(documento, ct);
    }
}
