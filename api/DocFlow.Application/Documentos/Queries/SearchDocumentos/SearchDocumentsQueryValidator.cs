using FluentValidation;

namespace DocFlow.Application.Documentos.Queries.SearchDocumentos;

public class SearchDocumentsQueryValidator : AbstractValidator<SearchDocumentsQuery>
{
    private static readonly HashSet<string> ColumnasValidas = new(StringComparer.OrdinalIgnoreCase)
    {
        "fecha", "correlativo", "numero", "remitente",
        "destinatario", "estado", "formato", "materia"
    };

    private static readonly HashSet<string> DireccionesValidas = new(StringComparer.OrdinalIgnoreCase)
    {
        "asc", "desc"
    };

    public SearchDocumentsQueryValidator()
    {
        RuleFor(x => x.Pagina).GreaterThan(0).WithMessage("La página debe ser mayor a 0.");
        RuleFor(x => x.TamanoPagina)
            .InclusiveBetween(1, 200)
            .WithMessage("El tamaño de página debe estar entre 1 y 200.");
        RuleFor(x => x.FechaDesde)
            .LessThanOrEqualTo(x => x.FechaHasta)
            .When(x => x.FechaDesde.HasValue && x.FechaHasta.HasValue)
            .WithMessage("La fecha desde no puede ser mayor a la fecha hasta.");
        RuleFor(x => x.SortColumn)
            .Must(c => c is null || ColumnasValidas.Contains(c))
            .WithMessage($"Columna de orden no válida. Permitidas: {string.Join(", ", ColumnasValidas)}");
        RuleFor(x => x.SortDirection)
            .Must(d => d is null || DireccionesValidas.Contains(d))
            .WithMessage("Dirección de orden no válida. Permitidas: asc, desc");
    }
}
