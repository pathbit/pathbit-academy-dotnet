# 0012 - Outbox transaccional con SQLite y .NET

[Português (Brasil)](README.md) · [English](README.en.md) · [Español](README.es.md)

El servicio guarda un pedido y debe enviar un evento. Si se detiene entre los dos pasos, existe el pedido y se pierde el evento. El outbox guarda la intención de publicar junto al pedido y permite retomar la entrega.

## Requisitos obligatorios

Instala el [SDK de .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0). La primera compilación restaura paquetes desde NuGet.

## Inicio rápido

Ejecuta desde la carpeta del laboratorio.

```bash
dotnet run --project src/OrderOutbox -- lose-ack
dotnet run --project src/OrderOutbox -- normal
```

En `lose-ack`, el primer intento devuelve `ack_lost` y deja un evento pendiente. El segundo devuelve `acknowledged`. El informe termina con cero pendientes y una sola entrega guardada.

## Cómo comprobar el resultado

La prueba cierra y vuelve a abrir un archivo SQLite entre intentos y comprueba la recuperación con un efecto. Otro caso hace fallar la inserción del evento y comprueba la reversión del pedido.

Ejecuta desde la raíz del repositorio.

```bash
dotnet test tests/OrderOutbox.Tests
```

[Artículo completo](article/ARTICLE.es.md) · [Código del laboratorio](src/OrderOutbox/OutboxStore.cs)

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
