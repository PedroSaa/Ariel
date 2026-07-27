using DocFlow.Application.Admin.CatalogosLegado.DTOs;
using DocFlow.Application.Common.Interfaces;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace DocFlow.Application.Admin.CatalogosLegado.Commands.CrearSeForpla;

public record CrearSeForplaCommand(
    string CodForm,
    string Usucod,
    short? TipoCod,
    string NomForm,
    byte[] BlobForm,
    string SisForm,
    string? ObsForm,
    string ExtForm,
    double? Alto,
    double? Ancho) : IRequest<SeForplaDto>;

public class CrearSeForplaCommandValidator : AbstractValidator<CrearSeForplaCommand>
{
    public CrearSeForplaCommandValidator()
    {
        RuleFor(x => x.CodForm)
            .NotEmpty().WithMessage("El código de plantilla es obligatorio.")
            .MaximumLength(100).WithMessage("El código de plantilla no puede superar los 100 caracteres.");

        RuleFor(x => x.Usucod)
            .NotEmpty().WithMessage("El usuario es obligatorio.")
            .MaximumLength(25).WithMessage("El usuario no puede superar los 25 caracteres.");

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

public class CrearSeForplaCommandHandler : IRequestHandler<CrearSeForplaCommand, SeForplaDto>
{
    private readonly ISeForplaRepository _repo;
    private readonly IAuditoriaRepository _auditoria;
    private readonly ICurrentUser _currentUser;
    private readonly ILogger<CrearSeForplaCommandHandler> _logger;

    public CrearSeForplaCommandHandler(
        ISeForplaRepository repo,
        IAuditoriaRepository auditoria,
        ICurrentUser currentUser,
        ILogger<CrearSeForplaCommandHandler> logger)
    {
        _repo = repo;
        _auditoria = auditoria;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task<SeForplaDto> Handle(CrearSeForplaCommand cmd, CancellationToken ct)
    {
        if (await _repo.ExistsAsync(cmd.CodForm))
            throw new InvalidOperationException($"Ya existe una plantilla con el código {cmd.CodForm}.");

        var entity = new SeForpla(cmd.CodForm, cmd.Usucod, cmd.TipoCod, cmd.NomForm, cmd.BlobForm, cmd.SisForm, cmd.ObsForm, cmd.ExtForm, cmd.Alto, cmd.Ancho);
        await _repo.CreateAsync(entity);

        var usuarioId = _currentUser.UserId;
        if (usuarioId is null)
            _logger.LogWarning("UserId null — fallback Guid.Empty para {Handler}", nameof(CrearSeForplaCommandHandler));

        await _auditoria.AddAsync(RegistroAuditoria.Crear(
            usuarioId ?? Guid.Empty,
            "CrearSeForpla",
            "SeForpla",
            entity.CodForm,
            $"Plantilla creada: {entity.NomForm}"));

        return new SeForplaDto(entity.CodForm, entity.Usucod, entity.TipoCod, entity.NomForm, entity.BlobForm, entity.SisForm, entity.ObsForm, entity.ExtForm, entity.Alto, entity.Ancho);
    }
}
