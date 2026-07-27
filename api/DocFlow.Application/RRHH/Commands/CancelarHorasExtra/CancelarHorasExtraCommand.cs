using DocFlow.Application.RRHH.DTOs;
using DocFlow.Domain.Interfaces.RRHH;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.RRHH.Commands.CancelarHorasExtra;

public record CancelarHorasExtraCommand(Guid HorasExtraId, Guid UsuarioId) : IRequest<HorasExtraDetalleDto>;

public class CancelarHorasExtraValidator : AbstractValidator<CancelarHorasExtraCommand>
{
    public CancelarHorasExtraValidator()
    {
        RuleFor(x => x.HorasExtraId).NotEmpty();
        RuleFor(x => x.UsuarioId).NotEmpty();
    }
}

public class CancelarHorasExtraHandler : IRequestHandler<CancelarHorasExtraCommand, HorasExtraDetalleDto>
{
    private readonly IHorasExtraRepository _repo;

    public CancelarHorasExtraHandler(IHorasExtraRepository repo) => _repo = repo;

    public async Task<HorasExtraDetalleDto> Handle(CancelarHorasExtraCommand cmd, CancellationToken ct)
    {
        var horasExtra = await _repo.GetByIdAsync(cmd.HorasExtraId, ct)
            ?? throw new KeyNotFoundException($"Registro de horas extras {cmd.HorasExtraId} no encontrado.");

        horasExtra.Cancelar(cmd.UsuarioId);
        await _repo.SaveAsync(horasExtra, ct);

        return HorasExtraDtoMapper.ToDetail(horasExtra);
    }
}
