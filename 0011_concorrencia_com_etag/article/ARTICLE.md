# Concorrência otimista com ETag e If-Match

[Português (Brasil)](ARTICLE.md) · [English](ARTICLE.en.md) · [Español](ARTICLE.es.md)

Duas pessoas abrem a mesma versão de um documento. A primeira salva um título novo. A segunda ainda edita a versão anterior e pode apagar aquela mudança ao salvar. Uma precondição permite ao serviço conferir qual versão o cliente editou.

## Pré-requisitos obrigatórios

Instale o [SDK do .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0). A primeira compilação restaura os pacotes pelo NuGet. Instale [curl](https://curl.se/download.html) para enviar as requisições. Os exemplos usam um shell POSIX.

## Leve a revisão lida até a requisição de escrita

O GET devolve uma tag forte ligada à revisão. O PUT usa `If-Match` para declarar a versão esperada. Sem cabeçalho, o laboratório devolve `428`. Uma tag válida que não coincide, inclusive uma tag fraca, devolve `412`. O cliente deve reler o documento e decidir como combinar as mudanças.

## Torne a comparação parte da atualização

O armazenamento compara e grava sob o mesmo lock. Em um banco, faça a condição de versão na própria operação de escrita. Uma lista de tags aceita qualquer correspondência forte. O curinga `*` exige apenas que exista uma representação, então quem precisa evitar sobrescrita deve enviar a tag específica que leu.

## Um 412 pede uma nova leitura

Dois editores leem `revision-1`. O primeiro conclui e a resposta mostra `revision-2`. O segundo ainda descreve a versão antiga. Ao receber `412`, a interface consulta o estado atual e dá à pessoa a chance de revisar a própria mudança. Trocar a ETag e reenviar em silêncio apagaria justamente a edição que o controle buscava preservar.

## Show-Me-The-Code

### Opção 1. Execute pelo guia do laboratório

[Guia do laboratório](../README.md)

No servidor recém-iniciado, o GET devolve `"revision-1"`. O primeiro PUT aceita a revisão e devolve `"revision-2"`. Repetir a tag antiga devolve `412`. O PUT sem cabeçalho devolve `428`.

### Opção 2. Confira o caso isolado

Execute este teste na raiz do repositório.

```bash
dotnet test tests/ConditionalTitle.Tests
```

[Código do laboratório](../src/ConditionalTitle.Api/Program.cs) · [Testes automatizados](../../tests/ConditionalTitle.Tests/TitleContracts.cs)

### Como conferir o resultado

O teste dispara duas atualizações com a mesma tag e confere que uma vence. Depois lê o documento e confirma que o título persistido é o da requisição aceita. Tags fracas, listas e curinga têm testes separados.

## Referências e continuidade

[Capítulo anterior](../../0010_idempotencia_http/article/ARTICLE.md) · [RFC 9110 §13.1.1](https://www.rfc-editor.org/rfc/rfc9110.html#section-13.1.1) · [RFC 6585 §3](https://www.rfc-editor.org/rfc/rfc6585.html#section-3) · [Continue no catálogo da trilha](../../README.md)

Próximo artigo · [Outbox transacional com SQLite e .NET](../../0012_outbox_transacional/article/ARTICLE.md)

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
