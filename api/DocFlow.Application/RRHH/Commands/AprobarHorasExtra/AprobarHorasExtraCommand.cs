using DocFlow.Application.RRHH.DTOs;
using DocFlow.Domain.Interfaces.RRHH;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.RRHH.Commands.AprobarHorasExtra;

public record AprobarHorasExtraCommand(Guid HorasExtraId, Guid AprobadoPor) : IRequest<HorasExtraDetalleDto>;

public class AprobarHorasExtraValidator : AbstractValidator<AprobarHorasExtraCommand>
{
    public AprobarHorasExtraValidator()
    {
        RuleFor(x => x.HorasExtraId).NotEmpty();
        RuleFor(x => x.AprobadoPor).NotEmpty();
    }
}

public class AprobarHorasExtraHandler : IRequestHandler<AprobarHorasExtraCommand, HorasExtraDetalleDto>
{
    private readonly IHorasExtraRepository _repo;

    public AprobarHorasExtraHandler(IHorasExtraRepository repo) => _repo = repo;

    public async Task<HorasExtraDetalleDto> Handle(AprobarHorasExtraCommand cmd, CancellationToken ct)
    {
        var horasExtra = await _repo.GetByIdAsync(cmd.HorasExtraId, ct)
            ?? throw new KeyNotFoundException($"Registro de horas extras {cmd.HorasExtraId} no encontrado.");

        horasExtra.Aprobar(cmd.AprobadoPor);
        await _repo.SaveAsync(horasExtra, ct);

        return HorasExtraDtoMapper.ToDetail(horasExtra);
    }
}
