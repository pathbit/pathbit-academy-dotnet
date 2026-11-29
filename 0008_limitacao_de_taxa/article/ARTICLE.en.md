# Rate limiting with 429 and Retry-After in ASP.NET Core

[Português (Brasil)](ARTICLE.md) · [English](ARTICLE.en.md) · [Español](ARTICLE.es.md)

When repeated calls make an endpoint expensive to serve, limit how many requests it accepts and tell the client when it has been throttled. This lab uses ASP.NET Core’s rate limiting middleware with two report endpoints in the same process.

## Required software

[.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) · [curl](https://curl.se/download.html)

[Lab setup and dependencies](../README.en.md)

## Apply and partition the policy

`AddRateLimiter` registers the `reports` policy. Because the policy depends on the selected endpoint, the code calls `UseRateLimiter` after `UseRouting`. Both `/reports/sales` and `/reports/inventory` opt into the policy with `RequireRateLimiting`. The server assigns endpoint names with `WithName` and uses those names as partition keys. Each report type gets two permits per 30-second window. `/about` stays outside this policy. [Configuration and endpoints](../src/ReportRateLimit.Api/Program.cs)

## Give the client a retry interval

With `QueueLimit = 0`, a rejected request immediately receives `429 Too Many Requests`. The fixed-window limiter exposes `RetryAfter` on the rejected lease. `OnRejected` rounds it up and writes whole seconds to the `Retry-After` header. If another limiter offers no estimate, the header is omitted. `Retry-After` tells the client how long to wait. The next request still competes for permits in that window. [Rate limiting in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/performance/rate-limit?view=aspnetcore-10.0) · [RFC 6585, section 4](https://www.rfc-editor.org/rfc/rfc6585.html#section-4)

## Observe the isolation between the endpoints

Send three sales requests in quick succession, then request inventory. On a freshly started process, the first two sales requests should pass, the third should receive `429`, and inventory should pass in its own partition. The tests verify that separation and the header without waiting for permits to replenish. [Quick start](../README.en.md) · [Contract tests](../../tests/ReportRateLimit.Tests/ReportRateLimitContracts.cs)

## Fit the policy to the load you need to control

The lab partitions quotas by endpoint and process. For per-client quotas, use an identity verified by the server and authenticate before evaluating a policy that depends on it. A fixed window can accept bursts around its boundary. To cap simultaneous operations or enforce a shared quota across replicas, choose a mechanism that enforces that limit.

## Show-Me-The-Code

### Option 1. Follow the lab guide

[Lab guide](../README.en.md)

### Option 2. Reproduce the case with the lab materials

Exhaust one route’s quota and verify `Retry-After` and availability on the other route. [contract tests](../../tests/ReportRateLimit.Tests)

From the repository root

```bash
dotnet test tests/ReportRateLimit.Tests
```

### How to verify the result

Two calls to one route pass. The third returns `429` and `Retry-After`, while the other route remains available. The test demonstrates partitioned quotas and a response that gives the client a waiting hint.

[Test source](../../tests/ReportRateLimit.Tests/ReportRateLimitContracts.cs)

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
