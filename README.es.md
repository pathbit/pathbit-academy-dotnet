# pathbit-academy-dotnet

[Português (Brasil)](README.md) · [English](README.en.md) · [Español](README.es.md)

Artículos prácticos de .NET de Pathbit, con código ejecutable y pruebas automatizadas.

## Requisitos previos

- Instala el [SDK de .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0), versión `10.0.100` o posterior de la serie `10.0`. La política de selección está en [global.json](global.json).
- Para los comandos HTTP de los laboratorios. [curl](https://curl.se/download.html).
- Para los laboratorios de contenedores de los artículos 0001 y 0003. [Docker con Compose](https://docs.docker.com/get-started/get-docker/).

## Inicio rápido

Descarga el ZIP o clona el repositorio con Git. [Descargar ZIP](https://github.com/pathbit/pathbit-academy-dotnet/archive/refs/heads/master.zip) · [Instalar Git](https://git-scm.com/install/)

Abre un terminal en la carpeta que contiene `PathBit.Academy.DotNet.slnx`. Comprueba el SDK seleccionado y ejecuta las pruebas de la solución. La primera ejecución puede descargar paquetes NuGet.

```bash
dotnet --version
dotnet test PathBit.Academy.DotNet.slnx
```

La versión mostrada comienza por `10.0.`. Si falta el SDK, consulta las versiones instaladas con `dotnet --list-sdks`. Cada proyecto debe terminar con cero pruebas fallidas. Para iniciar una API y enviar solicitudes manualmente, abre la guía del laboratorio. En PowerShell, usa `curl.exe` para los ejemplos HTTP.

## 📚 Artículos y laboratorios

| Artículo | Qué vas a probar |
| --- | --- |
| [0001 - Registros estructurados con Serilog y Seq](0001_serilog_seq_logging/README.es.md) | Centraliza los registros estructurados de una API que consulta un servicio externo. |
| [0002 - Versionado de API en ASP.NET Core](0002_versionamento_api/README.es.md) | Ejecuta dos versiones de una API y revisa las cabeceras y los documentos de Swagger. |
| [0003 - Liveness y readiness en ASP.NET Core](0003_liveness_readiness/README.es.md) | Detén y recupera una dependencia HTTP local para observar las comprobaciones de salud. |
| [0004 - Contratos de error HTTP con Problem Details](0004_problem_details/README.es.md) | Inspecciona errores de validación y conflictos de stock con el formato de la RFC 9457. |
| [0005 - Colas acotadas con Channels en ASP.NET Core](0005_filas_limitadas/README.es.md) | Llena una cola acotada y observa cómo la API se recupera cuando el consumidor libera espacio. |
| [0006 - Caché de respuestas con invalidación por etiqueta en ASP.NET Core](0006_output_cache/README.es.md) | Compara variantes, cambia un precio y observa la invalidación selectiva. |
| [0007 - Cancelación de solicitudes y plazos en ASP.NET Core](0007_cancelamento_http/README.es.md) | Compara un informe completado, el plazo del servidor y la desconexión del cliente. |
| [0008 - Limitación de tasa con 429 y Retry-After en ASP.NET Core](0008_limitacao_de_taxa/README.es.md) | Agota la cuota de una ruta, revisa la cabecera y llama a la otra ruta. |
| [0009 - Validación nativa en APIs mínimas de .NET 10](0009_validacao_minimal_apis/README.es.md) | Valida campos y sus combinaciones antes de crear una suscripción. |
| [0010 - Idempotencia de solicitudes HTTP en ASP.NET Core](0010_idempotencia_http/README.es.md) | Repite la creación de un pedido, comprueba su identificador y provoca un conflicto al reutilizar la clave con otro contenido. |
| [0011 - Concurrencia optimista con ETag e If-Match](0011_concorrencia_com_etag/README.es.md) | Abre dos copias del mismo documento y comprueba cuál puede guardar con la ETag original. |
| [0012 - Outbox transaccional con SQLite y .NET](0012_outbox_transacional/README.es.md) | Guarda el pedido y su evento juntos, simula la pérdida de la confirmación y retoma la entrega con el mismo identificador. |

Cada laboratorio tiene una guía de ejecución en portugués, inglés y español. Los artículos técnicos y ejemplos publicados están en `article/`, el código está en `src/` y las pruebas de la solución están en `tests/`. Los seis primeros laboratorios también enlazan a los artículos y publicaciones de LinkedIn en portugués de Brasil.

## Contacto

[Sitio de Pathbit](https://www.pathbit.com.br/) · [Pathbit en LinkedIn](https://linkedin.com/company/pathbit)

---

## Configuración de los agentes de código

Usa Node.js 24 o posterior con npm para recrear la configuración de agentes después de clonar el repositorio. [Descargar Node.js](https://nodejs.org/en/download).

```console
node .pbai4devs/scripts/sincronizar-agentes/SCRIPT.mjs
node .pbai4devs/scripts/sincronizar-agentes/SCRIPT.mjs --check
```

La selección se guarda en `.pbai4devs/project.json`. El segundo comando comprueba si los archivos locales de los agentes están actualizados.

---

## Contributing and Branch Protection

[Crea un fork en GitHub](https://docs.github.com/es/pull-requests/how-tos/work-with-forks/fork-a-repo) y clónalo. Haz el cambio en el laboratorio, mantén instrucciones equivalentes en los tres idiomas y ejecuta `dotnet test PathBit.Academy.DotNet.slnx`. Incluye el comando, el resultado y el laboratorio afectado en tu pull request. Usa `master` como destino en el repositorio original.

Activa el hook de autoría en el clon del fork con `git config --local core.hooksPath .githooks`.

Para informar de un problema o sugerir un artículo, [abre una issue](https://github.com/pathbit/pathbit-academy-dotnet/issues).

---

## 📄 License

Distribuido bajo la **licencia MIT**. El texto completo está en [LICENSE](LICENSE).

---

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
