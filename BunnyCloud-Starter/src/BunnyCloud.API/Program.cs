using BunnyCloud.API.Workers;
using BunnyCloud.Application;
using BunnyCloud.Domain;
using BunnyCloud.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IServerRepository, InMemoryServerRepository>();
builder.Services.AddSingleton<IServerOperationQueue, InMemoryServerOperationQueue>();
builder.Services.AddSingleton<ServerService>();
builder.Services.AddHostedService<ServerLifecycleWorker>();

var app = builder.Build();

app.MapGet("/", () => Results.Ok(new
{
    service = "BunnyCloud API",
    stage = "starter-prototype",
    note = "Control Plane prototype; not a Terraria dedicated server."
}));

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.MapGet("/api/servers", async (ServerService service, CancellationToken ct) =>
    Results.Ok(await service.GetAllAsync(ct)));

app.MapPost("/api/servers", async (CreateServerRequest request, ServerService service, CancellationToken ct) =>
{
    try
    {
        if (!Enum.TryParse<ServerVisibility>(request.Visibility, true, out var visibility))
            return Results.BadRequest(new { error = "visibility must be 'public' or 'private'." });

        var server = await service.CreateAsync(
            request.Name, visibility, request.MaxPlayers, request.IdleTimeoutSeconds, ct);

        return Results.Created($"/api/servers/{server.Id}", server);
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.MapGet("/api/servers/{id:guid}", async (Guid id, ServerService service, CancellationToken ct) =>
{
    try { return Results.Ok(await service.GetAsync(id, ct)); }
    catch (KeyNotFoundException ex) { return Results.NotFound(new { error = ex.Message }); }
});

app.MapPost("/api/servers/{id:guid}/start", async (Guid id, ServerService service, CancellationToken ct) =>
    await ExecuteOperation(() => service.StartAsync(id, ct)));

app.MapPost("/api/servers/{id:guid}/stop", async (Guid id, ServerService service, CancellationToken ct) =>
    await ExecuteOperation(() => service.StopAsync(id, ct)));

app.MapPost("/api/servers/{id:guid}/suspend", async (Guid id, ServerService service, CancellationToken ct) =>
    await ExecuteOperation(() => service.SuspendAsync(id, ct)));

app.Run();

static async Task<IResult> ExecuteOperation(Func<Task<CloudServer>> operation)
{
    try { return Results.Accepted(value: await operation()); }
    catch (KeyNotFoundException ex) { return Results.NotFound(new { error = ex.Message }); }
    catch (InvalidOperationException ex) { return Results.Conflict(new { error = ex.Message }); }
}

public sealed record CreateServerRequest(
    string Name,
    string Visibility,
    int MaxPlayers = 8,
    int IdleTimeoutSeconds = 600);
