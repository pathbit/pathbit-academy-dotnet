# Liveness y readiness en ASP.NET Core

[Português (Brasil)](README.md) · [English](README.en.md) · [Español](README.es.md)

## Requisitos obligatorios

- [Docker con Compose v2](https://docs.docker.com/compose/install/) y [curl](https://curl.se/download.html) para el laboratorio principal.
- [SDK de .NET 10](https://dotnet.microsoft.com/es-es/download/dotnet/10.0) para ejecutar la API localmente o correr las pruebas.
- Opcional, [kind](https://kind.sigs.k8s.io/docs/user/quick-start/#installation) y [kubectl](https://kubernetes.io/es/docs/tasks/tools/) para Kubernetes.

## Inicio rápido con Docker Compose

Ejecuta los comandos desde este directorio.

```bash
docker compose up -d --build --wait
curl -i http://localhost:19703/health/live
curl -i --fail --retry 10 --retry-delay 1 http://localhost:19703/health/ready
```

```bash
docker compose stop dependency
curl -i http://localhost:19703/health/live
curl -i http://localhost:19703/health/ready
docker compose start dependency
curl -i --fail --retry 10 --retry-delay 1 http://localhost:19703/health/ready
```

Ambas rutas empiezan con `200`. Cuando se detiene la dependencia, liveness mantiene `200` y readiness devuelve `503`. La última solicitud reintenta durante la recuperación. Detén el laboratorio con `docker compose down`. Si el puerto está ocupado, configura `HEALTH_LAB_PORT` y usa el mismo puerto en las solicitudes.

## Ejercicio opcional con Kubernetes

El [manifiesto](kubernetes.yml) define las dos sondas y un Service. Los comandos usan un kubeconfig dedicado y eliminan el clúster de demostración al finalizar.

```sh
lab_kubeconfig="$(mktemp -d)/kubeconfig"
kind create cluster --name pathbit-health-lab --kubeconfig "$lab_kubeconfig"
docker build --provenance=false -t pathbit-health-api:local .
kind load docker-image --name pathbit-health-lab pathbit-health-api:local
kubectl --kubeconfig "$lab_kubeconfig" apply -f kubernetes.yml
kubectl --kubeconfig "$lab_kubeconfig" rollout status deployment/health-api
kubectl --kubeconfig "$lab_kubeconfig" scale deployment/dependency --replicas=0
kubectl --kubeconfig "$lab_kubeconfig" wait --for=condition=Ready=false pod -l app=health-api --timeout=60s
kubectl --kubeconfig "$lab_kubeconfig" get endpointslices -l kubernetes.io/service-name=health-api -o yaml
kubectl --kubeconfig "$lab_kubeconfig" scale deployment/dependency --replicas=1
kubectl --kubeconfig "$lab_kubeconfig" wait --for=condition=Ready pod -l app=health-api --timeout=60s
kind delete cluster --name pathbit-health-lab --kubeconfig "$lab_kubeconfig"
```

Durante la interrupción, el EndpointSlice indica `ready: false`. Tras la recuperación, el mismo Pod puede recibir tráfico. Para ejecutar solo la API, configura `Dependency__HealthUrl` con una URL accesible y usa `dotnet run --project src/HealthChecks.Api -- --urls http://127.0.0.1:19703`. Ejecuta `dotnet test tests/HealthChecks.Tests` desde la raíz del repositorio.

[Lee el artículo](article/ARTICLE.es.md)

Detén los contenedores con `docker compose down`. Desde este laboratorio, ejecuta `dotnet test ../tests/HealthChecks.Tests` para comprobar las sondas con una dependencia simulada.

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
