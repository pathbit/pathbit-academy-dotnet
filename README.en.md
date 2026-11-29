# pathbit-academy-dotnet

[Português (Brasil)](README.md) · [English](README.en.md) · [Español](README.es.md)

Hands-on .NET articles from Pathbit, with runnable code and automated tests.

## Prerequisites

- Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0), version `10.0.100` or a later SDK in the `10.0` series. See the selection policy in [global.json](global.json).
- For HTTP commands in the lab guides. [curl](https://curl.se/download.html).
- For the container labs in articles 0001 and 0003. [Docker with Compose](https://docs.docker.com/get-started/get-docker/).

## Quick start

Download the ZIP archive or clone the repository with Git. [Download ZIP](https://github.com/pathbit/pathbit-academy-dotnet/archive/refs/heads/master.zip) · [Install Git](https://git-scm.com/install/)

Open a terminal in the directory containing `PathBit.Academy.DotNet.slnx`. Check the selected SDK and run the solution tests. The first run may download NuGet packages.

```bash
dotnet --version
dotnet test PathBit.Academy.DotNet.slnx
```

The displayed version starts with `10.0.`. If the SDK cannot be found, list the installed versions with `dotnet --list-sdks`. Each project should finish with zero failed tests. To start an API and send requests manually, open its lab guide. In PowerShell, use `curl.exe` for the HTTP examples.

## 📚 Articles and labs

| Article | What you will try |
| --- | --- |
| [0001 - Structured logging with Serilog and Seq](0001_serilog_seq_logging/README.en.md) | Centralize structured logs from an API that calls an external service. |
| [0002 - API versioning in ASP.NET Core](0002_versionamento_api/README.en.md) | Run two API versions and inspect version headers and Swagger documents. |
| [0003 - Liveness and readiness in ASP.NET Core](0003_liveness_readiness/README.en.md) | Stop and restore a local HTTP dependency to observe the health checks. |
| [0004 - HTTP error contracts with Problem Details](0004_problem_details/README.en.md) | Inspect validation errors and stock conflicts in the RFC 9457 format. |
| [0005 - Bounded queues with Channels in ASP.NET Core](0005_filas_limitadas/README.en.md) | Fill a bounded queue and watch the API recover as the consumer frees space. |
| [0006 - ASP.NET Core output caching with tag-based eviction](0006_output_cache/README.en.md) | Compare query variants, change a price, and observe selective cache eviction. |
| [0007 - Request cancellation and deadlines in ASP.NET Core](0007_cancelamento_http/README.en.md) | Compare a completed report, a server deadline, and a client disconnection. |
| [0008 - Rate limiting with 429 and Retry-After in ASP.NET Core](0008_limitacao_de_taxa/README.en.md) | Exhaust one route’s quota, inspect the response header, and call the other route. |
| [0009 - Built-in validation in .NET 10 Minimal APIs](0009_validacao_minimal_apis/README.en.md) | Validate individual fields and their combinations before creating a subscription. |
| [0010 - HTTP request idempotency in ASP.NET Core](0010_idempotencia_http/README.en.md) | Repeat order creation, check its identifier, and trigger a conflict by reusing the key with different content. |
| [0011 - Optimistic concurrency with ETag and If-Match](0011_concorrencia_com_etag/README.en.md) | Open two copies of the same document and check which one can save with the original ETag. |
| [0012 - Transactional outbox with SQLite and .NET](0012_outbox_transacional/README.en.md) | Store an order and its event together, simulate a lost acknowledgment, and resume delivery with the same identifier. |

Each lab has a run guide in Portuguese, English, and Spanish. The technical articles and published examples are in `article/`, the source is in `src/`, and the solution tests are under `tests/`. The first six labs also link to the published articles and LinkedIn posts in Brazilian Portuguese.

## Contact

[Pathbit website](https://www.pathbit.com.br/) · [Pathbit on LinkedIn](https://linkedin.com/company/pathbit)

---

## Coding agent setup

Use Node.js 24 or later with npm to recreate the agent setup after cloning the repository. [Download Node.js](https://nodejs.org/en/download).

```console
node .pbai4devs/scripts/sincronizar-agentes/SCRIPT.mjs
node .pbai4devs/scripts/sincronizar-agentes/SCRIPT.mjs --check
```

The selection is stored in `.pbai4devs/project.json`. The second command checks whether the local agent files are up to date.

---

## Contributing and Branch Protection

[Create a fork on GitHub](https://docs.github.com/en/pull-requests/how-tos/work-with-forks/fork-a-repo) and clone it. Make the change in the lab, keep the instructions equivalent in all three languages, and run `dotnet test PathBit.Academy.DotNet.slnx`. Include the command, result, and affected lab in your pull request. Target `master` in the upstream repository.

Enable the authorship hook in your fork clone with `git config --local core.hooksPath .githooks`.

To report a bug or suggest an article, [open an issue](https://github.com/pathbit/pathbit-academy-dotnet/issues).

---

## 📄 License

Distributed under the **MIT License**. The full text is in [LICENSE](LICENSE).

---

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
