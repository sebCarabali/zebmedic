---
title: 'Pipeline de CI en cada PR'
type: 'feature'
created: '2026-12-08'
status: 'ready-for-dev'
route: 'dispatch'
review_loop_iteration: 0
context: []
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Problem:** El workflow `.github/workflows/ci.yml` existe, pero no puede pasar en ningún PR. Los jobs de contratos apuntan a `services/api/openapi.yaml` y `apps/bff/openapi.yaml`, que no existen. El proyecto de la API es solo un `.csproj` sin solución ni proyecto de pruebas, así que `dotnet test` no tiene nada que correr. El escaneo Trivy solo cubre la imagen de la API.

**Approach:** Completar lo mínimo para que cada job de `ci.yml` corra de verdad y pase con el estado actual: solución .NET con proyecto de pruebas y prueba de `GET /health`, contratos OpenAPI mínimos con `GET /health`, verificación de que lint, pruebas y build del BFF y la PWA pasan, y un reporte de pruebas fallidas visible en el PR. Las imágenes se construyen sin publicarse y se escanean las tres.

## Boundaries & Constraints

**Always:** Los jobs de CI corren en cada PR a `develop` y `main`. El fallo de una prueba bloquea el PR. Las imágenes llevan el SHA del commit como etiqueta y nunca se publican desde un PR. Los mensajes del escaneo muestran paquete y versión corregida. Todo texto de la spec y del código sigue la convención del repo en español.

**Decisión:** El nombre de la prueba fallida aparece en el PR mediante una acción de reporte de pruebas que lee los `.trx` de .NET y los resultados de Vitest. Cuesta una dependencia de terceros más en CI.

**Never:** No se publica en OCIR ni se toca staging (eso es la 1-3). No se implementa dominio, casos de uso ni endpoints reales (eso es la 1-4 y siguientes). No se fijan versiones `[ASSUMPTION]` sin confirmarlas. No se modifica la protección de ramas de GitHub, que es acción del responsable del repositorio.

## I/O & Edge-Case Matrix

| Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----------|--------------|---------------------------|----------------|
| PR sano | PR a `develop` sin errores | Los cinco jobs pasan y el PR queda habilitado para integrar | N/A |
| Prueba rota | Una prueba de la API o del BFF falla | El job falla, el PR queda bloqueado y el nombre de la prueba aparece en el PR | El job termina con código distinto de cero |
| Vulnerabilidad alta | Imagen con CVE HIGH o CRITICAL con fix disponible | Trivy falla e indica paquete y versión corregida | `exit-code: 1` ya configurado |
| Contrato roto | Cambio incompatible en `openapi.yaml` | El lint de Spectral falla y lista el cambio | N/A |

</frozen-after-approval>

## Code Map

- `.github/workflows/ci.yml` -- workflow a completar. Jobs `contracts`, `api`, `bff`, `web`, `docker`. El job `api` ya sube el `.trx`, pero no hay proyecto de pruebas que lo genere.
- `services/api/ZebMedic.Api/ZebMedic.Api.csproj` -- único proyecto de la API. Se reutiliza; no se renombra.
- `services/api/ZebMedic.Api/Program.cs` -- revisar que exponga `GET /health` para la prueba. No añadir lógica de negocio.
- `apps/bff/src/health.controller.spec.ts`, `apps/bff/test/health.e2e-spec.ts` -- ya prueban `GET /health`. Reutilizar; no duplicar.
- `apps/web/angular.json`, `apps/web/eslint.config.js` -- scripts `lint`, `test`, `build` ya definidos. Verificar que pasan.
- `docker/api.Dockerfile`, `docker/bff.Dockerfile`, `docker/web.Dockerfile` -- builds desde la raíz. Verificar que construyen.
- `.github/workflows/commitlint.yml`, `.commitlintrc.json` -- validación de Conventional Commits. Pendiente de confirmar que resuelve el preset en CI (ver `deferred-work.md`).
- `CLAUDE.md` -- dice que BFF y PWA no existen. Está desactualizado. Corregir aparte, en un commit `docs`.

## Tasks & Acceptance

**Execution:**
- [x] `services/api/ZebMedic.slnx` y `ZebMedic.Tests/` -- ya existían con prueba de `GET /health` -- verificado: restore, build -warnaserror, test (3/3) y format pasan
- [x] `apps/bff` y `apps/web` -- ya existían -- verificado: lint, test y build pasan en ambos
- [x] `services/api/openapi.yaml` y `apps/bff/openapi.yaml` -- contrato mínimo con `GET /health` -- Spectral exit 0 con `.spectral.yaml` (`spectral:oas`); quedan 6 advertencias de metadatos (contact, tags, description) que no bloquean
- [ ] `apps/web/src/app/api-client/` -- generar el cliente desde `apps/bff/openapi.yaml` -- BLOQUEADO: el generador necesita Java, que no está instalado en esta máquina
- [x] `.github/workflows/ci.yml` -- Trivy para api, bff y web; reporte de pruebas con dorny/test-reporter para API (dotnet-trx) y BFF (junit) -- verificados localmente los archivos de salida; el reporte de la PWA queda pendiente
- [ ] `.github/workflows/commitlint.yml` -- pendiente de verificar el preset; no se puede probar sin un PR real
- [ ] Docker builds -- pendiente: el daemon de Docker no está corriendo aquí

**Acceptance Criteria:**
- Given un PR abierto hacia `develop`, when se publica o actualiza, then corren compilación, pruebas y lint de la API, el BFF y la PWA.
- Given una prueba que falla, when termina el pipeline, then el PR queda bloqueado y el nombre de la prueba aparece en el PR.
- Given una dependencia con vulnerabilidad alta o crítica, when corre el escaneo, then el pipeline falla e indica paquete y versión corregida.
- Given un PR que construye imágenes, when termina el build, then las imágenes llevan el SHA del commit y no se publican.

## Implementation Notes

## Design Notes

El contrato mínimo cubre solo `GET /health`. El cambio que lo amplía, con estado de sesión y cierre de sesión, es la 1-4. Así el job de contratos pasa ahora sin adelantar el trabajo de aprobación.

## Verification

**Commands:**
- `cd services/api && dotnet restore && dotnet build --no-restore --configuration Release -warnaserror && dotnet test --no-build --configuration Release` -- expected: exit 0, al menos una prueba corrida
- `cd services/api && dotnet format --verify-no-changes` -- expected: exit 0
- `cd apps/bff && npm ci && npm run lint && npm test && npm run build` -- expected: exit 0
- `cd apps/web && npm ci && npm run lint && npm test && npm run build -- --configuration production` -- expected: exit 0
- `npx --yes @stoplight/spectral-cli@6 lint services/api/openapi.yaml apps/bff/openapi.yaml` -- expected: exit 0
- `docker build -f docker/api.Dockerfile -t zebmedic-api:ci .` (igual para `bff` y `web`) -- expected: exit 0

**Manual checks (si no hay CLI):**
- En un PR de prueba, confirmar que los cinco jobs aparecen y que un mensaje de commit inválido bloquea el PR.
