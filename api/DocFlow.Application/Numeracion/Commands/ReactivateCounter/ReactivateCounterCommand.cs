using DocFlow.Application.Numeracion.DTOs;
using DocFlow.Application.Numeracion.Mappings;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Numeracion.Commands.ReactivateCounter;

public record ReactivateCounterCommand(Guid Id) : IRequest<CounterDto>;

public class ReactivateCounterValidator : AbstractValidator<ReactivateCounterCommand>
{
    public ReactivateCounterValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("El ID del contador es obligatorio.");
    }
}

public class ReactivateCounterHandler : IRequestHandler<ReactivateCounterCommand, CounterDto>
{
    private readonly ICounterService _counterService;

    public ReactivateCounterHandler(ICounterService counterService)
        => _counterService = counterService;

    public async Task<CounterDto> Handle(ReactivateCounterCommand cmd, CancellationToken ct)
    {
        var entity = await _counterService.ReactivateCounterAsync(cmd.Id, ct);
        return entity.ToDto();
    }
}
