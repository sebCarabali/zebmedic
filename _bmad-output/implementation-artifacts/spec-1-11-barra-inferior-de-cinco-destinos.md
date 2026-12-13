---
title: 'Barra inferior de cinco destinos'
type: 'feature'
created: '2026-12-13'
status: 'done'
route: 'dispatch'
review_loop_iteration: 0
context: []
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Problem:** La PWA solo muestra el placeholder de Angular. No hay forma de moverse entre Hoy, Medir, Citas, Medicación e Historial, ni de saber en cuál sección se está.

**Approach:** Reemplazar el placeholder por una barra inferior con los cinco destinos en orden fijo, una ruta Angular por destino y pantallas vacías que solo muestran el título. La raíz y las rutas desconocidas llevan a Hoy. El destino activo se marca con texto en negrita, una franja superior y `aria-current="page"`.

## Boundaries & Constraints

**Always:** El orden de los destinos sale de una sola lista (`navegacion/destinos.ts`) que usan la barra y las rutas. Los toques miden al menos 44 px y la barra al menos 56 px de alto (NFR3). El foco visible tiene contorno de 3 px con el token `primary`. Los textos de interfaz salen de `EXPERIENCE.md`, sin lenguaje diagnóstico.

**Never:** No se implementa el contenido de ningún destino (eso llega con sus épicas). No se toca `services/api` ni `apps/bff`. No se añade login: la historia 1-6 lo hará, y la raíz ya aterriza en Hoy.

## I/O & Edge-Case Matrix

| Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----------|--------------|---------------------------|----------------|
| Entrada a la app | Ruta `/` | Redirige a `/hoy` y la barra marca Hoy | N/A |
| Ruta desconocida | Ruta `/xyz` | Redirige a `/hoy` | Comodín `**` |
| Destino activo | Ruta `/citas` | Solo Citas tiene la clase `activo` y `aria-current="page"` | N/A |
| Cambio de destino | Navegar de Hoy a Historial | El destino activo pasa a Historial | N/A |
| Toque | Cualquier destino | Área de 44 px mínimo; barra de 56 px mínimo | Declarado en el CSS y probado en la prueba del CSS fuente |
| Teclado | Tab sobre la barra | El foco sigue el orden de lectura y se ve con contorno | N/A |

</frozen-after-approval>

## Code Map

- `apps/web/src/app/navegacion/destinos.ts` -- lista única de los cinco destinos (ruta y título) y destino inicial.
- `apps/web/src/app/navegacion/destino.ts` -- interfaz `Destino`.
- `apps/web/src/app/navegacion/barra-inferior.ts`, `.html`, `.css` -- componente `BarraInferior` con `nav` etiquetado y `RouterLinkActive`.
- `apps/web/src/app/navegacion/pantalla-destino.ts` -- placeholder que muestra el título del destino desde los datos de la ruta.
- `apps/web/src/app/app.routes.ts` -- rutas generadas desde `DESTINOS`, redirección de `''` y `**` a Hoy.
- `apps/web/src/app/app.ts`, `app.html`, `app.css` -- shell con `router-outlet` y la barra fija.
- `apps/web/src/app/app.spec.ts` -- pruebas de orden, aterrizaje en Hoy, destino activo, título y declaración de tamaños.

## Tasks & Acceptance

**Execution:**
- [x] `apps/web/src/app/navegacion/` -- lista de destinos, barra y placeholder -- orden fijo Hoy, Medir, Citas, Medicación, Historial.
- [x] `apps/web/src/app/app.routes.ts` y shell -- una ruta por destino; `''` y rutas desconocidas redirigen a Hoy.
- [x] `apps/web/src/app/app.spec.ts` -- reemplaza la prueba del placeholder "Hello, web" por pruebas de la barra.

**Acceptance Criteria:**
- Dado que entro a la app, cuando aterrizo, entonces estoy en Hoy y la barra muestra los cinco destinos en orden.
- Dado un destino activo, cuando miro la barra, entonces se distingue por texto (negrita) y por forma (franja), no solo por color.
- Dado que se mide la barra, entonces mide al menos 56 px de alto y cada destino al menos 44 px. Esto se verifica en la declaración del CSS fuente; jsdom no calcula el layout.
- Dado que toco un destino, cuando se abre, entonces muestra su título y su contenido queda vacío.
- Dado que navego con teclado, el orden de foco sigue el orden de lectura y el foco visible tiene contorno.
- Dado un lector de pantalla, cuando recorre la barra, anuncia cada destino y cuál está activo (`aria-current="page"`).

## Spec Change Log

## Design Notes

El aterrizaje en Hoy se implementa como redirección de la raíz. Cuando llegue el login (1-6), el flujo posterior a iniciar sesión debe navegar a `/hoy`, que es el mismo destino inicial.

Las pruebas de tamaño leen `barra-inferior.css` como fuente, igual que `design-tokens.spec.ts` lee `styles.css`. No miden píxeles reales: una prueba en navegador real queda fuera de esta historia.

## Verification

- `npm ci`, `npm run lint`, `npm test`, `npm run build -- --configuration production` ejecutados en `apps/web` (resultados en el reporte del PR).
