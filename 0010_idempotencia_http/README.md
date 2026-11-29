# 0010 - Idempotência de requisições HTTP no ASP.NET Core

[Português (Brasil)](README.md) · [English](README.en.md) · [Español](README.es.md)

O cliente envia um pedido e perde a resposta. A conexão não informa se o pedido foi gravado. Uma chave ligada à operação permite reenviar a mesma intenção e obter o pedido já criado.

## Pré-requisitos obrigatórios

Instale o [SDK do .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0). A primeira compilação restaura os pacotes pelo NuGet. Instale [curl](https://curl.se/download.html) para enviar as requisições. Os exemplos usam um shell POSIX.

## Início rápido

Na pasta do laboratório, execute.

```bash
dotnet run --project src/IdempotentOrders.Api -- --urls http://127.0.0.1:19810
```

Mantenha o servidor aberto e envie em outro terminal.

```bash
curl -si http://127.0.0.1:19810/orders -H 'Content-Type: application/json' -H 'Idempotency-Key: order-42' -d '{"item":"book","quantity":2}'
curl -si http://127.0.0.1:19810/orders -H 'Content-Type: application/json' -H 'Idempotency-Key: order-42' -d '{"item":"book","quantity":2}'
curl -si http://127.0.0.1:19810/orders -H 'Content-Type: application/json' -H 'Idempotency-Key: order-42' -d '{"item":"book","quantity":3}'
```

Em uma instância nova, as duas primeiras requisições devolvem `201` e `Location: /orders/1`. A segunda traz `Idempotency-Replayed: true`. Alterar a quantidade com a mesma chave devolve `409`.

## Como conferir o resultado

O teste concorrente verifica os oito cabeçalhos Location e confirma que `/orders/2` retorna `404`. Outro caso envia quantidade inválida e depois reaproveita a chave para mostrar que a falha de validação não a ocupou.

Execute este teste na raiz do repositório.

```bash
dotnet test tests/IdempotentOrders.Tests
```

[Artigo completo](article/ARTICLE.md) · [Código do laboratório](src/IdempotentOrders.Api/Program.cs)

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
