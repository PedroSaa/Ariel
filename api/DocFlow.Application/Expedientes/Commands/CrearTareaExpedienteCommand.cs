using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Expedientes.Commands;

public record CrearTareaExpedienteCommand(
    Guid ExpedienteId,
    string Descripcion,
    Guid UsuarioId,
    Guid? AsignadoAId = null,
    DateTime? FechaVencimiento = null) : IRequest<Guid>;

public class CrearTareaExpedienteValidator : AbstractValidator<CrearTareaExpedienteCommand>
{
    public CrearTareaExpedienteValidator()
    {
        RuleFor(x => x.ExpedienteId).NotEmpty();
        RuleFor(x => x.Descripcion).NotEmpty().WithMessage("La descripción de la tarea es obligatoria.");
        RuleFor(x => x.UsuarioId).NotEmpty();
    }
}

public class CrearTareaExpedienteHandler : IRequestHandler<CrearTareaExpedienteCommand, Guid>
{
    private readonly IExpedienteRepository _repo;

    public CrearTareaExpedienteHandler(IExpedienteRepository repo) => _repo = repo;

    public async Task<Guid> Handle(CrearTareaExpedienteCommand cmd, CancellationToken ct)
    {
        // Verificar que el expediente existe
        var expediente = await _repo.GetByIdAsync(cmd.ExpedienteId, ct)
            ?? throw new KeyNotFoundException($"Expediente {cmd.ExpedienteId} no encontrado.");

        var tarea = TareaExpediente.Crear(
            cmd.ExpedienteId,
            cmd.Descripcion,
            cmd.AsignadoAId,
            cmd.FechaVencimiento);

        await _repo.AddTareaAsync(tarea, ct);

        // Registrar en bitácora
        await _repo.AddBitacoraAsync(
            BitacoraExpediente.Crear(
                cmd.ExpedienteId,
                cmd.UsuarioId,
                "CrearTarea",
                $"Tarea \"{cmd.Descripcion}\" creada",
                "TareaExpediente",
                tarea.Id),
            ct);

        return tarea.Id;
    }
}
