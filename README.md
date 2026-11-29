# pathbit-academy-dotnet

[Português (Brasil)](README.md) · [English](README.en.md) · [Español](README.es.md)

Conteúdos técnicos sobre .NET publicados pela Pathbit

## Pré-requisitos

- Instale o [SDK do .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) na versão `10.0.100` ou posterior da série `10.0`. A política de seleção está no [global.json](global.json).
- Para os comandos HTTP nos laboratórios. [curl](https://curl.se/download.html).
- Para as bancadas em contêiner dos artigos 0001 e 0003. [Docker com Compose](https://docs.docker.com/get-started/get-docker/).

## Começo rápido

Baixe o ZIP ou clone o repositório com Git. [Baixar o ZIP](https://github.com/pathbit/pathbit-academy-dotnet/archive/refs/heads/master.zip) · [Instalar Git](https://git-scm.com/install/)

Abra um terminal na pasta que contém `PathBit.Academy.DotNet.slnx`. Confira o SDK selecionado e rode a solução de testes. A primeira execução pode baixar pacotes NuGet.

```bash
dotnet --version
dotnet test PathBit.Academy.DotNet.slnx
```

A versão exibida começa com `10.0.`. Caso o SDK não seja encontrado, confira as versões instaladas com `dotnet --list-sdks`. Cada projeto deve terminar com zero testes com falha. Para subir uma API e enviar requisições manualmente, abra o README do laboratório. No PowerShell, use `curl.exe` nos exemplos HTTP.

## 📚 Artigos e laboratórios

### [0001 - Centralizando e organizando logs no .NET com Serilog e Seq](./0001_serilog_seq_logging)

- **Ano:** 2025
- **Autor:** Eliel Sousa
- **Categoria:** .NET / Logging e Observabilidade

Aprenda a implementar logging estruturado em aplicações .NET usando Serilog e Seq. O artigo cobre desde a configuração básica até cenários práticos de troubleshooting, com exemplo completo de uma API que consome serviços externos e registra logs estruturados.

**Tecnologias:** .NET 10 LTS, Serilog, Seq, Docker

---

### [0002 - Versionamento de API no ASP.NET Core](./0002_versionamento_api)

**Categoria:** .NET / APIs

Exemplo executável com duas versões da mesma API (v1 deprecada e v2), rotas por versão na URL, headers `api-supported-versions` / `api-deprecated-versions` e um documento Swagger por versão.

**Tecnologias:** .NET 10 LTS, Microsoft.AspNetCore.Mvc.Versioning, Swashbuckle

---

### [0003 - Liveness e readiness no ASP.NET Core](./0003_liveness_readiness)

**Categoria:** .NET / Observabilidade

Laboratório com duas verificações de saúde e uma dependência HTTP que pode ser interrompida e restaurada no Docker Compose.

**Tecnologias:** .NET 10 LTS, ASP.NET Core Health Checks, Docker Compose

---

### [0004 - Contratos de erro HTTP com Problem Details](./0004_problem_details)

Uma API de prévia de reservas separa validação, produto inexistente, conflito de estoque e falha interna. Compare as respostas HTTP e verifique os campos usados pelo cliente.

**Tecnologias:** .NET 10 LTS, Minimal APIs, RFC 9457

---

### [0005 - Filas limitadas com Channels no ASP.NET Core](./0005_filas_limitadas)

Uma API aceita tarefas em memória, responde com `503` ao saturar e volta a aceitar trabalho quando o consumidor libera espaço. Os testes reproduzem a sobrecarga sem esperas fixas.

**Tecnologias:** .NET 10 LTS, Channels, BackgroundService

---

### [0006 - Output caching com invalidação por tag no ASP.NET Core](./0006_output_cache)

Um catálogo armazena respostas por variante e revisão. A alteração de preço atualiza as respostas relacionadas e preserva uma entrada independente do cache.

**Tecnologias:** .NET 10 LTS, Minimal APIs, ASP.NET Core Output Cache

---

### [0007 - Cancelamento de requisições e prazos no ASP.NET Core](./0007_cancelamento_http)

Uma API de relatórios passa o cancelamento da requisição para a operação que gera o resultado. Compare a conclusão normal, o prazo vencido e a desconexão do cliente.

**Tecnologias:** .NET 10 LTS, CancellationToken, ASP.NET Core Request Timeouts

---

### [0008 - Limitação de taxa com 429 e Retry-After no ASP.NET Core](./0008_limitacao_de_taxa)

Duas rotas de relatórios recebem cotas independentes. Esgote uma cota, confira o cabeçalho `Retry-After` e consulte a outra rota.

**Tecnologias:** .NET 10 LTS, ASP.NET Core Rate Limiting, janela fixa

---

### [0009 - Validação nativa em Minimal APIs no .NET 10](./0009_validacao_minimal_apis)

Uma API de assinaturas valida propriedades e combinações de campos. Compare os erros do contrato com a criação e a leitura de uma assinatura válida.

**Tecnologias:** .NET 10 LTS, DataAnnotations, Minimal APIs

---

### [0010 - Idempotência de requisições HTTP no ASP.NET Core](./0010_idempotencia_http)

Repita a criação de um pedido, confira seu identificador e provoque um conflito ao reaproveitar a chave com outro conteúdo.

**Tecnologias:** .NET 10 LTS, Minimal APIs, xUnit

---

### [0011 - Concorrência otimista com ETag e If-Match](./0011_concorrencia_com_etag)

Abra duas cópias do mesmo documento e confira qual delas pode gravar com a ETag original.

**Tecnologias:** .NET 10 LTS, HTTP condicional, xUnit

---

### [0012 - Outbox transacional com SQLite e .NET](./0012_outbox_transacional)

Grave pedido e evento juntos, simule a perda da confirmação e retome a entrega com o mesmo identificador.

**Tecnologias:** .NET 10 LTS, SQLite, xUnit

---

## 🎯 Sobre o Pathbit Academy

O Pathbit Academy é uma iniciativa da Pathbit para compartilhar conhecimento técnico de qualidade, com foco em aplicações práticas e exemplos reais. Todos os artigos incluem código fonte completo e instruções detalhadas para execução.

## 📖 Como Usar

Cada laboratório tem guia de execução e artigo técnico. Nos seis primeiros, a pasta `article/` também reúne o artigo e o post publicados no LinkedIn, em português do Brasil.

```text
000X_nome_do_artigo/
├── README.md               # Instruções de execução
├── article/
│   ├── ARTICLE.md          # Artigo técnico
│   ├── ARTICLE_LINKEDIN.md # Artigo para LinkedIn
│   └── POST_LINKEDIN.md    # Post para LinkedIn
├── assets/                 # Capturas de execução e diagramas
└── src/                    # Código-fonte do laboratório
```

## 📧 Contato

- **Site:** [Pathbit](https://www.pathbit.com.br/)
- **LinkedIn:** [Pathbit](https://linkedin.com/company/pathbit)

---

## Configuração dos agentes de código

Para recriar a configuração de agentes depois de clonar o repositório, use Node.js 24 ou superior com npm. [Baixar Node.js](https://nodejs.org/en/download).

```console
node .pbai4devs/scripts/sincronizar-agentes/SCRIPT.mjs
node .pbai4devs/scripts/sincronizar-agentes/SCRIPT.mjs --check
```

A seleção fica em `.pbai4devs/project.json`. O segundo comando verifica se os arquivos locais dos agentes estão atualizados.

---

## Contributing and Branch Protection

[Crie um fork no GitHub](https://docs.github.com/pt/pull-requests/how-tos/work-with-forks/fork-a-repo) e clone-o. Faça a alteração no laboratório, mantenha as instruções equivalentes nos três idiomas e rode `dotnet test PathBit.Academy.DotNet.slnx`. Inclua no pull request o comando, o resultado e o laboratório alterado. Use `master` como destino no repositório original.

No clone do fork, ative o hook de autoria com `git config --local core.hooksPath .githooks`.

Para informar um erro ou sugerir um artigo, [abra uma issue](https://github.com/pathbit/pathbit-academy-dotnet/issues).

---

## 📄 License

Distribuído sob a **Licença MIT**. O texto completo está em [LICENSE](./LICENSE).

---

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
