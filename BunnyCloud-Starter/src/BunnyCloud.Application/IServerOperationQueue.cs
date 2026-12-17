namespace BunnyCloud.Application;

public interface IServerOperationQueue
{
    ValueTask EnqueueAsync(ServerOperation operation, CancellationToken cancellationToken);
    IAsyncEnumerable<ServerOperation> ReadAllAsync(CancellationToken cancellationToken);
}
