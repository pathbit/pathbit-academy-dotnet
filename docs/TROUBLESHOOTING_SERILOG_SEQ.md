# Solução de problemas com Serilog e Seq

[Português (Brasil)](TROUBLESHOOTING_SERILOG_SEQ.md) · [English](TROUBLESHOOTING_SERILOG_SEQ.en.md) · [Español](TROUBLESHOOTING_SERILOG_SEQ.es.md)

Execute os comandos na pasta `0001_serilog_seq_logging`. O guia do laboratório lista as instalações obrigatórias e os links para download. [Laboratório de Serilog e Seq](../0001_serilog_seq_logging/README.md)

## A restauração do NuGet demora ou retorna NU1301

O erro `NU1301` pode indicar falha na leitura de uma origem de pacotes. Teste o acesso ao feed, veja as origens configuradas e restaure o projeto com logging de diagnóstico.

```sh
curl -fsS --max-time 15 https://api.nuget.org/v3/index.json -o /dev/null
dotnet nuget list source
dotnet restore src/ViaCepLogger.Api/ViaCepLogger.Api.csproj --verbosity diagnostic
```

Se o feed estiver inacessível, verifique DNS, proxy, firewall e certificados no ambiente de execução. Compare a origem com o `nuget.config` do laboratório. Para usar um mirror da organização, siga o mecanismo de credenciais daquele feed. As versões dos pacotes estão no projeto.

Quando o feed voltar a responder, limpe apenas o cache HTTP caso o NuGet ainda use metadados desatualizados. Isso preserva os pacotes já baixados.

```sh
dotnet nuget locals http-cache --clear
dotnet restore src/ViaCepLogger.Api/ViaCepLogger.Api.csproj
```

Se a restauração concluir e o compilador ainda apontar um namespace Serilog ausente, limpe e compile o mesmo projeto. [NU1301](https://learn.microsoft.com/pt-br/nuget/reference/errors-and-warnings/nu1301) · [Caches do NuGet](https://learn.microsoft.com/pt-br/nuget/consume-packages/managing-the-global-packages-and-cache-folders)

```sh
dotnet clean src/ViaCepLogger.Api/ViaCepLogger.Api.csproj
dotnet build src/ViaCepLogger.Api/ViaCepLogger.Api.csproj --no-restore
```

## Docker indisponível ou porta 5341 ocupada

Rode `docker version` e `docker context show`. Se o servidor estiver indisponível, abra o Docker Desktop ou inicie o serviço do Docker Engine e confira o contexto selecionado. [Diagnóstico do Docker](https://docs.docker.com/engine/daemon/troubleshoot/)

Use `docker ps --filter publish=5341` para localizar um container na porta. No macOS ou Linux, `lsof -nP -iTCP:5341 -sTCP:LISTEN` também identifica uma aplicação local. Se as duas aplicações precisarem rodar, escolha outra porta de host, como `127.0.0.1:5342:80` no Compose. Use a porta nova para abrir o Seq e para `Seq__ServerUrl` ao executar a API no host. O sidecar continua acessando `http://seq:80` na rede interna. [Configuração do Compose](../0001_serilog_seq_logging/docker-compose.yml)

## A API não responde ou o Seq não recebe eventos

No Compose, confira os três serviços. A API está na porta 8080. O perfil HTTP fora do Docker usa a porta 5001 e o perfil HTTPS usa a porta 7001.

```sh
docker compose ps
docker compose logs --tail 80 seq seq-gelf api
curl -fsS http://127.0.0.1:5341/health
curl -i http://127.0.0.1:8080/api/cep/health
curl -i http://127.0.0.1:8080/api/cep/abc123
```

A verificação do controller retorna `200`. O CEP inválido retorna `400` sem consultar o ViaCEP. No Seq, filtre pela tag `viaceploggerapi`. Se os eventos aparecerem no console e faltem no Seq, confira a entrada GELF no Compose. Para a API rodando no host, verifique `Seq:ServerUrl`, `Seq:UseHttpIngestion` e `Seq:ApiKey`. Quando a ingestão exigir chave, configure-a no componente que envia os eventos. A credencial de primeiro acesso do Seq só entra em vigor na criação do volume de dados. [Configuração da aplicação](../0001_serilog_seq_logging/src/ViaCepLogger.Api/appsettings.json) · [Seq no Docker](https://datalust.co/docs/getting-started?platform=docker)

## Compilação e uso de memória

Após restaurar os pacotes, `dotnet build --no-restore` evita resolver as dependências novamente. Em uma solução com vários projetos, `dotnet build -m` permite compilar projetos independentes em paralelo. Se precisar de um limite de memória para Seq, defina-o no Compose e monitore a inicialização e a ingestão de eventos com uma carga representativa.

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
