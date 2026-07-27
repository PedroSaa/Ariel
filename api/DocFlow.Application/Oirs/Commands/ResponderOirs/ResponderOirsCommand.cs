using DocFlow.Application.Oirs.DTOs;
using DocFlow.Application.Oirs.Mappings;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Oirs.Commands.ResponderOirs;

public record ResponderOirsCommand(
    Guid SolicitudId,
    Guid UsuarioId,
    string TextoRespuesta,
    string? ReferenciaDocumento = null)
    : IRequest<OirsDetalleDto>;

public class ResponderOirsCommandValidator : AbstractValidator<ResponderOirsCommand>
{
    public ResponderOirsCommandValidator()
    {
        RuleFor(x => x.SolicitudId).NotEmpty().WithMessage("El ID de la solicitud es obligatorio.");
        RuleFor(x => x.UsuarioId).NotEmpty().WithMessage("El usuario es obligatorio.");
        RuleFor(x => x.TextoRespuesta).NotEmpty().WithMessage("El texto de respuesta es obligatorio.");
    }
}

public class ResponderOirsCommandHandler : IRequestHandler<ResponderOirsCommand, OirsDetalleDto>
{
    private readonly IOirsRepository _repository;
    private readonly IOirsNotificationDispatcher _notifications;

    public ResponderOirsCommandHandler(IOirsRepository repository, IOirsNotificationDispatcher notifications)
    {
        _repository = repository;
        _notifications = notifications;
    }

    public async Task<OirsDetalleDto> Handle(ResponderOirsCommand cmd, CancellationToken ct)
    {
        var solicitud = await _repository.GetByIdAsync(cmd.SolicitudId, ct)
            ?? throw new KeyNotFoundException($"Solicitud OIRS {cmd.SolicitudId} no encontrada.");

        solicitud.Responder(cmd.TextoRespuesta, cmd.ReferenciaDocumento, cmd.UsuarioId, DateTime.UtcNow);

        await _repository.SaveAsync(solicitud, ct);
        await _notifications.NotificarRespuestaAsync(solicitud, ct);
        return OirsMappings.MapToDetalle(solicitud);
    }
}
