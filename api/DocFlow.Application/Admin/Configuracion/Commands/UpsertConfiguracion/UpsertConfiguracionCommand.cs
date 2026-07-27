using DocFlow.Application.Admin.Configuracion.DTOs;
using DocFlow.Application.Common;
using DocFlow.Application.Common.Interfaces;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace DocFlow.Application.Admin.Configuracion.Commands.UpsertConfiguracion;

public record UpsertConfiguracionCommand(
    string Clave,
    string Valor,
    string? Descripcion = null
) : IRequest<ConfiguracionDto>;

public class UpsertConfiguracionCommandValidator : AbstractValidator<UpsertConfiguracionCommand>
{
    public UpsertConfiguracionCommandValidator()
    {
        RuleFor(x => x.Clave)
            .NotEmpty().WithMessage("La clave es obligatoria.")
            .MaximumLength(100).WithMessage("La clave no puede superar los 100 caracteres.");

        RuleFor(x => x.Valor)
            .NotEmpty().WithMessage("El valor es obligatorio.")
            .MaximumLength(2000).WithMessage("El valor no puede superar los 2000 caracteres.");

        // Security key range validation — enforced only for known security keys
        When(x => SecurityKeyDefinitions.IsSecurityKey(x.Clave), () =>
        {
            RuleFor(x => x.Valor)
                .Must((cmd, valor) => BeValidForSecurityKey(cmd.Clave, valor))
                .WithMessage(cmd =>
                {
                    var def = SecurityKeyDefinitions.Keys[cmd.Clave];
                    return def.Type switch
                    {
                        SecurityKeyType.Int => $"El valor debe estar entre {def.MinValue} y {def.MaxValue} para la clave {cmd.Clave}.",
                        SecurityKeyType.Bool => $"El valor debe ser 'true' o 'false' para la clave {cmd.Clave}.",
                        _ => $"El valor no es válido para la clave {cmd.Clave}."
                    };
                });
        });
    }

    private static bool BeValidForSecurityKey(string clave, string valor)
    {
        if (!SecurityKeyDefinitions.Keys.TryGetValue(clave, out var def))
            return true; // not a security key — skip (already guarded by When)

        return def.Type switch
        {
            SecurityKeyType.Int => int.TryParse(valor, out var n) && n >= def.MinValue && n <= def.MaxValue,
            SecurityKeyType.Bool => valor is "true" or "false",
            _ => false
        };
    }
}

public class UpsertConfiguracionCommandHandler : IRequestHandler<UpsertConfiguracionCommand, ConfiguracionDto>
{
    private readonly IConfiguracionRepository _repo;
    private readonly IAuditoriaRepository _auditoria;
    private readonly ICurrentUser _currentUser;
    private readonly ISecurityPolicyService _securityPolicy;
    private readonly ILogger<UpsertConfiguracionCommandHandler> _logger;

    public UpsertConfiguracionCommandHandler(
        IConfiguracionRepository repo,
        IAuditoriaRepository auditoria,
        ICurrentUser currentUser,
        ISecurityPolicyService securityPolicy,
        ILogger<UpsertConfiguracionCommandHandler> logger)
    {
        _repo = repo;
        _auditoria = auditoria;
        _currentUser = currentUser;
        _securityPolicy = securityPolicy;
        _logger = logger;
    }

    public async Task<ConfiguracionDto> Handle(UpsertConfiguracionCommand cmd, CancellationToken ct)
    {
        var existing = await _repo.GetByClaveAsync(cmd.Clave);

        ConfiguracionSistema config;
        if (existing is not null)
        {
            existing.Actualizar(cmd.Valor, cmd.Descripcion ?? existing.Descripcion);
            config = existing;
        }
        else
        {
            config = ConfiguracionSistema.Crear(Guid.NewGuid(), cmd.Clave, cmd.Valor, cmd.Descripcion ?? string.Empty);
        }

        await _repo.UpsertAsync(config);

        // Invalidate cache for security keys so auth services pick up the new value immediately
        if (SecurityKeyDefinitions.IsSecurityKey(config.Clave))
            _securityPolicy.Invalidate(config.Clave);

        var usuarioId = _currentUser.UserId;
        if (usuarioId is null)
            _logger.LogWarning("UserId null — fallback Guid.Empty para {Handler}", nameof(UpsertConfiguracionCommandHandler));
        var registro = RegistroAuditoria.Crear(
            usuarioId ?? Guid.Empty, "UpsertConfiguracion", "ConfiguracionSistema", config.Id.ToString(),
            $"Configuración actualizada: {config.Clave} = {config.Valor}");
        await _auditoria.AddAsync(registro);

        return new ConfiguracionDto(config.Id, config.Clave, config.Valor, config.Descripcion, config.ActualizadoEn);
    }
}
