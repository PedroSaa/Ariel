using FluentValidation;

namespace DocFlow.Application.Expedientes.Queries.GetExpedienteBitacora;

public class GetExpedienteBitacoraQueryValidator : AbstractValidator<GetExpedienteBitacoraQuery>
{
    public GetExpedienteBitacoraQueryValidator()
    {
        RuleFor(x => x.ExpedienteId).NotEmpty();
        RuleFor(x => x.Pagina).GreaterThan(0);
        RuleFor(x => x.TamanoPagina).InclusiveBetween(1, 200);
    }
}
