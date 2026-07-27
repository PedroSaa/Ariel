using DocFlow.Application.Numeracion.DTOs;
using DocFlow.Application.Numeracion.Mappings;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Numeracion.Commands.CreateCounter;

public record CreateCounterCommand(
    string CodigoContador,
    string OrgDepCod,
    int TipoCod = 0,
    string DfTipo = "",
    string NivelCod = "",
    string Periodicidad = "CONTINUO",
    long ValorInicial = 0
) : IRequest<CounterDto>;

public class CreateCounterValidator : AbstractValidator<CreateCounterCommand>
{
    public CreateCounterValidator()
    {
        RuleFor(x => x.CodigoContador)
            .NotEmpty().WithMessage("El código de contador es obligatorio.")
            .MaximumLength(50).WithMessage("El código de contador no puede superar los 50 caracteres.");

        RuleFor(x => x.OrgDepCod)
            .NotEmpty().WithMessage("El código de organización es obligatorio.")
            .MaximumLength(20).WithMessage("El código de organización no puede superar los 20 caracteres.");

        RuleFor(x => x.Periodicidad)
            .NotEmpty().WithMessage("La periodicidad es obligatoria.")
            .Must(p => p is "CONTINUO" or "ANUAL" or "MENSUAL")
            .WithMessage("Periodicidad debe ser CONTINUO, ANUAL o MENSUAL.");

        RuleFor(x => x.ValorInicial)
            .GreaterThanOrEqualTo(0).WithMessage("El valor inicial no puede ser negativo.");

        RuleFor(x => x.NivelCod)
            .MaximumLength(20).WithMessage("El nivel no puede superar los 20 caracteres.");

        RuleFor(x => x.DfTipo)
            .MaximumLength(1).WithMessage("El tipo DF no puede superar 1 carácter.");
    }
}

public class CreateCounterHandler : IRequestHandler<CreateCounterCommand, CounterDto>
{
    private readonly Domain.Interfaces.ICounterService _counterService;

    public CreateCounterHandler(Domain.Interfaces.ICounterService counterService)
        => _counterService = counterService;

    public async Task<CounterDto> Handle(CreateCounterCommand cmd, CancellationToken ct)
    {
        var key = new Domain.ValueObjects.CounterKey(
            cmd.CodigoContador,
            cmd.OrgDepCod,
            cmd.NivelCod,
            cmd.TipoCod,
            cmd.DfTipo);

        var entity = await _counterService.CreateCounterAsync(
            key, cmd.ValorInicial, cmd.Periodicidad, ct);

        return entity.ToDto();
    }
}
