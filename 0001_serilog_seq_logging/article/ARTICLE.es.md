# Registros estructurados con Serilog y Seq

[Português (Brasil)](ARTICLE.md) · [English](ARTICLE.en.md) · [Español](ARTICLE.es.md)

La API consulta ViaCEP y usa Serilog para enviar eventos estructurados a Seq. Ante un fallo, los eventos ayudan a distinguir una solicitud inválida, un código postal inexistente y un servicio externo indisponible.

## Requisitos obligatorios

[SDK de .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) · [Docker con Compose v2](https://docs.docker.com/compose/install/) · [curl](https://curl.se/download.html)

[Instalación y configuración del laboratorio](../README.es.md)

## Usa propiedades que se puedan buscar

Una plantilla de mensaje da nombre a cada valor relevante. Por ejemplo, `logger.LogInformation("Looking up postal code {PostalCode}", postalCode)` registra un campo consultable. En un sistema real, revisa los campos permitidos, enmascara datos sensibles y evita guardar credenciales o cuerpos completos. Usa niveles de registro acordes con la gravedad y con el volumen que puedas conservar.

Seq indexa las propiedades del evento. Prueba `StatusCode = 404` para filtrar respuestas o `@Level = 'Error'` para ver errores. Las propiedades de correlación vinculan la solicitud con los eventos de la llamada externa. Ajusta alertas, retención y permisos a tu despliegue y a la edición de Seq.

## Elige el transporte de los eventos

El [archivo Compose](../docker-compose.yml) inicia Seq, la entrada GELF y la API. Docker envía los eventos de consola por UDP a la entrada GELF accesible por loopback, y esta los reenvía a Seq por HTTP. En una ejecución sin contenedor, el perfil habilita el sink HTTP de Serilog. Supervisa la entrega además de la disponibilidad. UDP puede perder paquetes y una cola en segundo plano puede perder eventos por sobrecarga o durante el cierre. Una auditoría puede exigir almacenamiento duradero.

## Comprueba los resultados HTTP

Un código válido devuelve `200`, uno malformado devuelve `400` y un código bien formado que ViaCEP declara inexistente devuelve `404`. Los errores externos y las respuestas inválidas devuelven `502`. Un tiempo de espera agotado devuelve `504`. Las pruebas simulan esas respuestas para reproducirlas.

Sigue el [inicio rápido](../README.es.md) y compara el estado HTTP con los eventos encontrados en Seq. Ejecuta `dotnet test tests/ViaCepLogger.Tests` desde la raíz del repositorio.

[Datos estructurados en Serilog](https://github.com/serilog/serilog/wiki/Structured-Data) · [Documentación de Seq](https://docs.datalust.co/docs)

## Show-Me-The-Code

### Opción 1. Sigue la guía del laboratorio

[Guía del laboratorio](../README.es.md)

### Opción 2. Reproduce el caso con el material del laboratorio

Compara un código inexistente, un fallo externo y un timeout con las respuestas simuladas de ViaCEP. [pruebas de contrato](../../tests/ViaCepLogger.Tests)

Desde la raíz del repositorio

```bash
dotnet test tests/ViaCepLogger.Tests
```

### Cómo comprobar el resultado

Una consulta simulada válida debe registrar `Cep`, `Cidade` y `UF` como propiedades consultables del evento de Serilog. Los fallos simulados del proveedor devuelven `502` o `504`. Usa Compose y el filtro por campo para comprobar la entrega a Seq.

[Código de la prueba](../../tests/ViaCepLogger.Tests/ViaCepContractAndUnitTests.cs)

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
