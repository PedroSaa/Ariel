using DocFlow.Application.Admin.Integraciones.DTOs;
using DocFlow.Application.Common.Interfaces;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace DocFlow.Application.Admin.Integraciones.Commands.ActualizarIntegracion;

public record ActualizarIntegracionCommand(
    Guid Id,
    string BaseUrl,
    string? ApiKey,
    bool Activo
) : IRequest<IntegracionDto>;

public class ActualizarIntegracionCommandValidator : AbstractValidator<ActualizarIntegracionCommand>
{
    public ActualizarIntegracionCommandValidator()
    {
        RuleFor(x => x.BaseUrl)
            .NotEmpty().WithMessage("La URL base es obligatoria.")
            .MaximumLength(500).WithMessage("La URL no puede superar los 500 caracteres.");
    }
}

public class ActualizarIntegracionCommandHandler : IRequestHandler<ActualizarIntegracionCommand, IntegracionDto>
{
    private readonly IIntegracionRepository _repo;
    private readonly IAuditoriaRepository _auditoria;
    private readonly ICurrentUser _currentUser;
    private readonly ILogger<ActualizarIntegracionCommandHandler> _logger;

    public ActualizarIntegracionCommandHandler(
        IIntegracionRepository repo,
        IAuditoriaRepository auditoria,
        ICurrentUser currentUser,
        ILogger<ActualizarIntegracionCommandHandler> logger)
    {
        _repo = repo;
        _auditoria = auditoria;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task<IntegracionDto> Handle(ActualizarIntegracionCommand cmd, CancellationToken ct)
    {
        var integracion = await _repo.GetByIdAsync(cmd.Id)
            ?? throw new KeyNotFoundException($"Integración {cmd.Id} no encontrada.");

        // If ApiKey is null or empty, keep the existing one
        var apiKey = string.IsNullOrWhiteSpace(cmd.ApiKey) ? integracion.ApiKey : cmd.ApiKey;

        integracion.Actualizar(integracion.Nombre, cmd.BaseUrl, apiKey, cmd.Activo);
        await _repo.UpdateAsync(integracion);

        var usuarioId = _currentUser.UserId;
        if (usuarioId is null)
            _logger.LogWarning("UserId null — fallback Guid.Empty para {Handler}", nameof(ActualizarIntegracionCommandHandler));
        var registro = RegistroAuditoria.Crear(
            usuarioId ?? Guid.Empty, "ActualizarIntegracion", "ConfiguracionIntegracion", integracion.Id.ToString(),
            $"Integración actualizada: {integracion.Nombre}, Activo={integracion.Activo}");
        await _auditoria.AddAsync(registro);

        return new IntegracionDto(
            integracion.Id,
            integracion.Nombre,
            integracion.Tipo.ToString(),
            integracion.BaseUrl,
            MaskApiKey(integracion.ApiKey),
            integracion.Activo);
    }

    private static string MaskApiKey(string apiKey) =>
        string.IsNullOrWhiteSpace(apiKey) || apiKey.Length <= 4
            ? "****"
            : "****" + apiKey[^4..];
}
