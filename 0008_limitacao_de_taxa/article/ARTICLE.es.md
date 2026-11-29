# Limitación de tasa con 429 y Retry-After en ASP.NET Core

[Português (Brasil)](ARTICLE.md) · [English](ARTICLE.en.md) · [Español](ARTICLE.es.md)

Cuando atender llamadas repetidas a un endpoint resulta costoso, limita la cantidad de solicitudes que acepta e informa al cliente si se alcanza ese límite. Este laboratorio usa el middleware de limitación de tasa de ASP.NET Core con dos endpoints de informes en el mismo proceso.

## Requisitos obligatorios

[SDK de .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) · [curl](https://curl.se/download.html)

[Instalación y configuración del laboratorio](../README.es.md)

## Aplica y particiona la política

`AddRateLimiter` registra la política `reports`. Como depende del endpoint seleccionado, el código llama a `UseRateLimiter` después de `UseRouting`. Tanto `/reports/sales` como `/reports/inventory` se adhieren a la política con `RequireRateLimiting`. El servidor asigna los nombres con `WithName` y los usa como claves de partición. Cada tipo de informe recibe dos permisos por ventana de 30 segundos. `/about` queda fuera de esta política. [Configuración y endpoints](../src/ReportRateLimit.Api/Program.cs)

## Indica cuánto esperar antes de reintentar

Con `QueueLimit = 0`, una solicitud rechazada recibe `429 Too Many Requests` de inmediato. El limitador de ventana fija expone `RetryAfter` en la concesión rechazada. `OnRejected` redondea el valor hacia arriba y escribe los segundos enteros en la cabecera `Retry-After`. Si otro limitador no ofrece una estimación, se omite la cabecera. `Retry-After` indica cuánto debe esperar el cliente. La siguiente solicitud vuelve a competir por los permisos de esa ventana. [Limitación de tasa en ASP.NET Core](https://learn.microsoft.com/es-es/aspnet/core/performance/rate-limit?view=aspnetcore-10.0) · [RFC 6585, sección 4](https://www.rfc-editor.org/rfc/rfc6585.html#section-4)

## Observa la separación entre endpoints

Realiza tres solicitudes seguidas a ventas y luego consulta inventario. En un proceso recién iniciado, las dos primeras solicitudes a ventas deben pasar, la tercera debe recibir `429` y la de inventario debe pasar en su propia partición. Las pruebas comprueban la separación y la cabecera sin esperar a que los permisos se renueven. [Inicio rápido](../README.es.md) · [Pruebas del contrato](../../tests/ReportRateLimit.Tests/ReportRateLimitContracts.cs)

## Ajusta la política a la carga que necesitas controlar

El laboratorio divide las cuotas por endpoint y proceso. Para cuotas por cliente, usa una identidad verificada por el servidor y autentica antes de evaluar la política que la necesita. Una ventana fija puede aceptar picos de solicitudes alrededor del cambio de ventana. Para limitar operaciones simultáneas o aplicar una cuota compartida entre réplicas, elige un mecanismo que imponga ese límite.

## Show-Me-The-Code

### Opción 1. Sigue la guía del laboratorio

[Guía del laboratorio](../README.es.md)

### Opción 2. Reproduce el caso con el material del laboratorio

Agota la cuota de una ruta y comprueba `Retry-After` y la disponibilidad de la otra. [pruebas de contrato](../../tests/ReportRateLimit.Tests)

Desde la raíz del repositorio

```bash
dotnet test tests/ReportRateLimit.Tests
```

### Cómo comprobar el resultado

Dos llamadas a una ruta pasan. La tercera devuelve `429` y `Retry-After`, mientras la otra ruta sigue disponible. La prueba demuestra que la cuota se divide por ruta y que la respuesta indica cuánto esperar.

[Código de la prueba](../../tests/ReportRateLimit.Tests/ReportRateLimitContracts.cs)

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
