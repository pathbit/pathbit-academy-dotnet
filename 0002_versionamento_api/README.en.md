# API versioning in ASP.NET Core

[Português (Brasil)](README.md) · [English](README.en.md) · [Español](README.es.md)

## Required software

Install the [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) and [curl](https://curl.se/download.html) for the command-line requests. The solution picks a compatible SDK using its `global.json`.

## Quick start

From this lab directory, start the API in its development profile.

```bash
dotnet run --project src/Api --launch-profile http
```

In another terminal, compare the responses.

```bash
curl -i http://localhost:7000/api/v1/customers/1
curl -i http://localhost:7000/api/v2/customers/1
curl -i http://localhost:7000/api/v3/users
```

The first two return `200`. The first `document` is a string and the second is a number. The v3 request yields `400` in this lab. The [Swagger UI](http://localhost:7000/swagger) has one document per supported API version.

If port `7000` is in use, run `DOTNET_ENVIRONMENT=Development dotnet run --project src/Api --no-launch-profile -- --urls http://127.0.0.1:17002` in a POSIX shell. Use that address for Swagger and the HTTP commands.

## Verify both contracts with one command

Keep the API running in Development. From the lab folder in a second terminal, run the [C# verifier](examples/VerifyContracts.cs).

```bash
dotnet run --file examples/VerifyContracts.cs
```

For the alternate port, run `dotnet run --file examples/VerifyContracts.cs -- http://127.0.0.1:17002`. The verifier checks the customer document types and values, the version headers, the v3 rejection, and both Swagger routes. It prints the failing route if a check fails. [File-based .NET apps](https://learn.microsoft.com/dotnet/core/sdk/file-based-apps).

[Read the article](article/ARTICLE.en.md) · [HTTP request file](src/Api/Api.http)

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
