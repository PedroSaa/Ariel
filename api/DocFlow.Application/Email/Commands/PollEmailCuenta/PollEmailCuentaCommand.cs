using DocFlow.Application.Email.DTOs;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Email.Commands.PollEmailCuenta;

/// <summary>
/// Downloads unread messages from an email account, creates EmailMensaje records as Pendiente,
/// handles duplicates idempotently, and creates an EmailPollingLog.
/// </summary>
public record PollEmailCuentaCommand(Guid CuentaId) : IRequest<EmailPollingLogDto>;

public class PollEmailCuentaCommandValidator : AbstractValidator<PollEmailCuentaCommand>
{
    public PollEmailCuentaCommandValidator()
    {
        RuleFor(x => x.CuentaId).NotEmpty()
            .WithMessage("El Id de la cuenta email es obligatorio.");
    }
}

public class PollEmailCuentaHandler : IRequestHandler<PollEmailCuentaCommand, EmailPollingLogDto>
{
    private readonly IEmailRepository _repo;
    private readonly IEmailClientService _client;

    public PollEmailCuentaHandler(IEmailRepository repo, IEmailClientService client)
    {
        _repo = repo;
        _client = client;
    }

    public async Task<EmailPollingLogDto> Handle(
        PollEmailCuentaCommand cmd,
        CancellationToken ct)
    {
        var cuenta = await _repo.GetCuentaByIdAsync(cmd.CuentaId, ct)
            ?? throw new KeyNotFoundException($"Cuenta de email {cmd.CuentaId} no encontrada.");

        if (!cuenta.PuedeImportar())
            throw new InvalidOperationException(
                $"La cuenta de email '{cuenta.Nombre}' no está activa y no puede ser sondeada.");

        var log = EmailPollingLog.Iniciar(Guid.NewGuid(), cmd.CuentaId);

        try
        {
            var items = await _client.GetUnreadAsync(cuenta, ct);

            int recibidos = 0, procesados = 0, errores = 0;

            foreach (var item in items)
            {
                try
                {
                    // Idempotent duplicate check
                    bool exists = await _repo.ExistsMensajeAsync(cmd.CuentaId, item.MessageId, ct);
                    if (exists)
                    {
                        procesados++; // already imported — count as processed
                        continue;
                    }

                    var mensaje = EmailMensaje.Crear(
                        Guid.NewGuid(),
                        cmd.CuentaId,
                        item.MessageId,
                        item.From,
                        item.Subject,
                        item.BodyPreview,
                        item.ReceivedAt,
                        item.HasAttachments);

                    await _repo.AddMensajeAsync(mensaje, ct);
                    recibidos++;
                }
                catch
                {
                    errores++;
                }
            }

            log.Completar(recibidos, procesados, errores);
        }
        catch (Exception ex)
        {
            log.Completar(0, 0, 1, ex.Message);
        }

        await _repo.AddPollingLogAsync(log, ct);

        return new EmailPollingLogDto(
            log.Id,
            log.CuentaId,
            log.IniciadoEn,
            log.FinalizadoEn,
            log.Recibidos,
            log.Procesados,
            log.Errores,
            log.ErrorMensaje);
    }
}
