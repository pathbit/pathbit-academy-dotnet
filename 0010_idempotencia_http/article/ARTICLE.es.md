# Idempotencia de solicitudes HTTP en ASP.NET Core

[Português (Brasil)](ARTICLE.md) · [English](ARTICLE.en.md) · [Español](ARTICLE.es.md)

El cliente envía un pedido y pierde la respuesta. El fallo de conexión no indica si el pedido se guardó. Una clave asociada a la operación permite reenviar la intención y obtener el pedido ya creado.

## Requisitos obligatorios

Instala el [SDK de .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0). La primera compilación restaura paquetes desde NuGet. Instala [curl](https://curl.se/download.html) para enviar solicitudes. Los ejemplos usan una shell POSIX.

## Asocia la clave a los datos de la operación

El cliente elige la clave una vez. El servidor valida el pedido antes de ocuparla y guarda los campos interpretados junto con el resultado. Repetir la clave y los campos devuelve el mismo `Location`. Una cantidad distinta devuelve `409` y conserva el pedido original.

## Deduplica en la frontera de escritura

Un bloqueo protege la comprobación y la escritura dentro del proceso. La prueba envía ocho solicitudes concurrentes y espera un pedido. En un servicio replicado, usa almacenamiento compartido, unicidad por cliente y operación, y una transacción que guarde juntos el efecto y su comprobante. Ajusta la retención al plazo de reintento que ofreces.

## Conserva la identidad de la operación

Si el cliente pierde la respuesta del primer `POST`, conserva la clave que envió. Mientras se trate de la misma operación, mantiene la clave y el contenido. El segundo `201` trae el mismo `Location`. Un pedido realmente nuevo recibe otra clave. En producción, vincula la clave con la identidad del cliente y guarda el pedido y el resultado en almacenamiento duradero dentro de la misma transacción.

## Show-Me-The-Code

### Opción 1. Ejecuta con la guía del laboratorio

[Guía del laboratorio](../README.es.md)

En una instancia nueva, las dos primeras solicitudes devuelven `201` y `Location: /orders/1`. La segunda incluye `Idempotency-Replayed: true`. Cambiar la cantidad con la misma clave devuelve `409`.

### Opción 2. Comprueba el caso aislado

Ejecuta desde la raíz del repositorio.

```bash
dotnet test tests/IdempotentOrders.Tests
```

[Código del laboratorio](../src/IdempotentOrders.Api/Program.cs) · [Pruebas automatizadas](../../tests/IdempotentOrders.Tests/OrderContracts.cs)

### Cómo comprobar el resultado

La prueba concurrente comprueba los ocho encabezados Location y que `/orders/2` devuelve `404`. Otro caso envía una cantidad inválida y reutiliza la clave para comprobar que la validación no la ocupó.

## Referencias y continuación

[Capítulo anterior](../../0009_validacao_minimal_apis/article/ARTICLE.es.md) · [RFC 9110 §9.2.2](https://www.rfc-editor.org/rfc/rfc9110.html#section-9.2.2) · [Amazon Builders’ Library](https://aws.amazon.com/builders-library/making-retries-safe-with-idempotent-APIs/) · [Continúa en el catálogo de la serie](../../README.es.md)

Artículo siguiente · [Concurrencia optimista con ETag e If-Match](../../0011_concorrencia_com_etag/article/ARTICLE.es.md)

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
