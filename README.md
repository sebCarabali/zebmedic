# ZebMedic

Registro personal de salud: citas, planes de medicación, mediciones de presión y frecuencia cardíaca, y resumen para consulta.

## Proyectos

| Proyecto | Ruta | Tecnología |
|---|---|---|
| API | `services/api/` | .NET 10 |
| BFF | `apps/bff/` | NestJS, Node 24 |
| PWA | `apps/web/` | Angular, Node 24 |

Solo la API accede a la base de datos. Ruta de las peticiones: PWA → BFF (cookie) → API (JWT).

## Requisitos

- .NET SDK 10
- Node.js 24 y npm
- Docker (para el stack local completo)

## Comandos

### API (`services/api/`)

```bash
dotnet restore
dotnet build --no-restore --configuration Release -warnaserror
dotnet test --no-build --configuration Release
dotnet format --verify-no-changes
dotnet run --project ZebMedic.Api     # GET http://localhost:5067/health
```

### BFF (`apps/bff/`)

```bash
npm ci
npm run lint
npm test
npm run build
npm run start:dev                     # GET http://localhost:3000/health
```

### PWA (`apps/web/`)

```bash
npm ci
npm run lint
npm test
npm run build -- --configuration production
npm start                             # http://localhost:4200
```

### Stack local con Docker

Requiere un `.env` con `DB_PASSWORD` y `OAUTH_GOOGLE_CLIENT_ID`, y los secretos de desarrollo en `secrets/`. Ambos están ignorados por Git y no se incluyen en el repositorio.

```bash
docker compose -f docker-compose.yml up --build
```

Puertos locales: web 8080, BFF 3000, API 8081, PostgreSQL 5432.

## Flujo de ramas (GitFlow)

Consulta [CONTRIBUTING.md](CONTRIBUTING.md) para el detalle.

- `main` es producción y `develop` es integración. Nadie hace push directo a ninguna de las dos.
- Cada historia nace de `origin/develop` en una rama `feature/<id>-<desc>`.
- Los commits siguen Conventional Commits (`feat`, `fix`, `docs`, `chore`, …).
- Todo entra por Pull Request.

## Documentación

- [CONTRIBUTING.md](CONTRIBUTING.md): flujo de trabajo y reglas de commits.
- [CLAUDE.md](CLAUDE.md): guía para agentes sobre comandos y arquitectura.
- `_bmad-output/planning-artifacts/`: planificación, épicas y arquitectura.
