using FluentValidation;

namespace DocFlow.Application.Archivadores.Queries.ListArchivadores;

public class ListArchivadoresQueryValidator : AbstractValidator<ListArchivadoresQuery>
{
    public ListArchivadoresQueryValidator()
    {
        RuleFor(x => x.Pagina)
            .GreaterThan(0)
            .WithMessage("La página debe ser mayor a 0.");

        RuleFor(x => x.TamanoPagina)
            .InclusiveBetween(1, 200)
            .WithMessage("El tamaño de página debe estar entre 1 y 200.");

        RuleFor(x => x.Anio)
            .InclusiveBetween(1900, 2100)
            .When(x => x.Anio.HasValue)
            .WithMessage("El año debe estar entre 1900 y 2100.");

        RuleFor(x => x.Mes)
            .InclusiveBetween(1, 12)
            .When(x => x.Mes.HasValue)
            .WithMessage("El mes debe estar entre 1 y 12.");
    }
}
