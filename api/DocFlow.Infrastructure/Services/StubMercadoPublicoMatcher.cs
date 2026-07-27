using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;

namespace DocFlow.Infrastructure.Services;

public class StubMercadoPublicoMatcher : IMercadoPublicoMatcher
{
    public Task<MercadoPublicoMatchResult?> MatchOcAsync(Factura factura, CancellationToken cancellationToken = default)
        => Task.FromResult<MercadoPublicoMatchResult?>(null);
}
