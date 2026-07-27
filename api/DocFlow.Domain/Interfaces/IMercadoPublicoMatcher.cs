using DocFlow.Domain.Entities;

namespace DocFlow.Domain.Interfaces;

public interface IMercadoPublicoMatcher
{
    Task<MercadoPublicoMatchResult?> MatchOcAsync(Factura factura, CancellationToken cancellationToken = default);
}

public class MercadoPublicoMatchResult
{
    public string OcNumber { get; init; } = string.Empty;
    public bool IsMatch { get; init; }
}
