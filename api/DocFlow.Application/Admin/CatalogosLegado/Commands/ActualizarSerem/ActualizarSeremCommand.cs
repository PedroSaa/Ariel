using DocFlow.Application.Common.Interfaces;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace DocFlow.Application.Admin.CatalogosLegado.Commands.ActualizarSerem;

public record ActualizarSeremCommand(
    string RemCod,
    string RemTipo,
    string RemNomb,
    short? RemRutValid = null,
    string? RemSector = null,
    string? RemComuna = null,
    int? RemNro = null,
    string? RemEmail = null,
    string? RemFax = null,
    string? RemRut = null,
    string? RemDirec = null,
    string? RemTelef = null,
    string? RemZip = null,
    string? RemRegion = null,
    string? RemBlock = null,
    string? RemCalle = null,
    decimal? RemCodDocDigital = null
) : IRequest;

public class ActualizarSeremCommandValidator : AbstractValidator<ActualizarSeremCommand>
{
    public ActualizarSeremCommandValidator()
    {
        RuleFor(x => x.RemCod)
            .NotEmpty().WithMessage("El código de remitente es obligatorio.")
            .MaximumLength(20).WithMessage("El código de remitente no puede superar los 20 caracteres.");

        RuleFor(x => x.RemTipo)
            .NotEmpty().WithMessage("El tipo de remitente es obligatorio.")
            .MaximumLength(3).WithMessage("El tipo de remitente no puede superar los 3 caracteres.");

        RuleFor(x => x.RemNomb)
            .NotEmpty().WithMessage("El nombre del remitente es obligatorio.")
            .MaximumLength(60).WithMessage("El nombre del remitente no puede superar los 60 caracteres.");
    }
}

public class ActualizarSeremCommandHandler : IRequestHandler<ActualizarSeremCommand>
{
    private readonly ISeremRepository _repo;
    private readonly ISeremTipoRepository _tipoRepo;
    private readonly IAuditoriaRepository _auditoria;
    private readonly ICurrentUser _currentUser;
    private readonly ILogger<ActualizarSeremCommandHandler> _logger;

    public ActualizarSeremCommandHandler(
        ISeremRepository repo,
        ISeremTipoRepository tipoRepo,
        IAuditoriaRepository auditoria,
        ICurrentUser currentUser,
        ILogger<ActualizarSeremCommandHandler> logger)
    {
        _repo = repo;
        _tipoRepo = tipoRepo;
        _auditoria = auditoria;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task Handle(ActualizarSeremCommand cmd, CancellationToken ct)
    {
        var serem = await _repo.GetByIdAsync(cmd.RemCod)
            ?? throw new KeyNotFoundException($"Remitente {cmd.RemCod} no encontrado.");

        if (await _tipoRepo.GetByIdAsync(cmd.RemTipo) is null)
            throw new KeyNotFoundException($"Tipo de remitente {cmd.RemTipo} no encontrado.");

        serem.Actualizar(
            cmd.RemTipo,
            cmd.RemNomb,
            cmd.RemRutValid,
            cmd.RemSector,
            cmd.RemComuna,
            cmd.RemNro,
            cmd.RemEmail,
            cmd.RemFax,
            cmd.RemRut,
            cmd.RemDirec,
            cmd.RemTelef,
            cmd.RemZip,
            cmd.RemRegion,
            cmd.RemBlock,
            cmd.RemCalle,
            cmd.RemCodDocDigital);

        await _repo.UpdateAsync(serem);

        var usuarioId = _currentUser.UserId;
        if (usuarioId is null)
            _logger.LogWarning("UserId null — fallback Guid.Empty para {Handler}", nameof(ActualizarSeremCommandHandler));

        await _auditoria.AddAsync(RegistroAuditoria.Crear(
            usuarioId ?? Guid.Empty,
            "ActualizarSerem",
            "Serem",
            serem.RemCod,
            $"Remitente actualizado: {serem.RemNomb}"));
    }
}
