# Validación nativa en APIs mínimas de .NET 10

[Português (Brasil)](ARTICLE.md) · [English](ARTICLE.en.md) · [Español](ARTICLE.es.md)

Una suscripción requiere una dirección de correo, un plan reconocido y un número válido de plazas. A partir de .NET 10, una API mínima puede declarar estas condiciones en su modelo de entrada y validarlas automáticamente antes de ejecutar el controlador del endpoint.

## Requisitos obligatorios

[SDK de .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) · [curl](https://curl.se/download.html)

[Instalación y configuración del laboratorio](../README.es.md)

## Declara las reglas de cada propiedad

El laboratorio habilita la validación con `AddValidation`. El modelo `CreateSubscription` combina `[Required]` y `[EmailAddress]` para el correo, `[Required]` y `[AllowedValues]` para el plan, y `[Range(1, 10)]` para `Seats`. `EmailAddress` comprueba el formato. En este laboratorio solo se conservan el identificador, el plan y el número de plazas. [Modelo de entrada](../src/SubscriptionValidation.Api/CreateSubscription.cs) · [Validación en ASP.NET Core](https://learn.microsoft.com/es-es/aspnet/core/fundamentals/validation?view=aspnetcore-10.0)

## Valida las combinaciones de campos

Un plan `starter` con cuatro plazas puede cumplir las reglas individuales. `IValidatableObject.Validate` comprueba la combinación y asocia el mensaje a `Seats`. El plan `team` permite esa misma cantidad porque el límite general es de diez plazas. Coloca esta regla en el modelo cuando dependa solo de los valores de entrada. Las comprobaciones que dependen de datos del sistema, como la disponibilidad o la unicidad, también deben aplicarse en la operación que persiste el estado.

## Observa el contrato HTTP

Si el JSON se convierte en el modelo pero incumple una regla, el flujo devuelve `400` con un objeto `errors` y omite la escritura. `AddProblemDetails` añade un `traceId` que se puede correlacionar con la solicitud. Un JSON mal formado falla durante el enlace de datos, antes de la validación del modelo. Cuando la entrada es válida, el controlador crea la suscripción y responde `201` con la cabecera `Location`. [Configuración y endpoints](../src/SubscriptionValidation.Api/Program.cs) · [Artículo sobre Problem Details](../../0004_problem_details/article/ARTICLE.es.md)

## Comprueba la respuesta y el efecto en el estado

Envía una suscripción `starter` con cuatro plazas y después la misma cantidad para el plan `team`. La prueba del rechazo también consulta `/subscriptions/1` en una instancia vacía para comprobar que la operación inválida no creó la primera suscripción. [Inicio rápido](../README.es.md) · [Pruebas del contrato](../../tests/SubscriptionValidation.Tests/SubscriptionValidationContracts.cs)

## Show-Me-The-Code

### Opción 1. Sigue la guía del laboratorio

[Guía del laboratorio](../README.es.md)

### Opción 2. Reproduce el caso con el material del laboratorio

Comprueba que la entrada inválida devuelve errores y deja el almacenamiento sin la primera suscripción. [pruebas de contrato](../../tests/SubscriptionValidation.Tests)

Desde la raíz del repositorio

```bash
dotnet test tests/SubscriptionValidation.Tests
```

### Cómo comprobar el resultado

Un plan `starter` de cuatro plazas falla con un error en `Seats` y deja el almacenamiento vacío. Un plan `team` con la misma cantidad devuelve `201`. Comprueba `Location` y consulta la suscripción para comparar el contrato con el estado guardado.

[Código de la prueba](../../tests/SubscriptionValidation.Tests/SubscriptionValidationContracts.cs)

Artículo siguiente · [Idempotencia de solicitudes HTTP en ASP.NET Core](../../0010_idempotencia_http/article/ARTICLE.es.md)

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
