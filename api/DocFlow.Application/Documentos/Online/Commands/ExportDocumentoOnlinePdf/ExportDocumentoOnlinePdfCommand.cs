using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Documentos.Online.Commands.ExportDocumentoOnlinePdf;

public record ExportDocumentoOnlinePdfCommand(
    Guid DocumentoId,
    Guid DocumentoOnlineId) : IRequest<(byte[] FileBytes, string FileName)>;

public class ExportDocumentoOnlinePdfValidator : AbstractValidator<ExportDocumentoOnlinePdfCommand>
{
    public ExportDocumentoOnlinePdfValidator()
    {
        RuleFor(x => x.DocumentoId).NotEmpty().WithMessage("El DocumentoId es obligatorio.");
        RuleFor(x => x.DocumentoOnlineId).NotEmpty().WithMessage("El DocumentoOnlineId es obligatorio.");
    }
}

public class ExportDocumentoOnlinePdfHandler
    : IRequestHandler<ExportDocumentoOnlinePdfCommand, (byte[] FileBytes, string FileName)>
{
    private readonly IDocumentoOnlineRepository _repo;
    private readonly IOnlyOfficeDocumentService _conversionService;

    public ExportDocumentoOnlinePdfHandler(
        IDocumentoOnlineRepository repo,
        IOnlyOfficeDocumentService conversionService)
    {
        _repo = repo;
        _conversionService = conversionService;
    }

    public async Task<(byte[] FileBytes, string FileName)> Handle(
        ExportDocumentoOnlinePdfCommand cmd, CancellationToken ct)
    {
        // 1. Cargar DocumentoOnline con versiones
        var documentoOnline = await _repo.GetByIdAsync(cmd.DocumentoOnlineId, ct)
            ?? throw new KeyNotFoundException($"DocumentoOnline {cmd.DocumentoOnlineId} no encontrado.");

        if (documentoOnline.DocumentoId != cmd.DocumentoId)
            throw new InvalidOperationException(
                $"El DocumentoOnline {cmd.DocumentoOnlineId} no pertenece al Documento {cmd.DocumentoId}.");

        if (documentoOnline.VersionActual == 0)
            throw new InvalidOperationException(
                "No hay contenido para exportar. El documento online no tiene versiones guardadas.");

        // 2. Obtener la ruta del .docx actual (última versión)
        var versionActual = documentoOnline.Versiones
            .FirstOrDefault(v => v.VersionNumero == documentoOnline.VersionActual);

        if (versionActual is null || !File.Exists(versionActual.ContenidoRuta))
            throw new InvalidOperationException(
                "El archivo .docx de la versión actual no se encuentra en el disco.");

        // 3. Leer el .docx y convertir a PDF via servicio
        var docxBytes = await File.ReadAllBytesAsync(versionActual.ContenidoRuta, ct);
        var pdfBytes = await _conversionService.ConvertToPdfAsync(docxBytes, ct);

        var fileName = $"documento_{cmd.DocumentoId}_export.pdf";

        return (pdfBytes, fileName);
    }
}
