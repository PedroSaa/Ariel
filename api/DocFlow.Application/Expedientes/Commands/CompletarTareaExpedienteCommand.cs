using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Expedientes.Commands;

public record CompletarTareaExpedienteCommand(
    Guid TareaId,
    Guid ExpedienteId,
    Guid UsuarioId) : IRequest;

public class CompletarTareaExpedienteValidator : AbstractValidator<CompletarTareaExpedienteCommand>
{
    public CompletarTareaExpedienteValidator()
    {
        RuleFor(x => x.TareaId).NotEmpty();
        RuleFor(x => x.ExpedienteId).NotEmpty();
        RuleFor(x => x.UsuarioId).NotEmpty();
    }
}

public class CompletarTareaExpedienteHandler : IRequestHandler<CompletarTareaExpedienteCommand>
{
    private readonly IExpedienteRepository _repo;

    public CompletarTareaExpedienteHandler(IExpedienteRepository repo) => _repo = repo;

    public async Task Handle(CompletarTareaExpedienteCommand cmd, CancellationToken ct)
    {
        // Verificar que el expediente existe
        var expediente = await _repo.GetByIdAsync(cmd.ExpedienteId, ct)
            ?? throw new KeyNotFoundException($"Expediente {cmd.ExpedienteId} no encontrado.");

        var tarea = await _repo.GetTareaByIdAsync(cmd.TareaId, ct)
            ?? throw new KeyNotFoundException($"Tarea {cmd.TareaId} no encontrada.");

        if (tarea.ExpedienteId != cmd.ExpedienteId)
            throw new InvalidOperationException($"La tarea {cmd.TareaId} no pertenece al expediente {cmd.ExpedienteId}.");

        tarea.Completar(cmd.UsuarioId);

        // Guardar cambios — el repositorio usa SaveChangesAsync que persiste todas las entidades trackeadas
        await _repo.SaveAsync(expediente, ct);

        // Registrar en bitácora
        await _repo.AddBitacoraAsync(
            BitacoraExpediente.Crear(
                cmd.ExpedienteId,
                cmd.UsuarioId,
                "CompletarTarea",
                $"Tarea \"{tarea.Descripcion}\" completada",
                "TareaExpediente",
                cmd.TareaId),
            ct);
    }
}
