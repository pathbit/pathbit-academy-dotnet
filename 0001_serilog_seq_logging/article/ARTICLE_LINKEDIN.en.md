# When a postal code lookup fails, give the logs something to explain

[Português (Brasil)](https://github.com/pathbit/pathbit-academy-dotnet/blob/master/0001_serilog_seq_logging/article/ARTICLE_LINKEDIN.md) · [English](https://github.com/pathbit/pathbit-academy-dotnet/blob/master/0001_serilog_seq_logging/article/ARTICLE_LINKEDIN.en.md) · [Español](https://github.com/pathbit/pathbit-academy-dotnet/blob/master/0001_serilog_seq_logging/article/ARTICLE_LINKEDIN.es.md)

“Request failed” leaves a developer with three very different possibilities. The caller sent an invalid postal code, the service could not find it, or the upstream request failed. A .NET lab that calls ViaCEP turns each outcome into an HTTP contract and a queryable event.

## Required software

[.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) · [Docker with Compose v2](https://docs.docker.com/compose/install/) · [curl](https://curl.se/download.html)

[Lab setup and dependencies](https://github.com/pathbit/pathbit-academy-dotnet/blob/master/0001_serilog_seq_logging/README.en.md)

## Start with the event fields

Serilog message templates record properties alongside the message. Seq can filter by those properties and correlate events from the same request. Try `StatusCode = 404` and compare it with the events for an upstream error. For real traffic, decide which values belong in the log and restrict access and retention.

## Check how events reach the destination

Docker Compose uses a GELF input for the API’s console logs. Running the API directly enables the Serilog HTTP sink. Verify both paths if your environments use both. Keep the delivery requirements explicit when you depend on an audit record. The lab’s UDP path can lose events.

Send a valid postal code, an invalid one, and a well-formed missing code, then look at the different status codes and properties. The local test suite simulates more upstream cases and checks `502` and `504` independently. [Lab guide](https://github.com/pathbit/pathbit-academy-dotnet/blob/master/0001_serilog_seq_logging/README.en.md) · [Full article](https://github.com/pathbit/pathbit-academy-dotnet/blob/master/0001_serilog_seq_logging/article/ARTICLE.en.md)

## Show-Me-The-Code

### Option 1. Follow the lab guide

[Lab guide](https://github.com/pathbit/pathbit-academy-dotnet/blob/master/0001_serilog_seq_logging/README.en.md)

### Option 2. Reproduce the case with the lab materials

Compare a missing postal code, an upstream failure and a timeout using simulated ViaCEP responses. [contract tests](https://github.com/pathbit/pathbit-academy-dotnet/tree/master/tests/ViaCepLogger.Tests)

From the repository root

```bash
dotnet test tests/ViaCepLogger.Tests
```

### How to verify the result

A successful simulated lookup must record `Cep`, `Cidade` and `UF` as searchable Serilog event properties. Simulated upstream failures produce `502` or `504`. Use Compose and the event field filter to verify delivery to Seq.

Find the procedure and expected outcome in the [full article](https://github.com/pathbit/pathbit-academy-dotnet/blob/master/0001_serilog_seq_logging/article/ARTICLE.en.md#how-to-verify-the-result).

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
