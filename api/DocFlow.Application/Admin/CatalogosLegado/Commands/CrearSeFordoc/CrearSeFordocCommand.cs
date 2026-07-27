using DocFlow.Application.Admin.CatalogosLegado.DTOs;
using DocFlow.Application.Common.Interfaces;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace DocFlow.Application.Admin.CatalogosLegado.Commands.CrearSeFordoc;

public record CrearSeFordocCommand(
    short TipoCod,
    short TipoRec,
    short TipoInt,
    string TipoDesc,
    int CorrN,
    DateTime CorrFecha,
    int? TipoEnv,
    short SeFordocVistaI,
    short SeFordocVistaE,
    short SeFordocVistaR,
    string? SeFordocFormatoNum) : IRequest<SeFordocDto>;

public class CrearSeFordocCommandValidator : AbstractValidator<CrearSeFordocCommand>
{
    public CrearSeFordocCommandValidator()
    {
        RuleFor(x => x.TipoCod).GreaterThan((short)0).WithMessage("El código de formato de documento es obligatorio.");
        RuleFor(x => x.TipoRec).GreaterThan((short)0).WithMessage("El tipo de recepción es obligatorio.");
        RuleFor(x => x.TipoInt).GreaterThan((short)0).WithMessage("El tipo interno es obligatorio.");
        RuleFor(x => x.TipoDesc)
            .NotEmpty().WithMessage("La descripción del formato es obligatoria.")
            .MaximumLength(100).WithMessage("La descripción del formato no puede superar los 100 caracteres.");
        RuleFor(x => x.SeFordocFormatoNum)
            .MaximumLength(40).WithMessage("El formato numérico no puede superar los 40 caracteres.");
    }
}

public class CrearSeFordocCommandHandler : IRequestHandler<CrearSeFordocCommand, SeFordocDto>
{
    private readonly ISeFordocRepository _repo;
    private readonly IAuditoriaRepository _auditoria;
    private readonly ICurrentUser _currentUser;
    private readonly ILogger<CrearSeFordocCommandHandler> _logger;

    public CrearSeFordocCommandHandler(
        ISeFordocRepository repo,
        IAuditoriaRepository auditoria,
        ICurrentUser currentUser,
        ILogger<CrearSeFordocCommandHandler> logger)
    {
        _repo = repo;
        _auditoria = auditoria;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task<SeFordocDto> Handle(CrearSeFordocCommand cmd, CancellationToken ct)
    {
        if (cmd.TipoCod <= 0)
            throw new ValidationException("El código de formato de documento es obligatorio.");

        if (cmd.TipoRec < 0)
            throw new ValidationException("El tipo de recepción no puede ser negativo.");

        if (cmd.TipoInt < 0)
            throw new ValidationException("El tipo interno no puede ser negativo.");

        if (string.IsNullOrWhiteSpace(cmd.TipoDesc))
            throw new ValidationException("La descripción del formato es obligatoria.");

        if (await _repo.ExistsAsync(cmd.TipoCod))
            throw new InvalidOperationException($"Ya existe un formato de documento con el código {cmd.TipoCod}.");

        var entity = new SeFordoc(cmd.TipoCod, cmd.TipoRec, cmd.TipoInt, cmd.TipoDesc, cmd.CorrN, cmd.CorrFecha, cmd.TipoEnv, cmd.SeFordocVistaI, cmd.SeFordocVistaE, cmd.SeFordocVistaR, cmd.SeFordocFormatoNum);
        await _repo.CreateAsync(entity);

        var usuarioId = _currentUser.UserId;
        if (usuarioId is null)
            _logger.LogWarning("UserId null — fallback Guid.Empty para {Handler}", nameof(CrearSeFordocCommandHandler));

        await _auditoria.AddAsync(RegistroAuditoria.Crear(
            usuarioId ?? Guid.Empty,
            "CrearSeFordoc",
            "SeFordoc",
            entity.TipoCod.ToString(),
            $"Formato de documento creado: {entity.TipoDesc}"));

        return new SeFordocDto(entity.TipoCod, entity.TipoRec, entity.TipoInt, entity.TipoDesc, entity.CorrN, entity.CorrFecha, entity.TipoEnv, entity.SeFordocVistaI, entity.SeFordocVistaE, entity.SeFordocVistaR, entity.SeFordocFormatoNum);
    }
}
