---
title: 'Aislar los datos de cada usuario'
type: 'feature'
created: '2026-12-13'
status: 'done'
route: 'dispatch'
review_loop_iteration: 0
context: []
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Problem:** La API todavía no filtra consultas por usuario. Sin ese filtro, cualquier agregado nuevo podría exponer datos de salud de otra cuenta por un olvido en un endpoint (AD-9, NFR-1).

**Approach:** Base mínima de aislamiento antes de que existan agregados de salud: puerto `ICurrentUser` en Application, base `UserOwnedEntity` en Domain, y un `ZebMedicDbContext` en Infrastructure que aplica un filtro global por `UserId` a toda entidad propia. Las pruebas de integración con dos cuentas corren sobre SQLite en memoria, sin PostgreSQL.

## Boundaries & Constraints

**Always:** El filtro se aplica a todo `UserOwnedEntity` sin que el código de cada consulta lo repita. Un UserId nulo, vacío o con solo espacios lanza `UsuarioNoValidoException` durante la ejecución de la consulta, antes de enviar SQL. Las pruebas de aislamiento corren sin `ConnectionStrings__Test`.

**Never:** No se implementan agregados de salud ni endpoints de negocio. No se añade autenticación JWT (eso es 1-5 a 1-8). No se toca `GET /health` ni `HealthEndpointTests`.

## I/O & Edge-Case Matrix

| Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----------|--------------|---------------------------|----------------|
| Pedir por id un registro ajeno | A pide el id de B | Nulo, igual que un id inexistente | N/A |
| Listar | A lista sus registros con B existente | Solo los de A | N/A |
| Modificar ajeno | A ejecuta un update sobre el id de B | 0 filas afectadas; B sin cambios | N/A |
| Sin UserId válido | UserId nulo, vacío o en blanco | Falla con `UsuarioNoValidoException` sin llegar a la base | Excepción antes de `ReaderExecuting` |
| Escritura de registro ajeno | A guarda una entidad con UserId de B | `SaveChanges` lanza y no guarda nada | `UsuarioNoValidoException` |

</frozen-after-approval>

## Code Map

- `services/api/ZebMedic.Application/Ports/ICurrentUser.cs` -- puerto del usuario de sesión (UserId = `sub`).
- `services/api/ZebMedic.Application/Excepciones/UsuarioNoValidoException.cs` -- excepción de UserId inválido.
- `services/api/ZebMedic.Domain/Common/UserOwnedEntity.cs` -- base de entidades con `UserId`.
- `services/api/ZebMedic.Infrastructure/Persistence/ZebMedicDbContext.cs` -- filtro global (`SetQueryFilter`) y validación de escritura.
- `services/api/ZebMedic.Tests/Aislamiento/` -- entidad de prueba `RegistroDePrueba`, contexto de prueba, base SQLite en memoria, contador de consultas e `AislamientoDeDatosTests` (8 pruebas).

## Tasks & Acceptance

**Execution:**
- [x] Puerto `ICurrentUser`, excepción `UsuarioNoValidoException` y base `UserOwnedEntity` -- creados
- [x] `ZebMedicDbContext` con filtro global y validación de escritura -- creado
- [x] Pruebas de aislamiento con dos cuentas -- 8 pruebas, todas en verde
- [x] Prueba de mutación: sin el filtro fallan 7 de 11 pruebas (las de aislamiento y la de consulta sin UserId); el filtro se restauró después

**Acceptance Criteria:**
- Given una consulta sobre datos del usuario, when se construye, then incluye el filtro por UserId de la sesión.
- Given una consulta sin UserId válido, when se ejecuta, then falla antes de llegar a la base de datos.
- Given dos cuentas A y B, when A pide el registro de B por id, then recibe nulo (equivalente a 404 de la API; el endpoint llega en historias posteriores).
- Given dos cuentas A y B, when A lista sus registros, then la lista no incluye los de B.
- Given dos cuentas A y B, when A intenta modificar el registro de B, then no se modifica nada y B conserva su valor.
- Given la suite en CI, when corre, then incluye pruebas de aislamiento que fallan si se quita el filtro.

## Design Notes

El 404 de la API no se demuestra todavía con HTTP: no hay endpoints de datos ni autenticación. Las pruebas comprueban la ausencia de resultado, que es lo que el endpoint traducirá a 404.

La escritura por entidades desconectadas (`Update` con un Id ajeno) no pasa por el filtro de consulta. Se mitiga con la validación de `SaveChanges` y con escrituras en lote filtradas (`ExecuteUpdate`). Queda registrado en la memlog como límite conocido.

## Verification

**Commands:**
- `cd services/api && dotnet restore && dotnet build --no-restore --configuration Release -warnaserror` -- resultado: correcto, 0 advertencias, 0 errores
- `cd services/api && dotnet test --no-build --configuration Release` -- resultado: 11/11 superadas
- `cd services/api && dotnet format --verify-no-changes` -- resultado: exit 0

**Manual checks:**
- Quitar la línea `SetQueryFilter` en `ZebMedicDbContext` hace fallar 7 de 11 pruebas. Se restauró la línea y el archivo quedó igual que antes.
