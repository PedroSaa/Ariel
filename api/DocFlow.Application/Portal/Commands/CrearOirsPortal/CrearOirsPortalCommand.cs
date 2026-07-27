using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using DocFlow.Domain.ValueObjects;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Portal.Commands.CrearOirsPortal;

public record CrearOirsPortalRequest(
    string Nombre,
    string? Email,
    string? Telefono,
    string Materia,
    string? Descripcion);

public record CrearOirsPortalResult(Guid SolicitudId, string CodigoSeguimiento);

public record CrearOirsPortalCommand(CrearOirsPortalRequest Request)
    : IRequest<CrearOirsPortalResult>;

public class CrearOirsPortalCommandValidator : AbstractValidator<CrearOirsPortalCommand>
{
    public CrearOirsPortalCommandValidator()
    {
        RuleFor(x => x.Request.Nombre).NotEmpty().WithMessage("El nombre es obligatorio.");
        RuleFor(x => x.Request.Materia).NotEmpty().WithMessage("La materia es obligatoria.");
    }
}

public class CrearOirsPortalCommandHandler : IRequestHandler<CrearOirsPortalCommand, CrearOirsPortalResult>
{
    private readonly IOirsRepository _repository;
    private readonly IOirsNotificationDispatcher _notifications;

    public CrearOirsPortalCommandHandler(IOirsRepository repository, IOirsNotificationDispatcher notifications)
    {
        _repository = repository;
        _notifications = notifications;
    }

    public async Task<CrearOirsPortalResult> Handle(CrearOirsPortalCommand cmd, CancellationToken ct)
    {
        var ahora = DateTime.UtcNow;
        var anio = ahora.Year;
        var secuencia = await _repository.GetNextSecuenciaAsync(anio, ct);

        var solicitud = SolicitudOirs.Crear(
            cmd.Request.Materia,
            cmd.Request.Descripcion,
            new SolicitanteInfo(cmd.Request.Nombre, cmd.Request.Email, cmd.Request.Telefono),
            new CodigoSeguimientoOirs(anio, secuencia),
            creadoPor: Guid.Empty,
            ahora,
            detalleIngreso: "Solicitud ingresada vía portal ciudadano.");

        await _repository.AddAsync(solicitud, ct);
        await _notifications.NotificarCreacionAsync(solicitud, ct);

        return new CrearOirsPortalResult(solicitud.Id, solicitud.CodigoSeguimiento!.Formatear());
    }
}
