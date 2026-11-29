# Outbox transacional com SQLite e .NET

[Português (Brasil)](ARTICLE.md) · [English](ARTICLE.en.md) · [Español](ARTICLE.es.md)

O serviço salva um pedido e precisa enviar um evento. Se ele cair entre os dois passos, o pedido existe e o evento se perde. A outbox grava a intenção de publicar junto com o pedido e permite que a entrega seja retomada.

## Pré-requisitos obrigatórios

Instale o [SDK do .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0). A primeira compilação restaura os pacotes pelo NuGet.

## Grave o pedido e o evento na mesma transação

O produtor insere o pedido e um evento com ID estável. As duas gravações são confirmadas juntas. Se o ID do evento já existir por erro, a transação desfaz o pedido novo. O relay só lê eventos pendentes que já foram gravados.

## Confirme a entrega depois do efeito

A entrega e a confirmação são passos separados. Se a confirmação se perder depois que o consumidor gravou o efeito, o evento continua pendente e pode ser entregue de novo. A chave única no consumidor mantém um efeito por ID. O exemplo usa tabelas SQLite para reproduzir o intervalo entre os passos, com um único relay local.

## Acompanhe o mesmo ID nos dois lados

Depois da primeira tentativa, ainda existe uma linha pendente na outbox e o consumidor já tem uma linha para o evento. Na segunda tentativa, o ID repetido coincide com a chave do consumidor. O efeito permanece registrado uma vez e só a confirmação muda. Com um broker, preserve esse ID no envelope e confirme a mensagem depois de gravar o efeito e a prova de que ele já foi aplicado.

## Show-Me-The-Code

### Opção 1. Execute pelo guia do laboratório

[Guia do laboratório](../README.md)

Em `lose-ack`, a primeira tentativa informa `ack_lost` e deixa um pendente. A segunda informa `acknowledged`. O relatório termina com zero pendentes e uma só entrega registrada.

### Opção 2. Confira o caso isolado

Execute este teste na raiz do repositório.

```bash
dotnet test tests/OrderOutbox.Tests
```

[Código do laboratório](../src/OrderOutbox/OutboxStore.cs) · [Testes automatizados](../../tests/OrderOutbox.Tests/OutboxContracts.cs)

### Como conferir o resultado

O teste fecha e reabre um arquivo SQLite entre as tentativas. Ele confirma que o evento pode ser retomado sem duplicar o efeito. Outro teste injeta uma falha ao inserir o evento e verifica o rollback do pedido.

## Referências e continuidade

[Capítulo anterior](../../0011_concorrencia_com_etag/article/ARTICLE.md) · [SQLite transactions](https://www.sqlite.org/lang_transaction.html) · [Transactional Outbox · Microsoft Learn](https://learn.microsoft.com/en-us/samples/azure-samples/cosmos-db-design-patterns/transactional-outbox/) · [Continue no catálogo da trilha](../../README.md)

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
