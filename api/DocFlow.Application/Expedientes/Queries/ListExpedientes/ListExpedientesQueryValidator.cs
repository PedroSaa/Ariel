using FluentValidation;

namespace DocFlow.Application.Expedientes.Queries.ListExpedientes;

public class ListExpedientesQueryValidator : AbstractValidator<ListExpedientesQuery>
{
    public ListExpedientesQueryValidator()
    {
        RuleFor(x => x.Pagina).GreaterThan(0).WithMessage("La página debe ser mayor a 0.");
        RuleFor(x => x.TamanoPagina)
            .InclusiveBetween(1, 200)
            .WithMessage("El tamaño de página debe estar entre 1 y 200.");
        RuleFor(x => x.FechaDesde)
            .LessThanOrEqualTo(x => x.FechaHasta)
            .When(x => x.FechaDesde.HasValue && x.FechaHasta.HasValue)
            .WithMessage("La fecha desde no puede ser mayor a la fecha hasta.");
    }
}
