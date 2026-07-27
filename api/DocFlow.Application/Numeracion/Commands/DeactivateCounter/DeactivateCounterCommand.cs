using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Numeracion.Commands.DeactivateCounter;

public record DeactivateCounterCommand(Guid Id) : IRequest;

public class DeactivateCounterValidator : AbstractValidator<DeactivateCounterCommand>
{
    public DeactivateCounterValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("El ID del contador es obligatorio.");
    }
}

public class DeactivateCounterHandler : IRequestHandler<DeactivateCounterCommand>
{
    private readonly ICounterService _counterService;

    public DeactivateCounterHandler(ICounterService counterService)
        => _counterService = counterService;

    public async Task Handle(DeactivateCounterCommand cmd, CancellationToken ct)
    {
        await _counterService.DeactivateCounterAsync(cmd.Id, ct);
    }
}
