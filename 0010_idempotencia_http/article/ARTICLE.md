# Idempotência de requisições HTTP no ASP.NET Core

[Português (Brasil)](ARTICLE.md) · [English](ARTICLE.en.md) · [Español](ARTICLE.es.md)

O cliente envia um pedido e perde a resposta. A conexão não informa se o pedido foi gravado. Uma chave ligada à operação permite reenviar a mesma intenção e obter o pedido já criado.

## Pré-requisitos obrigatórios

Instale o [SDK do .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0). A primeira compilação restaura os pacotes pelo NuGet. Instale [curl](https://curl.se/download.html) para enviar as requisições. Os exemplos usam um shell POSIX.

## Associe a chave ao conteúdo da operação

O cliente escolhe a chave uma vez. O servidor valida o pedido antes de reservar a chave e guarda o corpo interpretado junto com o resultado. Repetir a mesma chave e os mesmos campos devolve o mesmo `Location`. Se a quantidade mudar, o serviço devolve `409` e preserva o pedido original.

## Faça a gravação e a deduplicação na mesma fronteira

No laboratório, um lock protege a leitura e a gravação no mesmo processo. O teste envia oito requisições concorrentes e espera um único pedido. Em um serviço com réplicas, use armazenamento compartilhado, uma restrição de unicidade por cliente e operação e uma transação que grave o efeito e o comprovante juntos. Defina uma janela de retenção que cubra os retries que você promete.

## Conserve a identidade da operação

Se o cliente perde a resposta do primeiro `POST`, ele ainda tem a chave que enviou. Enquanto o pedido for a mesma operação, mantém a chave e o conteúdo. O segundo `201` carrega o mesmo `Location`. Um pedido realmente novo recebe uma nova chave. Em produção, vincule a chave à identidade do cliente e guarde o pedido e o resultado em armazenamento durável dentro da mesma transação.

## Show-Me-The-Code

### Opção 1. Execute pelo guia do laboratório

[Guia do laboratório](../README.md)

Em uma instância nova, as duas primeiras requisições devolvem `201` e `Location: /orders/1`. A segunda traz `Idempotency-Replayed: true`. Alterar a quantidade com a mesma chave devolve `409`.

### Opção 2. Confira o caso isolado

Execute este teste na raiz do repositório.

```bash
dotnet test tests/IdempotentOrders.Tests
```

[Código do laboratório](../src/IdempotentOrders.Api/Program.cs) · [Testes automatizados](../../tests/IdempotentOrders.Tests/OrderContracts.cs)

### Como conferir o resultado

O teste concorrente verifica os oito cabeçalhos Location e confirma que `/orders/2` retorna `404`. Outro caso envia quantidade inválida e depois reaproveita a chave para mostrar que a falha de validação não a ocupou.

## Referências e continuidade

[Capítulo anterior](../../0009_validacao_minimal_apis/article/ARTICLE.md) · [RFC 9110 §9.2.2](https://www.rfc-editor.org/rfc/rfc9110.html#section-9.2.2) · [Amazon Builders’ Library](https://aws.amazon.com/builders-library/making-retries-safe-with-idempotent-APIs/) · [Continue no catálogo da trilha](../../README.md)

Próximo artigo · [Concorrência otimista com ETag e If-Match](../../0011_concorrencia_com_etag/article/ARTICLE.md)

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
