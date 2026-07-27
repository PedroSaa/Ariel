using DocFlow.Application.Documentos.Interfaces;
using DocFlow.Application.Reportes.Interfaces;

namespace DocFlow.Infrastructure.Services;

public class ExcelReportGenerator : IReportGenerator
{
    private readonly IExcelExportService _excelService;

    public ExcelReportGenerator(IExcelExportService excelService) => _excelService = excelService;

    public Task<byte[]> GenerateAsync(
        IReadOnlyList<Dictionary<string, object>> rows,
        ReportExportMetadata meta)
    {
        return Task.FromResult(_excelService.Export(rows, meta));
    }
}
