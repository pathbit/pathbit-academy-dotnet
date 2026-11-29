# 0011 - Concurrencia optimista con ETag e If-Match

[Português (Brasil)](README.md) · [English](README.en.md) · [Español](README.es.md)

Dos personas abren la misma versión de un documento. La primera guarda un título nuevo. La segunda edita la versión anterior y puede sobrescribir ese cambio. Una precondición permite comprobar qué versión editó el cliente.

## Requisitos obligatorios

Instala el [SDK de .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0). La primera compilación restaura paquetes desde NuGet. Instala [curl](https://curl.se/download.html) para enviar solicitudes. Los ejemplos usan una shell POSIX.

## Inicio rápido

Ejecuta desde la carpeta del laboratorio.

```bash
dotnet run --project src/ConditionalTitle.Api -- --urls http://127.0.0.1:19811
```

Mantén abierto el servidor y envía las solicitudes en otra terminal.

```bash
curl -si http://127.0.0.1:19811/document
curl -si -X PUT http://127.0.0.1:19811/document -H 'Content-Type: application/json' -H 'If-Match: "revision-1"' -d '{"title":"Updated guide"}'
curl -si -X PUT http://127.0.0.1:19811/document -H 'Content-Type: application/json' -H 'If-Match: "revision-1"' -d '{"title":"Old edit"}'
curl -si -X PUT http://127.0.0.1:19811/document -H 'Content-Type: application/json' -d '{"title":"Unchecked edit"}'
```

En un servidor recién iniciado, GET devuelve `"revision-1"`. El primer PUT la acepta y devuelve `"revision-2"`. Repetir la etiqueta anterior devuelve `412`. Un PUT sin encabezado devuelve `428`.

## Cómo comprobar el resultado

La prueba envía dos actualizaciones con la misma etiqueta y comprueba que una gana. Luego lee el documento para confirmar que conserva el título aceptado. Las etiquetas débiles, las listas y el comodín tienen casos separados.

Ejecuta desde la raíz del repositorio.

```bash
dotnet test tests/ConditionalTitle.Tests
```

[Artículo completo](article/ARTICLE.es.md) · [Código del laboratorio](src/ConditionalTitle.Api/Program.cs)

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
