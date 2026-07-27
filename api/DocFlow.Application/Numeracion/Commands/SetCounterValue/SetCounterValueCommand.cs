using DocFlow.Application.Numeracion.DTOs;
using DocFlow.Application.Numeracion.Mappings;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Numeracion.Commands.SetCounterValue;

public record SetCounterValueCommand(Guid Id, long Valor) : IRequest<CounterDto>;

public class SetCounterValueValidator : AbstractValidator<SetCounterValueCommand>
{
    public SetCounterValueValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("El ID del contador es obligatorio.");

        RuleFor(x => x.Valor)
            .GreaterThanOrEqualTo(0).WithMessage("El valor no puede ser negativo.");
    }
}

public class SetCounterValueHandler : IRequestHandler<SetCounterValueCommand, CounterDto>
{
    private readonly ICounterService _counterService;

    public SetCounterValueHandler(ICounterService counterService)
        => _counterService = counterService;

    public async Task<CounterDto> Handle(SetCounterValueCommand cmd, CancellationToken ct)
    {
        var entity = await _counterService.SetCounterValueAsync(cmd.Id, cmd.Valor, ct);
        return entity.ToDto();
    }
}
