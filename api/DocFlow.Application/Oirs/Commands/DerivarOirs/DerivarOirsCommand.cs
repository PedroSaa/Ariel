using DocFlow.Application.Oirs.DTOs;
using DocFlow.Application.Oirs.Mappings;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Oirs.Commands.DerivarOirs;

public record DerivarOirsCommand(Guid SolicitudId, Guid UsuarioId, string UnidadDestino, string? Observacion)
    : IRequest<OirsDetalleDto>;

public class DerivarOirsCommandValidator : AbstractValidator<DerivarOirsCommand>
{
    public DerivarOirsCommandValidator()
    {
        RuleFor(x => x.SolicitudId).NotEmpty().WithMessage("El ID de la solicitud es obligatorio.");
        RuleFor(x => x.UsuarioId).NotEmpty().WithMessage("El usuario es obligatorio.");
        RuleFor(x => x.UnidadDestino).NotEmpty().WithMessage("La unidad de destino es obligatoria.");
    }
}

public class DerivarOirsCommandHandler : IRequestHandler<DerivarOirsCommand, OirsDetalleDto>
{
    private readonly IOirsRepository _repository;

    public DerivarOirsCommandHandler(IOirsRepository repository) => _repository = repository;

    public async Task<OirsDetalleDto> Handle(DerivarOirsCommand cmd, CancellationToken ct)
    {
        var solicitud = await _repository.GetByIdAsync(cmd.SolicitudId, ct)
            ?? throw new KeyNotFoundException($"Solicitud OIRS {cmd.SolicitudId} no encontrada.");

        solicitud.Derivar(cmd.UnidadDestino, cmd.Observacion, cmd.UsuarioId, DateTime.UtcNow);

        await _repository.SaveAsync(solicitud, ct);
        return OirsMappings.MapToDetalle(solicitud);
    }
}
