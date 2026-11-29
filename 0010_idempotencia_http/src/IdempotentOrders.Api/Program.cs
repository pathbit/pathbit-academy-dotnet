using System.Text.RegularExpressions;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<OrderStore>();
var app = builder.Build();

app.MapPost("/orders", IResult (HttpContext context, OrderRequest input, OrderStore store) =>
{
    var keys = context.Request.Headers["Idempotency-Key"];
    if (keys.Count != 1 || keys[0] is not { } key || !Regex.IsMatch(key, @"\A[a-zA-Z0-9_-]{1,64}\z"))
    {
        return Results.BadRequest(new { error = "invalid_idempotency_key" });
    }

    if (string.IsNullOrWhiteSpace(input.Item) || input.Quantity is < 1 or > 10)
    {
        return Results.BadRequest(new { error = "invalid_order" });
    }

    var order = store.Create(key, input, out bool replayed);
    if (order is null)
    {
        return Results.Conflict(new { error = "key_used_with_different_order" });
    }

    if (replayed)
    {
        context.Response.Headers["Idempotency-Replayed"] = "true";
    }

    return Results.Created($"/orders/{order.Id}", order);
});

app.MapGet("/orders/{id:int}", IResult (int id, OrderStore store) =>
    store.Find(id) is { } order ? Results.Ok(order) : Results.NotFound());

app.Run();

public record OrderRequest(string? Item, int Quantity);
public record Order(int Id, string Item, int Quantity);

public sealed class OrderStore
{
    private readonly object gate = new();
    private readonly Dictionary<string, Order> orders = new(StringComparer.Ordinal);

    public Order? Create(string key, OrderRequest input, out bool replayed)
    {
        lock (gate)
        {
            replayed = orders.TryGetValue(key, out var current);
            if (current is not null)
            {
                return current.Item == input.Item && current.Quantity == input.Quantity ? current : null;
            }

            var order = new Order(orders.Count + 1, input.Item!, input.Quantity);
            orders.Add(key, order);
            return order;
        }
    }

    public Order? Find(int id)
    {
        lock (gate)
        {
            return orders.Values.FirstOrDefault(order => order.Id == id);
        }
    }
}

public partial class Program;
