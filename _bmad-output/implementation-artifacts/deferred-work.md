- source_spec: `_bmad-output/implementation-artifacts/spec-1-1-configurar-repositorio-gitflow.md`
  summary: Verificar que el despliegue exige TLS 1.2 o superior en el proxy externo y documentarlo, y comprobar manualmente el cifrado del disco de PostgreSQL en la VM de Oracle Bogotá.
  evidence: Se separó de la historia 1.1 porque el despliegue (`docker-compose.deploy.yml`, proxy TLS y VM) se configura en la historia 1.3, y el cifrado del disco es un ajuste de la VM, no del repositorio.

## Deferred from: code review of spec-1-1-configurar-repositorio-gitflow.md (2026-12-08)

- Job "Contratos OpenAPI" de CI llama a `services/api/openapi.yaml` y `apps/bff/openapi.yaml`, que no existen; el job falla en todo PR (`.github/workflows/ci.yml:26,30`). Severidad alta. Pre-existente en `483973d`. Crear los contratos (AD-14) o condicionar el job, en la historia 1.2 o antes de integrar.
- `commitlint.yml` usa `npx -p` y `.commitlintrc.json` extiende `@commitlint/config-conventional`, que ningún `package.json` declara; puede fallar al resolver el preset en CI. Severidad media, sin verificar. Confirmar abriendo un PR de prueba con un mensaje inválido.
- `CLAUDE.md` ("Repository state") y `apps/bff/AGENTS.md` (catálogo de paquetes de Nest no aprobados) están desactualizados. Corregir a mano, porque son archivos de contexto de agentes.
- Protección de `develop` no configurada: CONTRIBUTING.md exige bloquear push directo también en `develop`, y el comando de la spec solo cubre `main`. Ejecutar el comando de protección de `develop` (la persona responsable) antes de integrar cualquier PR. Motivo del diferimiento: acción del responsable del repositorio, fuera del alcance de la 1.1.

## Deferred from: code review of spec-1-2-pipeline-de-ci-en-cada-pr.md (2026-12-09)

- Job BFF de CI ejecuta `npm test` pero no la suite e2e (`apps/bff/test/health.e2e-spec.ts`), que solo corre con `npm run test:e2e`. `/health` sí está cubierto por la prueba unitaria. Pre-existente en la configuración de Vitest. Decidir si la suite e2e entra en CI.
- Aprobación humana de los contratos OpenAPI (AD-14) sin registro. Proceso del responsable del proyecto.
- `openapi-templates/typescript-fetch/runtime.mustache` es una copia de 625 líneas sin versión upstream registrada. Dificulta futuras actualizaciones del generador.
