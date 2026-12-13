---
title: 'Aprobar el contrato OpenAPI y generar el cliente TypeScript'
type: 'feature'
created: '2026-12-13'
status: 'done'
route: 'dispatch'
review_loop_iteration: 0
context: []
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Problem:** Los contratos OpenAPI de la API y del BFF solo tienen `GET /health`. La épica 1 necesita también el estado de sesión y el cierre de sesión, y la PWA no tiene cliente TypeScript generado con esas operaciones. Sin el contrato ampliado, las historias 1.5 a 1.8 no pueden implementarse contra una definición aprobada (AD-14).

**Approach:** Ampliar `apps/bff/openapi.yaml` y `services/api/openapi.yaml` con `GET /health`, el estado de sesión y el cierre de sesión. Pasar el lint de Spectral sin errores ni advertencias. Regenerar el cliente TypeScript de la PWA desde el contrato del BFF con el generador y la plantilla del repositorio, sin editarlo a mano.

## Boundaries & Constraints

**Always:** El contrato se escribe antes de implementar (AD-14). El cliente de la PWA sale del contrato del BFF, nunca de un tipo escrito a mano. Las rutas del BFF y de la API se documentan en esta spec. Un cambio incompatible se publica como endpoint nuevo.

**Never:** No se implementa lógica de sesión, OAuth, JWT ni base de datos (eso es 1.5 a 1.8). No se edita a mano el cliente generado. No se incluyen datos personales ni de salud en los ejemplos del contrato.

</frozen-after-approval>

## Decisiones de diseño

- **Rutas del BFF:** `GET /health` (sin cambios), `GET /auth/session` y `POST /auth/logout`. El BFF no usa prefijo `/api`, igual que `/health` en la 1-2. El prefijo `/auth` agrupa las rutas de sesión que la PWA llama.
- **Estado de sesión del BFF:** responde 200 siempre. Sin cookie válida devuelve `authenticated: false` y no 401, para que la PWA decida si muestra el inicio de sesión sin tratarlo como error. `userId` aparece solo si hay sesión.
- **Cierre de sesión del BFF:** `POST /auth/logout` responde 204 y es idempotente. La PWA debe vaciar el almacén local o advertir antes de llamarlo (AD-7).
- **Rutas de la API:** `GET /health`, `GET /auth/session` (valida el JWT de acceso y devuelve `userId`, 401 si no es válido) y `POST /auth/logout` (revoca el refresh token asociado, 204). Ambas exigen `bearerAuth` (JWT).
- **Etiquetas sin tilde** (`Sesion`, `Autenticacion`): el generador de TypeScript quita los caracteres no ASCII y generaba `SesinApi`.
- **Sin datos personales:** `SessionState` del BFF y de la API expone solo `authenticated`/`userId`, sin correo ni nombre.

## Code Map

- `apps/bff/openapi.yaml` -- contrato del BFF, versión 0.2.0. Fuente del cliente de la PWA.
- `services/api/openapi.yaml` -- contrato de la API, versión 0.2.0.
- `apps/web/src/app/api-client/` -- cliente generado. Nuevos `apis/SesionApi.ts`, `apis/SistemaApi.ts` y `models/`. Se eliminó `DefaultApi.ts`, que el generador ya no produce porque las operaciones tienen etiqueta.
- `openapi-templates/typescript-fetch/runtime.mustache` -- plantilla parcheada del repositorio, usada sin cambios.

## Tasks & Acceptance

**Execution:**
- [x] `apps/bff/openapi.yaml` -- `GET /health`, `GET /auth/session` y `POST /auth/logout` con esquemas `HealthStatus` y `SessionState`.
- [x] `services/api/openapi.yaml` -- `GET /health`, `GET /auth/session` y `POST /auth/logout` con `bearerAuth`.
- [x] `apps/web/src/app/api-client/` -- regenerado desde el contrato del BFF con el comando del CLAUDE.md.
- [x] `_bmad-output/implementation-artifacts/sprint-status.yaml` -- historia 1-4 pasa a `review`.

**Acceptance Criteria:**
- Given el contrato inicial de la épica 1, when se revisa, then queda versionado en el repositorio mediante el PR de esta historia.
- Given el contrato aprobado, when se ejecuta la generación, then el cliente de la PWA se produce sin edición manual.
- Given un cambio que rompe compatibilidad, when corre el CI, then el lint de Spectral y el chequeo de sincronía fallan. **Parcial:** el CI detecta un contrato inválido o un cliente desincronizado, pero no hay un chequeo automático de compatibilidad entre versiones (por ejemplo oasdiff). Queda para una historia posterior.
- Given un endpoint nuevo, when se abre su PR, then no se integra si no aparece en el contrato. **Parcial:** es una regla de revisión; no hay chequeo automático en CI.
- Given el cliente generado, when la PWA lo compila, then compila sin errores. **Parcial:** la PWA todavía no importa el cliente, así que `ng build` no lo recorre. Se comprobó con `tsc` en modo estricto sobre `api-client/index.ts`.
- Given el cliente generado, then no contiene lógica de negocio, solo tipos y llamadas HTTP.

## Design Notes

El contrato de la API se escribió igual que el del BFF en las operaciones de sesión. La API aún no tiene endpoints, así que la aprobación de 1.4 no adelanta implementación.

## Verification

**Commands (resultado real, en el worktree `feature/1-4-contrato-openapi-epica-1`):**
- `npx --yes @stoplight/spectral-cli@6 lint services/api/openapi.yaml apps/bff/openapi.yaml` -- exit 0, sin errores ni advertencias.
- `npx --yes @openapitools/openapi-generator-cli@2 generate -i apps/bff/openapi.yaml -g typescript-fetch -t openapi-templates/typescript-fetch -o apps/web/src/app/api-client --skip-validate-spec` -- exit 0. Requiere Java 21. Java 21 ya estaba instalado (Temurin 21.0.13) en `C:/Program Files/Eclipse Adoptium/jdk-21.0.13.10002-hotspot` pero no estaba en el PATH de la sesión; se añadió solo para este comando. El intento de `winget install` devolvió 43 porque el paquete ya estaba instalado.
- `apps/bff`: `npm ci` exit 0; `npm run lint` exit 0; `npm test` exit 0 (2 pruebas); `npm run build` exit 0.
- `apps/web`: `npm ci` exit 0; `npm run build -- --configuration production` exit 0; `npm run lint` exit 0; `npm test` exit 0 (2 pruebas).
- `tsc --ignoreConfig --strict ... src/app/api-client/index.ts` -- exit 0.

**Not run:**
- Verificación de sincronía del cliente en CI: el comando de `ci.yml` (generar y `git diff --exit-code`) se comprobó localmente re-generando y el resultado es idéntico al commiteado; el `git diff` en CI se ejecutará en el PR.
- `dotnet` y Docker: no se tocaron en esta historia.

## Suggested Review Order

1. `apps/bff/openapi.yaml` -- contrato de la PWA y decisiones de sesión.
2. `services/api/openapi.yaml` -- contrato de la API con `bearerAuth`.
3. `apps/web/src/app/api-client/apis/SesionApi.ts` -- cliente generado (no editar a mano).
