---
name: ZebMedic Vitals
status: final
sources:
  - _bmad-output/planning-artifacts/prds/prd-ZebMedic-2026-12-08/prd.md
  - _bmad-output/planning-artifacts/briefs/brief-ZebMedic-2026-12-08/brief.md
updated: 2026-12-08
---

# Personal Health & Vital Signs Tracker — Especificación de experiencia

> Fast path. Decisiones inferidas del PRD y marcadas `[ASSUMPTION]`. Referencias visuales: `{colors.primary}`, `{typography.body}`, etc., definidas en `DESIGN.md`.

## Foundation

- **Forma:** PWA web instalable, móvil primero. Una columna. [ASSUMPTION] Vista de escritorio básica sin rediseño en MVP.
- **Sistema de UI:** ninguno nombrado. Se usan componentes nativos del navegador y convenciones de la plataforma. [ASSUMPTION]
- **Idioma:** español. Formato de fecha y hora según configuración regional.
- **Modo sin conexión:** el registro funciona sin conexión (NFR-4).

## Information Architecture

Barra inferior con cinco destinos (máximo recomendado):

| Destino | Propósito | Llega desde |
|---|---|---|
| Hoy | Próxima acción: tomas pendientes, próxima cita, medir | Inicio de la app |
| Medir | Registrar una medición de presión y pulso | Barra inferior, botón de Hoy |
| Citas | Próximas y pasadas citas | Barra inferior |
| Medicación | Planes, inventario, tomas | Barra inferior |
| Historial | Línea de tiempo unificada y Resumen de consulta | Barra inferior |

[ASSUMPTION] El Resumen de consulta vive dentro de Historial, con botón "Exportar resumen". Las citas se crean desde Citas. Los planes se crean desde Medicación.

Modales de una sola capa. Sin menú hamburguesa.

## Voice and Tone

Lenguaje descriptivo, no diagnóstico. Frases cortas y completas.

| Hacer | No hacer |
|---|---|
| "Presión registrada." | "¡Excelente!" |
| "Este valor está fuera del rango esperado. ¿Deseas confirmarlo?" | "¡Peligro! Presión muy alta" |
| "Sin mediciones en este período." | "¡No tienes datos!" |
| "Guardado." | "✓ Guardado con éxito" |
| "Los valores no sustituyen una evaluación médica." | "Tu salud está en riesgo" |

## Component Patterns

| Componente | Uso | Reglas de comportamiento |
|---|---|---|
| Botón de estado de toma | Hoy, Medicación | Un toque para `Tomada` u `Omitida`. `Pospuesta` abre selector de nueva hora. Deshacer durante 5 s [ASSUMPTION]. |
| Formulario de medición | Medir | Orden: sistólica, diastólica, frecuencia. Teclado numérico. Brazo, postura y contexto con valor por defecto `No indicado`. |
| Tarjeta de cita | Citas, Hoy | Toque abre detalle. Notas editables en cualquier estado. |
| Fila de historial | Historial | Toque abre detalle. Muestra contexto de medición. |
| Confirmación de eliminación | Medición | Diálogo con texto claro: "Se quitará de tus vistas y del resumen. Quedará guardada para auditoría." Botones `Cancelar` y `Eliminar`. |
| Confirmación de eliminación definitiva | Historial, lista de borrados | Diálogo: "Se eliminará para siempre de este teléfono y del servidor. No podrás recuperarlo. Quedará solo un registro de que lo eliminaste." Botones `Cancelar` y `Eliminar definitivamente`. Solo se abre desde la lista de borrados. |

## State Patterns

| Estado | Dónde | Tratamiento |
|---|---|---|
| Toma pendiente | Hoy, Medicación | Texto `Pendiente` con borde. Sin color de alarma. |
| Medición pendiente de sincronizar | Historial | Texto `Pendiente de sincronizar` junto al registro. Desaparece al sincronizar. |
| Error de sincronización | Historial, Ajustes | Aviso en Historial: `No pudimos sincronizar. Tus datos están en este dispositivo.` Nunca bloquea registrar. |
| Valor fuera de rango | Medir | Aviso `Fuera del rango de captura. ¿Confirmas el valor?` Con botón `Confirmar` y `Corregir`. |
| Valor atípico confirmado | Historial | Etiqueta de texto `Valor confirmado`. |
| Sin mediciones en el período | Historial, Resumen | `Sin mediciones en este período.` No se muestran promedios. |
| Inventario bajo | Medicación | Aviso `Quedan pocas dosis, unos X días.` con `status-attention`. |
| Sin citas próximas | Hoy, Citas | `No tienes citas programadas.` Enlace a crear cita. |

## Interaction Primitives

- Toque para actuar. Sin gestos complejos.
- Deslizar para eliminar: no se usa en MVP. La eliminación lógica se hace desde el detalle con confirmación. La eliminación definitiva se hace desde la lista de borrados de Historial, con su propia confirmación que advierte que no se puede recuperar.
- Sin carruseles, sin animaciones de bienvenida, sin contadores de racha, sin notificaciones de re-enganche.
- Guardado automático al salir de un campo, con confirmación de texto.

## Accessibility Floor

Comportamiento. Los contrastes y tamaños visuales están en `DESIGN.md`.

- Cumplimiento WCAG 2.1 AA [ASSUMPTION].
- Cada control tiene etiqueta accesible con rol y estado. Los botones de estado indican cuál está seleccionado.
- Cambios de estado (guardado, error, sincronización) se anuncian con región en vivo.
- Ningún estado depende solo del color: siempre hay texto.
- El texto escala con la configuración del dispositivo sin cortar controles.
- Tamaños de toque de 44 px mínimo. [ASSUMPTION] Botones de estado y campos de medición de 48 px de alto.
- Orden de foco igual al orden de lectura.
- Movimiento reducido: sin transiciones de deslizamiento al guardar.

## Inspiration & Anti-patterns

- **Rechazado:** rachas de cumplimiento. Pueden presionar al Usuario y no reflejan salud.
- **Rechazado:** semáforos de color por valor. Sugieren diagnóstico.
- **Rechazado:** recomendaciones automáticas dentro de la app.
- **Tomado de:** registros de bitácora clínica simples. Pocos campos, orden fijo, valores grandes.

## Key Flows

### Flujo 1 — Ana prepara su consulta (UJ-1)

1. Ana abre la app dos días antes de su cita.
2. Hoy muestra su próxima cita y la medición de la mañana.
3. Toca Historial y después `Exportar resumen`.
4. Elige el período de las últimas dos semanas.
5. Ve tabla de mediciones con brazo, postura y contexto, y la adherencia de su medicamento.
6. **Clímax:** el resumen en pantalla muestra sus valores y sus omisiones en un solo documento, sin interpretación.
7. Exporta a PDF o imprime.

Caso límite: sin mediciones en el período, el resumen dice `Sin mediciones en este período.` y no muestra promedios.

### Flujo 2 — Luis registra su dosis sin conexión (UJ-2)

1. Luis abre la app sin conexión.
2. Hoy muestra su toma pendiente de la mañana.
3. Toca `Tomada`. Queda marcada con texto y el botón se confirma.
4. Toca Medir, ingresa sistólica, diastólica y frecuencia, y guarda.
5. **Clímax:** la medición aparece con `Pendiente de sincronizar`. Su dosis y su presión están registradas sin pedir conexión.
6. Al recuperar conexión, el texto desaparece y no hay duplicados.

### Flujo 3 — Marta crea una cita de telemedicina (UJ-3)

1. Marta toca Citas y luego crear.
2. Elige especialidad, profesional, fecha y hora, y modalidad `Telemedicina`.
3. Agrega la nota "llevar últimas 3 mediciones".
4. **Clímax:** la cita aparece en Hoy como la próxima, con su nota visible.
5. Después de la fecha, Marta marca la cita como `Completada`.

Caso límite: si no la marca, la cita pasa a `Omitida` al cerrar el día [ASSUMPTION].
