var builder = WebApplication.CreateBuilder(args);
builder.Services.AddValidation();
builder.Services.AddProblemDetails(options => options.CustomizeProblemDetails = context =>
{
    context.ProblemDetails.Extensions.TryAdd("traceId", context.HttpContext.TraceIdentifier);
});
builder.Services.AddSingleton<SubscriptionStore>();

var app = builder.Build();

app.MapPost("/subscriptions", (CreateSubscription input, SubscriptionStore store) =>
{
    var subscription = store.Create(input);
    return TypedResults.Created($"/subscriptions/{subscription.Id}", subscription);
});

app.MapGet("/subscriptions/{id:int}", IResult (int id, SubscriptionStore store) =>
    store.Find(id) is { } subscription ? TypedResults.Ok(subscription) : TypedResults.NotFound());

app.Run();

public partial class Program;
