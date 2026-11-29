# ViaCEP Logger API - Serilog + Seq Demo

[Português (Brasil)](README.md) · [English](README.en.md) · [Español](README.es.md)

## 📌 Sobre o Projeto

API .NET que demonstra **logging estruturado** usando **Serilog** e **Seq**.
A aplicação consome a API pública do ViaCEP para consultar endereços por CEP, registrando logs estruturados de todas as operações.

[Leia o artigo](article/ARTICLE.md) · [Artigo para LinkedIn](article/ARTICLE_LINKEDIN.md) · [Post para LinkedIn](article/POST_LINKEDIN.md) · [Solução de problemas de Serilog e Seq](../docs/TROUBLESHOOTING_SERILOG_SEQ.md)

### 🎯 Funcionalidades

- ✅ Consulta de CEP via API ViaCEP
- ✅ Logging estruturado com Serilog
- ✅ Visualização de logs com Seq
- ✅ Health check endpoint
- ✅ Swagger UI integrado
- ✅ Redirecionamento automático da raiz para documentação

---

## 🚀 Como Executar

### 📋 Pré-requisitos

- [Docker Desktop ou Docker Engine com Compose v2](https://docs.docker.com/compose/install/) para executar o Seq.
- [SDK do .NET 10](https://dotnet.microsoft.com/pt-br/download/dotnet/10.0) se preferir executar a API fora do container.
- A API de demonstração consulta o ViaCEP pela internet. Os testes da solução usam respostas simuladas.
- Opcional, [VS Code](https://code.visualstudio.com/download) com [REST Client](https://marketplace.visualstudio.com/items?itemName=humao.rest-client) para abrir os arquivos `.http`.

### 🐳 1. Subir a API e o Seq com Docker Compose

```bash
# Entrar na pasta do projeto
cd 0001_serilog_seq_logging

# Subir Seq + sidecar GELF + API
test -f .env || cp .env.example .env
# Edite as credenciais em .env antes de subir.
docker compose up -d --build --wait

# Conferir os serviços
docker compose ps
```

- **API e Swagger**: <http://localhost:8080/>
- **Seq (UI + ingestão HTTP)**: <http://localhost:5341>
- **Sidecar GELF**: escuta em `udp://localhost:12201` (`pb-seq-gelf`)

> **Login no Seq:** usuário e senha vêm do `.env` (`SEQ_ADMIN_USERNAME` / `SEQ_ADMIN_PASSWORD`). No primeiro acesso o Seq **exige trocar a senha**; isso é comportamento do Seq, não erro. As credenciais só valem na criação do volume `seq-data`: alterar o `.env` não redefine um usuário existente. Use a administração do Seq; `docker compose down -v` apaga todos os logs e só deve ser usado após backup, em uma demo descartável.

Depois de gerar requisições, confira no Seq se os eventos chegam com o `tag` `viaceploggerapi`. Se mudar variáveis/ports, recrie os containers (`docker compose down && docker compose up -d --build --wait`).

> Dica: ao executar `dotnet run`, o Serilog ativa o sink HTTP automaticamente (`Seq__UseHttpIngestion=true`), então o sidecar só é necessário dentro de containers.


### 🚀 2. Executar a API fora do container

Na pasta do capítulo, mantenha apenas o Seq em execução pelo Compose.
A API local envia os eventos diretamente ao Seq por HTTP.

```bash
test -f .env || cp .env.example .env
# Edite as credenciais em .env antes de subir.
docker compose up -d --wait seq

# Restaurar dependências
dotnet restore src/ViaCepLogger.Api/ViaCepLogger.Api.csproj

# Executar a aplicação
dotnet run --project src/ViaCepLogger.Api/ViaCepLogger.Api.csproj --launch-profile http
```

**API estará disponível em:**

- **API e Swagger:** <http://localhost:5001/>
- **HTTPS opcional:** <https://localhost:7001/> com `--launch-profile https` e um certificado de desenvolvimento.

---

## 🧪 Testando a API

<a id="-opção-1-arquivo-http-recomendado"></a>

### 🎯 Opção 1 - Arquivo .http (Recomendado)

1. Abra `src/ViaCepLogger.Api/ViaCepLogger.Api.http` no VS Code
2. Ajuste `ViaCepLoggerApiBaseUrl` para a porta usada. O arquivo começa na porta `5001` do perfil local. Para o Compose, use `8080`.
3. Clique em **"Send Request"** acima do endpoint que deseja testar.

<a id="-opção-2-curl"></a>

### 🎯 Opção 2 - cURL

```bash
# Use 8080 para Docker Compose ou 5001 para o perfil local
api_url=http://localhost:8080

curl -i "$api_url/api/cep/health"
curl -i "$api_url/api/cep/01001000"  # CEP válido (200)
curl -i "$api_url/api/cep/00000000"  # CEP bem formado e inexistente (404)
curl -i "$api_url/api/cep/abc123"   # CEP malformado (400)
```

<a id="-opção-3-swagger-ui"></a>

### 🎯 Opção 3 - Swagger UI

1. Abra <http://localhost:5001/> para a API local ou <http://localhost:8080/> para o Compose.
2. Teste os endpoints diretamente na interface

---

## 📊 Visualizando os Logs

### 🔍 No Seq Dashboard

1. **Acesse:** <http://localhost:5341>
2. **Execute** alguns requests na API
3. **Observe** os logs estruturados em tempo real
4. **Use filtros:**
   - `StatusCode = 404` - CEPs não encontrados
   - `@Level = 'Error'` - Apenas erros
   - `RequestPath like '/api/cep%'` - Apenas requests de CEP

### 🔍 No Terminal

Logs também são exibidos no console com formatação colorida e estruturada.

---

## 🛠️ Tecnologias Utilizadas

| Tecnologia | Versão | Propósito |
|------------|--------|-----------|
| .NET | 10 LTS | Framework principal |
| Serilog.AspNetCore / Serilog.Sinks.Seq | 10.0.0 / 9.0.0 | Logging estruturado |
| Seq | - | Dashboard de logs |
| Swagger/OpenAPI | - | Documentação da API |
| ViaCEP API | - | Fonte de dados de CEP |

---

## 🔍 Estrutura do Projeto

```text
0001_serilog_seq_logging/
├── docker-compose.yml              # Seq + sidecar GELF + API
├── .env.example                    # Credenciais do Seq (copie para .env)
└── src/
    └── ViaCepLogger.Api/
        ├── Dockerfile                 # Imagem usada pelo serviço `api`
        ├── ViaCepLogger.Api.http      # Testes HTTP (VS Code)
        ├── Program.cs                 # Configuração da aplicação
        ├── Usings.cs                  # Global usings do projeto
        ├── appsettings.json           # Configurações (Seq em http://localhost:5341)
        ├── Controllers/
        │   └── CepController.cs       # Endpoints da API
        ├── Extensions/
        │   └── SerilogExtensions.cs   # Configuração do Serilog (sink HTTP ou GELF)
        ├── Services/
        │   └── ViaCepService.cs       # Integração com ViaCEP
        ├── Models/
        │   └── ViaCepResponse.cs      # Modelo de dados
        └── Infrastructure/
            └── Converters/
                └── StringToBoolConverter.cs  # ViaCEP devolve "erro": "true" como string
```

---

## 🎯 Endpoints Disponíveis

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| `GET` | `/` | Redireciona para Swagger UI |
| `GET` | `/health` | Verificação de saúde do ASP.NET Core |
| `GET` | `/api/cep/health` | Status exposto pelo controller de CEP |
| `GET` | `/api/cep/{cep}` | Consulta CEP via ViaCEP (400/404/502/504 conforme a causa) |

### 📝 Exemplos de Resposta

**✅ CEP Válido (200):**

```json
{
  "cep": "01001-000",
  "logradouro": "Praça da Sé",
  "bairro": "Sé",
  "localidade": "São Paulo",
  "uf": "SP"
}
```

**❌ CEP Não Encontrado (404):**

```json
{
  "error": "CEP não encontrado",
  "message": "Não foi possível encontrar informações para o CEP 00000000"
}
```

**❌ CEP Inválido (400):**

```json
{
  "error": "Formato de CEP inválido",
  "message": "O CEP deve conter exatamente 8 dígitos numéricos"
}
```

---

## 💡 Sobre Logging Estruturado

Este projeto demonstra as vantagens do logging estruturado sobre logs tradicionais:

- ✅ **Pesquisável:** Filtros por campos específicos
- ✅ **Contextual:** Informações estruturadas sobre cada operação
- ✅ **Correlacionável:** Request ID para rastrear operações
- ✅ **Métricas:** Análise de performance e padrões
- ✅ **Alertas:** Configuração de alertas baseados em condições

---

**Autor:** Eliel Sousa - _Pathbit Academy .NET_
