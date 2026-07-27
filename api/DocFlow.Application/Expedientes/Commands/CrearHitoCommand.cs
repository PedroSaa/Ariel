using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Expedientes.Commands;

public record CrearHitoCommand(
    Guid ExpedienteId,
    string Titulo,
    TipoHito Tipo,
    int Orden,
    Guid UsuarioId,
    string? Descripcion = null,
    DateTime? Fecha = null,
    Guid? ParentHitoId = null) : IRequest<Guid>;

public class CrearHitoValidator : AbstractValidator<CrearHitoCommand>
{
    public CrearHitoValidator()
    {
        RuleFor(x => x.ExpedienteId).NotEmpty();
        RuleFor(x => x.Titulo).NotEmpty().WithMessage("El título del hito es obligatorio.");
        RuleFor(x => x.UsuarioId).NotEmpty();
        RuleFor(x => x.Orden).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Tipo).IsInEnum();
    }
}

public class CrearHitoHandler : IRequestHandler<CrearHitoCommand, Guid>
{
    private readonly IExpedienteRepository _repo;

    public CrearHitoHandler(IExpedienteRepository repo) => _repo = repo;

    public async Task<Guid> Handle(CrearHitoCommand cmd, CancellationToken ct)
    {
        // Verificar que el expediente existe
        var expediente = await _repo.GetByIdAsync(cmd.ExpedienteId, ct)
            ?? throw new KeyNotFoundException($"Expediente {cmd.ExpedienteId} no encontrado.");

        // Si se especifica parentHitoId, verificar que existe
        if (cmd.ParentHitoId.HasValue)
        {
            var parent = await _repo.GetHitoByIdAsync(cmd.ParentHitoId.Value, ct)
                ?? throw new KeyNotFoundException($"Hito padre {cmd.ParentHitoId} no encontrado.");
        }

        var hito = Hito.Crear(
            cmd.ExpedienteId,
            cmd.Titulo,
            cmd.Tipo,
            cmd.Orden,
            cmd.Descripcion,
            cmd.Fecha,
            cmd.ParentHitoId);

        await _repo.AddHitoAsync(hito, ct);

        // Registrar en bitácora
        await _repo.AddBitacoraAsync(
            BitacoraExpediente.Crear(
                cmd.ExpedienteId,
                cmd.UsuarioId,
                "CrearHito",
                $"Hito \"{cmd.Titulo}\" creado",
                "Hito",
                hito.Id),
            ct);

        return hito.Id;
    }
}
