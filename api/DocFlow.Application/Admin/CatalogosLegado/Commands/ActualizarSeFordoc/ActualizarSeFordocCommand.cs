using DocFlow.Application.Common.Interfaces;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace DocFlow.Application.Admin.CatalogosLegado.Commands.ActualizarSeFordoc;

public record ActualizarSeFordocCommand(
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
    string? SeFordocFormatoNum) : IRequest;

public class ActualizarSeFordocCommandValidator : AbstractValidator<ActualizarSeFordocCommand>
{
    public ActualizarSeFordocCommandValidator()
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

public class ActualizarSeFordocCommandHandler : IRequestHandler<ActualizarSeFordocCommand>
{
    private readonly ISeFordocRepository _repo;
    private readonly IAuditoriaRepository _auditoria;
    private readonly ICurrentUser _currentUser;
    private readonly ILogger<ActualizarSeFordocCommandHandler> _logger;

    public ActualizarSeFordocCommandHandler(
        ISeFordocRepository repo,
        IAuditoriaRepository auditoria,
        ICurrentUser currentUser,
        ILogger<ActualizarSeFordocCommandHandler> logger)
    {
        _repo = repo;
        _auditoria = auditoria;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task Handle(ActualizarSeFordocCommand cmd, CancellationToken ct)
    {
        if (cmd.TipoRec < 0)
            throw new ValidationException("El tipo de recepción no puede ser negativo.");

        if (cmd.TipoInt < 0)
            throw new ValidationException("El tipo interno no puede ser negativo.");

        if (string.IsNullOrWhiteSpace(cmd.TipoDesc))
            throw new ValidationException("La descripción del formato es obligatoria.");

        var entity = await _repo.GetByIdAsync(cmd.TipoCod)
            ?? throw new KeyNotFoundException($"Formato de documento {cmd.TipoCod} no encontrado.");

        entity.Actualizar(cmd.TipoRec, cmd.TipoInt, cmd.TipoDesc, cmd.CorrN, cmd.CorrFecha, cmd.TipoEnv, cmd.SeFordocVistaI, cmd.SeFordocVistaE, cmd.SeFordocVistaR, cmd.SeFordocFormatoNum);
        await _repo.UpdateAsync(entity);

        var usuarioId = _currentUser.UserId;
        if (usuarioId is null)
            _logger.LogWarning("UserId null — fallback Guid.Empty para {Handler}", nameof(ActualizarSeFordocCommandHandler));

        await _auditoria.AddAsync(RegistroAuditoria.Crear(
            usuarioId ?? Guid.Empty,
            "ActualizarSeFordoc",
            "SeFordoc",
            entity.TipoCod.ToString(),
            $"Formato de documento actualizado: {entity.TipoDesc}"));
    }
}
