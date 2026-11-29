# Cancelación de solicitudes y plazos en ASP.NET Core

[Português (Brasil)](ARTICLE.md) · [English](ARTICLE.en.md) · [Español](ARTICLE.es.md)

Si el cliente cierra la conexión o vence el plazo de la API, el informe solicitado puede dejar de ser útil. En ASP.NET Core, el código que realiza el trabajo debe comprobar el token de la solicitud para liberar recursos en cuanto sea posible.

## Requisitos obligatorios

[SDK de .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) · [curl](https://curl.se/download.html)

[Instalación y configuración del laboratorio](../README.es.md)

## Define un plazo para el endpoint

La aplicación registra una política de un segundo con `AddRequestTimeouts` y llama a `UseRequestTimeouts` después de `UseRouting`. El endpoint `GET /report` selecciona esa política con `WithRequestTimeout("report")`. El argumento `delayMs` simula la duración de la operación y admite valores entre 0 y 5000. [Configuración y endpoint](../src/ReportTimeout.Api/Program.cs)

## Propaga la cancelación

El parámetro `CancellationToken` de la API mínima recibe `HttpContext.RequestAborted`. El middleware vincula el plazo con la cancelación de la solicitud antes de ejecutar el controlador del endpoint. El endpoint pasa ese token a `GenerateAsync`, que a su vez se lo pasa a `Task.Delay`. Ante la cancelación, la operación registra el evento y vuelve a lanzar la excepción para que el middleware gestione la respuesta. Si vence el plazo mientras el cliente sigue conectado y la respuesta aún no ha comenzado, el comportamiento predeterminado del middleware es devolver `504`. [Generador de informes](../src/ReportTimeout.Api/ReportGenerator.cs) · [Middleware de tiempo de espera de ASP.NET Core](https://learn.microsoft.com/es-es/aspnet/core/performance/timeouts?view=aspnetcore-10.0)

## Distingue el plazo de la desconexión

Cuando el límite de curl vence primero, el error 28 proviene del cliente. En este ejercicio se cierra la conexión y la API observa la cancelación del mismo trabajo. Comprueba el registro para confirmar que el generador recibió la señal. El tiempo medido desde la línea de comandos depende de la red local y de la planificación del sistema. [Inicio rápido](../README.es.md) · [Pruebas del contrato](../../tests/ReportTimeout.Tests/ReportTimeoutContracts.cs)

## Aplica el mismo flujo a las dependencias

En una API real, pasa el token a los clientes HTTP y a las operaciones de base de datos que admitan cancelación. En un cálculo largo, comprueba la señal en puntos donde sea seguro detenerte. Si la operación ya escribió datos, decide cómo mantener la coherencia y reconocer un reintento. La cancelación es cooperativa y los efectos confirmados requieren su propio tratamiento.

## Show-Me-The-Code

### Opción 1. Sigue la guía del laboratorio

[Guía del laboratorio](../README.es.md)

### Opción 2. Reproduce el caso con el material del laboratorio

Compara un informe completado, un plazo vencido y la cancelación del cliente. [pruebas de contrato](../../tests/ReportTimeout.Tests)

Desde la raíz del repositorio

```bash
dotnet test tests/ReportTimeout.Tests
```

### Cómo comprobar el resultado

Un informe rápido debe devolver `200` y uno que supera el plazo de la ruta debe devolver `504`. La prueba de cancelación comprueba que el token llega al generador e interrumpe el trabajo. Usa el ejercicio HTTP para observar también la desconexión del cliente.

[Código de la prueba](../../tests/ReportTimeout.Tests/ReportTimeoutContracts.cs)

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
