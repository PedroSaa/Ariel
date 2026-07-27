using DocFlow.Application.Numeracion.DTOs;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Numeracion.Commands.UpdatePlantilla;

public record UpdatePlantillaCommand(
    int Id,
    string Descripcion,
    string Patron
) : IRequest<PlantillaNumeracionDto>;

public class UpdatePlantillaHandler : IRequestHandler<UpdatePlantillaCommand, PlantillaNumeracionDto>
{
    private readonly IPlantillaService _service;

    public UpdatePlantillaHandler(IPlantillaService service) => _service = service;

    public async Task<PlantillaNumeracionDto> Handle(UpdatePlantillaCommand cmd, CancellationToken ct)
    {
        var plantilla = await _service.ActualizarAsync(cmd.Id, cmd.Descripcion, cmd.Patron, ct);
        return new PlantillaNumeracionDto(plantilla.Id, plantilla.Descripcion, plantilla.Patron, plantilla.Activo);
    }
}

public class UpdatePlantillaValidator : AbstractValidator<UpdatePlantillaCommand>
{
    public UpdatePlantillaValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("El Id debe ser mayor a 0.");
        RuleFor(x => x.Descripcion).NotEmpty().WithMessage("La descripción es obligatoria.")
            .MaximumLength(255);
        RuleFor(x => x.Patron).NotEmpty().WithMessage("El patrón es obligatorio.")
            .MaximumLength(200);
    }
}
