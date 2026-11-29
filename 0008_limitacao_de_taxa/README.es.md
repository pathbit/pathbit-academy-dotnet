# Limitación de tasa con 429 y Retry-After en ASP.NET Core

[Português (Brasil)](README.md) · [English](README.en.md) · [Español](README.es.md)

Una API usa la misma política de ventana fija en dos endpoints de informes. Cada uno tiene su propia cuota e indica cuándo reintentar después de agotarla.

[Lee el artículo](article/ARTICLE.es.md) · [Catálogo .NET](../README.es.md)

## Requisitos previos

- Obligatorio para ejecutar el laboratorio y las pruebas. [SDK de .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0).
- Para enviar las solicitudes HTTP de la guía desde la terminal. [curl](https://curl.se/download.html).

## Inicio rápido

Desde la carpeta del laboratorio, inicia la API en la interfaz de loopback.

```bash
dotnet run --project src/ReportRateLimit.Api --no-launch-profile -- --urls http://127.0.0.1:19808
```

## Agota la cuota de un endpoint

En otra terminal, realiza las cinco solicitudes seguidas en una ventana nueva. Las dos primeras devuelven `200` y la tercera devuelve `429` con `Retry-After` en segundos. Las de inventario e información de la API devuelven `200`. Espera el tiempo indicado en la cabecera y consulta de nuevo el informe de ventas para ver cómo se renuevan los permisos.

```bash
curl -sS -i http://127.0.0.1:19808/reports/sales
curl -sS -i http://127.0.0.1:19808/reports/sales
curl -sS -i http://127.0.0.1:19808/reports/sales
curl -sS -i http://127.0.0.1:19808/reports/inventory
curl -sS -i http://127.0.0.1:19808/about
```

Reinicia la API para empezar con cuotas sin consumir.

Detén la API con `Ctrl+C`.

## Ejecuta las pruebas

Las pruebas comprueban los dos permisos de la ventana, la cabecera del rechazo y el acceso a los otros endpoints.

```bash
dotnet test ../tests/ReportRateLimit.Tests
```

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
