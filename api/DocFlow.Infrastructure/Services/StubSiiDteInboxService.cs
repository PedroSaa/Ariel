using DocFlow.Domain.Interfaces;

namespace DocFlow.Infrastructure.Services;

public class StubSiiDteInboxService : ISiiDteInboxService
{
    public Task<IReadOnlyList<SiiDteEnvelope>> PullAsync(CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<SiiDteEnvelope>>([]);
}
