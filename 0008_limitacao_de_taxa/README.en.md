# Rate limiting with 429 and Retry-After in ASP.NET Core

[Português (Brasil)](README.md) · [English](README.en.md) · [Español](README.es.md)

An API uses the same fixed-window policy for two report endpoints. Each endpoint has its own quota and tells clients when to retry after it runs out.

[Read the article](article/ARTICLE.en.md) · [.NET catalog](../README.en.md)

## Prerequisites

- Required to run the lab and its tests. [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).
- For sending the guide’s HTTP requests from a terminal. [curl](https://curl.se/download.html).

## Quick start

From this lab directory, start the API on loopback.

```bash
dotnet run --project src/ReportRateLimit.Api --no-launch-profile -- --urls http://127.0.0.1:19808
```

## Exhaust one endpoint’s quota

In another terminal, send all five requests in order in a fresh window. The first two return `200` and the third returns `429` with `Retry-After` in seconds. The inventory and about requests return `200`. Wait for the interval in the header and call the sales endpoint again to see how permits replenish.

```bash
curl -sS -i http://127.0.0.1:19808/reports/sales
curl -sS -i http://127.0.0.1:19808/reports/sales
curl -sS -i http://127.0.0.1:19808/reports/sales
curl -sS -i http://127.0.0.1:19808/reports/inventory
curl -sS -i http://127.0.0.1:19808/about
```

Restart the API to begin with unused quotas.

Stop the API with `Ctrl+C`.

## Run the tests

The tests check the two permits per window, the rejection header, and access to the other endpoints.

```bash
dotnet test ../tests/ReportRateLimit.Tests
```

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
