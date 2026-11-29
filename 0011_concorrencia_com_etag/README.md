# 0011 - Concorrência otimista com ETag e If-Match

[Português (Brasil)](README.md) · [English](README.en.md) · [Español](README.es.md)

Duas pessoas abrem a mesma versão de um documento. A primeira salva um título novo. A segunda ainda edita a versão anterior e pode apagar aquela mudança ao salvar. Uma precondição permite ao serviço conferir qual versão o cliente editou.

## Pré-requisitos obrigatórios

Instale o [SDK do .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0). A primeira compilação restaura os pacotes pelo NuGet. Instale [curl](https://curl.se/download.html) para enviar as requisições. Os exemplos usam um shell POSIX.

## Início rápido

Na pasta do laboratório, execute.

```bash
dotnet run --project src/ConditionalTitle.Api -- --urls http://127.0.0.1:19811
```

Mantenha o servidor aberto e envie em outro terminal.

```bash
curl -si http://127.0.0.1:19811/document
curl -si -X PUT http://127.0.0.1:19811/document -H 'Content-Type: application/json' -H 'If-Match: "revision-1"' -d '{"title":"Updated guide"}'
curl -si -X PUT http://127.0.0.1:19811/document -H 'Content-Type: application/json' -H 'If-Match: "revision-1"' -d '{"title":"Old edit"}'
curl -si -X PUT http://127.0.0.1:19811/document -H 'Content-Type: application/json' -d '{"title":"Unchecked edit"}'
```

No servidor recém-iniciado, o GET devolve `"revision-1"`. O primeiro PUT aceita a revisão e devolve `"revision-2"`. Repetir a tag antiga devolve `412`. O PUT sem cabeçalho devolve `428`.

## Como conferir o resultado

O teste dispara duas atualizações com a mesma tag e confere que uma vence. Depois lê o documento e confirma que o título persistido é o da requisição aceita. Tags fracas, listas e curinga têm testes separados.

Execute este teste na raiz do repositório.

```bash
dotnet test tests/ConditionalTitle.Tests
```

[Artigo completo](article/ARTICLE.md) · [Código do laboratório](src/ConditionalTitle.Api/Program.cs)

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
