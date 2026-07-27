using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Expedientes.Commands;

public record ActualizarHitoCommand(
    Guid HitoId,
    Guid ExpedienteId,
    Guid UsuarioId,
    string? Titulo = null,
    string? Descripcion = null,
    int? Orden = null,
    bool? Completado = null,
    Guid? ParentHitoId = null) : IRequest;

public class ActualizarHitoValidator : AbstractValidator<ActualizarHitoCommand>
{
    public ActualizarHitoValidator()
    {
        RuleFor(x => x.HitoId).NotEmpty();
        RuleFor(x => x.ExpedienteId).NotEmpty();
        RuleFor(x => x.UsuarioId).NotEmpty();
    }
}

public class ActualizarHitoHandler : IRequestHandler<ActualizarHitoCommand>
{
    private readonly IExpedienteRepository _repo;

    public ActualizarHitoHandler(IExpedienteRepository repo) => _repo = repo;

    public async Task Handle(ActualizarHitoCommand cmd, CancellationToken ct)
    {
        var hito = await _repo.GetHitoByIdAsync(cmd.HitoId, ct)
            ?? throw new KeyNotFoundException($"Hito {cmd.HitoId} no encontrado.");

        var cambios = new List<string>();

        // Actualizar campos mediante reflexión (partial update)
        if (cmd.Titulo != null)
        {
            var prop = typeof(Hito).GetProperty("Titulo");
            var actual = prop?.GetValue(hito)?.ToString();
            if (actual != cmd.Titulo)
            {
                cambios.Add($"Hito.Título: \"{actual}\" → \"{cmd.Titulo}\"");
                prop?.SetValue(hito, cmd.Titulo);
            }
        }

        if (cmd.Descripcion != null)
        {
            var prop = typeof(Hito).GetProperty("Descripcion");
            var actual = prop?.GetValue(hito)?.ToString();
            if (actual != cmd.Descripcion)
            {
                cambios.Add($"Hito.Descripción: \"{actual ?? "—"}\" → \"{cmd.Descripcion}\"");
                prop?.SetValue(hito, cmd.Descripcion);
            }
        }

        if (cmd.Orden.HasValue)
        {
            var prop = typeof(Hito).GetProperty("Orden");
            var actual = prop?.GetValue(hito) as int?;
            if (actual != cmd.Orden)
            {
                cambios.Add($"Hito.Orden: {actual} → {cmd.Orden}");
                prop?.SetValue(hito, cmd.Orden);
            }
        }

        if (cmd.ParentHitoId.HasValue)
        {
            var prop = typeof(Hito).GetProperty("ParentHitoId");
            var actual = prop?.GetValue(hito) as Guid?;
            if (actual != cmd.ParentHitoId)
            {
                cambios.Add($"Hito.ParentHitoId: {actual} → {cmd.ParentHitoId}");
                prop?.SetValue(hito, cmd.ParentHitoId);
            }
        }

        // Transiciones de estado completado/pendiente
        if (cmd.Completado == true && !hito.Completado)
        {
            hito.MarcarCompletado();
            cambios.Add("Hito marcado como completado");
        }
        else if (cmd.Completado == false && hito.Completado)
        {
            hito.MarcarPendiente();
            cambios.Add("Hito marcado como pendiente");
        }

        typeof(Hito).GetProperty("ActualizadoEn")?.SetValue(hito, DateTime.UtcNow);

        // Guardar (SaveAsync también persiste hitos si el DbContext las trackea)
        var expediente = await _repo.GetByIdAsync(cmd.ExpedienteId, ct)
            ?? throw new KeyNotFoundException($"Expediente {cmd.ExpedienteId} no encontrado.");
        await _repo.SaveAsync(expediente, ct);

        // Registrar cambios en bitácora
        foreach (var cambio in cambios)
        {
            await _repo.AddBitacoraAsync(
                BitacoraExpediente.Crear(
                    cmd.ExpedienteId,
                    cmd.UsuarioId,
                    "ActualizarHito",
                    cambio,
                    "Hito",
                    cmd.HitoId),
                ct);
        }
    }
}
