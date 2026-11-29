# 0010 - HTTP request idempotency in ASP.NET Core

[Português (Brasil)](README.md) · [English](README.en.md) · [Español](README.es.md)

A client submits an order and loses the response. The network failure says nothing about whether the order was stored. An operation key lets the client submit the same intent and get the order already created.

## Required software

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). The first build restores packages from NuGet. Install [curl](https://curl.se/download.html) to send requests. The examples use a POSIX shell.

## Quick start

Run from the lab directory.

```bash
dotnet run --project src/IdempotentOrders.Api -- --urls http://127.0.0.1:19810
```

Keep the server open and send requests in a second terminal.

```bash
curl -si http://127.0.0.1:19810/orders -H 'Content-Type: application/json' -H 'Idempotency-Key: order-42' -d '{"item":"book","quantity":2}'
curl -si http://127.0.0.1:19810/orders -H 'Content-Type: application/json' -H 'Idempotency-Key: order-42' -d '{"item":"book","quantity":2}'
curl -si http://127.0.0.1:19810/orders -H 'Content-Type: application/json' -H 'Idempotency-Key: order-42' -d '{"item":"book","quantity":3}'
```

In a fresh server, the first two calls return `201` and `Location: /orders/1`. The second includes `Idempotency-Replayed: true`. Changing quantity with the same key returns `409`.

## How to verify the result

The concurrency test verifies all eight Location headers and checks that `/orders/2` returns `404`. Another case sends an invalid quantity and then reuses the key to show that validation did not consume it.

Run from the repository root.

```bash
dotnet test tests/IdempotentOrders.Tests
```

[Full article](article/ARTICLE.en.md) · [Lab source](src/IdempotentOrders.Api/Program.cs)

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
