# 0011 - Optimistic concurrency with ETag and If-Match

[Português (Brasil)](README.md) · [English](README.en.md) · [Español](README.es.md)

Two people open the same document version. The first saves a new title. The second edits the old version and can overwrite that change. A precondition lets the service check which version the client edited.

## Required software

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). The first build restores packages from NuGet. Install [curl](https://curl.se/download.html) to send requests. The examples use a POSIX shell.

## Quick start

Run from the lab directory.

```bash
dotnet run --project src/ConditionalTitle.Api -- --urls http://127.0.0.1:19811
```

Keep the server open and send requests in a second terminal.

```bash
curl -si http://127.0.0.1:19811/document
curl -si -X PUT http://127.0.0.1:19811/document -H 'Content-Type: application/json' -H 'If-Match: "revision-1"' -d '{"title":"Updated guide"}'
curl -si -X PUT http://127.0.0.1:19811/document -H 'Content-Type: application/json' -H 'If-Match: "revision-1"' -d '{"title":"Old edit"}'
curl -si -X PUT http://127.0.0.1:19811/document -H 'Content-Type: application/json' -d '{"title":"Unchecked edit"}'
```

In a fresh server, GET returns `"revision-1"`. The first PUT accepts it and returns `"revision-2"`. Reusing the old tag returns `412`. An update without the header returns `428`.

## How to verify the result

The test sends two updates with the same tag and checks that one wins. It rereads the document to confirm that its title matches the accepted request. Weak tags, lists and the wildcard have separate cases.

Run from the repository root.

```bash
dotnet test tests/ConditionalTitle.Tests
```

[Full article](article/ARTICLE.en.md) · [Lab source](src/ConditionalTitle.Api/Program.cs)

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
