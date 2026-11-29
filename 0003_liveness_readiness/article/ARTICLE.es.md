# Liveness y readiness en ASP.NET Core

[Português (Brasil)](ARTICLE.md) · [English](ARTICLE.en.md) · [Español](ARTICLE.es.md)

Una instancia puede seguir activa mientras temporalmente no puede atender tráfico nuevo. El laboratorio usa una dependencia HTTP para mostrar la diferencia.

## Requisitos obligatorios

[SDK de .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) · [Docker con Compose v2](https://docs.docker.com/compose/install/) · [curl](https://curl.se/download.html)

[Instalación y configuración del laboratorio](../README.es.md)

## Implementa sondas con propósitos distintos

`AddHealthChecks` registra la comprobación de la dependencia. La ruta de liveness no selecciona comprobaciones externas. Su `200` indica que el proceso atendió la sonda. La ruta de readiness selecciona la comprobación etiquetada `ready`. Usa un cliente HTTP con límite de 2 segundos y sin redirecciones. Un `2xx` indica que la dependencia responde. Los demás resultados hacen que la ruta devuelva `503`.

## Reproduce una interrupción

Sigue el [inicio rápido con Compose](../README.es.md) y detén la dependencia Nginx. Liveness mantiene `200`, mientras readiness cambia de `200` a `503` y vuelve a `200` al recuperarse. Compose usa liveness para informar del estado del contenedor. Kubernetes puede usar readiness para retirar temporalmente el Pod del tráfico del Service y liveness para decidir cuándo reiniciar el proceso.

## Mantén la comprobación ligera

Incluye las dependencias imprescindibles para atender solicitudes. Usa límites cortos, evita consultas costosas y guarda los diagnósticos en los registros. La demostración devuelve un estado agregado. [Health checks de ASP.NET Core](https://learn.microsoft.com/es-es/aspnet/core/host-and-deploy/health-checks?view=aspnetcore-10.0) · [Sondas de Kubernetes](https://kubernetes.io/docs/concepts/workloads/pods/probes/)

[Artículo completo publicado con más código y ejemplos (PT-BR)](ARTICLE.md).

![Readiness cambia cuando la dependencia falla y se recupera](../assets/01_falha_e_recuperacao.png)

## Show-Me-The-Code

### Opción 1. Sigue la guía del laboratorio

[Guía del laboratorio](../README.es.md)

### Opción 2. Reproduce el caso con el material del laboratorio

Confirma que solo cambia readiness cuando la dependencia deja de estar disponible. [pruebas de contrato](../../tests/HealthChecks.Tests)

Desde la raíz del repositorio

```bash
dotnet test tests/HealthChecks.Tests
```

### Cómo comprobar el resultado

Con la dependencia simulada caída, `/health/live` debe mantener `200` y `/health/ready` debe devolver `503`. La prueba también comprueba que liveness no consulta la dependencia. Así el fallo puede retirar la instancia del tráfico sin provocar por sí solo un reinicio.

[Código de la prueba](../../tests/HealthChecks.Tests/HealthContractTests.cs)

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
