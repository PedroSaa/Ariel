using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Expedientes.Commands;

public record ActualizarExpedienteCommand(
    Guid ExpedienteId,
    Guid UsuarioId,
    string? Titulo = null,
    string? Descripcion = null,
    string? TipoExpediente = null,
    Guid? DepartamentoId = null,
    Guid? ResponsableId = null,
    string? AccionEstado = null) : IRequest;

public class ActualizarExpedienteValidator : AbstractValidator<ActualizarExpedienteCommand>
{
    public ActualizarExpedienteValidator()
    {
        RuleFor(x => x.ExpedienteId).NotEmpty();
        RuleFor(x => x.UsuarioId).NotEmpty();
        RuleFor(x => x.AccionEstado)
            .Must(a => a == null || new[] { "Cerrar", "Suspender", "Reanudar" }.Contains(a))
            .WithMessage("Acción de estado no válida. Opciones: Cerrar, Suspender, Reanudar.");
    }
}

public class ActualizarExpedienteHandler : IRequestHandler<ActualizarExpedienteCommand>
{
    private readonly IExpedienteRepository _repo;

    public ActualizarExpedienteHandler(IExpedienteRepository repo) => _repo = repo;

    public async Task Handle(ActualizarExpedienteCommand cmd, CancellationToken ct)
    {
        var expediente = await _repo.GetByIdAsync(cmd.ExpedienteId, ct)
            ?? throw new KeyNotFoundException($"Expediente {cmd.ExpedienteId} no encontrado.");

        var cambios = new List<string>();

        // Actualizar campos solo si se proporcionan (partial update)
        if (cmd.Titulo != null && cmd.Titulo != expediente.Titulo)
        {
            cambios.Add($"Título: \"{expediente.Titulo}\" → \"{cmd.Titulo}\"");
            expediente.GetType().GetProperty("Titulo")?.SetValue(expediente, cmd.Titulo);
        }

        if (cmd.Descripcion != null && cmd.Descripcion != expediente.Descripcion)
        {
            cambios.Add($"Descripción: \"{expediente.Descripcion ?? "—"}\" → \"{cmd.Descripcion}\"");
            expediente.GetType().GetProperty("Descripcion")?.SetValue(expediente, cmd.Descripcion);
        }

        if (cmd.TipoExpediente != null && cmd.TipoExpediente != expediente.TipoExpediente)
        {
            cambios.Add($"Tipo: \"{expediente.TipoExpediente ?? "—"}\" → \"{cmd.TipoExpediente}\"");
            expediente.GetType().GetProperty("TipoExpediente")?.SetValue(expediente, cmd.TipoExpediente);
        }

        if (cmd.DepartamentoId.HasValue && cmd.DepartamentoId != expediente.DepartamentoId)
        {
            cambios.Add($"Departamento: {expediente.DepartamentoId} → {cmd.DepartamentoId}");
            expediente.GetType().GetProperty("DepartamentoId")?.SetValue(expediente, cmd.DepartamentoId);
        }

        if (cmd.ResponsableId.HasValue)
        {
            var prop = expediente.GetType().GetProperty("ResponsableId");
            if (prop != null)
            {
                var actual = prop.GetValue(expediente) as Guid?;
                if (cmd.ResponsableId != actual)
                {
                    cambios.Add($"Responsable: {actual} → {cmd.ResponsableId}");
                    prop.SetValue(expediente, cmd.ResponsableId);
                }
            }
        }

        // State transitions
        string? estadoAnterior = null;
        switch (cmd.AccionEstado)
        {
            case "Cerrar":
                estadoAnterior = expediente.Estado.ToString();
                expediente.Cerrar();
                cambios.Add($"Estado: {estadoAnterior} → {expediente.Estado}");
                break;
            case "Suspender":
                estadoAnterior = expediente.Estado.ToString();
                expediente.Suspender();
                cambios.Add($"Estado: {estadoAnterior} → {expediente.Estado}");
                break;
            case "Reanudar":
                estadoAnterior = expediente.Estado.ToString();
                expediente.Reanudar();
                cambios.Add($"Estado: {estadoAnterior} → {expediente.Estado}");
                break;
        }

        // Actualizar timestamp
        expediente.GetType().GetProperty("ActualizadoEn")?.SetValue(expediente, DateTime.UtcNow);

        await _repo.SaveAsync(expediente, ct);

        // Registrar cada cambio en bitácora como entrada individual
        foreach (var cambio in cambios)
        {
            await _repo.AddBitacoraAsync(
                BitacoraExpediente.Crear(
                    cmd.ExpedienteId,
                    cmd.UsuarioId,
                    "Actualizar",
                    cambio,
                    "Expediente",
                    cmd.ExpedienteId),
                ct);
        }
    }
}
