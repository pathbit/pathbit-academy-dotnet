# Cancelamento de requisições e prazos no ASP.NET Core

[Português (Brasil)](README.md) · [English](README.en.md) · [Español](README.es.md)

Uma API de relatórios repassa o cancelamento da requisição até a operação que gera o resultado. Compare uma resposta concluída, um prazo vencido e um cliente que encerra a conexão.

[Leia o artigo](article/ARTICLE.md) · [Catálogo .NET](../README.md)

## Pré-requisitos

- Obrigatório para executar o laboratório e os testes. [SDK do .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0).
- Para enviar as requisições do guia pelo terminal. [curl](https://curl.se/download.html).

## Começo rápido

Na pasta deste laboratório, inicie a API em loopback.

```bash
dotnet run --project src/ReportTimeout.Api --no-launch-profile -- --urls http://127.0.0.1:19807
```

## Compare os três resultados

Em outro terminal, execute as chamadas abaixo. A primeira responde `200` com `completed: 12` e `pending: 3`. A segunda ultrapassa o prazo de um segundo e responde `504`. Na terceira, o próprio curl encerra a espera em 200 ms e apresenta o erro 28. Confira no terminal da API a mensagem `Report generation canceled.` nas duas operações interrompidas.

```bash
curl -sS -i 'http://127.0.0.1:19807/report?delayMs=100'
curl -sS -i 'http://127.0.0.1:19807/report?delayMs=3000'
curl -sS -i --max-time 0.2 'http://127.0.0.1:19807/report?delayMs=3000'
```

Execute sem um depurador anexado. O middleware desativa o prazo nessa situação.

Encerre a API com `Ctrl+C`.

## Execute os testes

Os testes conferem o relatório concluído, o prazo vencido, a rejeição de um tempo inválido e a reação do gerador ao cancelamento do token.

```bash
dotnet test ../tests/ReportTimeout.Tests
```

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
