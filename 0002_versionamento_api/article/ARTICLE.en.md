# API versioning in ASP.NET Core

[Português (Brasil)](ARTICLE.md) · [English](ARTICLE.en.md) · [Español](ARTICLE.es.md)

Changing a URL or a JSON type can break a client already using an API. This lab serves two contracts from the same process. Each client chooses a version through the URL, and Swagger shows the operations for that version.

## Required software

[.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) · [curl](https://curl.se/download.html)

[Lab setup and dependencies](../README.en.md)

## Declare each contract

`AddApiVersioning` registers version routing. `[ApiVersion]` declares supported versions on a controller, the route constraint `v{version:apiVersion}` reads the requested version, and `[MapToApiVersion]` binds an action to the version it implements.

The v1 user route is `/api/v1/users/{id}`. The v2 route is `/api/v2/users/id/{id}`. For customers, v1 returns a string `document` such as `"123.456.789-00"`, while v2 sends `12345678900` as a number. This breaks compatibility deliberately for the exercise. Identifiers with significant leading zeroes should keep their string representation.

## Inspect the responses and documentation

Run the requests in the [quick start](../README.en.md). Both customer requests return `200 OK`. A request to `/api/v3/users` returns `400` with `UnsupportedApiVersion` in this implementation. With `ReportApiVersions`, the versioned routes report v2 in `api-supported-versions` and v1 in `api-deprecated-versions`.

`AddVersionedApiExplorer` groups actions and substitutes the URL parameter. `ConfigureSwaggerOptions` registers a document for each group. Switch between `V1` and `V2` in Swagger in the Development environment and inspect the differences in each contract.

## Plan the v1 migration

Deprecation signals the move while v1 is still available. Publish a timeline and a list of changed operations, then measure which clients still use v1 before retiring it. This lab retains `Microsoft.AspNetCore.Mvc.Versioning` 5.1 to illustrate the original behavior. The maintained package for new MVC projects is `Asp.Versioning.Mvc`. [API Versioning migration guide](https://github.com/dotnet/aspnet-api-versioning/wiki/Migration)

Follow the [executable contract verifier](../README.en.md#verify-both-contracts-with-one-command) to check both HTTP responses and OpenAPI contracts against a running API.

## Show-Me-The-Code

### Option 1. Follow the lab guide

[Lab guide](../README.en.md)

### Option 2. Reproduce the case with the lab materials

Check the `document` type and version headers on both routes. [contract tests](../../tests/ApiVersioning.Tests)

From the repository root

```bash
dotnet test tests/ApiVersioning.Tests
```

### How to verify the result

The same client reads `document` as a string in v1 and as a number in v2. The HTTP test checks the version headers and the v3 `400`. Compare both Swagger documents to see which routes each contract advertises.

[Test source](../../tests/ApiVersioning.Tests/ApiVersioningHttpTests.cs)

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
