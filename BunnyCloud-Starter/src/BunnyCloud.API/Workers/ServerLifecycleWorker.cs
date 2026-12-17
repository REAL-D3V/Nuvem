using BunnyCloud.Application;
using BunnyCloud.Domain;

namespace BunnyCloud.API.Workers;

/// <summary>
/// Worker temporário hospedado junto à API para facilitar a primeira prova de conceito.
/// Posteriormente será extraído para BunnyCloud.Worker com uma fila durável compartilhada.
/// </summary>
public sealed class ServerLifecycleWorker : BackgroundService
{
    private readonly IServerOperationQueue _queue;
    private readonly IServerRepository _repository;
    private readonly ILogger<ServerLifecycleWorker> _logger;

    public ServerLifecycleWorker(
        IServerOperationQueue queue,
        IServerRepository repository,
        ILogger<ServerLifecycleWorker> logger)
    {
        _queue = queue;
        _repository = repository;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var operation in _queue.ReadAllAsync(stoppingToken))
        {
            try
            {
                var server = await _repository.GetByIdAsync(operation.ServerId, stoppingToken);
                if (server is null)
                {
                    _logger.LogWarning("Queued operation references missing server {ServerId}", operation.ServerId);
                    continue;
                }

                // Simula o tempo de provisionamento. Nenhum processo Terraria é iniciado nesta versão.
                await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);

                var targetState = operation.Type switch
                {
                    ServerOperationType.Start => ServerState.Online,
                    ServerOperationType.Stop => ServerState.Offline,
                    ServerOperationType.Suspend => ServerState.Suspended,
                    _ => ServerState.Error
                };

                server.SetState(targetState);
                await _repository.UpdateAsync(server, stoppingToken);

                _logger.LogInformation(
                    "Server {ServerId} operation {Operation} completed with state {State}",
                    server.Id, operation.Type, targetState);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to process server operation {Operation}", operation);
            }
        }
    }
}
