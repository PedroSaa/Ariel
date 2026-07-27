using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Expedientes.Commands;

public record CrearExpedienteCommand(
    string NumeroExpediente,
    string Titulo,
    Guid CreadoPor,
    string? Descripcion = null,
    string? TipoExpediente = null,
    Guid? DepartamentoId = null,
    Guid? ResponsableId = null) : IRequest<Guid>;

public class CrearExpedienteValidator : AbstractValidator<CrearExpedienteCommand>
{
    public CrearExpedienteValidator()
    {
        RuleFor(x => x.NumeroExpediente).NotEmpty().WithMessage("El número de expediente es obligatorio.");
        RuleFor(x => x.Titulo).NotEmpty().WithMessage("El título es obligatorio.");
        RuleFor(x => x.CreadoPor).NotEmpty().WithMessage("El usuario creador es obligatorio.");
    }
}

public class CrearExpedienteHandler : IRequestHandler<CrearExpedienteCommand, Guid>
{
    private readonly IExpedienteRepository _repo;
    private readonly ICatalogosRepository _catalogos;

    public CrearExpedienteHandler(IExpedienteRepository repo, ICatalogosRepository catalogos)
    {
        _repo = repo;
        _catalogos = catalogos;
    }

    public async Task<Guid> Handle(CrearExpedienteCommand cmd, CancellationToken ct)
    {
        // Validar que el departamento exista si se especificó
        if (cmd.DepartamentoId.HasValue)
        {
            var departamentos = await _catalogos.GetDepartamentosActivosAsync(ct);
            if (!departamentos.Any(d => d.Id == cmd.DepartamentoId.Value))
                throw new KeyNotFoundException($"Departamento {cmd.DepartamentoId} no encontrado.");
        }

        var expediente = Expediente.Crear(
            Guid.NewGuid(),
            cmd.NumeroExpediente,
            cmd.Titulo,
            cmd.CreadoPor,
            cmd.Descripcion,
            cmd.TipoExpediente,
            cmd.DepartamentoId,
            cmd.ResponsableId);

        await _repo.SaveAsync(expediente, ct);

        // Registrar en bitácora
        await _repo.AddBitacoraAsync(
            BitacoraExpediente.Crear(
                expediente.Id,
                cmd.CreadoPor,
                "Crear",
                "Expediente creado",
                "Expediente",
                expediente.Id),
            ct);

        return expediente.Id;
    }
}
