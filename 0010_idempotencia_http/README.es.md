# 0010 - Idempotencia de solicitudes HTTP en ASP.NET Core

[Português (Brasil)](README.md) · [English](README.en.md) · [Español](README.es.md)

El cliente envía un pedido y pierde la respuesta. El fallo de conexión no indica si el pedido se guardó. Una clave asociada a la operación permite reenviar la intención y obtener el pedido ya creado.

## Requisitos obligatorios

Instala el [SDK de .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0). La primera compilación restaura paquetes desde NuGet. Instala [curl](https://curl.se/download.html) para enviar solicitudes. Los ejemplos usan una shell POSIX.

## Inicio rápido

Ejecuta desde la carpeta del laboratorio.

```bash
dotnet run --project src/IdempotentOrders.Api -- --urls http://127.0.0.1:19810
```

Mantén abierto el servidor y envía las solicitudes en otra terminal.

```bash
curl -si http://127.0.0.1:19810/orders -H 'Content-Type: application/json' -H 'Idempotency-Key: order-42' -d '{"item":"book","quantity":2}'
curl -si http://127.0.0.1:19810/orders -H 'Content-Type: application/json' -H 'Idempotency-Key: order-42' -d '{"item":"book","quantity":2}'
curl -si http://127.0.0.1:19810/orders -H 'Content-Type: application/json' -H 'Idempotency-Key: order-42' -d '{"item":"book","quantity":3}'
```

En una instancia nueva, las dos primeras solicitudes devuelven `201` y `Location: /orders/1`. La segunda incluye `Idempotency-Replayed: true`. Cambiar la cantidad con la misma clave devuelve `409`.

## Cómo comprobar el resultado

La prueba concurrente comprueba los ocho encabezados Location y que `/orders/2` devuelve `404`. Otro caso envía una cantidad inválida y reutiliza la clave para comprobar que la validación no la ocupó.

Ejecuta desde la raíz del repositorio.

```bash
dotnet test tests/IdempotentOrders.Tests
```

[Artículo completo](article/ARTICLE.es.md) · [Código del laboratorio](src/IdempotentOrders.Api/Program.cs)

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
