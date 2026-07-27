using DocFlow.Application.Email.DTOs;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Email.Commands.CreateEmailCuenta;

/// <summary>
/// Creates a new email account.
/// The password is passed as plain text; encryption is handled by the infrastructure layer.
/// </summary>
public record CreateEmailCuentaCommand(
    string Nombre,
    ProtocoloEmail Protocolo,
    string Host,
    int Puerto,
    bool UsarSsl,
    string Usuario,
    string Password
) : IRequest<EmailCuentaDto>;

public class CreateEmailCuentaValidator : AbstractValidator<CreateEmailCuentaCommand>
{
    public CreateEmailCuentaValidator()
    {
        RuleFor(x => x.Nombre).NotEmpty()
            .WithMessage("El nombre de la cuenta email es obligatorio.");
        RuleFor(x => x.Host).NotEmpty()
            .WithMessage("El host es obligatorio.");
        RuleFor(x => x.Puerto).InclusiveBetween(1, 65535)
            .WithMessage("El puerto debe estar entre 1 y 65535.");
        RuleFor(x => x.Usuario).NotEmpty()
            .WithMessage("El usuario es obligatorio.");
        RuleFor(x => x.Password).NotEmpty()
            .WithMessage("La contraseña es obligatoria.");
        RuleFor(x => x.Protocolo).IsInEnum()
            .WithMessage("El protocolo debe ser un valor válido (Imap, Pop3).");
    }
}

public class CreateEmailCuentaHandler : IRequestHandler<CreateEmailCuentaCommand, EmailCuentaDto>
{
    private readonly IEmailRepository _repo;

    public CreateEmailCuentaHandler(IEmailRepository repo) => _repo = repo;

    public async Task<EmailCuentaDto> Handle(
        CreateEmailCuentaCommand cmd,
        CancellationToken ct)
    {
        var cuenta = EmailCuenta.Crear(
            Guid.NewGuid(),
            cmd.Nombre,
            cmd.Protocolo,
            cmd.Host,
            cmd.Puerto,
            cmd.UsarSsl,
            cmd.Usuario,
            credencialProtegida: cmd.Password);

        await _repo.AddCuentaAsync(cuenta, ct);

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
