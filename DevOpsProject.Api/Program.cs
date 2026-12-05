using System.Collections.Concurrent;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks();

var app = builder.Build();

var appEnv = Environment.GetEnvironmentVariable("APP_ENV") ?? "Development";
var items = new ConcurrentDictionary<int, Item>();
var nextId = 0;

app.MapGet("/", () => Results.Ok(new { message = "API de Itens no ar", environment = appEnv }));

app.MapGet("/info", () => Results.Ok(new { environment = appEnv }));

app.MapGet("/items", (ILogger<Program> logger) =>
{
    logger.LogInformation("Listando {Count} itens", items.Count);
    return Results.Ok(items.Values.OrderBy(i => i.Id));
});

app.MapGet("/items/{id:int}", (int id, ILogger<Program> logger) =>
{
    if (!items.TryGetValue(id, out var item))
    {
        logger.LogWarning("Item {Id} não encontrado", id);
        return Results.NotFound(new { error = $"Item {id} não encontrado" });
    }
    return Results.Ok(item);
});

app.MapPost("/items", (CreateItemRequest request, ILogger<Program> logger) =>
{
    if (string.IsNullOrWhiteSpace(request.Name))
    {
        logger.LogWarning("Tentativa de criar item sem nome");
        return Results.BadRequest(new { error = "O nome é obrigatório" });
    }

    var id = Interlocked.Increment(ref nextId);
    var item = new Item(id, request.Name.Trim());
    items[id] = item;
    logger.LogInformation("Item {Id} criado", item.Id);
    return Results.Created($"/items/{id}", item);
});

app.MapDelete("/items/{id:int}", (int id, ILogger<Program> logger) =>
{
    if (!items.TryRemove(id, out _))
    {
        logger.LogWarning("Item {Id} não encontrado", id);
        return Results.NotFound(new { error = $"Item {id} não encontrado" });
    }
    logger.LogInformation("Item {Id} removido", id);
    return Results.NoContent();
});

app.MapHealthChecks("/health");

app.Run();

public record Item(int Id, string Name);
public record CreateItemRequest(string? Name);

public partial class Program { }