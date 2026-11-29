# Troubleshooting Serilog and Seq

[Português (Brasil)](TROUBLESHOOTING_SERILOG_SEQ.md) · [English](TROUBLESHOOTING_SERILOG_SEQ.en.md) · [Español](TROUBLESHOOTING_SERILOG_SEQ.es.md)

Run the commands from `0001_serilog_seq_logging`. The lab README lists the required software and the download links. [Serilog and Seq lab](../0001_serilog_seq_logging/README.en.md)

## NuGet restore times out or reports NU1301

`NU1301` can indicate that NuGet could not read a configured package source. Test access to the public feed, review the sources NuGet sees, and restore the project with a diagnostic log.

```sh
curl -fsS --max-time 15 https://api.nuget.org/v3/index.json -o /dev/null
dotnet nuget list source
dotnet restore src/ViaCepLogger.Api/ViaCepLogger.Api.csproj --verbosity diagnostic
```

If the connection fails, check DNS, proxy, firewall, and certificates in the environment where restore runs. Compare the URL with the lab’s `nuget.config`. If your organization provides an approved mirror, use its real URL and credential mechanism. Keep package versions in the project file.

Once the feed is reachable, clear the HTTP cache if NuGet still appears to be using stale metadata, then restore again. This keeps the already downloaded packages in the global folder.

```sh
dotnet nuget locals http-cache --clear
dotnet restore src/ViaCepLogger.Api/ViaCepLogger.Api.csproj
```

If restore succeeds but the build still reports a missing Serilog namespace, clean and rebuild the same project. [NU1301](https://learn.microsoft.com/en-us/nuget/reference/errors-and-warnings/nu1301) · [NuGet cache folders](https://learn.microsoft.com/en-us/nuget/consume-packages/managing-the-global-packages-and-cache-folders)

```sh
dotnet clean src/ViaCepLogger.Api/ViaCepLogger.Api.csproj
dotnet build src/ViaCepLogger.Api/ViaCepLogger.Api.csproj --no-restore
```

## Docker is unavailable or port 5341 is busy

Run `docker version` and `docker context show`. If the server is unavailable, start Docker Desktop or the Docker Engine service for your platform and check the selected context. [Docker daemon troubleshooting](https://docs.docker.com/engine/daemon/troubleshoot/)

If Compose reports a bind error, check for another container on the port with `docker ps --filter publish=5341`. On macOS or Linux, `lsof -nP -iTCP:5341 -sTCP:LISTEN` also checks for a local application. Use an available host port if both services need to run. For example, set Seq’s mapping to `127.0.0.1:5342:80` and recreate that service. Use the new port for the browser and for `Seq__ServerUrl` when running the API directly on the host. The GELF bridge still connects to `http://seq:80` inside Compose. [Compose configuration](../0001_serilog_seq_logging/docker-compose.yml)

## The API is unavailable or Seq has no events

For the Compose setup, inspect the three services and probe their endpoints. The API uses port 8080 in Compose, port 5001 in the standalone HTTP profile, and port 7001 for HTTPS when using the `https` profile.

```sh
docker compose ps
docker compose logs --tail 80 seq seq-gelf api
curl -fsS http://127.0.0.1:5341/health
curl -i http://127.0.0.1:8080/api/cep/health
curl -i http://127.0.0.1:8080/api/cep/abc123
```

In the lab, the controller health request returns `200`, and `abc123` returns `400` without calling ViaCEP. Once Seq is healthy, open its web interface and filter for the tag `viaceploggerapi`. If the console shows events but Seq does not, check the GELF bridge in the Compose setup. If the API runs on the host, check the direct HTTP sink’s `Seq:ServerUrl`, `Seq:UseHttpIngestion`, and `Seq:ApiKey` settings. When the Seq administrator requires ingestion keys, configure the key for the component sending events. The first-run administrator settings apply when Seq initializes a new data volume. [Application settings](../0001_serilog_seq_logging/src/ViaCepLogger.Api/appsettings.json) · [Run Seq in Docker](https://datalust.co/docs/getting-started?platform=docker)

## Rebuild and measure resource use

After a successful restore, `dotnet build --no-restore` skips repeated package resolution. For a multi-project build, `dotnet build -m` lets MSBuild build independent projects in parallel. If Seq needs a memory limit, configure one in Compose and observe startup, ingestion, and errors under representative load. For the demo, choose a limit based on that measurement.

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
