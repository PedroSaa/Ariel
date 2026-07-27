using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.DocDigital.Commands.RefreshTracking;

/// <summary>
/// Force-refreshes the tracking status from the DocDigital API.
/// Can target a single document or bulk-refresh all non-Archivado documents.
/// </summary>
public record RefreshTrackingCommand(
    Guid? DocumentoId = null
) : IRequest<RefreshTrackingResult>;

/// <summary>
/// Result of a tracking refresh — number of documents whose estado was updated
/// and failures isolated during bulk refresh.
/// </summary>
public record RefreshTrackingResult(
    int DocumentosActualizados,
    int Fallidos = 0,
    IReadOnlyList<string>? Errores = null);

public class RefreshTrackingValidator : AbstractValidator<RefreshTrackingCommand>
{
    public RefreshTrackingValidator()
    {
        RuleFor(x => x.DocumentoId)
            .NotEmpty()
            .When(x => x.DocumentoId.HasValue)
            .WithMessage("El DocumentoId no puede estar vacío.");
    }
}

public class RefreshTrackingHandler : IRequestHandler<RefreshTrackingCommand, RefreshTrackingResult>
{
    private readonly IDocDigitalService _docDigital;
    private readonly IDocDigitalDocumentoRepository _ddRepo;

    public RefreshTrackingHandler(
        IDocDigitalService docDigital,
        IDocDigitalDocumentoRepository ddRepo)
    {
        _docDigital = docDigital;
        _ddRepo = ddRepo;
    }

    public async Task<RefreshTrackingResult> Handle(
        RefreshTrackingCommand cmd,
        CancellationToken ct)
    {
        if (cmd.DocumentoId.HasValue)
        {
            // Single-document refresh
            var dd = await _ddRepo.GetByDocumentoIdAsync(cmd.DocumentoId.Value, ct);
            if (dd is null)
                return new RefreshTrackingResult(0);

            var updated = await RefreshSingleAsync(dd, ct);
            return new RefreshTrackingResult(updated ? 1 : 0);
        }

        // Bulk refresh — all non-Archivado documents
        var pendientes = await _ddRepo.GetPendientesEnviadosAsync(ct);
        var count = 0;
        var errores = new List<string>();

        foreach (var dd in pendientes)
        {
            try
            {
                if (await RefreshSingleAsync(dd, ct))
                    count++;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                errores.Add($"{dd.DocDigitalId}: {ex.Message}");
            }
        }

        return new RefreshTrackingResult(count, errores.Count, errores);
    }

    private async Task<bool> RefreshSingleAsync(
        DocDigitalDocumento dd,
        CancellationToken ct)
    {
        var nuevoEstado = await _docDigital.ObtenerEstadoAsync(dd.DocDigitalId, ct);

        // If DocDigital doesn't know this document yet, skip
        if (nuevoEstado is null)
            return false;

        // Only update if state has meaningfully advanced
        if (dd.Estado == nuevoEstado.Value)
            return false;

        dd.ActualizarEstado(nuevoEstado.Value);
        await _ddRepo.UpdateAsync(dd, ct);
        return true;
    }
}
