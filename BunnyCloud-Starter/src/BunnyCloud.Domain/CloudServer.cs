namespace BunnyCloud.Domain;

public sealed class CloudServer
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Name { get; private set; }
    public ServerVisibility Visibility { get; private set; }
    public ServerState State { get; private set; } = ServerState.Offline;
    public int MaxPlayers { get; private set; }
    public int IdleTimeoutSeconds { get; private set; }
    public int ConnectedPlayers { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; private set; } = DateTimeOffset.UtcNow;

    public CloudServer(
        string name,
        ServerVisibility visibility,
        int maxPlayers,
        int idleTimeoutSeconds)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Server name is required.", nameof(name));
        if (maxPlayers is < 1 or > 100)
            throw new ArgumentOutOfRangeException(nameof(maxPlayers), "Max players must be between 1 and 100.");
        if (idleTimeoutSeconds is < 60 or > 86400)
            throw new ArgumentOutOfRangeException(nameof(idleTimeoutSeconds), "Idle timeout must be between 60 and 86400 seconds.");

        Name = name.Trim();
        Visibility = visibility;
        MaxPlayers = maxPlayers;
        IdleTimeoutSeconds = idleTimeoutSeconds;
    }

    public void SetState(ServerState state)
    {
        State = state;
        Touch();
    }

    public void SetConnectedPlayers(int count)
    {
        if (count < 0 || count > MaxPlayers)
            throw new ArgumentOutOfRangeException(nameof(count));
        ConnectedPlayers = count;
        Touch();
    }

    private void Touch() => UpdatedAt = DateTimeOffset.UtcNow;
}
