# Structured logging with Serilog and Seq

[Português (Brasil)](README.md) · [English](README.en.md) · [Español](README.es.md)

The API queries ViaCEP and records structured events in Seq.

## Required software

- [Docker with Compose v2](https://docs.docker.com/compose/install/) to start Seq or the full lab.
- [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) for a host run or the tests.
- [curl](https://curl.se/download.html) to send the requests below. The sample uses ViaCEP over the internet. The tests use simulated responses.

## Quick start

From this lab directory, copy `.env.example` to `.env` if it does not exist yet, choose unique demo credentials, and start the three services.

```sh
test -f .env || cp .env.example .env
# Edit credentials in .env before starting.
docker compose up -d --build --wait
curl -i http://localhost:8080/api/cep/health
curl -i http://localhost:8080/api/cep/01001000
curl -i http://localhost:8080/api/cep/abc123
```

Open [Swagger](http://localhost:8080/) and [Seq](http://localhost:5341/). A fresh Seq volume uses the credentials from `.env` and can require a password change on first access. In Seq, filter by the tag `viaceploggerapi`. Stop the environment with `docker compose down`, which keeps the volume.

To send events directly through the HTTP sink, start only Seq with `docker compose up -d --wait seq` and run `dotnet run --project src/ViaCepLogger.Api --launch-profile http`. The host API uses port `5001`. Run `dotnet test tests/ViaCepLogger.Tests` from the repository root.

[Read the article](article/ARTICLE.en.md) · [HTTP request file](src/ViaCepLogger.Api/ViaCepLogger.Api.http) · [Troubleshooting guide](../docs/TROUBLESHOOTING_SERILOG_SEQ.en.md) · [LinkedIn article](article/ARTICLE_LINKEDIN.en.md)

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
