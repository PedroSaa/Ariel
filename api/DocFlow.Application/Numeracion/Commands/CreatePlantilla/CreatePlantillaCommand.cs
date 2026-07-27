using DocFlow.Application.Numeracion.DTOs;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Numeracion.Commands.CreatePlantilla;

public record CreatePlantillaCommand(
    int Id,
    string Descripcion,
    string Patron
) : IRequest<PlantillaNumeracionDto>;

public class CreatePlantillaHandler : IRequestHandler<CreatePlantillaCommand, PlantillaNumeracionDto>
{
    private readonly IPlantillaService _service;

    public CreatePlantillaHandler(IPlantillaService service) => _service = service;

    public async Task<PlantillaNumeracionDto> Handle(CreatePlantillaCommand cmd, CancellationToken ct)
    {
        var plantilla = await _service.CrearAsync(cmd.Id, cmd.Descripcion, cmd.Patron, ct);
        return new PlantillaNumeracionDto(plantilla.Id, plantilla.Descripcion, plantilla.Patron, plantilla.Activo);
    }
}

public class CreatePlantillaValidator : AbstractValidator<CreatePlantillaCommand>
{
    public CreatePlantillaValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("El Id debe ser mayor a 0.");
        RuleFor(x => x.Descripcion).NotEmpty().WithMessage("La descripción es obligatoria.")
            .MaximumLength(255);
        RuleFor(x => x.Patron).NotEmpty().WithMessage("El patrón es obligatorio.")
            .MaximumLength(200);
    }
}
