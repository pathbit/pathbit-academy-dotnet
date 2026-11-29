# Request cancellation and deadlines in ASP.NET Core

[Português (Brasil)](ARTICLE.md) · [English](ARTICLE.en.md) · [Español](ARTICLE.es.md)

When a client closes the connection or the API deadline expires, the report it requested may no longer be useful. In ASP.NET Core, the code doing the work needs to observe the request token so it can release resources as soon as possible.

## Required software

[.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) · [curl](https://curl.se/download.html)

[Lab setup and dependencies](../README.en.md)

## Set a deadline for the endpoint

The application registers a one-second policy with `AddRequestTimeouts` and calls `UseRequestTimeouts` after `UseRouting`. The `GET /report` endpoint selects that policy with `WithRequestTimeout("report")`. The `delayMs` argument simulates the operation’s duration and accepts values from 0 to 5000. [Configuration and endpoint](../src/ReportTimeout.Api/Program.cs)

## Propagate cancellation

The Minimal API’s `CancellationToken` parameter receives `HttpContext.RequestAborted`. The middleware links the deadline to request cancellation before running the handler. The endpoint passes that token to `GenerateAsync`, which passes it to `Task.Delay`. On cancellation, the operation logs the event and rethrows the exception so the middleware can handle the response. When the deadline expires while the client is connected and the response has yet to start, the middleware defaults to `504`. [Report generator](../src/ReportTimeout.Api/ReportGenerator.cs) · [ASP.NET Core request timeouts middleware](https://learn.microsoft.com/en-us/aspnet/core/performance/timeouts?view=aspnetcore-10.0)

## Distinguish the deadline from disconnection

When curl’s limit expires first, error 28 comes from the client. In this exercise the connection closes and the API observes cancellation of the same work. Check the log to confirm that the generator received the signal. The time measured at the command line depends on the local network and system scheduling. [Quick start](../README.en.md) · [Contract tests](../../tests/ReportTimeout.Tests/ReportTimeoutContracts.cs)

## Carry cancellation through dependencies

In a real API, pass the token to HTTP clients and database operations that support cancellation. Check the signal at safe stopping points during long computations. If the operation has already written data, decide how to maintain consistency and recognize a retry. Cancellation is cooperative and committed effects need their own handling.

## Show-Me-The-Code

### Option 1. Follow the lab guide

[Lab guide](../README.en.md)

### Option 2. Reproduce the case with the lab materials

Compare a completed report, an expired deadline and client cancellation. [contract tests](../../tests/ReportTimeout.Tests)

From the repository root

```bash
dotnet test tests/ReportTimeout.Tests
```

### How to verify the result

A quick report must return `200`, and one that exceeds the route’s deadline must return `504`. The cancellation test confirms that the token reaches the generator and interrupts its work. Use the HTTP exercise to observe client disconnection as well.

[Test source](../../tests/ReportTimeout.Tests/ReportTimeoutContracts.cs)

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
