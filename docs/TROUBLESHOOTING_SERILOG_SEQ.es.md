# Solución de problemas de Serilog y Seq

[Português (Brasil)](TROUBLESHOOTING_SERILOG_SEQ.md) · [English](TROUBLESHOOTING_SERILOG_SEQ.en.md) · [Español](TROUBLESHOOTING_SERILOG_SEQ.es.md)

Ejecuta los comandos desde `0001_serilog_seq_logging`. El README del laboratorio enumera el software obligatorio y los enlaces de descarga. [Laboratorio de Serilog y Seq](../0001_serilog_seq_logging/README.es.md)

## La restauración de NuGet agota el tiempo de espera o informa NU1301

`NU1301` puede indicar que NuGet no pudo leer un origen de paquetes configurado. Comprueba el acceso al origen público, revisa los orígenes que utiliza NuGet y restaura el proyecto con un registro de diagnóstico.

```sh
curl -fsS --max-time 15 https://api.nuget.org/v3/index.json -o /dev/null
dotnet nuget list source
dotnet restore src/ViaCepLogger.Api/ViaCepLogger.Api.csproj --verbosity diagnostic
```

Si falla la conexión, comprueba DNS, proxy, firewall y certificados en el entorno donde se ejecuta la restauración. Compara la URL con la del archivo `nuget.config` del laboratorio. Si tu organización ofrece una réplica aprobada, usa su URL real y su mecanismo de credenciales. Conserva las versiones de los paquetes en el archivo de proyecto.

Cuando puedas acceder al origen, limpia la caché HTTP si NuGet sigue usando metadatos antiguos y vuelve a restaurar. Así se conservan los paquetes ya descargados en la carpeta global.

```sh
dotnet nuget locals http-cache --clear
dotnet restore src/ViaCepLogger.Api/ViaCepLogger.Api.csproj
```

Si la restauración funciona pero la compilación sigue indicando que falta un espacio de nombres de Serilog, limpia y recompila el mismo proyecto. [NU1301](https://learn.microsoft.com/es-es/nuget/reference/errors-and-warnings/nu1301) · [Carpetas de caché de NuGet](https://learn.microsoft.com/es-es/nuget/consume-packages/managing-the-global-packages-and-cache-folders)

```sh
dotnet clean src/ViaCepLogger.Api/ViaCepLogger.Api.csproj
dotnet build src/ViaCepLogger.Api/ViaCepLogger.Api.csproj --no-restore
```

## Docker no está disponible o el puerto 5341 está ocupado

Ejecuta `docker version` y `docker context show`. Si el servidor no está disponible, inicia Docker Desktop o el servicio Docker Engine de tu plataforma y comprueba el contexto seleccionado. [Solución de problemas del daemon de Docker](https://docs.docker.com/engine/daemon/troubleshoot/)

Si Compose informa de un error al asignar el puerto, busca otro contenedor con `docker ps --filter publish=5341`. En macOS o Linux, `lsof -nP -iTCP:5341 -sTCP:LISTEN` también comprueba si una aplicación local usa el puerto. Si ambos servicios deben seguir activos, asigna a Seq otro puerto del equipo. Por ejemplo, cambia la asignación a `127.0.0.1:5342:80` y recrea ese servicio. Usa el nuevo puerto en el navegador y en `Seq__ServerUrl` si ejecutas la API directamente en el equipo. El puente GELF sigue conectado a `http://seq:80` dentro de Compose. [Configuración de Compose](../0001_serilog_seq_logging/docker-compose.yml)

## La API no responde o Seq no muestra eventos

En Compose, inspecciona los tres servicios y comprueba sus endpoints. La API usa el puerto 8080 con Compose, el 5001 en el perfil HTTP local y el 7001 para HTTPS al usar el perfil `https`.

```sh
docker compose ps
docker compose logs --tail 80 seq seq-gelf api
curl -fsS http://127.0.0.1:5341/health
curl -i http://127.0.0.1:8080/api/cep/health
curl -i http://127.0.0.1:8080/api/cep/abc123
```

En el laboratorio, la comprobación de salud del controlador devuelve `200` y `abc123` devuelve `400` sin llamar a ViaCEP. Cuando Seq esté listo, abre su interfaz web y filtra por la etiqueta `viaceploggerapi`. Si la consola muestra eventos pero Seq no, revisa el puente GELF en Compose. Si ejecutas la API en el equipo, comprueba `Seq:ServerUrl`, `Seq:UseHttpIngestion` y `Seq:ApiKey` en la configuración del envío directo por HTTP. Si el administrador de Seq exige claves de ingesta, configura la clave en el componente que envía los eventos. Los ajustes del administrador inicial se aplican cuando Seq inicializa un volumen de datos nuevo. [Configuración de la aplicación](../0001_serilog_seq_logging/src/ViaCepLogger.Api/appsettings.json) · [Ejecutar Seq en Docker](https://datalust.co/docs/getting-started?platform=docker)

## Recompila y mide el consumo de recursos

Después de una restauración satisfactoria, `dotnet build --no-restore` evita volver a resolver paquetes. Con varios proyectos, `dotnet build -m` permite que MSBuild compile en paralelo los proyectos independientes. Si Seq necesita un límite de memoria, configúralo en Compose y observa el inicio, la ingesta y los errores bajo una carga representativa. Ajusta el límite a partir de esas mediciones.

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
