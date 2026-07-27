using DocFlow.Application.Common.Interfaces;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace DocFlow.Application.Admin.CatalogosLegado.Commands.ActualizarSeForpla;

public record ActualizarSeForplaCommand(
    string CodForm,
    short? TipoCod,
    string NomForm,
    byte[] BlobForm,
    string SisForm,
    string? ObsForm,
    string ExtForm,
    double? Alto,
    double? Ancho) : IRequest;

public class ActualizarSeForplaCommandValidator : AbstractValidator<ActualizarSeForplaCommand>
{
    public ActualizarSeForplaCommandValidator()
    {
        RuleFor(x => x.CodForm)
            .NotEmpty().WithMessage("El código de plantilla es obligatorio.")
            .MaximumLength(100).WithMessage("El código de plantilla no puede superar los 100 caracteres.");

        RuleFor(x => x.TipoCod)
            .GreaterThan((short)0).When(x => x.TipoCod.HasValue).WithMessage("El tipo de documento debe ser mayor que cero cuando se especifica.");

        RuleFor(x => x.NomForm)
            .NotEmpty().WithMessage("El nombre de la plantilla es obligatorio.")
            .MaximumLength(30).WithMessage("El nombre de la plantilla no puede superar los 30 caracteres.");

        RuleFor(x => x.BlobForm)
            .NotEmpty().WithMessage("El contenido de la plantilla es obligatorio.");

        RuleFor(x => x.SisForm)
            .NotEmpty().WithMessage("El sistema es obligatorio.")
            .MaximumLength(30).WithMessage("El sistema no puede superar los 30 caracteres.");

        RuleFor(x => x.ObsForm)
            .MaximumLength(255).WithMessage("La observación no puede superar los 255 caracteres.");

        RuleFor(x => x.ExtForm)
            .NotEmpty().WithMessage("La extensión es obligatoria.")
            .MaximumLength(10).WithMessage("La extensión no puede superar los 10 caracteres.");
    }
}

public class ActualizarSeForplaCommandHandler : IRequestHandler<ActualizarSeForplaCommand>
{
    private readonly ISeForplaRepository _repo;
    private readonly IAuditoriaRepository _auditoria;
    private readonly ICurrentUser _currentUser;
    private readonly ILogger<ActualizarSeForplaCommandHandler> _logger;

    public ActualizarSeForplaCommandHandler(
        ISeForplaRepository repo,
        IAuditoriaRepository auditoria,
        ICurrentUser currentUser,
        ILogger<ActualizarSeForplaCommandHandler> logger)
    {
        _repo = repo;
        _auditoria = auditoria;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task Handle(ActualizarSeForplaCommand cmd, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(cmd.CodForm)
            ?? throw new KeyNotFoundException($"Plantilla {cmd.CodForm} no encontrada.");

        entity.Actualizar(cmd.TipoCod, cmd.NomForm, cmd.BlobForm, cmd.SisForm, cmd.ObsForm, cmd.ExtForm, cmd.Alto, cmd.Ancho);
        await _repo.UpdateAsync(entity);

        var usuarioId = _currentUser.UserId;
        if (usuarioId is null)
            _logger.LogWarning("UserId null — fallback Guid.Empty para {Handler}", nameof(ActualizarSeForplaCommandHandler));

        await _auditoria.AddAsync(RegistroAuditoria.Crear(
            usuarioId ?? Guid.Empty,
            "ActualizarSeForpla",
            "SeForpla",
            entity.CodForm,
            $"Plantilla actualizada: {entity.NomForm}"));
    }
}
