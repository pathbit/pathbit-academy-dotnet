# Versionado de API en ASP.NET Core

[Português (Brasil)](README.md) · [English](README.en.md) · [Español](README.es.md)

## Requisitos obligatorios

Instala el [SDK de .NET 10](https://dotnet.microsoft.com/es-es/download/dotnet/10.0) y [curl](https://curl.se/download.html) para las solicitudes de línea de comandos. La solución selecciona un SDK compatible con `global.json`.

## Inicio rápido

Desde el directorio del laboratorio, inicia la API con el perfil de desarrollo.

```bash
dotnet run --project src/Api --launch-profile http
```

En otra terminal, compara las respuestas.

```bash
curl -i http://localhost:7000/api/v1/customers/1
curl -i http://localhost:7000/api/v2/customers/1
curl -i http://localhost:7000/api/v3/users
```

Las primeras dos devuelven `200`. El primer `document` es texto y el segundo es numérico. En este laboratorio, la ruta de v3 devuelve `400`. La [interfaz Swagger](http://localhost:7000/swagger) muestra un documento por versión.

Si el puerto `7000` está ocupado, ejecuta `DOTNET_ENVIRONMENT=Development dotnet run --project src/Api --no-launch-profile -- --urls http://127.0.0.1:17002` en un shell POSIX. Usa esa dirección para Swagger y los comandos HTTP.

## Comprueba ambos contratos con un comando

Mantén la API en ejecución en Development. Desde la carpeta del laboratorio, ejecuta el [verificador en C#](examples/VerifyContracts.cs) en otro terminal.

```bash
dotnet run --file examples/VerifyContracts.cs
```

Para el puerto alternativo, ejecuta `dotnet run --file examples/VerifyContracts.cs -- http://127.0.0.1:17002`. El verificador comprueba los tipos y valores del documento de cliente, las cabeceras de versiones, el rechazo de la v3 y ambas rutas de Swagger. Si una comprobación falla, muestra la ruta. [Aplicaciones .NET basadas en archivos](https://learn.microsoft.com/dotnet/core/sdk/file-based-apps).

[Lee el artículo](article/ARTICLE.es.md) · [Archivo de solicitudes HTTP](src/Api/Api.http)

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
