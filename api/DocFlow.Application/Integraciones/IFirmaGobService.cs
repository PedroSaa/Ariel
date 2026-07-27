namespace DocFlow.Application.Integraciones;

public record FirmaGobTicketResult(string ExternalTicketId, bool Success, string? Error);
public record FirmaGobEstadoResult(string Estado, bool Success);
public record FirmaGobValidacionResult(bool Firmado, bool Success, string? Error);

public interface IFirmaGobService
{
    Task<FirmaGobTicketResult> SolicitarTicket(
        Guid documentoId,
        Guid solicitadoPor,
        CancellationToken ct = default);

    Task<FirmaGobEstadoResult> ConsultarEstado(
        string externalTicketId,
        CancellationToken ct = default);

    Task<FirmaGobValidacionResult> ValidarFirma(
        string externalTicketId,
        CancellationToken ct = default);
}
