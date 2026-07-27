using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Documentos.Commands.ActualizarTareaDocumento;

public record ActualizarTareaDocumentoCommand(
    Guid DocumentoId,
    Guid TareaId,
    Guid UsuarioId,
    string Descripcion,
    Guid? AsignadoAId,
    string? Observacion,
    DateTime? FechaRespuesta,
    DateTime? FechaCumplimiento) : IRequest;

public class ActualizarTareaDocumentoValidator : AbstractValidator<ActualizarTareaDocumentoCommand>
{
    public ActualizarTareaDocumentoValidator()
    {
        RuleFor(x => x.DocumentoId).NotEmpty();
        RuleFor(x => x.TareaId).NotEmpty();
        RuleFor(x => x.UsuarioId).NotEmpty();
        RuleFor(x => x.Descripcion).NotEmpty();
        RuleFor(x => x.FechaRespuesta)
            .Must(BeNowOrFuture)
            .When(x => x.FechaRespuesta.HasValue)
            .WithMessage("La fecha de respuesta no puede ser menor que la actual.");
        RuleFor(x => x.FechaCumplimiento)
            .Must(BeNowOrFuture)
            .When(x => x.FechaCumplimiento.HasValue)
            .WithMessage("La fecha de cumplimiento no puede ser menor que la actual.");
    }

    private static bool BeNowOrFuture(DateTime? value)
    {
        if (!value.HasValue)
            return true;

        var utc = value.Value.Kind switch
        {
            DateTimeKind.Utc => value.Value,
            DateTimeKind.Local => value.Value.ToUniversalTime(),
            DateTimeKind.Unspecified => DateTime.SpecifyKind(value.Value, DateTimeKind.Utc),
            _ => DateTime.SpecifyKind(value.Value, DateTimeKind.Utc),
        };

        return utc.Date >= DateTime.UtcNow.Date;
    }
}

public class ActualizarTareaDocumentoHandler : IRequestHandler<ActualizarTareaDocumentoCommand>
{
    private readonly IDocumentoRepository _repo;

    public ActualizarTareaDocumentoHandler(IDocumentoRepository repo) => _repo = repo;

    public async Task Handle(ActualizarTareaDocumentoCommand cmd, CancellationToken ct)
    {
        var documento = await _repo.GetDetalleAsync(cmd.DocumentoId, ct)
            ?? throw new KeyNotFoundException($"Documento {cmd.DocumentoId} no encontrado.");

        var tarea = documento.Tareas.FirstOrDefault(t => t.Id == cmd.TareaId)
            ?? throw new KeyNotFoundException($"Tarea {cmd.TareaId} no encontrada.");

        tarea.Actualizar(
            cmd.UsuarioId,
            cmd.Descripcion,
            cmd.AsignadoAId,
            cmd.Observacion,
            cmd.FechaRespuesta,
            cmd.FechaCumplimiento);

        await _repo.SaveAsync(documento, ct);
    }
}
