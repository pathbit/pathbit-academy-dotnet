# Request cancellation and deadlines in ASP.NET Core

[Português (Brasil)](README.md) · [English](README.en.md) · [Español](README.es.md)

A reporting API passes request cancellation to the operation that produces the result. Compare a completed response, an expired deadline, and a client that closes the connection.

[Read the article](article/ARTICLE.en.md) · [.NET catalog](../README.en.md)

## Prerequisites

- Required to run the lab and its tests. [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).
- For sending the guide’s HTTP requests from a terminal. [curl](https://curl.se/download.html).

## Quick start

From this lab directory, start the API on loopback.

```bash
dotnet run --project src/ReportTimeout.Api --no-launch-profile -- --urls http://127.0.0.1:19807
```

## Compare the three outcomes

In another terminal, send the requests below. The first returns `200` with `completed: 12` and `pending: 3`. The second exceeds the one-second deadline and returns `504`. On the third, curl stops waiting after 200 ms and reports error 28. Check the API terminal for `Report generation canceled.` for both interrupted operations.

```bash
curl -sS -i 'http://127.0.0.1:19807/report?delayMs=100'
curl -sS -i 'http://127.0.0.1:19807/report?delayMs=3000'
curl -sS -i --max-time 0.2 'http://127.0.0.1:19807/report?delayMs=3000'
```

Run without a debugger attached. The middleware disables the deadline when a debugger is attached.

Stop the API with `Ctrl+C`.

## Run the tests

The tests check a completed report, an expired deadline, rejection of an invalid delay, and the generator’s response to token cancellation.

```bash
dotnet test ../tests/ReportTimeout.Tests
```

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
