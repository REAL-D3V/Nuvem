namespace BunnyCloud.Application;

public enum ServerOperationType
{
    Start,
    Stop,
    Suspend
}

public sealed record ServerOperation(Guid ServerId, ServerOperationType Type, DateTimeOffset EnqueuedAt);
