# Versionamento de API no ASP.NET Core

[Português (Brasil)](ARTICLE.md) · [English](ARTICLE.en.md) · [Español](ARTICLE.es.md)

Uma mudança de rota ou de tipo no JSON pode quebrar aplicações que já usam uma API. Neste laboratório, dois contratos convivem no mesmo serviço. O cliente escolhe a versão no caminho da requisição, e o Swagger mostra as operações disponíveis em cada uma.

## Pré-requisitos obrigatórios

[SDK do .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) · [curl](https://curl.se/download.html)

[Instalação e configuração do laboratório](../README.md)

## Defina o contrato de cada versão

Em `Program.cs`, `AddApiVersioning` registra o versionamento. O atributo `[ApiVersion]` declara as versões atendidas pelo controller. O trecho `v{version:apiVersion}` da rota lê a versão informada no caminho. Quando uma ação implementa um contrato específico, `[MapToApiVersion]` liga a ação à versão correspondente.

O `UserController` muda a rota de busca por id de `/api/v1/users/{id}` para `/api/v2/users/id/{id}`. No `CustomerController`, a v1 devolve `document` como string e a v2 como número. Essa é uma quebra de contrato deliberada para o laboratório. Identificadores que podem ter zeros à esquerda devem conservar a representação textual.

## Rode os dois contratos

Com o SDK do .NET 10 instalado, rode os comandos a partir da pasta do capítulo.

```bash
dotnet run --project src/Api --launch-profile http
```

Em outro terminal, compare os tipos e os cabeçalhos.

```bash
curl -i http://localhost:7000/api/v1/customers/1
curl -i http://localhost:7000/api/v2/customers/1
curl -i http://localhost:7000/api/v3/users
```

As duas primeiras respostas são `200 OK`. A v1 informa o documento como `"123.456.789-00"`, enquanto a v2 o representa como `12345678900`. A consulta à v3 retorna `400` com `UnsupportedApiVersion` nesta implementação. Em rotas versionadas, `ReportApiVersions` expõe a v2 em `api-supported-versions` e a v1 em `api-deprecated-versions`.

Use os comandos do [guia](../README.md) para reproduzir o exemplo. Observe os cabeçalhos de versionamento e o tipo do campo do documento.

![Terminal com duas respostas 200, tipos distintos para document e o erro UnsupportedApiVersion da v3](../assets/01_contratos_v1_v2.png)

Com a API em execução, use `dotnet run --file examples/VerifyContracts.cs` na pasta do módulo para repetir as verificações. Passar uma URL de loopback após `--` permite usar outra porta. O script confirma o que o consumidor recebe e a rota que cada documento Swagger anuncia. [Instruções do verificador](../README.md#confira-os-contratos-com-um-comando).

## Publique uma descrição por versão

Abra o [Swagger local](http://localhost:7000/swagger) em ambiente `Development` e alterne entre `V1` e `V2`. `AddVersionedApiExplorer` agrupa as ações por versão e substitui o parâmetro na URL. `ConfigureSwaggerOptions` registra um documento para cada grupo. O documento correspondente mostra a rota de usuário por id e o tipo de `document` daquele contrato.

Consulte cada arquivo OpenAPI para comparar as rotas de usuário e os esquemas de cada contrato.

![Terminal com os documentos Swagger da v1 e da v2, caminhos diferentes para busca por id e document como string e integer](../assets/02_swagger_por_versao.png)

A depreciação mantém a v1 acessível e sinaliza a migração. Para planejar a remoção, informe aos clientes quais operações mudam, publique um prazo e verifique quem ainda consome a v1 antes de desligá-la.

O exemplo usa `Microsoft.AspNetCore.Mvc.Versioning` 5.1 para preservar o comportamento original do laboratório. Para novas APIs, a biblioteca é mantida como `Asp.Versioning.Mvc`. [Guia de migração do projeto API Versioning](https://github.com/dotnet/aspnet-api-versioning/wiki/Migration).

[Instruções e tabela de rotas do exemplo](../README.md)

## Show-Me-The-Code

### Opção 1. Execute pelo guia do laboratório

[Guia do laboratório](../README.md)

### Opção 2. Reproduza o caso com o material do laboratório

Confira o tipo de `document` e os cabeçalhos de versão nas duas rotas. [testes de contrato](../../tests/ApiVersioning.Tests)

Na raiz do repositório

```bash
dotnet test tests/ApiVersioning.Tests
```

### Como conferir o resultado

O mesmo cliente lê `document` como texto na v1 e como número na v2. O teste HTTP confere os cabeçalhos de versão e o `400` da v3. Abra também os dois documentos Swagger para ver quais rotas cada contrato anuncia.

[Código do teste](../../tests/ApiVersioning.Tests/ApiVersioningHttpTests.cs)

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
