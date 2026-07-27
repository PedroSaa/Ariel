using DocFlow.Application.Documentos.Interfaces;
using DocFlow.Application.Reportes.Interfaces;

namespace DocFlow.Infrastructure.Services;

public class PdfReportGenerator : IReportGenerator
{
    private readonly IPdfExportService _pdfService;

    public PdfReportGenerator(IPdfExportService pdfService) => _pdfService = pdfService;

    public Task<byte[]> GenerateAsync(
        IReadOnlyList<Dictionary<string, object>> rows,
        ReportExportMetadata meta)
    {
        return Task.FromResult(_pdfService.Export(rows, meta));
    }
}
