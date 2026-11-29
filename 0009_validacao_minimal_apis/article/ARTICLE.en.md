# Built-in validation in .NET 10 Minimal APIs

[Português (Brasil)](ARTICLE.md) · [English](ARTICLE.en.md) · [Español](ARTICLE.es.md)

A subscription requires an email address, a recognized plan, and a valid seat count. Starting with .NET 10, a Minimal API can declare these constraints on its input model and validate them automatically before the handler runs.

## Required software

[.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) · [curl](https://curl.se/download.html)

[Lab setup and dependencies](../README.en.md)

## Declare the rules for individual properties

The lab enables validation with `AddValidation`. The `CreateSubscription` model combines `[Required]` and `[EmailAddress]` for the email, `[Required]` and `[AllowedValues]` for the plan, and `[Range(1, 10)]` for `Seats`. `EmailAddress` checks the format. In this lab, the store keeps only the identifier, plan, and seat count. [Input model](../src/SubscriptionValidation.Api/CreateSubscription.cs) · [Validation in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/validation?view=aspnetcore-10.0)

## Validate combinations of fields

A `starter` plan with four seats can satisfy the individual rules. `IValidatableObject.Validate` checks the combination and attaches the message to `Seats`. The `team` plan permits the same count because the overall limit is ten seats. Place this rule on the model when it depends only on the input values. Checks that depend on system data, such as availability or uniqueness, also need to be enforced at the operation that persists the state.

## Observe the HTTP contract

If the JSON binds to the model but a rule fails, the pipeline returns `400` with an `errors` object and skips the write. `AddProblemDetails` adds a `traceId` that can be correlated with the request. Malformed JSON fails during binding, ahead of model validation. When the input passes, the handler creates the subscription and returns `201` with a `Location` header. [Configuration and endpoints](../src/SubscriptionValidation.Api/Program.cs) · [Problem Details article](../../0004_problem_details/article/ARTICLE.en.md)

## Check both the response and the effect on state

Try a `starter` subscription with four seats and then send the same count for `team`. The rejection test also requests `/subscriptions/1` in an empty instance to check that invalid input did not create the first subscription. [Quick start](../README.en.md) · [Contract tests](../../tests/SubscriptionValidation.Tests/SubscriptionValidationContracts.cs)

## Show-Me-The-Code

### Option 1. Follow the lab guide

[Lab guide](../README.en.md)

### Option 2. Reproduce the case with the lab materials

Verify that invalid input returns errors and leaves the first subscription absent. [contract tests](../../tests/SubscriptionValidation.Tests)

From the repository root

```bash
dotnet test tests/SubscriptionValidation.Tests
```

### How to verify the result

A `starter` plan with four seats fails with a `Seats` error and leaves storage empty. A `team` plan with the same number returns `201`. Check `Location` and read the new subscription to compare the contract with stored state.

[Test source](../../tests/SubscriptionValidation.Tests/SubscriptionValidationContracts.cs)

Next article · [HTTP request idempotency in ASP.NET Core](../../0010_idempotencia_http/article/ARTICLE.en.md)

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
