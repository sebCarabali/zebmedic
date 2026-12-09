# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Repository state

ZebMedic is a personal health tracker (MVP: appointments, medication plans, blood pressure and heart rate readings, consultation summary). The repo is still in scaffolding: the Docker files, compose files, CI/CD workflows, contributing rules and planning documents exist, but **`services/api/`, `apps/bff/` and `apps/web/` do not exist yet**. The commands below are the ones CI runs against those projects once they are created; they have not been run locally. Check that the project exists before running a command for it.

## Commands

The authoritative commands are in `.github/workflows/ci.yml`.

**API (.NET 10, `services/api/`)**
- Restore and build: `dotnet restore`, then `dotnet build --no-restore --configuration Release -warnaserror`
- Tests (needs PostgreSQL 18; CI supplies the connection string through the `ConnectionStrings__Test` env var): `dotnet test --no-build --configuration Release`
- Single test: `dotnet test --filter "FullyQualifiedName~NombreDeLaPrueba"`
- Style check (CI enforces it): `dotnet format --verify-no-changes`

**BFF (NestJS, `apps/bff/`, Node 24)**
- `npm ci`, `npm run lint`, `npm test`, `npm run build`
- Vitest runs unit tests (`*.spec.ts`); `npm run test:e2e` runs the e2e suite in `test/`.

**PWA (Angular, `apps/web/`, Node 24)**
- Tests run with Vitest: `npm test`
- Production build: `npm run build -- --configuration production`
- Lint: `npm run lint`

**OpenAPI contracts** (see AD-14 below)
- Lint: `npx --yes @stoplight/spectral-cli@6 lint services/api/openapi.yaml apps/bff/openapi.yaml`
- Regenerate the PWA client after changing the BFF contract: `npx --yes @openapitools/openapi-generator-cli@2 generate -i apps/bff/openapi.yaml -g typescript-fetch -t openapi-templates/typescript-fetch -o apps/web/src/app/api-client --skip-validate-spec`. The `-t` folder holds a patched `runtime.mustache` (adds `override` to `cause`, needed by the PWA's strict TypeScript); it needs Java 21 installed. CI fails if the committed client differs from the generated one, so commit the regenerated client with the contract change.

**Docker**
- Build an image from the repo root (the build context is always the root): `docker build -f docker/api.Dockerfile -t zebmedic-api:ci .` (same for `bff` and `web`).
- Local stack: `docker compose -f docker-compose.yml up --build`. It needs a `.env` with `DB_PASSWORD` and `OAUTH_GOOGLE_CLIENT_ID`, plus `secrets/jwt_signing_key.dev.pem` and `secrets/google_client_secret.dev.txt`. All of these are git-ignored. Local ports: web 8080, BFF 3000, API 8081, PostgreSQL 5432.

## Architecture

One bounded context, "Salud personal", split into three deployable units. The binding spec is `_bmad-output/planning-artifacts/architecture/architecture-ZebMedic-2026-12-08/ARCHITECTURE-SPINE.md` (decisions AD-1 to AD-16). Read it before changing anything structural.

- **`services/api/`** (.NET 10): the only source of truth for data and business rules. Four projects: `ZebMedic.Domain` (aggregates, `VitalRange`, rules, events), `ZebMedic.Application` (use cases and ports), `ZebMedic.Infrastructure` (EF Core + PostgreSQL, field encryption, ASP.NET Core Identity), `ZebMedic.Api` (HTTP endpoints, startup).
- **`apps/bff/`** (NestJS): browser session through an HttpOnly cookie, OAuth/OIDC with Google, response aggregation. It stores tokens server-side, keeps no users, and holds no business rules.
- **`apps/web/`** (Angular PWA): UI, IndexedDB through Dexie, an outbox queue, service worker.

Request path: PWA → BFF (cookie) → API (JWT). Only the API touches the database.

### Dependency rules (AD-2, AD-12)
- In .NET, `Domain` references nothing; `Application` references `Domain`; `Infrastructure` and `Api` reference `Application`.
- Use cases never import an HTTP framework, an ORM, or Angular.
- Business rules live only in `Domain` or `Application`. The BFF and the PWA validate format only.

### Offline-first writes (AD-4, AD-5)
- The UI calls a command on the PWA application service. The command writes the record and its outbox entry to IndexedDB in one local transaction. Components never write to Dexie or call the API directly.
- Every record gets a client-generated UUIDv7. Remote writes are idempotent by that `Id`.
- Conflicts: the edit the API receives last wins. The client clock is only displayed. A delete counts as an edit. The overwritten version goes into `audit_log`, which is append-only: the API never runs `UPDATE` or `DELETE` on it.

### Aggregates and ids (AD-3)
- `MedicalAppointment`, `MedicationPlan` (owns its `IntakeLog`s), `VitalSignReading`.
- Aggregates reference each other only by `Id`. `IntakeLog` changes go through its `MedicationPlan`.
- `IntakeLog.Id = UUIDv5(PlanId, ScheduledAt)`, so the PWA and the API produce the same intake without coordinating.

### Data isolation and deletes (AD-9, AD-10)
- The infrastructure layer applies a global filter on `UserId` (the JWT `sub`) to every aggregate query. Integration tests must prove that two accounts cannot see each other's data.
- Vital readings are soft-deleted with `DeletedAt`. Views and the summary exclude non-null `DeletedAt`.

### Identity (AD-8)
- Google OIDC with authorization code and PKCE runs in the BFF. The API owns the user: it maps the (provider, subject) pair, or a verified email, to one `UserId`.
- Email and password use ASP.NET Core Identity inside the API. The password never leaves the API and is never stored in clear.
- Both flows end in an API-issued JWT (short-lived access token, rotated refresh token stored hashed). The BFF keeps the tokens server-side. Tokens never go into `localStorage` or `sessionStorage`.

### Clinical rules (AD-6, AD-11)
- `VitalRange` in the Domain is the only place plausibility ranges are defined. The API serves them at `GET /reference/vital-ranges`. CI exports them as a versioned JSON file that ships in the PWA build, so first-run validation works offline. The API validates again before persisting.
- A value outside its range is stored only with status `VALOR_ATIPICO_CONFIRMADO`.
- The product must not produce diagnostic language or classifications (no "hipertensión", no traffic lights). UI text comes only from `EXPERIENCE.md` in `_bmad-output/planning-artifacts/ux-designs/`.

### Contracts first (AD-14)
- An OpenAPI spec for the API and for the BFF is written and approved before its story is implemented. The PWA client is generated from the BFF spec, and nothing writes its own response types.
- An incompatible change ships as a new endpoint version. The old endpoint stays.

### Sensitive data (AD-7)
- Logs never contain health values or notes. Appointment notes are encrypted per field with AES-256-GCM and envelope encryption.
- The PWA keeps health data in clear in IndexedDB (an accepted risk, see Deferred in the spine). Logout must wipe the local store, after the outbox is flushed or the user is warned.

### Code conventions (AD-13, AD-12)
- One class, interface or enum per file, named after the type.
- Each pattern used must be named in the story that introduces it. A new pattern needs an entry in the memlog (`.memlog.md` next to the planning artifacts).

## Git workflow

Follow `CONTRIBUTING.md` (GitFlow, Spanish):
- `main` is production. `develop` is integration and deploys to staging. Nobody commits or pushes directly to either. Everything enters through a PR to `develop`, or to `main` for release and hotfix branches.
- Start each story from an updated base: `git fetch origin`, then `git switch -c feature/<id>-<desc> origin/develop`.
- Commits follow Conventional Commits: `feat`, `fix`, `docs`, `style`, `refactor`, `test`, `chore`, `build`, `ci`, `perf`, `revert`.
- Claude does not merge PRs. Create the PR, leave it open, and give the user the command to run: `gh pr merge <n> --repo sebCarabali/zebmedic --merge --delete-branch`. Do not use auto-merge, even when CI passes.
- The repo is public. Never commit real secrets, `.env` files, patient data, or screenshots with real health information. Use `.env.example` with fake values.

## CI/CD

- CI (`ci.yml`) runs on PRs to `develop`/`main` and on pushes to `develop`. It covers contract lint and client sync, the three test suites, `dotnet format`, the Docker builds, and a Trivy scan of the API image (fails on CRITICAL/HIGH).
- CD (`cd.yml`) pushes images tagged with the commit SHA to OCIR (Bogotá). A push to `develop` deploys to staging. A `vX.Y.Z` tag deploys to production after approval in the `production` environment. Never deploy `latest`.
- Versions marked `[ASSUMPTION]` in the workflows and in the spine are unverified. Confirm them before pinning.

## Planning artifacts

- `_bmad-output/planning-artifacts/`: brief, PRD, epics (`epics.md`), architecture spine, UX (`DESIGN.md`, `EXPERIENCE.md`, mockups).
- `_bmad-output/implementation-artifacts/sprint-status.yaml`: story status, tracked in files. Story ids look like `1-2-pipeline-de-ci-en-cada-pr`.
- `.claude/skills/bmad-*` and `_bmad/`: BMAD workflow tooling. It is not application code.
- The copies in `_bmad-output/.../ci-cd/` are reference material. The root `docker/`, `docker-compose*.yml` and `.github/workflows/` files are the ones that run.
