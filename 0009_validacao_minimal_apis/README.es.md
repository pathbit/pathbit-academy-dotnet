# Validación nativa en APIs mínimas de .NET 10

[Português (Brasil)](README.md) · [English](README.en.md) · [Español](README.es.md)

Una API de suscripciones valida el JSON recibido, explica qué campos necesitan corrección y crea la suscripción cuando la entrada es válida.

[Lee el artículo](article/ARTICLE.es.md) · [Catálogo .NET](../README.es.md)

## Requisitos previos

- Obligatorio para ejecutar el laboratorio y las pruebas. [SDK de .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0).
- Para enviar las solicitudes HTTP de la guía desde la terminal. [curl](https://curl.se/download.html).

## Inicio rápido

Desde la carpeta del laboratorio, inicia la API en la interfaz de loopback.

```bash
dotnet run --project src/SubscriptionValidation.Api --no-launch-profile -- --urls http://127.0.0.1:19809
```

## Compara las respuestas de validación y creación

En otra terminal, realiza las solicitudes justo después de iniciar la API. La primera devuelve `400` con errores en `Email`, `Plan` y `Seats`. La segunda también devuelve `400`, con un error en `Seats` porque el plan `starter` admite hasta tres plazas. La tercera devuelve `201` con la ubicación `/subscriptions/1`. La última recupera la nueva suscripción.

```bash
curl -sS -i http://127.0.0.1:19809/subscriptions \
  -H 'Content-Type: application/json' -d '{"email":"invalid","plan":"unknown","seats":0}'
curl -sS -i http://127.0.0.1:19809/subscriptions \
  -H 'Content-Type: application/json' -d '{"email":"reader@example.test","plan":"starter","seats":4}'
curl -sS -i http://127.0.0.1:19809/subscriptions \
  -H 'Content-Type: application/json' -d '{"email":"reader@example.test","plan":"team","seats":4}'
curl -sS -i http://127.0.0.1:19809/subscriptions/1
```

Las respuestas de validación usan `application/problem+json` e incluyen `errors` y `traceId`. El almacenamiento está en memoria. Usa la dirección de `Location` si la API ya aceptó otras suscripciones.

Detén la API con `Ctrl+C`.

## Ejecuta las pruebas

Las pruebas comprueban las claves de los errores, la regla que combina varios campos, que la entrada inválida no se guarde y que se pueda recuperar el recurso creado.

```bash
dotnet test ../tests/SubscriptionValidation.Tests
```

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
