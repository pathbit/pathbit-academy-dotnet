# 0012 - Outbox transacional com SQLite e .NET

[Português (Brasil)](README.md) · [English](README.en.md) · [Español](README.es.md)

O serviço salva um pedido e precisa enviar um evento. Se ele cair entre os dois passos, o pedido existe e o evento se perde. A outbox grava a intenção de publicar junto com o pedido e permite que a entrega seja retomada.

## Pré-requisitos obrigatórios

Instale o [SDK do .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0). A primeira compilação restaura os pacotes pelo NuGet.

## Início rápido

Na pasta do laboratório, execute.

```bash
dotnet run --project src/OrderOutbox -- lose-ack
dotnet run --project src/OrderOutbox -- normal
```

Em `lose-ack`, a primeira tentativa informa `ack_lost` e deixa um pendente. A segunda informa `acknowledged`. O relatório termina com zero pendentes e uma só entrega registrada.

## Como conferir o resultado

O teste fecha e reabre um arquivo SQLite entre as tentativas. Ele confirma que o evento pode ser retomado sem duplicar o efeito. Outro teste injeta uma falha ao inserir o evento e verifica o rollback do pedido.

Execute este teste na raiz do repositório.

```bash
dotnet test tests/OrderOutbox.Tests
```

[Artigo completo](article/ARTICLE.md) · [Código do laboratório](src/OrderOutbox/OutboxStore.cs)

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
