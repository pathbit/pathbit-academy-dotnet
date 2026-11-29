# Versionado de API en ASP.NET Core

[Português (Brasil)](ARTICLE.md) · [English](ARTICLE.en.md) · [Español](ARTICLE.es.md)

Un cambio de URL o de tipo JSON puede romper un cliente que ya usa la API. Este laboratorio sirve dos contratos desde el mismo proceso. El cliente elige la versión por URL y Swagger muestra las operaciones de ese contrato.

## Requisitos obligatorios

[SDK de .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) · [curl](https://curl.se/download.html)

[Instalación y configuración del laboratorio](../README.es.md)

## Declara el contrato de cada versión

`AddApiVersioning` registra el versionado. `[ApiVersion]` declara las versiones del controlador, la restricción de ruta `v{version:apiVersion}` lee la versión solicitada y `[MapToApiVersion]` asocia una acción a la versión que implementa.

La ruta de usuario cambia de `/api/v1/users/{id}` a `/api/v2/users/id/{id}`. En el contrato de clientes, v1 devuelve `"123.456.789-00"` y v2 devuelve el número `12345678900`. El laboratorio introduce esa ruptura deliberadamente. Los identificadores con ceros iniciales significativos deben conservar una representación textual.

## Inspecciona las respuestas y Swagger

Ejecuta las solicitudes del [inicio rápido](../README.es.md). Las dos solicitudes de clientes devuelven `200 OK`. En esta implementación, `/api/v3/users` devuelve `400` y `UnsupportedApiVersion`. Con `ReportApiVersions`, las rutas versionadas anuncian v2 en `api-supported-versions` y v1 en `api-deprecated-versions`.

`AddVersionedApiExplorer` agrupa las acciones y sustituye el parámetro de la URL. `ConfigureSwaggerOptions` registra un documento por grupo. Cambia de `V1` a `V2` en Swagger con el entorno de desarrollo y observa las diferencias de ruta y de tipo.

## Planifica la migración desde v1

La deprecación avisa de la migración mientras v1 sigue disponible. Comunica el plazo y las operaciones afectadas y mide el uso de v1 antes de retirarla. El laboratorio conserva `Microsoft.AspNetCore.Mvc.Versioning` 5.1. Para proyectos MVC nuevos, el paquete mantenido es `Asp.Versioning.Mvc`. [Guía de migración de API Versioning](https://github.com/dotnet/aspnet-api-versioning/wiki/Migration)

Usa el [verificador ejecutable de contratos](../README.es.md#comprueba-ambos-contratos-con-un-comando) para comprobar las respuestas HTTP y los contratos de OpenAPI de una API en ejecución.

## Show-Me-The-Code

### Opción 1. Sigue la guía del laboratorio

[Guía del laboratorio](../README.es.md)

### Opción 2. Reproduce el caso con el material del laboratorio

Comprueba el tipo de `document` y las cabeceras de versión en las dos rutas. [pruebas de contrato](../../tests/ApiVersioning.Tests)

Desde la raíz del repositorio

```bash
dotnet test tests/ApiVersioning.Tests
```

### Cómo comprobar el resultado

El mismo cliente lee `document` como texto en v1 y como número en v2. La prueba HTTP comprueba las cabeceras de versión y el `400` de v3. Compara ambos documentos Swagger para ver las rutas de cada contrato.

[Código de la prueba](../../tests/ApiVersioning.Tests/ApiVersioningHttpTests.cs)

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
