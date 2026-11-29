# Cuando falla una consulta de código postal, registra datos que expliquen el resultado

[Português (Brasil)](https://github.com/pathbit/pathbit-academy-dotnet/blob/master/0001_serilog_seq_logging/article/ARTICLE_LINKEDIN.md) · [English](https://github.com/pathbit/pathbit-academy-dotnet/blob/master/0001_serilog_seq_logging/article/ARTICLE_LINKEDIN.en.md) · [Español](https://github.com/pathbit/pathbit-academy-dotnet/blob/master/0001_serilog_seq_logging/article/ARTICLE_LINKEDIN.es.md)

«La solicitud falló» puede significar que el código era inválido, que no existía o que el servicio externo no respondió. El laboratorio de .NET que consulta ViaCEP asigna un resultado HTTP a cada caso y genera eventos que se pueden consultar.

## Requisitos obligatorios

[SDK de .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) · [Docker con Compose v2](https://docs.docker.com/compose/install/) · [curl](https://curl.se/download.html)

[Instalación y configuración del laboratorio](https://github.com/pathbit/pathbit-academy-dotnet/blob/master/0001_serilog_seq_logging/README.es.md)

## Empieza por los campos del evento

Serilog registra propiedades junto al mensaje. En Seq puedes filtrar esas propiedades y correlacionar eventos de una solicitud. Prueba `StatusCode = 404` y compara los eventos con un error externo. En tráfico real, selecciona los datos permitidos y controla el acceso y la retención.

## Comprueba cómo llega el registro

Docker Compose usa una entrada GELF para los registros de consola de la API. Al ejecutar la API directamente, el perfil activa el sink HTTP de Serilog. Prueba ambos recorridos cuando tu despliegue dependa de ellos. El transporte UDP del laboratorio puede perder eventos y una auditoría puede requerir otras garantías de entrega.

Envía un código válido, uno malformado y uno bien formado que no exista. Compara el estado HTTP con las propiedades en Seq. Las pruebas locales simulan además fallos del proveedor y comprueban `502` y `504`. [Guía del laboratorio](https://github.com/pathbit/pathbit-academy-dotnet/blob/master/0001_serilog_seq_logging/README.es.md) · [Artículo completo](https://github.com/pathbit/pathbit-academy-dotnet/blob/master/0001_serilog_seq_logging/article/ARTICLE.es.md)

## Show-Me-The-Code

### Opción 1. Sigue la guía del laboratorio

[Guía del laboratorio](https://github.com/pathbit/pathbit-academy-dotnet/blob/master/0001_serilog_seq_logging/README.es.md)

### Opción 2. Reproduce el caso con el material del laboratorio

Compara un código inexistente, un fallo externo y un timeout con las respuestas simuladas de ViaCEP. [pruebas de contrato](https://github.com/pathbit/pathbit-academy-dotnet/tree/master/tests/ViaCepLogger.Tests)

Desde la raíz del repositorio

```bash
dotnet test tests/ViaCepLogger.Tests
```

### Cómo comprobar el resultado

Una consulta simulada válida debe registrar `Cep`, `Cidade` y `UF` como propiedades consultables del evento de Serilog. Los fallos simulados del proveedor devuelven `502` o `504`. Usa Compose y el filtro por campo para comprobar la entrega a Seq.

Consulta el procedimiento y el resultado esperado en el [artículo completo](https://github.com/pathbit/pathbit-academy-dotnet/blob/master/0001_serilog_seq_logging/article/ARTICLE.es.md#cómo-comprobar-el-resultado).

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
