---
title: 'Historia 1.1: Configurar el repositorio, los tres proyectos y GitFlow'
type: 'feature'
created: '2026-12-08'
status: 'done'
route: 'dispatch'
review_loop_iteration: 0
baseline_commit: '483973d773201840e069518c3c2222d2a3efa430'
context: ['{project-root}/CONTRIBUTING.md', '{project-root}/_bmad-output/planning-artifacts/architecture/architecture-ZebMedic-2026-12-08/ARCHITECTURE-SPINE.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Problem:** El repositorio solo tiene documentación, Docker y CI. No existen `services/api/`, `apps/bff/` ni `apps/web/`, así que ninguna historia puede construir ni integrarse por PR desde una base común.

**Approach:** Crear los tres proyectos vacíos pero compilables y arrancables (API .NET 10 con arquitectura de cuatro proyectos, BFF NestJS, PWA Angular), con un `GET /health` en la API, un README con los comandos de arranque y reglas de GitFlow verificables.

## Boundaries & Constraints

**Always:** Cada proyecto compila y arranca en local con los comandos de `CLAUDE.md`. La prueba de arquitectura de la API falla si `ZebMedic.Domain` referencia infraestructura (AD-2). Los commits siguen Conventional Commits, y cada tarea va en su propio commit. No se incluyen secretos, `.env` ni datos reales.

**Never:** No implementar lógica de negocio ni endpoints distintos de `/health`. No crear el pipeline de CI (historia 1.2), el despliegue ni la verificación de TLS y cifrado de disco (historia 1.3, ver `deferred-work.md`).

## I/O & Edge-Case Matrix

| Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----------|--------------|---------------------------|----------------|
| Health OK | `GET /health` con la API arrancada | 200 | N/A |
| Dominio impuro | `ZebMedic.Domain` referencia `ZebMedic.Infrastructure` | Prueba de arquitectura falla | Build en rojo |
| Commit inválido | Mensaje que no sigue Conventional Commits | Validación rechaza e indica el formato | Mensaje con formato esperado |

</frozen-after-approval>

## Decisions

- **Versiones:** se usan las plantillas más recientes de .NET 10, NestJS y Angular. Al fijar las versiones de CI, las marcadas `[ASSUMPTION]` se confirman antes de fijarlas.
- **Protección de ramas:** se protege solo `main`, como indica el criterio. El comando `gh api` lo ejecuta la persona responsable, no el agente.
- **Conventional Commits:** la validación se añade en esta historia con un workflow mínimo.
- **Commits:** cada tarea de la lista va en su propio commit.

## Code Map

- `_bmad-output/planning-artifacts/epics.md` -- criterios de aceptación de la historia 1.1 (línea 169).
- `_bmad-output/planning-artifacts/architecture/architecture-ZebMedic-2026-12-08/ARCHITECTURE-SPINE.md` -- AD-2 (dependencias), AD-15 (GitFlow), AD-16 (CI/CD).
- `CLAUDE.md`, `CONTRIBUTING.md` -- comandos oficiales y reglas de flujo. Reutilizar; no cambiar el flujo descrito.
- `.github/workflows/ci.yml`, `.github/workflows/cd.yml` -- rutas `services/api`, `apps/bff`, `apps/web`, y versiones `[ASSUMPTION]`. No modificar en esta historia.
- `docker/api.Dockerfile`, `docker/bff.Dockerfile`, `docker/web.Dockerfile`, `docker-compose.yml` -- ya existen; reutilizar. Puertos locales: web 8080, BFF 3000, API 8081, PostgreSQL 5432.
- `.gitignore` -- ya ignora `.env` y `secrets/`. Reutilizar.

## Tasks & Acceptance

**Execution:**
- [x] `services/api/` -- crear la solución .NET 10 con `ZebMedic.Domain`, `ZebMedic.Application`, `ZebMedic.Infrastructure`, `ZebMedic.Api` y un proyecto de pruebas -- cubre el primer criterio de la API. Commit propio.
- [x] `services/api/ZebMedic.Api` -- añadir `GET /health` -- cubre el criterio de salud. Commit propio.
- [x] `services/api/tests` -- prueba de arquitectura de dependencias (AD-2) -- cubre el criterio de dominio puro. Commit propio.
- [x] `apps/bff/` -- crear el proyecto NestJS con `npm run lint`, `npm test` y `npm run build` funcionales -- cubre el criterio del BFF. Commit propio.
- [x] `apps/web/` -- crear el proyecto Angular con `npm test` y `npm run build` funcionales -- cubre el criterio de la PWA. Commit propio.
- [x] `README.md` -- documentar los comandos de arranque de los tres proyectos y las reglas de ramas -- cubre el criterio del README. Commit propio.
- [x] `.github/workflows/commitlint.yml` y configuración de commitlint -- validar Conventional Commits en PRs hacia `develop` y `main` -- cubre el criterio de formato de commits. Commit propio.
- [x] Protección de `main` -- entregar el comando `gh api` que la activa; lo ejecuta la persona responsable -- cubre el criterio de push directo rechazado. Sin commit.

**Acceptance Criteria:**
- Given un repositorio recién clonado, when se siguen los comandos del README, then la API, el BFF y la PWA compilan y arrancan sin errores.
- Given la API arrancada, when se llama `GET /health`, then responde 200.
- Given una rama nueva de historia, when se crea, then su nombre es `feature/<id>-<desc>` y nace de `origin/develop`.
- Given un commit que no sigue Conventional Commits, when se abre un PR, then la validación lo rechaza e indica el formato esperado.
- Given `main` protegida, when alguien hace push directo, then GitHub lo rechaza.
- Given el dominio de la API, when se ejecuta la prueba de arquitectura, then falla si `ZebMedic.Domain` referencia infraestructura.

### Review Findings

Revisión `bmad-code-review` sobre `483973d...HEAD` (capas: Blind Hunter, Edge Case Hunter, Verification Gap, Acceptance Auditor).

- [x] [Review][Decision] `@nestjs/mau` y el script `deploy` sin justificar en la BFF — `apps/bff/package.json:11,33`. Resuelto: **eliminar**. Se quitaron `@nestjs/mau` (con sus dependencias transitivas del lockfile) y el script `deploy`.
- [x] [Review][Decision] Los pasos de test de CI se desvían de una restricción de la spec — `.github/workflows/ci.yml:80,98`. Resuelto: **aprobado**. Se mantiene el cambio a `npm test`, documentado en Implementation Notes.
- [x] [Review][Defer] `develop` sin protección — CONTRIBUTING.md exige que nadie haga push directo a `main` ni a `develop`, y el comando de protección solo cubre `main`. Resuelto: **fuera de la historia**. Motivo: la protección de ramas es una acción del responsable del repositorio fuera del alcance de la 1.1 y debe quedar registrada en `deferred-work.md`. Pendiente antes de integrar nada en `develop`.
- [x] [Review][Patch] `GET /health` de la BFF no lo ejecuta la CI — la prueba HTTP está en `apps/bff/test/health.e2e-spec.ts:19-21`, que `vitest.config.ts` no incluye y `npm test` no ejecuta. Mover la aserción HTTP a un `*.spec.ts` (supertest ya es dependencia) [apps/bff/src/health.controller.spec.ts:15-17]
- [x] [Review][Patch] Entrada de depuración "ng test" apunta a Karma — `apps/web/.vscode/launch.json:17` usa `localhost:9876`, que ya no sirve el runner de Vitest. Eliminar la entrada.
- [x] [Review][Patch] `afterEach` sin guarda enmascara fallos de `beforeEach` — `apps/bff/test/health.e2e-spec.ts:23-25`. Usar `app?.close()`.
- [x] [Review][Patch] Idioma y título de la PWA — `apps/web/src/index.html:2` tiene `lang="en"` y `<title>Web</title>`; el producto es en español y se llama ZebMedic. Corregir ambos.
- [x] [Review][Patch] Falta `strict` en la PWA — `apps/web/tsconfig.json` no tiene `"strict": true`; la BFF sí. Añadirlo y verificar que `npm run build` siga pasando.
- [x] [Review][Patch] Falta `.env.example` — CONTRIBUTING.md y CLAUDE.md piden un `.env.example` con valores ficticios, y el README pide crear un `.env` sin plantilla. Crear el archivo con `DB_PASSWORD` y `OAUTH_GOOGLE_CLIENT_ID` de ejemplo.
- [x] [Review][Defer] Job "Contratos OpenAPI" llama a `services/api/openapi.yaml` y `apps/bff/openapi.yaml`, que no existen — `.github/workflows/ci.yml:26,30`. Severidad alta: el job falla en todo PR. Pre-existente: el job ya está en `483973d`, no lo añade este cambio. Crear los contratos (AD-14) o condicionar el job es una decisión de la historia 1.2 — deferred: pre-existente.
- [x] [Review][Defer] Commitlint puede no resolver `config-conventional` en CI — `.github/workflows/commitlint.yml` usa `npx -p` y `.commitlintrc.json` hace `extends` desde el repo, y ningún `package.json` declara el preset. Severidad media, sin verificar. Deferred: se confirma abriendo un PR de prueba con un mensaje que no cumple el formato y comprobando que el job falla.
- [x] [Review][Defer] Agente de contexto desactualizado — `CLAUDE.md` dice que `services/api`, `apps/bff` y `apps/web` "no existen todavía", y `apps/bff/AGENTS.md` cataloga unos 30 paquetes de Nest no aprobados. Deferred: las correcciones tocan archivos de contexto de agentes, así que las decide una persona.

**Rechazados (resumen):** `.dockerignore` sin `.env`/`secrets/` (falso: ningún Dockerfile hace `COPY . .`); `afterEach` "sin guarda" de la prueba de dominio y nombres de ensamblado (falso o sin daño práctico); `PORT` con `||` y `bootstrap` sin `catch` (Node ya sale con error); `--watch=false` eliminado en la PWA (no verificable, bajo); plantilla por defecto de `app.html` (reemplazarla excede una corrección directa); `AllowedHosts: "*"`, `launchBrowser` en la API y forma distinta de `/health` (bajo; la forma pertenece al contrato de la historia 1.4); engines, `.nvmrc`, `global.json` y formato de Prettier (bajo); patrones sin entrada en memlog (bajo); CODEOWNERS, plantilla de PR y SECURITY.md (no los pide la spec); checkbox de protección de `main` marcado `[x]` (la corrección edita la spec revisada, se rechaza por regla; corregirlo a mano).

## Implementation Notes

- **API:** solución `services/api/ZebMedic.slnx`, proyectos en `services/api/ZebMedic.*/` (el Dockerfile los referencia por nombre). `GET /health` con Minimal API. Pruebas: integración de `/health` (WebApplicationFactory) y reglas de dependencia por reflexión sobre los ensamblados.
- **BFF:** generado con `@nestjs/cli@latest` (Nest 12, Vitest, oxlint). Se quitó `@nestjs/observe` (telemetría de terceros con claves de marcador, fuera de la especificación) y el endpoint de saludo. Queda `GET /health`, que usa el healthcheck de `docker/bff.Dockerfile`.
- **PWA:** generada con `@angular/cli@latest` (Angular 22, sin SSR, Vitest). `ng lint` con angular-eslint. La salida de build está en `dist/web/browser`, la ruta que usa `docker/web.Dockerfile`. No se añadió `@angular/pwa`; eso es la historia 1.10.
- **Desviación de CI:** los pasos `npm test -- --ci` (BFF) y `npm test -- --watch=false --browsers=ChromeHeadless` (PWA) usan opciones de Jest y Karma, que Vitest no admite. Se cambiaron a `npm test` en `.github/workflows/ci.yml`, en commits propios.
- **Commitlint:** `.commitlintrc.json` con `config-conventional`, validado en local con un mensaje correcto (pasa) y uno sin formato (falla).
- **Protección de `main`:** pendiente de ejecución por la persona responsable. Comando sugerido:
  `gh api --method PUT repos/sebCarabali/zebmedic/branches/main/protection --input -` con el cuerpo `{"required_status_checks":null,"enforce_admins":true,"required_pull_request_reviews":{"required_approving_review_count":0},"restrictions":null,"allow_force_pushes":false,"allow_deletions":false}`.
- **Sin subagentes:** la implementación se hizo directamente desde la especificación. La revisión de la historia 1.1 la hace una persona, no el agente.
- **Verificación:** `dotnet build -warnaserror`, `dotnet test` (3/3), `dotnet format --verify-no-changes`, BFF `lint` / `test` / `build` / `test:e2e`, PWA `lint` / `test` / `build --configuration production`: todo en verde. Arranque real: `GET /health` responde 200 en la API (puerto 5067) y en el BFF (puerto 3000).
- **Pendiente fuera del repo:** comprobar el cifrado del disco de PostgreSQL y TLS 1.2+ (historia 1.3, ver `deferred-work.md`).

## Spec Change Log

## Review Triage Log

## Verification

**Commands:**
- `dotnet build --no-restore --configuration Release -warnaserror` (en `services/api`) -- expected: compila sin advertencias
- `dotnet test --no-build --configuration Release` (en `services/api`) -- expected: prueba de arquitectura en verde
- `npm run lint && npm test && npm run build` (en `apps/bff`) -- expected: sin errores
- `npm run lint && npm test && npm run build -- --configuration production` (en `apps/web`) -- expected: sin errores

**Manual checks (if no CLI):**
- Levantar la API y comprobar `GET http://localhost:8081/health` responde 200.
- Tras ejecutar el comando de protección, comprobar en GitHub que `main` rechaza el push directo.
