using System.Collections.Concurrent;
using BunnyCloud.Application;
using BunnyCloud.Domain;

namespace BunnyCloud.Infrastructure;

public sealed class InMemoryServerRepository : IServerRepository
{
    private readonly ConcurrentDictionary<Guid, CloudServer> _servers = new();

    public Task<IReadOnlyCollection<CloudServer>> GetAllAsync(CancellationToken cancellationToken)
    {
        IReadOnlyCollection<CloudServer> result = _servers.Values
            .OrderByDescending(server => server.CreatedAt).ToArray();
        return Task.FromResult(result);
    }

    public Task<CloudServer?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        _servers.TryGetValue(id, out var server);
        return Task.FromResult(server);
    }

    public Task AddAsync(CloudServer server, CancellationToken cancellationToken)
    {
        if (!_servers.TryAdd(server.Id, server))
            throw new InvalidOperationException("A server with this ID already exists.");
        return Task.CompletedTask;
    }

    public Task UpdateAsync(CloudServer server, CancellationToken cancellationToken)
    {
        _servers[server.Id] = server;
        return Task.CompletedTask;
    }
}
