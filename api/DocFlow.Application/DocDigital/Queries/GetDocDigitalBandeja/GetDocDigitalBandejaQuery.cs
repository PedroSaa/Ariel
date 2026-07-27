using System.Net.Http;
using DocFlow.Application.DocDigital.DTOs;
using DocFlow.Domain.Interfaces;
using MediatR;

namespace DocFlow.Application.DocDigital.Queries.GetDocDigitalBandeja;

/// <summary>
/// Retrieves the current DocDigital inbox from the external API.
/// </summary>
public record GetDocDigitalBandejaQuery : IRequest<IReadOnlyList<DocDigitalBandejaItemDto>>;

public class GetDocDigitalBandejaHandler : IRequestHandler<GetDocDigitalBandejaQuery, IReadOnlyList<DocDigitalBandejaItemDto>>
{
    private readonly IDocDigitalService _docDigital;

    public GetDocDigitalBandejaHandler(IDocDigitalService docDigital) => _docDigital = docDigital;

    public async Task<IReadOnlyList<DocDigitalBandejaItemDto>> Handle(
        GetDocDigitalBandejaQuery query,
        CancellationToken ct)
    {
        IReadOnlyList<DocDigitalBandejaItem> bandeja;
        try
        {
            bandeja = await _docDigital.ObtenerBandejaAsync(ct);
        }
        catch (TimeoutException ex)
        {
            throw new TimeoutException("DocDigital API timeout", ex);
        }
        catch (TaskCanceledException ex) when (!ct.IsCancellationRequested)
        {
            throw new TimeoutException("DocDigital API timeout", ex);
        }
        catch (UnauthorizedAccessException ex)
        {
            throw new InvalidOperationException("DocDigital authentication failed", ex);
        }
        catch (HttpRequestException ex) when (IsAuthFailure(ex))
        {
            throw new InvalidOperationException("DocDigital authentication failed", ex);
        }

        return bandeja.Select(item => new DocDigitalBandejaItemDto(
                item.DocDigitalId,
                item.Cite,
                item.Remitente,
                item.FechaRecepcion.ToString("yyyy-MM-dd")))
            .ToList();
    }

    private static bool IsAuthFailure(Exception ex)
    {
        return ex.Message.Contains("401", StringComparison.OrdinalIgnoreCase)
            || ex.Message.Contains("unauthoriz", StringComparison.OrdinalIgnoreCase)
            || ex.Message.Contains("forbidden", StringComparison.OrdinalIgnoreCase)
            || ex.Message.Contains("auth", StringComparison.OrdinalIgnoreCase)
            || (ex.InnerException is not null && IsAuthFailure(ex.InnerException));
    }
}
