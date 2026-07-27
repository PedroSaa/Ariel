using DocFlow.Application.DocDigital.DTOs;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.DocDigital.Commands.EnviarDocDigital;

/// <summary>
/// Sends a signed document to the DocDigital platform.
/// Verifies the document has a firma (422 if missing), checks it hasn't already been sent (409),
/// uploads to DocDigital, and transitions the tracking state to Entregado.
/// </summary>
public record EnviarDocDigitalCommand(Guid DocumentoId) : IRequest<DocDigitalDocumentoDto>;

public class EnviarDocDigitalValidator : AbstractValidator<EnviarDocDigitalCommand>
{
    public EnviarDocDigitalValidator()
    {
        RuleFor(x => x.DocumentoId).NotEmpty()
            .WithMessage("El DocumentoId es obligatorio.");
    }
}

public class EnviarDocDigitalHandler : IRequestHandler<EnviarDocDigitalCommand, DocDigitalDocumentoDto>
{
    private readonly IDocDigitalService _docDigital;
    private readonly IDocDigitalDocumentoRepository _ddRepo;
    private readonly IBandejaRepository _bandejaRepo;

    public EnviarDocDigitalHandler(
        IDocDigitalService docDigital,
        IDocDigitalDocumentoRepository ddRepo,
        IBandejaRepository bandejaRepo)
    {
        _docDigital = docDigital;
        _ddRepo = ddRepo;
        _bandejaRepo = bandejaRepo;
    }

    public async Task<DocDigitalDocumentoDto> Handle(
        EnviarDocDigitalCommand cmd,
        CancellationToken ct)
    {
        // Verify document exists
        var documento = await _bandejaRepo.GetByIdAsync(cmd.DocumentoId, ct)
            ?? throw new KeyNotFoundException($"Documento {cmd.DocumentoId} no encontrado.");

        // Verify firma exists (422 if missing)
        if (!documento.TieneFirma)
            throw new InvalidOperationException("El documento requiere firma antes de ser enviado a DocDigital.");

        // Get tracking entity
        var dd = await _ddRepo.GetByDocumentoIdAsync(cmd.DocumentoId, ct)
            ?? throw new KeyNotFoundException($"DocDigitalDocumento no encontrado para documento {cmd.DocumentoId}.");

        // Check not already sent (409)
        if (dd.Estado != EstadoSeguimiento.Pendiente)
            throw new InvalidOperationException(
                $"El documento ya fue enviado a DocDigital (estado actual: {dd.Estado}).");

        // Upload to DocDigital — stub ignores PDF bytes, real impl needs signed PDF content
        await _docDigital.EnviarAsync(cmd.DocumentoId, Array.Empty<byte>(), ct);

        // Transition tracking state
        dd.ActualizarEstado(EstadoSeguimiento.Entregado);
        await _ddRepo.UpdateAsync(dd, ct);

        return MapToDto(dd);
    }

    private static DocDigitalDocumentoDto MapToDto(DocDigitalDocumento dd) => new(
        dd.Id,
        dd.DocumentoId,
        dd.DocDigitalId,
        dd.Cite,
        dd.Estado.ToString(),
        dd.FechaUltimaActualizacion);
}
