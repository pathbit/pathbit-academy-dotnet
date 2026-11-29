# Limitação de taxa com 429 e Retry-After no ASP.NET Core

[Português (Brasil)](ARTICLE.md) · [English](ARTICLE.en.md) · [Español](ARTICLE.es.md)

Quando uma rota fica cara sob chamadas repetidas, limite quantas requisições ela aceita e comunique a recusa ao cliente. Este laboratório usa o middleware de limitação de taxa do ASP.NET Core e roda com duas rotas de relatórios no mesmo processo.

## Pré-requisitos obrigatórios

[SDK do .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) · [curl](https://curl.se/download.html)

[Instalação e configuração do laboratório](../README.md)

## Aplique e particione a política

`AddRateLimiter` registra a política `reports`. Como ela depende do endpoint selecionado, o código chama `UseRateLimiter` depois de `UseRouting`. As rotas `/reports/sales` e `/reports/inventory` optam pela política com `RequireRateLimiting`. O nome da rota, definido no servidor com `WithName`, identifica a partição. Assim, cada tipo de relatório recebe duas permissões por janela de 30 segundos. `/about` fica fora dessa política. [Configuração e rotas](../src/ReportRateLimit.Api/Program.cs)

## Devolva um prazo para a próxima tentativa

Com `QueueLimit = 0`, uma requisição recusada recebe `429 Too Many Requests` imediatamente. O limitador de janela fixa disponibiliza `RetryAfter` na concessão recusada. `OnRejected` arredonda o valor para cima e o escreve como segundos inteiros no cabeçalho `Retry-After`. Se outro limitador não oferecer essa estimativa, o cabeçalho é omitido. `Retry-After` informa o tempo de espera. A próxima requisição ainda disputa as permissões daquela janela. [Limitação de taxa no ASP.NET Core](https://learn.microsoft.com/pt-br/aspnet/core/performance/rate-limit?view=aspnetcore-10.0) · [RFC 6585, seção 4](https://www.rfc-editor.org/rfc/rfc6585.html#section-4)

## Observe a separação entre as rotas

Execute três chamadas seguidas para vendas e depois consulte inventário. Com o processo recém-iniciado, as duas primeiras chamadas de vendas devem passar, a terceira deve receber `429` e inventário deve passar na sua própria partição. Os testes verificam essa separação e o cabeçalho sem esperar a janela renovar. [Começo rápido](../README.md) · [Testes do contrato](../../tests/ReportRateLimit.Tests/ReportRateLimitContracts.cs)

## Ajuste a política à carga que você quer controlar

O laboratório divide cotas por rota e por processo. Para dividir cotas por cliente, use uma identidade verificada pelo servidor e execute a autenticação antes da política que a usa. Uma janela fixa pode aceitar rajadas em torno da troca de janela. Para limitar operações simultâneas ou aplicar uma cota compartilhada entre réplicas, escolha um mecanismo que imponha esse limite.

## Show-Me-The-Code

### Opção 1. Execute pelo guia do laboratório

[Guia do laboratório](../README.md)

### Opção 2. Reproduza o caso com o material do laboratório

Esgote a cota de uma rota e confira o `Retry-After` e a disponibilidade da outra. [testes de contrato](../../tests/ReportRateLimit.Tests)

Na raiz do repositório

```bash
dotnet test tests/ReportRateLimit.Tests
```

### Como conferir o resultado

Duas chamadas à mesma rota passam. A terceira devolve `429` e `Retry-After`, enquanto a outra rota ainda atende. O teste demonstra que a cota é particionada e que a resposta dá ao cliente uma indicação de espera.

[Código do teste](../../tests/ReportRateLimit.Tests/ReportRateLimitContracts.cs)

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
