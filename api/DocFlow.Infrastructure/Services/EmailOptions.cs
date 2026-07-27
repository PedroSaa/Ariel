namespace DocFlow.Infrastructure.Services;

public sealed class EmailOptions
{
    public bool StubMode { get; set; } = true;
    public PollingOptions Polling { get; set; } = new();
    public List<StubInboxItemOptions> StubInbox { get; set; } = [];
}

public sealed class PollingOptions
{
    public bool Enabled { get; set; } = false;
    public int IntervalMinutes { get; set; } = 15;
    public int MaxRetries { get; set; } = 3;
}

public sealed class StubInboxItemOptions
{
    public string MessageId { get; set; } = string.Empty;
    public string From { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string BodyPreview { get; set; } = string.Empty;
    public DateTime? ReceivedAt { get; set; }
    public bool HasAttachments { get; set; }
}
