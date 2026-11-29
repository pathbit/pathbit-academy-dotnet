# Registros estructurados con Serilog y Seq

[Português (Brasil)](README.md) · [English](README.en.md) · [Español](README.es.md)

La API consulta ViaCEP y registra eventos estructurados en Seq.

## Requisitos obligatorios

- [Docker con Compose v2](https://docs.docker.com/compose/install/) para iniciar Seq o el laboratorio completo.
- [SDK de .NET 10](https://dotnet.microsoft.com/es-es/download/dotnet/10.0) para ejecutar la API en el equipo o correr las pruebas.
- [curl](https://curl.se/download.html) para enviar las solicitudes de ejemplo. La demostración consulta ViaCEP por internet. Las pruebas usan respuestas simuladas.

## Inicio rápido

En el directorio del laboratorio, copia `.env.example` a `.env` si aún no existe, elige credenciales exclusivas para la demostración e inicia los tres servicios.

```sh
test -f .env || cp .env.example .env
# Edit credentials in .env before starting.
docker compose up -d --build --wait
curl -i http://localhost:8080/api/cep/health
curl -i http://localhost:8080/api/cep/01001000
curl -i http://localhost:8080/api/cep/abc123
```

Abre [Swagger](http://localhost:8080/) y [Seq](http://localhost:5341/). Un volumen nuevo de Seq usa las credenciales de `.env` y puede solicitar un cambio de contraseña en el primer acceso. Filtra por la etiqueta `viaceploggerapi`. Detén el entorno con `docker compose down`, que conserva el volumen.

Para enviar eventos directamente por HTTP, inicia solo Seq con `docker compose up -d --wait seq` y ejecuta `dotnet run --project src/ViaCepLogger.Api --launch-profile http`. La API local usa el puerto `5001`. Ejecuta `dotnet test tests/ViaCepLogger.Tests` desde la raíz del repositorio.

[Lee el artículo](article/ARTICLE.es.md) · [Archivo de solicitudes HTTP](src/ViaCepLogger.Api/ViaCepLogger.Api.http) · [Guía de solución de problemas](../docs/TROUBLESHOOTING_SERILOG_SEQ.es.md) · [Artículo para LinkedIn](article/ARTICLE_LINKEDIN.es.md)

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
