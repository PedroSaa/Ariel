using DocFlow.Application.Oirs.DTOs;
using DocFlow.Application.Oirs.Mappings;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Oirs.Commands.DerivarInternoOirs;

public record DerivarInternoOirsCommand(Guid SolicitudId, Guid UsuarioId, string UnidadDestino, string? Observacion)
    : IRequest<OirsDetalleDto>;

public class DerivarInternoOirsCommandValidator : AbstractValidator<DerivarInternoOirsCommand>
{
    public DerivarInternoOirsCommandValidator()
    {
        RuleFor(x => x.SolicitudId).NotEmpty().WithMessage("El ID de la solicitud es obligatorio.");
        RuleFor(x => x.UsuarioId).NotEmpty().WithMessage("El usuario es obligatorio.");
        RuleFor(x => x.UnidadDestino).NotEmpty().WithMessage("La unidad de destino es obligatoria.");
    }
}

public class DerivarInternoOirsCommandHandler : IRequestHandler<DerivarInternoOirsCommand, OirsDetalleDto>
{
    private readonly IOirsRepository _repository;

    public DerivarInternoOirsCommandHandler(IOirsRepository repository) => _repository = repository;

    public async Task<OirsDetalleDto> Handle(DerivarInternoOirsCommand cmd, CancellationToken ct)
    {
        var solicitud = await _repository.GetByIdAsync(cmd.SolicitudId, ct)
            ?? throw new KeyNotFoundException($"Solicitud OIRS {cmd.SolicitudId} no encontrada.");

        solicitud.DerivarInterno(cmd.UnidadDestino, cmd.Observacion, cmd.UsuarioId, DateTime.UtcNow);

        await _repository.SaveAsync(solicitud, ct);
        return OirsMappings.MapToDetalle(solicitud);
    }
}
