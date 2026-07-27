using DocFlow.Domain.Interfaces;
using MediatR;

namespace DocFlow.Application.Numeracion.Commands.TogglePlantilla;

public record TogglePlantillaCommand(int Id) : IRequest;

public class TogglePlantillaHandler : IRequestHandler<TogglePlantillaCommand>
{
    private readonly IPlantillaService _service;

    public TogglePlantillaHandler(IPlantillaService service) => _service = service;

    public async Task Handle(TogglePlantillaCommand cmd, CancellationToken ct)
    {
        await _service.ToggleActivoAsync(cmd.Id, ct);
    }
}
