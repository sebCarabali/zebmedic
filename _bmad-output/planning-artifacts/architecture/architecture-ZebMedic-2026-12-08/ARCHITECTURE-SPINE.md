---
name: 'ZebMedic — Personal Health & Vital Signs Tracker'
type: architecture-spine
purpose: build-substrate
altitude: feature
paradigm: 'hexagonal (ports & adapters) + DDD en la API .NET; BFF NestJS; PWA Angular'
scope: 'MVP: citas médicas, planes de medicamento y tomas, mediciones de presión y frecuencia, historial y resumen de consulta. PWA Angular móvil primero, con uso sin conexión. Identidad por OAuth con respaldo email + contraseña.'
status: final
created: '2026-12-08'
updated: '2026-12-08'
binds: [FR-1..FR-20, NFR-1..NFR-8, UJ-1..UJ-3]
sources:
  - _bmad-output/planning-artifacts/prds/prd-ZebMedic-2026-12-08/prd.md
  - _bmad-output/planning-artifacts/ux-designs/ux-ZebMedic-2026-12-08/DESIGN.md
  - _bmad-output/planning-artifacts/ux-designs/ux-ZebMedic-2026-12-08/EXPERIENCE.md
  - _bmad-output/planning-artifacts/briefs/brief-ZebMedic-2026-12-08/brief.md
companions: []
---

# Architecture Spine — ZebMedic (Personal Health & Vital Signs Tracker)

## Design Paradigm

**Hexagonal (ports & adapters) con DDD**, un solo contexto acotado: *Salud personal*. Vive en la API .NET. El BFF y la PWA son adaptadores de entrada.

| Unidad | Directorio | Rol |
| --- | --- | --- |
| API de dominio (.NET) | `services/api/` | Dominio, aplicación, persistencia y reglas. Única fuente de verdad de los datos y de las reglas. |
| BFF (NestJS) | `apps/bff/` | Sesión del navegador, orquestación de OAuth, agregación de respuestas para la PWA. Sin reglas de negocio. |
| PWA (Angular) | `apps/web/` | UI, almacén local (IndexedDB vía Dexie), cola de salida, service worker. |

Dentro de `services/api/`:

| Capa | Proyecto | Contenido |
| --- | --- | --- |
| Dominio | `ZebMedic.Domain` | Agregados, objetos de valor (`VitalRange`), reglas, eventos. Sin dependencias externas. |
| Aplicación | `ZebMedic.Application` | Casos de uso, puertos (repositorios, reloj, cifrado, emisor de tokens). |
| Adaptadores | `ZebMedic.Infrastructure`, `ZebMedic.Api` | EF Core + PostgreSQL, cifrado de campo, ASP.NET Core Identity, endpoints HTTP. |

## Inherited Invariants

Ninguno. Este es el spine raíz del MVP.

## Invariants & Rules

### AD-1 — Paradigma y mapa de capas

- **Binds:** las tres unidades (API, BFF, PWA) y sus capas.
- **Prevents:** lógica clínica o de validación repartida entre la PWA, el BFF y la API.
- **Rule:** toda regla de negocio vive en `ZebMedic.Domain` o `ZebMedic.Application`. El BFF y la PWA no contienen reglas de negocio; solo orquestan, presentan y validan formato.

### AD-2 — Dirección de dependencias

- **Binds:** todos los proyectos.
- **Prevents:** que la infraestructura contamine el dominio, o que el BFF y la PWA dupliquen reglas.
- **Rule:**
  - En .NET: `Domain` no referencia a nadie. `Application` referencia a `Domain`. `Infrastructure` y `Api` referencian a `Application`.
  - Entre unidades: la PWA llama solo al BFF. El BFF llama solo a la API. Ninguna unidad accede a la base de datos directamente.

```mermaid
flowchart LR
  pwa[apps/web Angular PWA] -->|HTTPS, cookie HttpOnly| bff[apps/bff NestJS]
  bff -->|HTTPS, JWT| api[services/api .NET]
  api --> app[ZebMedic.Application]
  infra[ZebMedic.Infrastructure] --> app
  app --> domain[ZebMedic.Domain]
  api --> infra
```

### AD-3 — Agregados y dueños

- **Binds:** `MedicalAppointment`, `MedicationPlan` (con sus `IntakeLog`), `VitalSignReading`.
- **Prevents:** dos módulos que escriben la misma entidad, y referencias de objeto entre agregados que rompen la sincronización.
- **Rule:** cada agregado tiene un único dueño en `ZebMedic.Domain`. Un agregado referencia a otro solo por `Id`. Las tomas (`IntakeLog`) se modifican solo a través de su `MedicationPlan`. Los `Id` de `IntakeLog` son deterministas, `UUIDv5(PlanId, ScheduledAt)`, para que la PWA y la API generen la misma toma sin coordinarse y no se dupliquen tomas pendientes.

```mermaid
erDiagram
  USER ||--o{ MEDICAL_APPOINTMENT : tiene
  USER ||--o{ MEDICATION_PLAN : tiene
  MEDICATION_PLAN ||--o{ INTAKE_LOG : genera
  USER ||--o{ VITAL_SIGN_READING : registra
```

### AD-4 — Mutaciones offline-first

- **Binds:** todos los comandos que modifican datos del Usuario.
- **Prevents:** rutas de escritura paralelas (UI a base local y API a la vez) que dejan el estado local y el remoto en desacuerdo.
- **Rule:** la PWA invoca comandos del servicio de aplicación de la PWA. El comando escribe en IndexedDB y en la cola de salida dentro de la misma transacción local. Ningún componente de la UI escribe en IndexedDB ni llama a la API directamente.

### AD-5 — Identidad de registros, idempotencia y conflictos

- **Binds:** cola de salida, endpoints de escritura de la API, tabla de auditoría.
- **Prevents:** registros duplicados al reintentar, y pérdida silenciosa de ediciones (NFR-4).
- **Rule:** cada registro tiene `Id` UUIDv7 generado en el cliente. Cada escritura remota es idempotente por `Id`. En conflicto gana la edición que la API recibió más tarde, según su hora de recepción; el reloj del cliente solo se muestra y no decide el orden. Un borrado cuenta como una edición más: si llega después de una edición, gana el borrado. La versión anterior se inserta en `audit_log`, tabla append-only. La API no ejecuta `UPDATE` ni `DELETE` sobre `audit_log`.

### AD-6 — Rangos de plausibilidad: fuente única en el dominio

- **Binds:** FR-10, FR-12, SM-Q1.
- **Prevents:** que la PWA acepte valores que la API rechaza, o que cada lado tenga su propia tabla de rangos.
- **Rule:** los rangos viven solo en `VitalRange` (.NET). La API expone `GET /reference/vital-ranges` con los rangos. Los rangos también se exportan como archivo JSON versionado desde el dominio en CI, y ese archivo va dentro del build de la PWA; así la primera instalación valida sin conexión. Cuando `GET /reference/vital-ranges` devuelve una versión distinta, la PWA descarga la nueva. La API valida de nuevo antes de persistir. Un valor fuera de rango solo se guarda con el estado `VALOR_ATIPICO_CONFIRMADO`.

### AD-7 — Cifrado

- **Binds:** NFR-1, notas de Cita médica, tabla de auditoría.
- **Prevents:** notas o valores sensibles en texto plano en la base de datos, en logs o en el almacenamiento del navegador.
- **Rule:** TLS 1.2 o superior en todos los saltos. Cifrado de disco en PostgreSQL. Los respaldos se cifran antes de salir de Oracle Bogotá, y sus claves se gestionan dentro de Colombia. Las notas de Cita médica se cifran a nivel de campo con AES-256-GCM y envelope encryption; la clave de datos se envuelve con una clave gestionada fuera de la base. Los logs nunca contienen valores de salud ni notas.

### AD-8 — Identidad: OAuth primario con respaldo email + contraseña

- **Binds:** NFR-8, flujo de inicio de sesión, todos los endpoints protegidos.
- **Prevents:** tokens expuestos al JavaScript del navegador, y cuentas con dos identidades que no se reconcilian.
- **Rule:**
  1. El inicio de sesión principal es OAuth 2.0 / OpenID Connect con Google como proveedor, con código de autorización y PKCE. El flujo corre en el BFF.
  2. El respaldo es email + contraseña. El registro y la verificación de contraseña corren en la API con ASP.NET Core Identity; la contraseña nunca sale de la API y nunca se guarda en claro.
  3. Ambos flujos terminan en un JWT firmado por la API (`access token` de vida corta y `refresh token` rotado, guardado con hash). El BFF guarda los tokens en el servidor y entrega al navegador una cookie HttpOnly, Secure y SameSite=Strict. Los tokens no se guardan en `localStorage` ni en `sessionStorage`.
  4. La API es dueña de la identidad del Usuario. El par (proveedor, subject) de OAuth o el email verificado de una cuenta con contraseña apunta a un único `UserId`. El BFF no guarda usuarios. Si el email de OAuth coincide con una cuenta de contraseña, se vincula solo después de verificación de propiedad del email.
  5. Cada consulta y escritura en la API filtra por el `sub` del JWT verificado (ver AD-9).

### AD-9 — Autorización por usuario en la persistencia

- **Binds:** todos los endpoints y consultas de la API.
- **Prevents:** acceso cruzado entre usuarios por un filtro olvidado en la PWA o en el BFF.
- **Rule:** la capa de infraestructura aplica un filtro global por `UserId` (`sub` del JWT) a todas las consultas de agregados del Usuario. Ningún endpoint devuelve datos sin ese filtro. Las pruebas de integración verifican el aislamiento entre dos cuentas.

### AD-10 — Borrado lógico y auditoría

- **Binds:** FR-14, FR-15, NFR-6.
- **Prevents:** pérdida de trazabilidad clínica, y mediciones eliminadas que reaparecen en el historial.
- **Rule:** las mediciones se marcan con `DeletedAt` y no se borran físicamente. Las consultas de vistas y del resumen excluyen `DeletedAt` no nulo. Cada cambio deja una entrada en `audit_log`.

### AD-11 — Sin lenguaje ni lógica diagnóstica

- **Binds:** FR-20, NFR-7, todos los textos de la UI.
- **Prevents:** clasificaciones clínicas automáticas que el producto no debe emitir.
- **Rule:** el dominio no contiene clasificaciones del tipo "hipertensión" ni semáforos. Los textos de la UI se toman solo de `EXPERIENCE.md`. La revisión de código revisa cambios en `VitalRange` y en textos.

### AD-12 — Principios de diseño obligatorios

- **Binds:** todo el código de `services/api/`, `apps/bff/` y `apps/web/`.
- **Prevents:** clases con varias responsabilidades, dependencias concretas que impiden probar, y patrones elegidos a mano en cada módulo.
- **Rule:**
  1. **SOLID** en todo el código. Una clase tiene una razón de cambio (SRP). Las dependencias se inyectan por abstracción (DIP). Las interfaces son pequeñas y específicas al consumidor (ISP).
  2. **Arquitectura limpia:** las reglas de la AD-2 aplican a cada unidad. Ningún caso de uso importa un framework HTTP, un ORM ni Angular.
  3. **Patrones de diseño permitidos, nombrados en la historia que los usa:**
     - API: Repository, Unit of Work, Factory (creación de agregados válidos), Strategy (reglas de validación), Outbox (cola de salida en el servidor si aplica), Command/Query para separar escritura y lectura.
     - BFF: Gateway/Facade hacia la API, Adapter para OAuth.
     - PWA: Facade de servicio de aplicación, Repository sobre Dexie, Observer (estado reactivo de Angular), componentes presentacionales separados de los contenedores.
  4. Un patrón nuevo requiere una entrada en el memlog que explique qué problema resuelve.

### AD-13 — Una clase por archivo

- **Binds:** todos los archivos de código fuente.
- **Prevents:** archivos con varias clases que se vuelven difíciles de revisar y de ubicar.
- **Rule:** cada archivo contiene exactamente una clase, interfaz, enumeración o registro de nivel superior. El nombre del archivo coincide con el del tipo (`MedicalAppointment.cs`, `intake-log.repository.ts`). Los tipos auxiliares privados que no se exponen pueden vivir en el mismo archivo solo si son partes de la misma clase.

### AD-14 — Contratos antes de implementar

- **Binds:** todos los endpoints de la API, del BFF y los mensajes entre unidades.
- **Prevents:** implementaciones que se contradicen entre API, BFF y PWA, y cambios de forma descubiertos tarde.
- **Rule:**
  1. Antes de implementar una historia, su contrato se escribe y se aprueba: especificación OpenAPI para la API y para el BFF, y los tipos de los eventos o comandos.
  2. La PWA consume un cliente TypeScript generado desde la especificación OpenAPI del BFF. Ningún componente escribe su propia forma de respuesta.
  3. Una historia no se integra si su implementación no coincide con el contrato. Las pruebas de contrato se ejecutan en la integración.
  4. Un cambio incompatible en un contrato se hace con una versión nueva del endpoint, no reemplazando el anterior.

### AD-15 — Flujo Git con GitFlow

- **Binds:** todos los repositorios del proyecto y todas las historias.
- **Prevents:** trabajo de una historia construido sobre otra no integrada, y ramas de larga duración que divergen.
- **Rule:**
  1. Ramas permanentes: `main` (producción) y `develop` (integración). Ramas de trabajo: `feature/<id-historia>-<descripcion>`, `release/<version>`, `hotfix/<version>`.
  2. Antes de iniciar cada historia: `git fetch origin` y luego `git switch -c feature/<id-historia>-<descripcion> origin/develop`. Nunca se parte de una rama local sin actualizar.
  3. Las historias se integran a `develop` mediante Pull Request. Un `release/*` sale de `develop` y se integra a `main` y a `develop`. Un `hotfix/*` sale de `main`.
  4. Los mensajes de commit siguen Conventional Commits.
  5. `main` y `develop` no reciben commits directos.

  **Nota:** la rama de integración se llama `develop`, según la convención de GitFlow y la decisión del Usuario.

### AD-16 — CI/CD con GitHub Actions y Docker

- **Binds:** los repositorios, las imágenes de las tres unidades y los entornos `dev`, `staging` y `prod`.
- **Prevents:** imágenes distintas a lo que se probó, secretos en el repositorio, y despliegues a producción sin aprobación.
- **Rule:**
  1. **Docker en todas las unidades:** una imagen por unidad, construida en varias etapas, con usuario no root y sin herramientas de build en el runtime. Los Dockerfiles viven en `docker/`. El desarrollo local usa `docker-compose.yml` (PostgreSQL 18, API, BFF y PWA).
  2. **CI (GitHub Actions):** se ejecuta en cada Pull Request hacia `develop` o `main` y en cada push a `develop`. Incluye: lint de contratos OpenAPI, sincronización del cliente generado (AD-14), build y pruebas de API, BFF y PWA, análisis de estilo, construcción de imágenes y escaneo de vulnerabilidades. Un fallo bloquea la integración.
  3. **CD (GitHub Actions):** un push a `develop` despliega a `staging` de forma automática. Un tag `vX.Y.Z` en `main` despliega a `prod` y requiere aprobación del entorno `production`.
  4. **Imágenes inmutables:** cada imagen se etiqueta con el SHA del commit y se publica en Oracle Container Registry en Bogotá. Ningún despliegue usa `latest`.
  5. **Secretos:** solo en los secretos del entorno de GitHub o en archivos del servidor fuera de Git. Ningún secreto aparece en Dockerfiles, compose ni workflows.
  6. **Verificación:** después de cada despliegue, el job de CD consulta `/health` y falla si no responde.
- **Artefactos de referencia:** `ci-cd/github/workflows/ci.yml`, `ci-cd/github/workflows/cd.yml`, `ci-cd/docker/` y `ci-cd/docker-compose*.yml`. Son definiciones iniciales; se copian a la raíz del repositorio al crearlo.

## Consistency Conventions

| Concern | Convention |
| --- | --- |
| Naming (entities, files, interfaces, events) | Entidades en inglés según el Glosario (`MedicalAppointment`, `IntakeLog`). Términos de UI en español. C#: PascalCase, `I` para interfaces. TypeScript: camelCase, archivos en `kebab-case`. Eventos en pasado (`MeasurementRecorded`). |
| Data & formats | Ids UUIDv7. Fechas en ISO 8601 en UTC; la PWA convierte a la zona del Usuario. Errores con forma `{ code, message, field? }` en las tres unidades. |
| State & cross-cutting | Mutaciones solo por comandos (AD-4). Errores de dominio como resultados tipados; excepciones solo para fallas técnicas. Logs estructurados sin datos de salud. Configuración por variables de entorno validadas al arrancar. |

## Stack

| Name | Version |
| --- | --- |
| .NET (API de dominio) | 10 LTS (10.0.x) |
| ASP.NET Core Identity | incluido con .NET 10 |
| EF Core + Npgsql | acorde a .NET 10 [ASSUMPTION] |
| NestJS (BFF) | 12.x |
| Node.js (BFF y herramientas) | 24 LTS [ASSUMPTION: NestJS 12 exige Node 20.19+ o 22.12+] |
| Angular (PWA) | 22.x |
| @angular/service-worker | acorde a Angular 22 [ASSUMPTION] |
| Dexie (IndexedDB) | 4.4.x |
| PostgreSQL | 18.x |

Las versiones marcadas `[ASSUMPTION]` no se verificaron. Los parches exactos de .NET, Angular y NestJS se confirman al crear los proyectos (`dotnet --list-sdks`, `npm view @angular/core version`, `npm view @nestjs/core version`).

## Structural Seed

### Contexto y contenedores

```mermaid
flowchart LR
  user((Usuario)) -->|PWA instalable| pwa[PWA Angular + Dexie]
  pwa -->|HTTPS, cookie HttpOnly| bff[BFF NestJS]
  bff -->|HTTPS, JWT| api[API .NET 10]
  bff -->|OIDC| idp[Proveedor OAuth externo]
  api --> db[(PostgreSQL 18)]
  api --> kms[Gestor de claves]
```

### Despliegue y entornos

- Entornos: `dev` (local), `staging` y `prod`. Cada uno con su base de datos.
- Tres contenedores: PWA estática, BFF y API. La base es PostgreSQL gestionado.
- Región primaria: Oracle Cloud, Bogotá (`sa-bogota-1`), con una sola zona de disponibilidad. Los respaldos cifrados salen a una región fuera de Colombia (ver Deferred).

### Árbol de código

```text
apps/
  web/              # PWA Angular: UI, IndexedDB (Dexie), cola de salida, service worker
  bff/              # NestJS: sesión por cookie, OAuth, agregación para la PWA
services/
  api/
    ZebMedic.Domain/           # agregados, VitalRange, reglas, eventos
    ZebMedic.Application/      # casos de uso y puertos
    ZebMedic.Infrastructure/   # EF Core, cifrado de campo, Identity
    ZebMedic.Api/              # endpoints HTTP y arranque
```

## Capability → Architecture Map

| Capacidad / Área | Vive en | Gobernado por |
| --- | --- | --- |
| Citas médicas (FR-1 a FR-4) | `Domain/MedicalAppointment`, casos de uso de cita | AD-3, AD-4, AD-7 (notas) |
| Planes y tomas (FR-5 a FR-9) | `Domain/MedicationPlan`, `IntakeLog` | AD-3, AD-4 |
| Mediciones y rangos (FR-10 a FR-14, FR-20) | `Domain/VitalSignReading`, `VitalRange`, `apps/web` | AD-6, AD-10, AD-11 |
| Historial y resumen (FR-15 a FR-19) | proyecciones de lectura en `Application` | AD-9, AD-10 |
| Sin conexión y sincronización (NFR-4) | `apps/web` (Dexie, cola de salida) | AD-4, AD-5, AD-6 |
| Privacidad y cifrado (NFR-1) | `Infrastructure` (cifrado de campo), TLS | AD-7, AD-9 |
| Autenticación (NFR-8) | `apps/bff` (OIDC, cookie), `Infrastructure` (Identity, JWT) | AD-8 |
| Auditoría (NFR-6) | tabla `audit_log` | AD-5, AD-10 |

## Deferred

- **Proveedor OAuth externo: Google** (decidido por el Usuario). Pendiente antes de `prod`: registrar la aplicación en Google Cloud, configurar la pantalla de consentimiento y completar la verificación de la app cuando se pidan alcances sensibles. Solo se piden identidad básica (email, nombre, identificador).
- **Región de respaldos fuera de Colombia** (decidido por el Usuario: respaldos fuera del país): destino por definir. Condición: asesoría jurídica sobre transferencia internacional de datos de salud (Ley 1581) antes de activar el primer respaldo externo. Las claves de cifrado permanecen en Oracle Bogotá.
- **Almacén local en claro (decidido por el Usuario, opción a):** AD-7 cifra los datos en el servidor, pero IndexedDB guarda los datos de salud del Usuario en claro dentro del navegador, aislados por origen. Se acepta ese riesgo. Regla: al cerrar sesión, la PWA borra el almacén local completo y la cola de salida pendiente se envía antes de borrar, o se advierte al Usuario si no hay conexión. Un dispositivo compartido requiere cerrar sesión explícitamente.
- **Riesgo conocido:** la región Bogotá tiene una sola zona de disponibilidad. Si falla, la recuperación depende de los respaldos externos. El RTO y el RPO se definen al desplegar `prod`.
- **Asesoría jurídica** sobre historia clínica y conservación de datos (Ley 1581). Condición: antes de `prod`.
- **Estrategia de backups, retención y restauración**: se define al desplegar `prod`.
- **Monitoreo y alertas operativas**: se define con el primer despliegue en `staging`.
- **Proveedor de hosting: Oracle Cloud** (decidido). **CI/CD:** GitHub Actions (AD-16). Pendiente de confirmar: despliegue en VM con docker compose frente a OKE, y los códigos de región y namespace de OCIR.
- **Pruebas con usuarios y verificación de contraste WCAG**: fuera de la arquitectura; condición: UX pendiente de verificación.
- **Versiones exactas** marcadas `[ASSUMPTION]`: se confirman al crear los proyectos.
