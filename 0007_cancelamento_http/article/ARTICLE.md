# Cancelamento de requisições e prazos no ASP.NET Core

[Português (Brasil)](ARTICLE.md) · [English](ARTICLE.en.md) · [Español](ARTICLE.es.md)

Se o cliente fecha a conexão ou o prazo da API termina, a geração de um relatório pode perder a utilidade. Em ASP.NET Core, o código que executa o trabalho precisa observar o token da requisição para liberar recursos assim que for possível.

## Pré-requisitos obrigatórios

[SDK do .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) · [curl](https://curl.se/download.html)

[Instalação e configuração do laboratório](../README.md)

## Defina um prazo para a rota

O aplicativo registra uma política de um segundo com `AddRequestTimeouts` e chama `UseRequestTimeouts` depois de `UseRouting`. A rota `GET /report` seleciona essa política com `WithRequestTimeout("report")`. O valor `delayMs` simula a duração da operação e aceita valores de 0 a 5000. [Configuração e rota](../src/ReportTimeout.Api/Program.cs)

## Propague o cancelamento

O argumento `CancellationToken` da Minimal API recebe `HttpContext.RequestAborted`. O middleware associa o prazo ao cancelamento da requisição antes de executar o handler. A rota passa esse token para `GenerateAsync`, que por sua vez o passa para `Task.Delay`. Ao detectar o cancelamento, a operação registra o evento e relança a exceção para que o middleware trate a resposta. Com o prazo vencido, uma resposta ainda não iniciada e o cliente conectado, o comportamento padrão desse middleware é devolver `504`. [Gerador de relatório](../src/ReportTimeout.Api/ReportGenerator.cs) · [Middleware de tempo limite do ASP.NET Core](https://learn.microsoft.com/pt-br/aspnet/core/performance/timeouts?view=aspnetcore-10.0)

## Distinga o prazo da desconexão

Quando o limite do curl vence primeiro, o erro 28 pertence ao cliente. Nessa execução, a conexão é encerrada e a API observa o cancelamento do mesmo trabalho. Consulte o log para confirmar que o gerador recebeu o sinal. O tempo medido na linha de comando depende da rede local e do escalonamento do sistema. [Começo rápido](../README.md) · [Testes do contrato](../../tests/ReportTimeout.Tests/ReportTimeoutContracts.cs)

## Aplique o mesmo fluxo às dependências

Em uma API real, passe o token para clientes HTTP e operações de banco que aceitem cancelamento. Em um cálculo longo, verifique o sinal em pontos onde seja possível parar com segurança. Se a operação já gravou dados, determine como preservar a consistência e como identificar uma repetição. O cancelamento é cooperativo e efeitos já confirmados exigem tratamento próprio.

## Show-Me-The-Code

### Opção 1. Execute pelo guia do laboratório

[Guia do laboratório](../README.md)

### Opção 2. Reproduza o caso com o material do laboratório

Compare um relatório concluído, o prazo excedido e o cancelamento pelo cliente. [testes de contrato](../../tests/ReportTimeout.Tests)

Na raiz do repositório

```bash
dotnet test tests/ReportTimeout.Tests
```

### Como conferir o resultado

Um relatório rápido deve devolver `200`, e um que ultrapassa o prazo da rota deve devolver `504`. O teste de cancelamento confere que o token chega ao gerador e interrompe o trabalho. Use o exercício HTTP para observar também a desconexão do cliente.

[Código do teste](../../tests/ReportTimeout.Tests/ReportTimeoutContracts.cs)

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
