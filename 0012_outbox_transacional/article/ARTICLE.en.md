# Transactional outbox with SQLite and .NET

[Português (Brasil)](ARTICLE.md) · [English](ARTICLE.en.md) · [Español](ARTICLE.es.md)

A service stores an order and must emit an event. If it stops between the two steps, the order exists and the event is lost. The outbox records the intent to publish alongside the order so delivery can resume.

## Required software

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). The first build restores packages from NuGet.

## Commit the order and event together

The producer inserts the order and an event with a stable ID. Both writes commit together. If an event ID already exists because of a mistake, the transaction rolls back the new order. The relay reads committed pending events.

## Acknowledge after the effect

Delivery and acknowledgment are distinct steps. If acknowledgment is lost after the consumer has recorded the effect, the event stays pending and can be delivered again. A unique key at the consumer keeps one effect per event ID. This lab uses SQLite tables and a single local relay to reproduce that interval.

## Track the same ID on both sides

After the first attempt, a row is still pending in the outbox and the consumer has already recorded a row for the event. On the second attempt, the repeated ID matches the consumer's key. The effect remains recorded once and only the acknowledgment changes. With a broker, keep this ID in the envelope and acknowledge the message after storing both the effect and the record that it was applied.

## Show-Me-The-Code

### Option 1. Run from the lab guide

[Lab guide](../README.en.md)

In `lose-ack`, the first attempt reports `ack_lost` and leaves one pending event. The second reports `acknowledged`. The report ends with zero pending events and one stored delivery.

### Option 2. Check the isolated case

Run from the repository root.

```bash
dotnet test tests/OrderOutbox.Tests
```

[Lab source](../src/OrderOutbox/OutboxStore.cs) · [Automated tests](../../tests/OrderOutbox.Tests/OutboxContracts.cs)

### How to verify the result

The test closes and reopens a SQLite file between attempts and verifies recovery with one effect. A second case fails the event insert and checks that the order rolls back.

## References and next steps

[Previous chapter](../../0011_concorrencia_com_etag/article/ARTICLE.en.md) · [SQLite transactions](https://www.sqlite.org/lang_transaction.html) · [Transactional Outbox · Microsoft Learn](https://learn.microsoft.com/en-us/samples/azure-samples/cosmos-db-design-patterns/transactional-outbox/) · [Continue in the series catalog](../../README.en.md)

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
