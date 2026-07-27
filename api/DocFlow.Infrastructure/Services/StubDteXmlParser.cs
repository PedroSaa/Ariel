using DocFlow.Domain.Interfaces;

namespace DocFlow.Infrastructure.Services;

public class StubDteXmlParser : IDteXmlParser
{
    public Task<ParsedFacturaDraft?> ParseAsync(string xml, CancellationToken cancellationToken = default)
        => Task.FromResult<ParsedFacturaDraft?>(null);
}
