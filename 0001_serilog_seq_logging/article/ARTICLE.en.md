# Structured logging with Serilog and Seq

[Português (Brasil)](ARTICLE.md) · [English](ARTICLE.en.md) · [Español](ARTICLE.es.md)

The API calls ViaCEP and uses Serilog to send structured events to Seq. When a call fails, the events help distinguish an invalid request, a missing postal code and a failed upstream service.

## Required software

[.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) · [Docker with Compose v2](https://docs.docker.com/compose/install/) · [curl](https://curl.se/download.html)

[Lab setup and dependencies](../README.en.md)

## Make important values searchable

A message template gives each useful value a name. For example, `logger.LogInformation("Looking up postal code {PostalCode}", postalCode)` records a field instead of burying the value in interpolated text. In a real system, review which fields can be logged and mask or omit sensitive values. Use error level for actionable failures and keep diagnostics and request data at appropriate levels. Avoid storing credentials and full request bodies.

Seq indexes event properties for filtering. Try `StatusCode = 404` for HTTP responses or `@Level = 'Error'` for errors. Correlation properties can link a request to events from the upstream call. Add result counts, retention, access controls and failure alerts according to your deployment and Seq edition.

## Choose an ingestion path

The [Compose file](../docker-compose.yml) runs Seq, the GELF input and the API. Docker sends the API console events over UDP to the GELF input exposed on loopback. The input forwards the events to Seq over HTTP. For a host run, the launch profile enables the Serilog Seq HTTP sink. Watch both application availability and ingestion. UDP can lose packets, and a background queue can lose events during overload or shutdown. Audit records may require a durable destination.

## Check the endpoint outcomes

A valid postal code yields `200`, a malformed one yields `400`, and a valid-looking code reported absent by ViaCEP yields `404`. An upstream failure is a different outcome. The API maps upstream errors and malformed responses to `502` and a timeout to `504`. The tests use controlled responses to keep those cases reproducible.

Follow the [quick start](../README.en.md), inspect the events after making a request, and compare the filters with the HTTP status. The test command is `dotnet test tests/ViaCepLogger.Tests` from the repository root.

[Serilog structured data](https://github.com/serilog/serilog/wiki/Structured-Data) · [Seq documentation](https://docs.datalust.co/docs)

## Show-Me-The-Code

### Option 1. Follow the lab guide

[Lab guide](../README.en.md)

### Option 2. Reproduce the case with the lab materials

Compare a missing postal code, an upstream failure and a timeout using simulated ViaCEP responses. [contract tests](../../tests/ViaCepLogger.Tests)

From the repository root

```bash
dotnet test tests/ViaCepLogger.Tests
```

### How to verify the result

A successful simulated lookup must record `Cep`, `Cidade` and `UF` as searchable Serilog event properties. Simulated upstream failures produce `502` or `504`. Use Compose and the event field filter to verify delivery to Seq.

[Test source](../../tests/ViaCepLogger.Tests/ViaCepContractAndUnitTests.cs)

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
