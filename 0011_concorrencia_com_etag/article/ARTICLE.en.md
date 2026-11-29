# Optimistic concurrency with ETag and If-Match

[Português (Brasil)](ARTICLE.md) · [English](ARTICLE.en.md) · [Español](ARTICLE.es.md)

Two people open the same document version. The first saves a new title. The second edits the old version and can overwrite that change. A precondition lets the service check which version the client edited.

## Required software

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). The first build restores packages from NuGet. Install [curl](https://curl.se/download.html) to send requests. The examples use a POSIX shell.

## Carry the observed revision into the write

GET returns a strong tag for the revision. PUT uses `If-Match` to declare the expected version. An absent header returns `428`. A valid tag that does not match, including a weak tag, returns `412`. The client can reread the document and decide how to merge.

## Make the comparison part of the update

The store checks and writes under one lock. In a database, express the version condition in the write itself. A list accepts any strong match. The wildcard `*` demands only an existing representation, so a client guarding against overwrite should send the specific tag it read.

## A 412 calls for a fresh read

Two editors read `revision-1`. The first finishes and its response shows `revision-2`. The second still describes the old version. On `412`, the interface fetches the current state and lets the person review their change. Silently replacing the ETag and resending would erase the very edit the check was designed to preserve.

## Show-Me-The-Code

### Option 1. Run from the lab guide

[Lab guide](../README.en.md)

In a fresh server, GET returns `"revision-1"`. The first PUT accepts it and returns `"revision-2"`. Reusing the old tag returns `412`. An update without the header returns `428`.

### Option 2. Check the isolated case

Run from the repository root.

```bash
dotnet test tests/ConditionalTitle.Tests
```

[Lab source](../src/ConditionalTitle.Api/Program.cs) · [Automated tests](../../tests/ConditionalTitle.Tests/TitleContracts.cs)

### How to verify the result

The test sends two updates with the same tag and checks that one wins. It rereads the document to confirm that its title matches the accepted request. Weak tags, lists and the wildcard have separate cases.

## References and next steps

[Previous chapter](../../0010_idempotencia_http/article/ARTICLE.en.md) · [RFC 9110 §13.1.1](https://www.rfc-editor.org/rfc/rfc9110.html#section-13.1.1) · [RFC 6585 §3](https://www.rfc-editor.org/rfc/rfc6585.html#section-3) · [Continue in the series catalog](../../README.en.md)

Next article · [Transactional outbox with SQLite and .NET](../../0012_outbox_transacional/article/ARTICLE.en.md)

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
