using DocFlow.Application.RRHH.DTOs;
using DocFlow.Domain.Interfaces.RRHH;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.RRHH.Commands.EnviarHorasExtra;

public record EnviarHorasExtraCommand(Guid HorasExtraId, Guid UsuarioId) : IRequest<HorasExtraDetalleDto>;

public class EnviarHorasExtraValidator : AbstractValidator<EnviarHorasExtraCommand>
{
    public EnviarHorasExtraValidator()
    {
        RuleFor(x => x.HorasExtraId).NotEmpty();
        RuleFor(x => x.UsuarioId).NotEmpty();
    }
}

public class EnviarHorasExtraHandler : IRequestHandler<EnviarHorasExtraCommand, HorasExtraDetalleDto>
{
    private readonly IHorasExtraRepository _repo;

    public EnviarHorasExtraHandler(IHorasExtraRepository repo) => _repo = repo;

    public async Task<HorasExtraDetalleDto> Handle(EnviarHorasExtraCommand cmd, CancellationToken ct)
    {
        var horasExtra = await _repo.GetByIdAsync(cmd.HorasExtraId, ct)
            ?? throw new KeyNotFoundException($"Registro de horas extras {cmd.HorasExtraId} no encontrado.");

        horasExtra.Enviar(cmd.UsuarioId);
        await _repo.SaveAsync(horasExtra, ct);

        return HorasExtraDtoMapper.ToDetail(horasExtra);
    }
}
