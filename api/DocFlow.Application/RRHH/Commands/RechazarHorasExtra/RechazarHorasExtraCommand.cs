using DocFlow.Application.RRHH.DTOs;
using DocFlow.Domain.Interfaces.RRHH;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.RRHH.Commands.RechazarHorasExtra;

public record RechazarHorasExtraCommand(Guid HorasExtraId, Guid RechazadoPor, string MotivoRechazo) : IRequest<HorasExtraDetalleDto>;

public class RechazarHorasExtraValidator : AbstractValidator<RechazarHorasExtraCommand>
{
    public RechazarHorasExtraValidator()
    {
        RuleFor(x => x.HorasExtraId).NotEmpty();
        RuleFor(x => x.RechazadoPor).NotEmpty();
        RuleFor(x => x.MotivoRechazo).NotEmpty().MaximumLength(1000).WithMessage("El motivo de rechazo es obligatorio.");
    }
}

public class RechazarHorasExtraHandler : IRequestHandler<RechazarHorasExtraCommand, HorasExtraDetalleDto>
{
    private readonly IHorasExtraRepository _repo;

    public RechazarHorasExtraHandler(IHorasExtraRepository repo) => _repo = repo;

    public async Task<HorasExtraDetalleDto> Handle(RechazarHorasExtraCommand cmd, CancellationToken ct)
    {
        var horasExtra = await _repo.GetByIdAsync(cmd.HorasExtraId, ct)
            ?? throw new KeyNotFoundException($"Registro de horas extras {cmd.HorasExtraId} no encontrado.");

        horasExtra.Rechazar(cmd.RechazadoPor, cmd.MotivoRechazo);
        await _repo.SaveAsync(horasExtra, ct);

        return HorasExtraDtoMapper.ToDetail(horasExtra);
    }
}
