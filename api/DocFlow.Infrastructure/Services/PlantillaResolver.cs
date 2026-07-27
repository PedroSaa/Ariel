using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using Microsoft.Extensions.Configuration;

namespace DocFlow.Infrastructure.Services;

public class PlantillaResolver : IPlantillaResolver
{
    private readonly string _basePath;

    public PlantillaResolver(IConfiguration configuration)
    {
        _basePath = configuration.GetValue<string>("TemplateBasePath")
                    ?? Path.Combine(AppContext.BaseDirectory, "Plantillas");
    }

    public string? Resolve(TipoFormato formato)
    {
        var fileName = $"{formato}.docx";
        var fullPath = Path.Combine(_basePath, fileName);

        return File.Exists(fullPath) ? fullPath : null;
    }
}
