---
title: 'Tokens de diseño y modo oscuro'
type: 'feature'
created: '2026-12-13'
status: 'done'
route: 'dispatch'
review_loop_iteration: 0
context: []
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Problem:** La PWA no tiene todavía colores, tipografía ni espaciado definidos como tokens. Sin ellos, cada pantalla fijaría sus propios valores y el contraste no se podría verificar.

**Approach:** Declarar los tokens de `DESIGN.md` como variables CSS en `apps/web/src/styles.css`, con los valores claros y los valores oscuros bajo `prefers-color-scheme: dark`. Verificar con pruebas Vitest el contraste de cada par texto/fondo, la escala tipográfica, el espaciado y la ausencia de valores de color sueltos.

## Boundaries & Constraints

**Always:** Los colores salen solo de los tokens de `DESIGN.md`. Las pruebas leen `styles.css` como fuente única. El modo oscuro sigue la preferencia del sistema.

**Never:** No se guarda ninguna preferencia en `localStorage` ni `sessionStorage` (no hay control manual en esta historia). No se tocan `app.routes` ni la barra inferior (historia 1-11). No se inventan valores de color que `DESIGN.md` no define.

## I/O & Edge-Case Matrix

| Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----------|--------------|---------------------------|----------------|
| Sistema en claro | `prefers-color-scheme: light` | Se aplican los tokens claros | N/A |
| Sistema en oscuro | `prefers-color-scheme: dark` | Se aplican los tokens oscuros de `DESIGN.md` | N/A |
| Par que no cumple contraste | Token nuevo o cambiado con contraste bajo | La prueba de contraste falla | Vitest reporta el par y el ratio |
| Par sin valor oscuro en DESIGN.md | `status-attention`, `primary-on` en oscuro | Hereda el valor claro; queda registrado como pendiente | Lista `KNOWN_GAPS` en la prueba |

</frozen-after-approval>

## Code Map

- `apps/web/src/styles.css` -- tokens de color, tipografía, espaciado y radios; bloque `prefers-color-scheme: dark`; estilo base de `body`.
- `apps/web/src/app/theme/design-tokens.spec.ts` -- pruebas: contraste por modo, tipografía, espaciado y ausencia de literales de color fuera de los tokens.
- `apps/web/tsconfig.spec.json` -- agrega el tipo `node` para leer `styles.css` en las pruebas.
- `apps/web/package.json` -- devDependency `@types/node@24`.

## Tasks & Acceptance

**Execution:**
- [x] `apps/web/src/styles.css` -- tokens de DESIGN.md en claro y oscuro -- verificado con las pruebas de contraste
- [x] `apps/web/src/app/theme/design-tokens.spec.ts` -- pruebas de contraste, tipografía, espaciado y literales -- 42 pruebas pasan
- [x] Lint, pruebas y build de producción de `apps/web` -- pasan

**Acceptance Criteria:**
- Given los estilos de la app, when se revisan, then los colores salen solo de los tokens (prueba de literales fuera de los tokens).
- Given cualquier par de texto y fondo, when corre la prueba de contraste, then el texto normal cumple 4.5:1 y los componentes 3:1, salvo los pares listados en `KNOWN_GAPS`.
- Given la escala tipográfica, when se revisa, then cuerpo 18 px, título 24 px, valor 40 px y fuente del sistema.
- Given el espaciado, when se revisa, then solo 4, 8, 12, 16, 24 y 32 px, y margen lateral de 16 px.
- Given un teléfono en modo oscuro, when abro la app, then se aplica la paleta oscura (regla `prefers-color-scheme: dark`).

## Implementation Notes

- Las variables de color usan el prefijo `--color-`. El modo oscuro redefine solo los tokens que `DESIGN.md` define en oscuro (fondos, tinta primaria y secundaria, primario).
- `--color-status-pending` y `--color-status-done` referencian `ink-primary` y `primary`. Así siguen al modo oscuro. Es el mismo valor que DESIGN.md da en claro.
- Las pruebas leen `styles.css` con `node:fs`. El import `?raw` de Vite no funciona en el builder de pruebas de Angular.

## Design Notes

**Pendientes de decisión de diseño (`KNOWN_GAPS` en la prueba):**
- `ink-disabled` sobre fondos claros: 2.8:1 y 3.0:1. Falla el texto normal. DESIGN.md no define excepción para deshabilitado.
- `border-hairline` sobre fondos claros: 1.25:1 y 1.32:1. Falla el mínimo de 3:1 para componentes.
- `status-attention` en oscuro: no está definido. Hereda el valor claro y da 2.4:1 y 2.1:1.
- `primary-on` sobre `primary` en oscuro: no está definido. Blanco sobre `#4FB8BE` da 2.35:1. Afecta al estado seleccionado de los botones de toma.

Observación visual, no de contraste: el borde `border-hairline` claro hereda a modo oscuro y se verá brillante sobre fondo oscuro, porque DESIGN.md no define su valor oscuro.

## Verification

**Commands:**
- `cd apps/web && npm ci && npm run lint && npm test && npm run build -- --configuration production` -- expected: exit 0
