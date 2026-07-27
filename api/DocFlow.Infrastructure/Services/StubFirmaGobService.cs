using DocFlow.Application.Integraciones;
using Microsoft.Extensions.Configuration;

namespace DocFlow.Infrastructure.Services;

/// <summary>
/// Stub implementation of IFirmaGobService for development.
/// Set FirmaGob:StubRejectFirma=true in configuration to simulate rejections.
/// </summary>
public class StubFirmaGobService : IFirmaGobService
{
    private readonly bool _rejectFirma;

    public StubFirmaGobService(IConfiguration configuration)
    {
        _rejectFirma = configuration.GetValue<bool>("FirmaGob:StubRejectFirma");
    }

    public Task<FirmaGobTicketResult> SolicitarTicket(
        Guid documentoId,
        Guid solicitadoPor,
        CancellationToken ct = default)
    {
        var externalId = $"FGOB-{Guid.NewGuid()}";
        return Task.FromResult(new FirmaGobTicketResult(externalId, true, null));
    }

    public Task<FirmaGobEstadoResult> ConsultarEstado(
        string externalTicketId,
        CancellationToken ct = default)
        => Task.FromResult(new FirmaGobEstadoResult("Pendiente", true));

    public Task<FirmaGobValidacionResult> ValidarFirma(
        string externalTicketId,
        CancellationToken ct = default)
    {
        if (_rejectFirma)
            return Task.FromResult(new FirmaGobValidacionResult(false, true, "Rechazado por stub"));

        return Task.FromResult(new FirmaGobValidacionResult(true, true, null));
    }
}
