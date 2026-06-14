namespace EventDrivenOrderManagement.Api.Messaging;

public sealed class OutboxOptions
{
    public int PollIntervalSeconds { get; set; } = 2;
    public int BatchSize { get; set; } = 20;
}
