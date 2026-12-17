namespace BunnyCloud.Domain;

public enum ServerState
{
    Offline,
    Starting,
    Online,
    Stopping,
    Suspending,
    Suspended,
    Error
}
