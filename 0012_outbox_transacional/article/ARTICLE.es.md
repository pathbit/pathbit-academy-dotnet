# Outbox transaccional con SQLite y .NET

[Português (Brasil)](ARTICLE.md) · [English](ARTICLE.en.md) · [Español](ARTICLE.es.md)

El servicio guarda un pedido y debe enviar un evento. Si se detiene entre los dos pasos, existe el pedido y se pierde el evento. El outbox guarda la intención de publicar junto al pedido y permite retomar la entrega.

## Requisitos obligatorios

Instala el [SDK de .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0). La primera compilación restaura paquetes desde NuGet.

## Confirma el pedido y el evento juntos

El productor inserta el pedido y un evento con identificador estable. Ambas escrituras se confirman juntas. Si el identificador ya existe por error, la transacción revierte el nuevo pedido. El relay lee los eventos pendientes ya confirmados.

## Confirma la entrega después del efecto

La entrega y la confirmación son pasos distintos. Si se pierde la confirmación tras guardar el efecto, el evento queda pendiente y puede entregarse otra vez. Una clave única en el consumidor conserva un efecto por ID. El ejemplo usa tablas SQLite y un relay local para reproducir ese intervalo.

## Sigue el mismo ID a ambos lados

Después del primer intento queda una fila pendiente en la outbox y el consumidor ya tiene una fila para el evento. En el segundo intento, el ID repetido coincide con la clave del consumidor. El efecto permanece registrado una sola vez y solo cambia la confirmación. Con un broker, conserva ese ID en el mensaje y confirma después de registrar el efecto y la prueba de que ya se aplicó.

## Show-Me-The-Code

### Opción 1. Ejecuta con la guía del laboratorio

[Guía del laboratorio](../README.es.md)

En `lose-ack`, el primer intento devuelve `ack_lost` y deja un evento pendiente. El segundo devuelve `acknowledged`. El informe termina con cero pendientes y una sola entrega guardada.

### Opción 2. Comprueba el caso aislado

Ejecuta desde la raíz del repositorio.

```bash
dotnet test tests/OrderOutbox.Tests
```

[Código del laboratorio](../src/OrderOutbox/OutboxStore.cs) · [Pruebas automatizadas](../../tests/OrderOutbox.Tests/OutboxContracts.cs)

### Cómo comprobar el resultado

La prueba cierra y vuelve a abrir un archivo SQLite entre intentos y comprueba la recuperación con un efecto. Otro caso hace fallar la inserción del evento y comprueba la reversión del pedido.

## Referencias y continuación

[Capítulo anterior](../../0011_concorrencia_com_etag/article/ARTICLE.es.md) · [SQLite transactions](https://www.sqlite.org/lang_transaction.html) · [Transactional Outbox · Microsoft Learn](https://learn.microsoft.com/en-us/samples/azure-samples/cosmos-db-design-patterns/transactional-outbox/) · [Continúa en el catálogo de la serie](../../README.es.md)

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
