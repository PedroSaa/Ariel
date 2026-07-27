namespace DocFlow.Domain.Interfaces;

public interface ISiiDteInboxService
{
    Task<IReadOnlyList<SiiDteEnvelope>> PullAsync(CancellationToken cancellationToken = default);
}

public class SiiDteEnvelope
{
    public string XmlContent { get; init; } = string.Empty;
    public DateTime ReceivedAt { get; init; }
}
