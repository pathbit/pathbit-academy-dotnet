# Validação nativa em Minimal APIs no .NET 10

[Português (Brasil)](README.md) · [English](README.en.md) · [Español](README.es.md)

Uma API de assinaturas valida o JSON de entrada, explica quais campos precisam de correção e grava a assinatura quando a entrada é válida.

[Leia o artigo](article/ARTICLE.md) · [Catálogo .NET](../README.md)

## Pré-requisitos

- Obrigatório para executar o laboratório e os testes. [SDK do .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0).
- Para enviar as requisições do guia pelo terminal. [curl](https://curl.se/download.html).

## Começo rápido

Na pasta deste laboratório, inicie a API em loopback.

```bash
dotnet run --project src/SubscriptionValidation.Api --no-launch-profile -- --urls http://127.0.0.1:19809
```

## Compare as respostas de validação e criação

Em outro terminal, execute as chamadas abaixo logo após iniciar a API. A primeira recebe `400` com erros em `Email`, `Plan` e `Seats`. A segunda também recebe `400`, com um erro de `Seats` porque o plano `starter` admite até três lugares. A terceira recebe `201` com a localização `/subscriptions/1`. A última recupera a assinatura criada.

```bash
curl -sS -i http://127.0.0.1:19809/subscriptions \
  -H 'Content-Type: application/json' -d '{"email":"invalid","plan":"unknown","seats":0}'
curl -sS -i http://127.0.0.1:19809/subscriptions \
  -H 'Content-Type: application/json' -d '{"email":"reader@example.test","plan":"starter","seats":4}'
curl -sS -i http://127.0.0.1:19809/subscriptions \
  -H 'Content-Type: application/json' -d '{"email":"reader@example.test","plan":"team","seats":4}'
curl -sS -i http://127.0.0.1:19809/subscriptions/1
```

As respostas de validação usam `application/problem+json` e incluem `errors` e `traceId`. O armazenamento é em memória. Use o endereço retornado em `Location` se a API já tiver aceitado outras assinaturas.

Encerre a API com `Ctrl+C`.

## Execute os testes

Os testes conferem as chaves dos erros, a regra que combina campos, a ausência de gravação da entrada inválida e a leitura do recurso criado.

```bash
dotnet test ../tests/SubscriptionValidation.Tests
```

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
