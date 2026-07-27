using DocFlow.Application.Email.DTOs;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Email.Commands.UpdateEmailCuenta;

/// <summary>
/// Updates an existing email account. Password is optional — omit to keep the current credential.
/// </summary>
public record UpdateEmailCuentaCommand(
    Guid CuentaId,
    string Nombre,
    ProtocoloEmail Protocolo,
    string Host,
    int Puerto,
    bool UsarSsl,
    string Usuario,
    string? Password = null
) : IRequest<EmailCuentaDto>;

public class UpdateEmailCuentaValidator : AbstractValidator<UpdateEmailCuentaCommand>
{
    public UpdateEmailCuentaValidator()
    {
        RuleFor(x => x.CuentaId).NotEmpty()
            .WithMessage("El Id de la cuenta email es obligatorio.");
        RuleFor(x => x.Nombre).NotEmpty()
            .WithMessage("El nombre de la cuenta email es obligatorio.");
        RuleFor(x => x.Host).NotEmpty()
            .WithMessage("El host es obligatorio.");
        RuleFor(x => x.Puerto).InclusiveBetween(1, 65535)
            .WithMessage("El puerto debe estar entre 1 y 65535.");
        RuleFor(x => x.Usuario).NotEmpty()
            .WithMessage("El usuario es obligatorio.");
        RuleFor(x => x.Protocolo).IsInEnum()
            .WithMessage("El protocolo debe ser un valor válido (Imap, Pop3).");
    }
}

public class UpdateEmailCuentaHandler : IRequestHandler<UpdateEmailCuentaCommand, EmailCuentaDto>
{
    private readonly IEmailRepository _repo;

    public UpdateEmailCuentaHandler(IEmailRepository repo) => _repo = repo;

    public async Task<EmailCuentaDto> Handle(
        UpdateEmailCuentaCommand cmd,
        CancellationToken ct)
    {
        var cuenta = await _repo.GetCuentaByIdAsync(cmd.CuentaId, ct)
            ?? throw new KeyNotFoundException($"Cuenta de email {cmd.CuentaId} no encontrada.");

        // Rebuild the account with updated values using the static factory.
        // Note: In a full implementation an Update method or mapper would be used.
        // For now we delegate to the repository which handles merge via EF tracking.
        var updated = EmailCuenta.Crear(
            cmd.CuentaId,
            cmd.Nombre,
            cmd.Protocolo,
            cmd.Host,
            cmd.Puerto,
            cmd.UsarSsl,
            cmd.Usuario,
            credencialProtegida: cmd.Password ?? cuenta.CredencialProtegida);

        await _repo.UpdateCuentaAsync(updated, ct);

        return new EmailCuentaDto(
            updated.Id,
            updated.Nombre,
            updated.Protocolo,
            updated.Host,
            updated.Puerto,
            updated.UsarSsl,
            updated.Usuario,
            updated.Estado,
            updated.CreadoEn,
            updated.ActualizadoEn);
    }
}
