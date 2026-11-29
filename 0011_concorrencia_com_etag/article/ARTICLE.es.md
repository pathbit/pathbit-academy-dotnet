# Concurrencia optimista con ETag e If-Match

[Português (Brasil)](ARTICLE.md) · [English](ARTICLE.en.md) · [Español](ARTICLE.es.md)

Dos personas abren la misma versión de un documento. La primera guarda un título nuevo. La segunda edita la versión anterior y puede sobrescribir ese cambio. Una precondición permite comprobar qué versión editó el cliente.

## Requisitos obligatorios

Instala el [SDK de .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0). La primera compilación restaura paquetes desde NuGet. Instala [curl](https://curl.se/download.html) para enviar solicitudes. Los ejemplos usan una shell POSIX.

## Lleva la revisión leída a la escritura

GET devuelve una etiqueta fuerte de la revisión. PUT usa `If-Match` para declarar la versión esperada. Sin encabezado, el laboratorio devuelve `428`. Una etiqueta sin coincidencia fuerte, incluida una débil, devuelve `412`. El cliente puede volver a leer y decidir cómo combinar los cambios.

## Incluye la comparación en la actualización

El almacenamiento compara y escribe bajo el mismo bloqueo. En una base de datos, expresa la condición de versión en la propia escritura. Una lista acepta cualquier coincidencia fuerte. El comodín `*` solo exige que exista una representación, así que para evitar sobrescrituras el cliente debe enviar la etiqueta específica que leyó.

## Un 412 requiere una nueva lectura

Dos editores leen `revision-1`. El primero termina y su respuesta muestra `revision-2`. El segundo todavía describe la versión antigua. Al recibir `412`, la interfaz consulta el estado actual y permite que la persona revise su cambio. Sustituir la ETag y reenviar en silencio borraría la edición que el control quería preservar.

## Show-Me-The-Code

### Opción 1. Ejecuta con la guía del laboratorio

[Guía del laboratorio](../README.es.md)

En un servidor recién iniciado, GET devuelve `"revision-1"`. El primer PUT la acepta y devuelve `"revision-2"`. Repetir la etiqueta anterior devuelve `412`. Un PUT sin encabezado devuelve `428`.

### Opción 2. Comprueba el caso aislado

Ejecuta desde la raíz del repositorio.

```bash
dotnet test tests/ConditionalTitle.Tests
```

[Código del laboratorio](../src/ConditionalTitle.Api/Program.cs) · [Pruebas automatizadas](../../tests/ConditionalTitle.Tests/TitleContracts.cs)

### Cómo comprobar el resultado

La prueba envía dos actualizaciones con la misma etiqueta y comprueba que una gana. Luego lee el documento para confirmar que conserva el título aceptado. Las etiquetas débiles, las listas y el comodín tienen casos separados.

## Referencias y continuación

[Capítulo anterior](../../0010_idempotencia_http/article/ARTICLE.es.md) · [RFC 9110 §13.1.1](https://www.rfc-editor.org/rfc/rfc9110.html#section-13.1.1) · [RFC 6585 §3](https://www.rfc-editor.org/rfc/rfc6585.html#section-3) · [Continúa en el catálogo de la serie](../../README.es.md)

Artículo siguiente · [Outbox transaccional con SQLite y .NET](../../0012_outbox_transacional/article/ARTICLE.es.md)

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
