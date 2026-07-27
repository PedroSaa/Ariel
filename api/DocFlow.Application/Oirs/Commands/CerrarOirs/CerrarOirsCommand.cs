using DocFlow.Application.Oirs.DTOs;
using DocFlow.Application.Oirs.Mappings;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Oirs.Commands.CerrarOirs;

public record CerrarOirsCommand(Guid SolicitudId, Guid UsuarioId)
    : IRequest<OirsDetalleDto>;

public class CerrarOirsCommandValidator : AbstractValidator<CerrarOirsCommand>
{
    public CerrarOirsCommandValidator()
    {
        RuleFor(x => x.SolicitudId).NotEmpty().WithMessage("El ID de la solicitud es obligatorio.");
        RuleFor(x => x.UsuarioId).NotEmpty().WithMessage("El usuario es obligatorio.");
    }
}

public class CerrarOirsCommandHandler : IRequestHandler<CerrarOirsCommand, OirsDetalleDto>
{
    private readonly IOirsRepository _repository;
    private readonly IOirsNotificationDispatcher _notifications;

    public CerrarOirsCommandHandler(IOirsRepository repository, IOirsNotificationDispatcher notifications)
    {
        _repository = repository;
        _notifications = notifications;
    }

    public async Task<OirsDetalleDto> Handle(CerrarOirsCommand cmd, CancellationToken ct)
    {
        var solicitud = await _repository.GetByIdAsync(cmd.SolicitudId, ct)
            ?? throw new KeyNotFoundException($"Solicitud OIRS {cmd.SolicitudId} no encontrada.");

        solicitud.Cerrar(cmd.UsuarioId, DateTime.UtcNow);

        await _repository.SaveAsync(solicitud, ct);
        await _notifications.NotificarCierreAsync(solicitud, ct);
        return OirsMappings.MapToDetalle(solicitud);
    }
}
