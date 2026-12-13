---
title: 'Iniciar sesión con email y contraseña'
type: 'feature'
created: '2026-12-13'
status: 'done'
route: 'dispatch'
review_loop_iteration: 0
context: []
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Problem:** La persona usuaria necesita entrar a ZebMedic aunque no tenga cuenta de Google. Hoy no hay registro ni inicio de sesión: solo existen `GET /health` y los contratos de la épica 1.

**Approach:** Registro y inicio de sesión con email y contraseña. La API crea la cuenta con ASP.NET Core Identity, aplica la regla de contraseña del dominio y bloquea la cuenta tras cinco intentos fallidos. Emite un JWT de acceso. El BFF guarda ese token en el servidor y entrega al navegador solo la cookie de sesión `zm_sesion` (HttpOnly, Secure, SameSite=Strict).

## Boundaries & Constraints

**Always:** La contraseña nunca sale de la API y se guarda solo como hash de ASP.NET Core Identity. Los tokens nunca llegan al navegador ni a `localStorage`. Las respuestas de error no revelan si un email existe, salvo el 409 del registro que exige la historia. Los contratos OpenAPI de ambos servicios se actualizan antes que el código y el cliente de la PWA se genera desde el contrato del BFF (AD-14).

**Ask First:** Confirmar los valores `[ASSUMPTION]`: 10 caracteres de contraseña, 5 intentos y 15 minutos de bloqueo.

**Never:** No se implementa el inicio con Google (historia 1.5) ni la vinculación de cuentas (historia 1.7). No se emiten refresh tokens (historia 1.8). No se escribe lógica de negocio en el BFF ni en la PWA: el BFF valida solo que existan los campos.

## I/O & Edge-Case Matrix

| Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----------|--------------|---------------------------|----------------|
| Registro válido | Email nuevo, contraseña de 10 o más caracteres | 201 en la API; BFF responde `{authenticated: true, userId}` y la cookie `zm_sesion` | N/A |
| Contraseña corta | Contraseña de 9 caracteres | 400 con "al menos 10 caracteres"; no se crea cuenta | Mensaje de la API pasa al BFF |
| Email ya registrado | Email con cuenta existente | 409 con "Inicia sesión para continuar"; sin datos de la cuenta; sin cookie | Mensaje de la API pasa al BFF |
| Email mal formado | `no-es-email` | 400 en registro; 401 genérico en inicio | Sin cuenta creada |
| Inicio correcto | Credenciales válidas | 200; misma cookie segura que el registro | N/A |
| Credenciales incorrectas | Contraseña mala o email inexistente | 401 con el mismo mensaje para ambos casos | Mismo tiempo de respuesta: se calcula un hash aunque la cuenta no exista |
| Cuatro fallos seguidos | 4 contraseñas malas y luego la buena | 200: no bloquea | N/A |
| Cinco fallos seguidos | 5 contraseñas malas y luego la buena | 429 con `Retry-After: 900` y mensaje de 15 minutos, aunque la contraseña sea correcta | El bloqueo dura 15 minutos desde el quinto fallo |
| Contraseña en la base | Cuenta registrada | Solo hash `AQAAAA...` de Identity; la contraseña no aparece en ninguna columna | N/A |
| API no disponible | La API no responde o responde 5xx | 503 con mensaje en español | Sin cookie |

</frozen-after-approval>

## Code Map

- `services/api/ZebMedic.Domain/Cuentas/ReglasDeContrasena.cs` -- mínimo de 10 caracteres, única definición de la regla.
- `services/api/ZebMedic.Domain/Cuentas/ReglasDeEmail.cs` -- formato del email con `MailAddress`.
- `services/api/ZebMedic.Application/Cuentas/` -- casos de uso `RegistrarCuentaCasoDeUso` e `IniciarSesionCasoDeUso`, y sus resultados. Sin Identity ni HTTP.
- `services/api/ZebMedic.Application/Ports/IGestorDeCuentas.cs`, `IEmisorDeTokens.cs` -- puertos.
- `services/api/ZebMedic.Infrastructure/Identidad/` -- adaptadores: `GestorDeCuentasIdentity`, `EmisorDeTokensJwt`, `ConfiguracionDeIdentidad` (contraseña y bloqueo), `ZebMedicIdentityDbContext`, `UsuarioZebMedic`, `OpcionesJwt`.
- `services/api/ZebMedic.Infrastructure/ZebMedicInfrastructureExtensions.cs` -- registro de Identity y del emisor de JWT.
- `services/api/ZebMedic.Api/Cuentas/` -- `CuentasEndpoints` (`POST /auth/register`, `POST /auth/login`), DTO de entrada y de salida.
- `services/api/ZebMedic.Api/Program.cs` -- cableado; PostgreSQL con Npgsql en la cadena `ZebMedic`.
- `services/api/ZebMedic.Tests/Cuentas/` -- pruebas de integración con la API real sobre SQLite en memoria, una por criterio.
- `apps/bff/src/auth/` -- `AuthController`, `CuentasApiClient`, `SessionStore`, `session-cookie.ts`, DTO y pruebas.
- `apps/bff/src/app.module.ts` -- importa `AuthModule`.
- `services/api/openapi.yaml` (0.3.0) y `apps/bff/openapi.yaml` (0.3.0) -- contratos con los endpoints nuevos.
- `apps/web/src/app/api-client/` -- cliente regenerado desde el contrato del BFF. Sin edición manual.
- `_bmad-output/planning-artifacts/architecture/architecture-ZebMedic-2026-12-08/.memlog.md` -- patrones nuevos.
- `_bmad-output/implementation-artifacts/deferred-work.md` -- límites conocidos.

## Tasks & Acceptance

**Execution:**
- [x] Contratos: añadir `/auth/register` y `/auth/login` a ambos OpenAPI antes del código -- Spectral sin errores.
- [x] API: dominio, casos de uso y puertos -- compilan con `-warnaserror`.
- [x] API: adaptador de Identity con bloqueo y hash, y emisor de JWT RS256 -- pruebas verdes.
- [x] API: endpoints y mapeo de errores a HTTP en español -- pruebas verdes.
- [x] BFF: `AuthController` con cookie segura y token solo en `SessionStore` -- pruebas verdes.
- [x] Cliente de la PWA regenerado con el comando de CLAUDE.md (Java 21 solo para ese comando) -- la PWA compila.
- [x] Memlog y deferred-work actualizados.

**Acceptance Criteria:**
- [x] Registro válido: se crea la cuenta y queda la sesión iniciada. Pruebas `RegistroDeCuentaTests` y `AuthController register`.
- [x] Contraseña de menos de 10 caracteres: mensaje del requisito y sin cuenta. `ContrasenaDeMenosDeDiezCaracteres_RechazaYNoCreaLaCuenta`; 10 caracteres se aceptan.
- [x] Email ya registrado: mensaje que invita a iniciar sesión y sin datos de la cuenta. `EmailYaRegistrado_InvitaAIniciarSesionSinRevelarDatos`.
- [x] Inicio correcto: misma cookie que el registro. `CredencialesCorrectas_...` y `login` en el BFF.
- [x] Credenciales incorrectas: mensaje genérico idéntico para contraseña mala y email inexistente. `ContrasenaIncorrecta_...`, `EmailInexistente_...`.
- [x] Cinco fallos seguidos: 429 y 15 minutos. `CincoFallosSeguidos_...`, `Bloqueo_DuraQuinceMinutos`; cuatro fallos no bloquean.
- [x] Contraseña solo como hash de Identity. `LaBaseNoContieneLaContrasenaEnClaro`, `ElHashEsVerificableConElHasherDeIdentity`.
- [x] Tokens fuera del navegador. `nunca devuelve el token...` y `guarda el token solo en el servidor...`.

## Design Notes

Patrones usados (nombrados aquí y en el memlog): **puerto y adaptador** (`IGestorDeCuentas`, `IEmisorDeTokens`), **caso de uso** (`RegistrarCuentaCasoDeUso`, `IniciarSesionCasoDeUso`), **resultado tipado** en lugar de excepciones para los estados de negocio, **contexto de base separado** para Identity (`ZebMedicIdentityDbContext`) y **sesión del lado del servidor** en el BFF (`SessionStore` con cookie opaca).

Decisiones:
- El filtro de aislamiento de `ZebMedicDbContext` (AD-9) no se usa para Identity: el registro ocurre sin sesión y el filtro lanzaría. Identity tiene su propio contexto.
- El bloqueo usa el mecanismo de Identity (`AccessFailedAsync`, `IsLockedOutAsync`). El límite `MaxFailedAccessAttempts = 5` y `DefaultLockoutTimeSpan = 15 min` viven en `ConfiguracionDeIdentidad`.
- Para una cuenta inexistente se calcula igualmente un hash, de modo que el tiempo de respuesta no revele si el email existe.
- El BFF valida solo que `email` y `contrasena` existan. La longitud mínima la aplica la API, que es la única dueña de la regla.
- Versiones: Identity 10.0.16 no restaura con EF Core 10.0.4 (NU1605), así que EF Core sube a 10.0.16. Además 10.0.4 de Identity tenía la advisory GHSA-fq9x-gv3c-8fxr en `Microsoft.Extensions.Identity.Core`. Npgsql 10.0.1.

## Verification

Resultados reales en `C:/Users/lordk/zm-wt/1-6`:

| Comando | Resultado |
|---------|-----------|
| `dotnet restore` (services/api) | exit 0, sin advertencias de vulnerabilidad tras la subida |
| `dotnet build --no-restore --configuration Release -warnaserror` | exit 0, 0 advertencias, 0 errores |
| `dotnet test --no-build --configuration Release` | exit 0, 37 de 37 superadas |
| `dotnet format --verify-no-changes` | exit 0 |
| `npm ci` (apps/bff) | exit 0 |
| `npm run lint` (apps/bff) | exit 0 |
| `npm test` (apps/bff) | exit 0, 17 de 17 superadas |
| `npm run build` (apps/bff) | exit 0 |
| `npm run test:e2e` (apps/bff) | exit 0, 1 de 1 superada |
| `npx --yes @stoplight/spectral-cli@6 lint services/api/openapi.yaml apps/bff/openapi.yaml` | exit 0, sin errores |
| Regeneración del cliente (openapi-generator-cli@2, Java 21) | exit 0 |
| `npm ci` (apps/web) | exit 0 |
| `npm run build -- --configuration production` (apps/web) | exit 0 |

Pendiente de verificación real: PostgreSQL (CI lo aporta con `ConnectionStrings__ZebMedic`) y la prueba de la cookie desde un navegador con el stack de Docker.
