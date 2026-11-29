# Liveness and readiness in ASP.NET Core

[Português (Brasil)](README.md) · [English](README.en.md) · [Español](README.es.md)

## Required software

- [Docker with Compose v2](https://docs.docker.com/compose/install/) and [curl](https://curl.se/download.html) for the main lab.
- [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) for a host run or automated tests.
- Optional, [kind](https://kind.sigs.k8s.io/docs/user/quick-start/#installation) and [kubectl](https://kubernetes.io/docs/tasks/tools/) for Kubernetes.

## Quick start with Docker Compose

Run the commands from this lab directory.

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

Both routes start at `200`. While the dependency is stopped, liveness remains `200` and readiness becomes `503`. The final request retries during recovery. Stop the lab with `docker compose down`. If the default port is busy, set `HEALTH_LAB_PORT` and use the same port in the requests.

## Optional Kubernetes exercise

The [manifest](kubernetes.yml) defines both probes and a Service. The next commands use a dedicated kubeconfig and delete the named demo cluster afterwards.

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

During the outage, the EndpointSlice shows `ready: false`. After recovery, the same Pod can receive traffic again. To run just the API, set `Dependency__HealthUrl` to a reachable endpoint and use `dotnet run --project src/HealthChecks.Api -- --urls http://127.0.0.1:19703`. Run `dotnet test tests/HealthChecks.Tests` from the repository root.

[Read the article](article/ARTICLE.en.md)

Stop the containers with `docker compose down`. From this lab, run `dotnet test ../tests/HealthChecks.Tests` to check the probes against a simulated dependency.

Developed with ❤️ by [Pathbit](https://www.pathbit.com.br/)
