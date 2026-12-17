using BunnyCloud.Domain;

namespace BunnyCloud.Application;

public interface IServerRepository
{
    Task<IReadOnlyCollection<CloudServer>> GetAllAsync(CancellationToken cancellationToken);
    Task<CloudServer?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task AddAsync(CloudServer server, CancellationToken cancellationToken);
    Task UpdateAsync(CloudServer server, CancellationToken cancellationToken);
}
