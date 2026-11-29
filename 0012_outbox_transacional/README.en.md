# 0012 - Transactional outbox with SQLite and .NET

[Português (Brasil)](README.md) · [English](README.en.md) · [Español](README.es.md)

A service stores an order and must emit an event. If it stops between the two steps, the order exists and the event is lost. The outbox records the intent to publish alongside the order so delivery can resume.

## Required software

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). The first build restores packages from NuGet.

## Quick start

Run from the lab directory.

```bash
dotnet run --project src/OrderOutbox -- lose-ack
dotnet run --project src/OrderOutbox -- normal
```

In `lose-ack`, the first attempt reports `ack_lost` and leaves one pending event. The second reports `acknowledged`. The report ends with zero pending events and one stored delivery.

## How to verify the result

The test closes and reopens a SQLite file between attempts and verifies recovery with one effect. A second case fails the event insert and checks that the order rolls back.

Run from the repository root.

```bash
dotnet test tests/OrderOutbox.Tests
```

[Full article](article/ARTICLE.en.md) · [Lab source](src/OrderOutbox/OutboxStore.cs)

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
