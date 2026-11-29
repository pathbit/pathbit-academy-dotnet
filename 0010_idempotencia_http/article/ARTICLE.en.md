# HTTP request idempotency in ASP.NET Core

[Português (Brasil)](ARTICLE.md) · [English](ARTICLE.en.md) · [Español](ARTICLE.es.md)

A client submits an order and loses the response. The network failure says nothing about whether the order was stored. An operation key lets the client submit the same intent and get the order already created.

## Required software

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). The first build restores packages from NuGet. Install [curl](https://curl.se/download.html) to send requests. The examples use a POSIX shell.

## Bind the key to the operation inputs

The client chooses the key once. The server validates the order before claiming the key and retains the interpreted inputs with the result. The same key and inputs return the same `Location`. A changed quantity returns `409` and preserves the original order.

## Deduplicate at the write boundary

A lock protects the check and write inside this process. The test sends eight concurrent requests and expects one order. In a replicated service, use shared storage, uniqueness scoped to caller and operation, and a transaction that records the effect and its receipt together. Set retention to cover the retry window you promise.

## Keep the operation identity

If the client loses the first `POST` response, it still has the key it sent. As long as the request is for the same operation, it keeps the key and body. The second `201` has the same `Location`. A genuinely new order gets a new key. In production, bind the key to the caller and store the order and recorded result in durable storage within the same transaction.

## Show-Me-The-Code

### Option 1. Run from the lab guide

[Lab guide](../README.en.md)

In a fresh server, the first two calls return `201` and `Location: /orders/1`. The second includes `Idempotency-Replayed: true`. Changing quantity with the same key returns `409`.

### Option 2. Check the isolated case

Run from the repository root.

```bash
dotnet test tests/IdempotentOrders.Tests
```

[Lab source](../src/IdempotentOrders.Api/Program.cs) · [Automated tests](../../tests/IdempotentOrders.Tests/OrderContracts.cs)

### How to verify the result

The concurrency test verifies all eight Location headers and checks that `/orders/2` returns `404`. Another case sends an invalid quantity and then reuses the key to show that validation did not consume it.

## References and next steps

[Previous chapter](../../0009_validacao_minimal_apis/article/ARTICLE.en.md) · [RFC 9110 §9.2.2](https://www.rfc-editor.org/rfc/rfc9110.html#section-9.2.2) · [Amazon Builders’ Library](https://aws.amazon.com/builders-library/making-retries-safe-with-idempotent-APIs/) · [Continue in the series catalog](../../README.en.md)

Next article · [Optimistic concurrency with ETag and If-Match](../../0011_concorrencia_com_etag/article/ARTICLE.en.md)

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
