using System.Threading.Channels;
using BunnyCloud.Application;

namespace BunnyCloud.Infrastructure;

public sealed class InMemoryServerOperationQueue : IServerOperationQueue
{
    private readonly Channel<ServerOperation> _channel =
        Channel.CreateUnbounded<ServerOperation>(new UnboundedChannelOptions
        {
            SingleReader = true,
            SingleWriter = false
        });

    public ValueTask EnqueueAsync(ServerOperation operation, CancellationToken cancellationToken) =>
        _channel.Writer.WriteAsync(operation, cancellationToken);

    public IAsyncEnumerable<ServerOperation> ReadAllAsync(CancellationToken cancellationToken) =>
        _channel.Reader.ReadAllAsync(cancellationToken);
}
