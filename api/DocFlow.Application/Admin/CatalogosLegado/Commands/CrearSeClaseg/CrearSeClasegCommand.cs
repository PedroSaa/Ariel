using DocFlow.Application.Admin.CatalogosLegado.DTOs;
using DocFlow.Application.Common.Interfaces;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace DocFlow.Application.Admin.CatalogosLegado.Commands.CrearSeClaseg;

public record CrearSeClasegCommand(short DFClasif, string DFNCLASIF, string DFDClasif) : IRequest<SeClasegDto>;

public class CrearSeClasegCommandValidator : AbstractValidator<CrearSeClasegCommand>
{
    public CrearSeClasegCommandValidator()
    {
        RuleFor(x => x.DFClasif).GreaterThan((short)0).WithMessage("El código de clasificación es obligatorio.");

        RuleFor(x => x.DFNCLASIF)
            .NotEmpty().WithMessage("El nombre de la clasificación es obligatorio.")
            .MaximumLength(2).WithMessage("El nombre de la clasificación no puede superar los 2 caracteres.");

        RuleFor(x => x.DFDClasif)
            .NotEmpty().WithMessage("La descripción de la clasificación es obligatoria.")
            .MaximumLength(15).WithMessage("La descripción de la clasificación no puede superar los 15 caracteres.");
    }
}

public class CrearSeClasegCommandHandler : IRequestHandler<CrearSeClasegCommand, SeClasegDto>
{
    private readonly ISeClasegRepository _repo;
    private readonly IAuditoriaRepository _auditoria;
    private readonly ICurrentUser _currentUser;
    private readonly ILogger<CrearSeClasegCommandHandler> _logger;

    public CrearSeClasegCommandHandler(
        ISeClasegRepository repo,
        IAuditoriaRepository auditoria,
        ICurrentUser currentUser,
        ILogger<CrearSeClasegCommandHandler> logger)
    {
        _repo = repo;
        _auditoria = auditoria;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task<SeClasegDto> Handle(CrearSeClasegCommand cmd, CancellationToken ct)
    {
        if (await _repo.ExistsAsync(cmd.DFClasif))
            throw new InvalidOperationException($"Ya existe una clasificación con el código {cmd.DFClasif}.");

        var entity = new SeClaseg(cmd.DFClasif, cmd.DFNCLASIF, cmd.DFDClasif);
        await _repo.CreateAsync(entity);

        var usuarioId = _currentUser.UserId;
        if (usuarioId is null)
            _logger.LogWarning("UserId null — fallback Guid.Empty para {Handler}", nameof(CrearSeClasegCommandHandler));

        await _auditoria.AddAsync(RegistroAuditoria.Crear(
            usuarioId ?? Guid.Empty,
            "CrearSeClaseg",
            "SeClaseg",
            entity.DFClasif.ToString(),
            $"Clasificación creada: {entity.DFDClasif}"));

        return new SeClasegDto(entity.DFClasif, entity.DFNCLASIF, entity.DFDClasif);
    }
}
