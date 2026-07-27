using DocFlow.Domain.Enums;

namespace DocFlow.Domain.Interfaces;

public interface IPlantillaResolver
{
    string? Resolve(TipoFormato formato);
}
