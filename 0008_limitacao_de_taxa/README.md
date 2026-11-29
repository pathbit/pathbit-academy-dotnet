# Limitação de taxa com 429 e Retry-After no ASP.NET Core

[Português (Brasil)](README.md) · [English](README.en.md) · [Español](README.es.md)

Uma API usa a mesma política de janela fixa para duas rotas de relatórios. Cada rota tem sua própria cota e informa quando tentar novamente depois de esgotá-la.

[Leia o artigo](article/ARTICLE.md) · [Catálogo .NET](../README.md)

## Pré-requisitos

- Obrigatório para executar o laboratório e os testes. [SDK do .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0).
- Para enviar as requisições do guia pelo terminal. [curl](https://curl.se/download.html).

## Começo rápido

Na pasta deste laboratório, inicie a API em loopback.

```bash
dotnet run --project src/ReportRateLimit.Api --no-launch-profile -- --urls http://127.0.0.1:19808
```

## Esgote a cota de uma rota

Em outro terminal, execute as cinco chamadas em sequência em uma janela nova. As duas primeiras respondem `200` e a terceira responde `429` com `Retry-After` em segundos. As chamadas de inventário e sobre a API respondem `200`. Aguarde o período indicado no cabeçalho e consulte o relatório de vendas novamente para observar a renovação das permissões.

```bash
curl -sS -i http://127.0.0.1:19808/reports/sales
curl -sS -i http://127.0.0.1:19808/reports/sales
curl -sS -i http://127.0.0.1:19808/reports/sales
curl -sS -i http://127.0.0.1:19808/reports/inventory
curl -sS -i http://127.0.0.1:19808/about
```

Reinicie a API para começar com cotas sem consumo.

Encerre a API com `Ctrl+C`.

## Execute os testes

Os testes conferem as duas permissões da janela, o cabeçalho da rejeição e o acesso às outras rotas.

```bash
dotnet test ../tests/ReportRateLimit.Tests
```

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
