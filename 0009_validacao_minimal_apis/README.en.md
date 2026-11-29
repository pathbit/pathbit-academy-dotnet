# Built-in validation in .NET 10 Minimal APIs

[Português (Brasil)](README.md) · [English](README.en.md) · [Español](README.es.md)

A subscription API validates incoming JSON, explains which fields need correction, and creates the subscription when its input is valid.

[Read the article](article/ARTICLE.en.md) · [.NET catalog](../README.en.md)

## Prerequisites

- Required to run the lab and its tests. [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).
- For sending the guide’s HTTP requests from a terminal. [curl](https://curl.se/download.html).

## Quick start

From this lab directory, start the API on loopback.

```bash
dotnet run --project src/SubscriptionValidation.Api --no-launch-profile -- --urls http://127.0.0.1:19809
```

## Compare validation and creation responses

In another terminal, run the requests below just after starting the API. The first returns `400` with errors in `Email`, `Plan`, and `Seats`. The second also returns `400`, with a `Seats` error because the `starter` plan allows up to three seats. The third returns `201` with the location `/subscriptions/1`. The last request retrieves the new subscription.

```bash
curl -sS -i http://127.0.0.1:19809/subscriptions \
  -H 'Content-Type: application/json' -d '{"email":"invalid","plan":"unknown","seats":0}'
curl -sS -i http://127.0.0.1:19809/subscriptions \
  -H 'Content-Type: application/json' -d '{"email":"reader@example.test","plan":"starter","seats":4}'
curl -sS -i http://127.0.0.1:19809/subscriptions \
  -H 'Content-Type: application/json' -d '{"email":"reader@example.test","plan":"team","seats":4}'
curl -sS -i http://127.0.0.1:19809/subscriptions/1
```

Validation responses use `application/problem+json` and include `errors` and `traceId`. Storage is in memory. Use the address in `Location` if the API has already accepted other subscriptions.

Stop the API with `Ctrl+C`.

## Run the tests

The tests check the error keys, the cross-field rule, the absence of a write for invalid input, and retrieval of the created resource.

```bash
dotnet test ../tests/SubscriptionValidation.Tests
```

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
