# Liveness and readiness in ASP.NET Core

[Português (Brasil)](ARTICLE.md) · [English](ARTICLE.en.md) · [Español](ARTICLE.es.md)

Operationally, an instance can be alive while it is unable to handle new traffic. The lab uses an HTTP dependency to show the difference.

## Required software

[.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) · [Docker with Compose v2](https://docs.docker.com/compose/install/) · [curl](https://curl.se/download.html)

[Lab setup and dependencies](../README.en.md)

## Implement probes for different questions

`AddHealthChecks` registers the dependency probe. The liveness route selects no dependency checks. Its `200` means the process handled the probe. The readiness route selects the probe tagged `ready`. That check uses an HTTP client with a 2-second limit and redirects disabled. A `2xx` marks the dependency healthy. Other outcomes make the route return `503`.

## Reproduce an outage

Use the [Compose quick start](../README.en.md) to stop the Nginx dependency. Liveness stays at `200`. Readiness changes from `200` to `503` and goes back to `200` after recovery. Compose uses liveness to report the API container status. Kubernetes can use readiness to remove the Pod from Service traffic during the outage and liveness to decide when it should restart the process.

## Keep readiness inexpensive

Check dependencies required to serve this instance. Use short timeouts, avoid unnecessary queries, and keep diagnostics in logs rather than sending details in probe responses. The demo returns an aggregate status. [ASP.NET Core health checks](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/health-checks?view=aspnetcore-10.0) · [Kubernetes probes](https://kubernetes.io/docs/concepts/workloads/pods/probes/)

[Complete published article with more code and examples (PT-BR)](ARTICLE.md).

![Readiness changes during dependency failure and recovery](../assets/01_falha_e_recuperacao.png)

## Show-Me-The-Code

### Option 1. Follow the lab guide

[Lab guide](../README.en.md)

### Option 2. Reproduce the case with the lab materials

Confirm that only readiness changes when the dependency becomes unavailable. [contract tests](../../tests/HealthChecks.Tests)

From the repository root

```bash
dotnet test tests/HealthChecks.Tests
```

### How to verify the result

With the simulated dependency unavailable, `/health/live` must still return `200` and `/health/ready` must return `503`. The test also checks that liveness never calls the dependency. A failed dependency can therefore remove an instance from traffic without triggering a restart by itself.

[Test source](../../tests/HealthChecks.Tests/HealthContractTests.cs)

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
