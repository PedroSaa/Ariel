using DocFlow.Application.DocDigital.DTOs;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.DocDigital.Commands.RegistrarDocDigital;

/// <summary>
/// Registers a DocDigital document into DocFlow.
/// Creates a Documento (Formato=REC, estado=Pendiente) and a DocDigitalDocumento tracking entity.
/// Rejects duplicates by DocDigitalId (throws InvalidOperationException → mapped to 409 by controller).
/// </summary>
public record RegistrarDocDigitalCommand(
    string DocDigitalId,
    string Cite,
    string Remitente,
    string Materia,
    Guid CreadoPor
) : IRequest<DocDigitalDocumentoDto>;

public class RegistrarDocDigitalValidator : AbstractValidator<RegistrarDocDigitalCommand>
{
    public RegistrarDocDigitalValidator()
    {
        RuleFor(x => x.DocDigitalId).NotEmpty()
            .WithMessage("El DocDigitalId es obligatorio.");
        RuleFor(x => x.Cite).NotEmpty()
            .WithMessage("El Cite es obligatorio.");
        RuleFor(x => x.Remitente).NotEmpty()
            .WithMessage("El remitente es obligatorio.");
        RuleFor(x => x.Materia).NotEmpty()
            .WithMessage("La materia es obligatoria.");
        RuleFor(x => x.CreadoPor).NotEmpty()
            .WithMessage("El usuario creador es obligatorio.");
    }
}

public class RegistrarDocDigitalHandler : IRequestHandler<RegistrarDocDigitalCommand, DocDigitalDocumentoDto>
{
    private readonly IDocDigitalDocumentoRepository _ddRepo;
    private readonly IBandejaRepository _bandejaRepo;

    public RegistrarDocDigitalHandler(
        IDocDigitalDocumentoRepository ddRepo,
        IBandejaRepository bandejaRepo)
    {
        _ddRepo = ddRepo;
        _bandejaRepo = bandejaRepo;
    }

    public async Task<DocDigitalDocumentoDto> Handle(
        RegistrarDocDigitalCommand cmd,
        CancellationToken ct)
    {
        // Duplicate check by external DocDigital identifier
        var existing = await _ddRepo.GetByDocDigitalIdAsync(cmd.DocDigitalId, ct);
        if (existing is not null)
            throw new InvalidOperationException($"El documento con DocDigitalId '{cmd.DocDigitalId}' ya fue registrado.");

        // Create the Documento entity (REC = received form)
        var documentoId = Guid.NewGuid();
        var correlativo = await _bandejaRepo.GetNextCorrelativoAsync(ct);

        var documento = Documento.Crear(
            documentoId,
            correlativo,
            numero: cmd.DocDigitalId,
            fechaDocumento: DateOnly.FromDateTime(DateTime.UtcNow),
            formato: TipoFormato.REC,
            remitente: cmd.Remitente,
            materia: cmd.Materia,
            creadoPor: cmd.CreadoPor,
            esExterno: true);

        await _bandejaRepo.SaveAsync(documento, ct);

        // Create tracking entity
        var dd = DocDigitalDocumento.Crear(
            Guid.NewGuid(),
            documentoId,
            cmd.DocDigitalId,
            cmd.Cite);

        await _ddRepo.AddAsync(dd, ct);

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
