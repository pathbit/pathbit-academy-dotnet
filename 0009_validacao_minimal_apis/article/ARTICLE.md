# Validação nativa em Minimal APIs no .NET 10

[Português (Brasil)](ARTICLE.md) · [English](ARTICLE.en.md) · [Español](ARTICLE.es.md)

Uma assinatura exige um e-mail, um plano reconhecido e uma quantidade válida de lugares. A partir do .NET 10, uma Minimal API pode declarar essas condições no modelo de entrada e validá-las automaticamente antes que o handler seja executado.

## Pré-requisitos obrigatórios

[SDK do .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) · [curl](https://curl.se/download.html)

[Instalação e configuração do laboratório](../README.md)

## Declare as regras de cada propriedade

O laboratório habilita a validação com `AddValidation`. O modelo `CreateSubscription` combina `[Required]` e `[EmailAddress]` para o e-mail, `[Required]` e `[AllowedValues]` para o plano e `[Range(1, 10)]` para `Seats`. `EmailAddress` verifica o formato. Neste laboratório, o armazenamento guarda somente o identificador, o plano e o número de lugares. [Modelo de entrada](../src/SubscriptionValidation.Api/CreateSubscription.cs) · [Validação no ASP.NET Core](https://learn.microsoft.com/pt-br/aspnet/core/fundamentals/validation?view=aspnetcore-10.0)

## Valide a combinação entre campos

Um plano `starter` com quatro lugares pode passar pelas regras individuais. `IValidatableObject.Validate` verifica a combinação e associa a mensagem a `Seats`. O plano `team` permite a mesma quantidade, pois o limite geral é de dez lugares. Escreva essa regra no modelo quando ela depende dos valores recebidos. Verificações que dependem de dados do sistema, como disponibilidade ou unicidade, também precisam de proteção na operação que persiste o estado.

## Observe o contrato HTTP

Se o JSON puder ser convertido no modelo, mas uma regra falhar, o pipeline devolve `400` com um objeto `errors` e não executa a gravação. `AddProblemDetails` adiciona um `traceId` que pode ser correlacionado com a requisição. Um JSON malformado falha durante o binding, antes dessa validação de modelo. Quando a entrada é aceita, o handler cria a assinatura e responde `201` com o cabeçalho `Location`. [Configuração e rotas](../src/SubscriptionValidation.Api/Program.cs) · [Artigo sobre Problem Details](../../0004_problem_details/article/ARTICLE.md)

## Confira o resultado e o efeito no estado

No exercício, envie a assinatura `starter` com quatro lugares e depois envie a mesma quantidade no plano `team`. O teste de rejeição também consulta `/subscriptions/1` em uma instância vazia para verificar que a operação inválida não criou a primeira assinatura. [Começo rápido](../README.md) · [Testes do contrato](../../tests/SubscriptionValidation.Tests/SubscriptionValidationContracts.cs)

## Show-Me-The-Code

### Opção 1. Execute pelo guia do laboratório

[Guia do laboratório](../README.md)

### Opção 2. Reproduza o caso com o material do laboratório

Verifique que a entrada inválida devolve erros e deixa o armazenamento sem a primeira assinatura. [testes de contrato](../../tests/SubscriptionValidation.Tests)

Na raiz do repositório

```bash
dotnet test tests/SubscriptionValidation.Tests
```

### Como conferir o resultado

Um plano `starter` com quatro lugares falha com um erro em `Seats` e deixa o armazenamento vazio. O plano `team` com a mesma quantidade retorna `201`. Confira o `Location` e consulte a assinatura criada para comparar o contrato com o estado gravado.

[Código do teste](../../tests/SubscriptionValidation.Tests/SubscriptionValidationContracts.cs)

Próximo artigo · [Idempotência de requisições HTTP no ASP.NET Core](../../0010_idempotencia_http/article/ARTICLE.md)

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
