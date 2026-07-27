using DocFlow.Application.Email.DTOs;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Email.Commands.ToggleEmailCuenta;

/// <summary>
/// Activates or deactivates an email account.
/// </summary>
public record ToggleEmailCuentaCommand(Guid CuentaId, bool Activar) : IRequest<EmailCuentaDto>;

public class ToggleEmailCuentaValidator : AbstractValidator<ToggleEmailCuentaCommand>
{
    public ToggleEmailCuentaValidator()
    {
        RuleFor(x => x.CuentaId).NotEmpty()
            .WithMessage("El Id de la cuenta email es obligatorio.");
    }
}

public class ToggleEmailCuentaHandler : IRequestHandler<ToggleEmailCuentaCommand, EmailCuentaDto>
{
    private readonly IEmailRepository _repo;

    public ToggleEmailCuentaHandler(IEmailRepository repo) => _repo = repo;

    public async Task<EmailCuentaDto> Handle(
        ToggleEmailCuentaCommand cmd,
        CancellationToken ct)
    {
        var cuenta = await _repo.GetCuentaByIdAsync(cmd.CuentaId, ct)
            ?? throw new KeyNotFoundException($"Cuenta de email {cmd.CuentaId} no encontrada.");

        if (cmd.Activar)
            cuenta.Activar();
        else
            cuenta.Desactivar();

        await _repo.UpdateCuentaAsync(cuenta, ct);

        return new EmailCuentaDto(
            cuenta.Id,
            cuenta.Nombre,
            cuenta.Protocolo,
            cuenta.Host,
            cuenta.Puerto,
            cuenta.UsarSsl,
            cuenta.Usuario,
            cuenta.Estado,
            cuenta.CreadoEn,
            cuenta.ActualizadoEn);
    }
}
