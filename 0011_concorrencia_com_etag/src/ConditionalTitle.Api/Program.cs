using Microsoft.Net.Http.Headers;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<TitleStore>();
var app = builder.Build();

app.MapGet("/document", (HttpContext context, TitleStore store) =>
{
    var document = store.Read();
    context.Response.Headers.ETag = document.Tag.ToString();
    return Results.Ok(new { document.Title, document.Revision });
});

app.MapPut("/document", IResult (HttpContext context, TitleRequest input, TitleStore store) =>
{
    if (string.IsNullOrWhiteSpace(input.Title))
    {
        return Results.BadRequest(new { error = "invalid_title" });
    }

    var raw = context.Request.Headers.IfMatch;
    if (raw.Count == 0)
    {
        return Results.StatusCode(StatusCodes.Status428PreconditionRequired);
    }

    if (!EntityTagHeaderValue.TryParseStrictList(raw.Select(value => value ?? string.Empty).ToArray(), out var tags) ||
        tags.Count == 0 || (tags.Count > 1 && tags.Contains(EntityTagHeaderValue.Any)))
    {
        return Results.BadRequest(new { error = "invalid_if_match" });
    }

    var updated = store.Update(input.Title, tags);
    if (updated is null)
    {
        return Results.StatusCode(StatusCodes.Status412PreconditionFailed);
    }

    context.Response.Headers.ETag = updated.Tag.ToString();
    return Results.Ok(new { updated.Title, updated.Revision });
});

app.Run();

public record TitleRequest(string? Title);
public record Document(string Title, int Revision)
{
    public EntityTagHeaderValue Tag => new($"\"revision-{Revision}\"");
}

public sealed class TitleStore
{
    private readonly object gate = new();
    private Document document = new("Shipping guide", 1);

    public Document Read()
    {
        lock (gate)
        {
            return document;
        }
    }

    public Document? Update(string title, IEnumerable<EntityTagHeaderValue> tags)
    {
        lock (gate)
        {
            var current = document.Tag;
            if (!tags.Any(tag => tag.Equals(EntityTagHeaderValue.Any) || tag.Compare(current, useStrongComparison: true)))
            {
                return null;
            }

            document = new Document(title, document.Revision + 1);
            return document;
        }
    }
}

public partial class Program;
