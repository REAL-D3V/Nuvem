using BunnyCloud.Domain;

namespace BunnyCloud.Application;

public sealed class ServerService
{
    private readonly IServerRepository _repository;
    private readonly IServerOperationQueue _queue;

    public ServerService(IServerRepository repository, IServerOperationQueue queue)
    {
        _repository = repository;
        _queue = queue;
    }

    public Task<IReadOnlyCollection<CloudServer>> GetAllAsync(CancellationToken ct) =>
        _repository.GetAllAsync(ct);

    public async Task<CloudServer> GetAsync(Guid id, CancellationToken ct) =>
        await _repository.GetByIdAsync(id, ct)
        ?? throw new KeyNotFoundException($"Server '{id}' was not found.");

    public async Task<CloudServer> CreateAsync(
        string name, ServerVisibility visibility, int maxPlayers, int idleTimeoutSeconds,
        CancellationToken ct)
    {
        var server = new CloudServer(name, visibility, maxPlayers, idleTimeoutSeconds);
        await _repository.AddAsync(server, ct);
        return server;
    }

    public async Task<CloudServer> StartAsync(Guid id, CancellationToken ct)
    {
        var server = await GetAsync(id, ct);
        if (server.State is not (ServerState.Offline or ServerState.Suspended))
            throw new InvalidOperationException($"Cannot start a server in state '{server.State}'.");

        server.SetState(ServerState.Starting);
        await _repository.UpdateAsync(server, ct);
        await _queue.EnqueueAsync(
            new ServerOperation(id, ServerOperationType.Start, DateTimeOffset.UtcNow), ct);
        return server;
    }

    public async Task<CloudServer> StopAsync(Guid id, CancellationToken ct)
    {
        var server = await GetAsync(id, ct);
        if (server.State is not (ServerState.Online or ServerState.Starting))
            throw new InvalidOperationException($"Cannot stop a server in state '{server.State}'.");

        server.SetState(ServerState.Stopping);
        await _repository.UpdateAsync(server, ct);
        await _queue.EnqueueAsync(
            new ServerOperation(id, ServerOperationType.Stop, DateTimeOffset.UtcNow), ct);
        return server;
    }

    public async Task<CloudServer> SuspendAsync(Guid id, CancellationToken ct)
    {
        var server = await GetAsync(id, ct);
        if (server.State != ServerState.Online)
            throw new InvalidOperationException("Only an online server can be suspended.");
        if (server.ConnectedPlayers > 0)
            throw new InvalidOperationException("A server with connected players cannot be suspended.");

        server.SetState(ServerState.Suspending);
        await _repository.UpdateAsync(server, ct);
        await _queue.EnqueueAsync(
            new ServerOperation(id, ServerOperationType.Suspend, DateTimeOffset.UtcNow), ct);
        return server;
    }
}
