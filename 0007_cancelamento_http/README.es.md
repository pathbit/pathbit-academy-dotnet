# Cancelación de solicitudes y plazos en ASP.NET Core

[Português (Brasil)](README.md) · [English](README.en.md) · [Español](README.es.md)

Una API de informes propaga la cancelación de la solicitud hasta la operación que genera el resultado. Compara una respuesta completada, un plazo vencido y un cliente que cierra la conexión.

[Lee el artículo](article/ARTICLE.es.md) · [Catálogo .NET](../README.es.md)

## Requisitos previos

- Obligatorio para ejecutar el laboratorio y las pruebas. [SDK de .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0).
- Para enviar las solicitudes HTTP de la guía desde la terminal. [curl](https://curl.se/download.html).

## Inicio rápido

Desde la carpeta del laboratorio, inicia la API en la interfaz de loopback.

```bash
dotnet run --project src/ReportTimeout.Api --no-launch-profile -- --urls http://127.0.0.1:19807
```

## Compara los tres resultados

En otra terminal, realiza las siguientes solicitudes. La primera responde `200` con `completed: 12` y `pending: 3`. La segunda supera el plazo de un segundo y responde `504`. En la tercera, curl deja de esperar a los 200 ms y muestra el error 28. Busca `Report generation canceled.` en la terminal de la API para las dos operaciones interrumpidas.

```bash
curl -sS -i 'http://127.0.0.1:19807/report?delayMs=100'
curl -sS -i 'http://127.0.0.1:19807/report?delayMs=3000'
curl -sS -i --max-time 0.2 'http://127.0.0.1:19807/report?delayMs=3000'
```

Ejecuta sin un depurador conectado. El middleware desactiva el plazo cuando hay un depurador conectado.

Detén la API con `Ctrl+C`.

## Ejecuta las pruebas

Las pruebas comprueban el informe completado, el plazo vencido, el rechazo de un tiempo inválido y la reacción del generador a la cancelación del token.

```bash
dotnet test ../tests/ReportTimeout.Tests
```

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
