# Revisión del PRD — Personal Health & Vital Signs Tracker

**Documento revisado:** `prd.md` (estado `draft`)
**Fuente de contraste:** `brief-ZebMedic-2026-12-08/brief.md`
**Lentes ejecutadas:** Estructura (`structure`), Prosa (`prose`), y revisión manual de consistencia de Glosario, trazabilidad FR/UJ/SM y supuestos sin marcar.
**Lente de lectura:** documento de producto para lectores humanos y para flujos BMAD posteriores (UX, arquitectura, épicas).
**Alcance:** solo revisión. No se modificó `prd.md`.

**Lectura del propósito:** este documento existe para que el equipo de producto, diseño y arquitectura acuerde qué debe hacer el MVP de registro de citas, medicamentos y mediciones, y para que las épicas posteriores se deriven de él sin ambigüedad.

---

## Hallazgos de consistencia y referencias (prioridad alta)

| # | Ubicación | Problema | Corrección sugerida |
|---|---|---|---|
| 1 | §0, línea 15 | Dice que los supuestos se indexan en la **sección 9**, pero el índice está en la **sección 10**. La sección 9 son las preguntas abiertas. | Cambiar "sección 9" por "sección 10". |
| 2 | §3 Glosario "Adherencia" vs. FR-9 vs. SM-3 | Tres definiciones distintas. El Glosario cuenta las Tomas con **estado registrado** (incluidas `SKIPPED`). FR-9 cuenta solo `TAKEN` sobre el total. SM-3 mide "estado registrado" con meta del 80 %. Así, SM-3 mide si el usuario **registra**, no si **toma** la medicación. | Elegir una sola definición. Propuesta: Adherencia = `TAKEN` / total de Tomas del período. Ajustar SM-3 para medir registro (tasa de registro) y añadir una métrica separada de adherencia real. |
| 3 | FR-6 y UJ-2 | Aparece el estado "pendiente" (Toma) y "pendientes de sincronizar" (UJ-2). Ninguno está definido en el Glosario, que solo tiene `TAKEN`, `SKIPPED`, `POSTPONED`. Viola la disciplina de términos que el propio PRD declara. | Agregar al Glosario "Toma pendiente" y "Medición pendiente de sincronizar", con su condición de salida. |
| 4 | FR-5 | La frecuencia "entero entre 1 y 168 horas" y "dosis restante no negativa" son reglas de negocio inventadas sin marca `[ASSUMPTION]`. | Marcar como `[ASSUMPTION]` o confirmar el rango con el equipo clínico. |
| 5 | FR-12 y Glosario "Rango válido" | "Rango válido" se define como intervalo aceptado, pero el PRD no da ningún valor numérico para sistólica, diastólica ni frecuencia. Un implementador no puede validar nada sin esos números. | Agregar una tabla de Rangos válidos marcada como `[ASSUMPTION]` con su fuente (guía AHA/ESC), pendiente de validación clínica. |

## Hallazgos de estructura (prioridad media)

| # | Ubicación | Problema | Corrección sugerida |
|---|---|---|---|
| 6 | §8, líneas 239-241 | NFR-8 aparece antes que NFR-2. La numeración está desordenada. | Reordenar NFR-1, NFR-2, …, NFR-8. |
| 7 | §4.3, nota final | Un requisito de producto ("el Usuario debe poder ver una nota fija de que los valores no sustituyen una evaluación médica") está escondido en una nota `[NOTE FOR PM]`. | Convertirlo en FR propio, p. ej. FR-20, y realizarlo en UJ-1 o UJ-2. |
| 8 | §4.2, nota final | La decisión "la vista de Hoy es el único punto de atención en MVP" es un requisito escondido en una nota. | Pasarla a §5 No objetivos o a §6.2. |
| 9 | §5 y §6.2 | Se repiten Bluetooth, cuentas de cuidadores y telemedicina entre No objetivos y Fuera del alcance. | Dejar cada elemento en un solo lugar. Sugerencia: No objetivos para lo que no se hará nunca, y Fuera del alcance para lo que llega después. |
| 10 | §2.3 "Journeys clave" | El encabezado en inglés rompe la convención de idioma del documento. | Cambiar a "Recorridos clave". |
| 11 | FR-14 vs. NFR-6 | FR-14 permite eliminar una Medición, pero NFR-6 exige conservar fecha y hora del cambio. No se define si la eliminación es borrado lógico o físico, ni qué se conserva. | Definir la eliminación como lógica (marca de borrado) o precisar qué guarda la auditoría. |

## Hallazgos de prosa y claridad (prioridad media-baja)

| # | Ubicación | Problema | Corrección sugerida |
|---|---|---|---|
| 12 | UJ-2 | Usa "pulso" mientras el Glosario define "frecuencia cardíaca". | Usar "frecuencia cardíaca" en UJ-2. |
| 13 | §2.1, §1, UJ-1 | Se alterna entre "Usuario" (Glosario) y "paciente". | Usar "Usuario" en todo el documento. "Paciente" solo en §2.1 si se explica el contexto. |
| 14 | FR-12 | Frase redundante: "Quedan pendientes de validación … que es un bloqueo para el lanzamiento." | Consider: "La validación clínica por un profesional de salud es bloqueante para el lanzamiento." |
| 15 | FR-12 | `[OUT_OF_RANGE_CONFIRMED]` usa corchetes, igual que la marca de supuestos `[ASSUMPTION]`. Un lector puede confundirlos. | Consider: usar un identificador sin corchetes, p. ej. `estado: VALOR_ATIPICO_CONFIRMADO`. |
| 16 | FR-1 y FR-2 | Un Usuario que registra una cita pasada como `SCHEDULED` quedaría en `MISSED` al terminar su día. Falta aclarar que la cita retrospectiva debe nacer como `COMPLETED` o `CANCELLED`. | Añadir una frase en FR-1 que indique el estado inicial para citas pasadas. |

## Hallazgos de trazabilidad (prioridad media)

| # | Ubicación | Problema | Corrección sugerida |
|---|---|---|---|
| 17 | Supuestos sin marcar | Varias cifras de negocio aparecen como hechos y no como supuestos: FR-4 (30 s), NFR-5 (300 ms), SM-1 (≥ 4 mediciones/semana), SM-2 (≤ 15 s), SM-3 (≥ 80 %). El brief sí las marcaba como supuestos y el PRD perdió esa marca. | Añadir `[ASSUMPTION]` a cada meta y a su índice en §10. |
| 18 | FR-16 | Sin métrica que lo valide. | Aceptable para MVP; anotarlo o asociarlo a SM-5 si se quiere. |
| 19 | FR-2 | Sin Realiza UJ. | Asociarlo a UJ-3 (cambio de estado al terminar la cita). |
| 20 | SM-1 | "Valida FR-14" (eliminación), que no tiene relación directa con la métrica de registros. | Quitar FR-14 de la lista de validación de SM-1. |

## Hallazgos de término (prioridad media)

| # | Ubicación | Problema |
|---|---|---|
| 21 | FR-10 y Glosario "Medición" | El campo se llama "Contexto" en el Glosario y "Contexto de medición" en FR-10. Unificar. |
| 22 | NFR-2 | "en el cliente y en el servidor o almacenamiento" deja abierta la arquitectura. Es un detalle de implementación que debe estar en `addendum.md` o en la arquitectura, no en el PRD. |

---

## Resumen

- **Hallazgos totales:** 22 (5 prioridad alta, 9 media, 8 media-baja o de estilo).
- **Veredicto:** el PRD es sólido en visión, journeys, alcance y funcionalidades. Antes de pasar a `bmad-ux` o `bmad-architecture` conviene resolver los hallazgos 1 a 5. Son los que hacen ambiguas las reglas de negocio o rompen referencias.
- **Fuera de esta revisión:** no se validó contra normativa colombiana ni contra guías clínicas. Eso sigue pendiente, como indica el PRD.

## Salida JSON

```json
[
  {"lens":"structure","location":"§0, línea 15","trigger_condition":"Referencia a sección 9 para el índice de supuestos; el índice está en la sección 10","guard_snippet":"Cambiar 'sección 9' por 'sección 10'","potential_consequence":"El lector busca los supuestos en un lugar equivocado"},
  {"lens":"consistency","location":"§3 Adherencia; FR-9; SM-3","trigger_condition":"Tres definiciones de Adherencia: registrado, TAKEN/total y registro del 80 %","guard_snippet":"Definir Adherencia = TAKEN / total de Tomas; separar métrica de registro y métrica de adherencia","potential_consequence":"El equipo mide registro y cree que mide adherencia; el producto se evalúa mal"},
  {"lens":"consistency","location":"FR-6; UJ-2","trigger_condition":"Estados 'pendiente' y 'pendientes de sincronizar' no definidos en el Glosario","guard_snippet":"Añadir términos al Glosario con condición de salida","potential_consequence":"Estados implementados de forma distinta por diseño y backend"},
  {"lens":"verification","location":"FR-5","trigger_condition":"Rangos de frecuencia (1-168 h) y dosis no negativa sin marca de supuesto","guard_snippet":"Marcar [ASSUMPTION] o confirmar el rango","potential_consequence":"Regla de negocio aceptada sin decisión explícita"},
  {"lens":"verification","location":"FR-12; Glosario Rango válido","trigger_condition":"No hay valores numéricos de Rango válido","guard_snippet":"Tabla de rangos con fuente y marca [ASSUMPTION]","potential_consequence":"La validación no puede implementarse ni probarse"},
  {"lens":"structure","location":"§8, líneas 239-241","trigger_condition":"NFR-8 antes que NFR-2","guard_snippet":"Reordenar NFR-1 a NFR-8","potential_consequence":"Referencias desordenadas"},
  {"lens":"structure","location":"§4.3 nota final","trigger_condition":"Requisito de producto dentro de una nota","guard_snippet":"Convertir en FR-20","potential_consequence":"Requisito omitido en épicas y pruebas"},
  {"lens":"structure","location":"§4.2 nota final; §5; §6.2","trigger_condition":"Decisión de alcance escondida en notas; duplicación entre No objetivos y Fuera del alcance","guard_snippet":"Mover a §5 o §6.2 y dejar un solo lugar por elemento","potential_consequence":"Alcance contradictorio al editar"},
  {"lens":"prose","location":"§2.3 encabezado","trigger_condition":"Encabezado en inglés 'Journeys clave'","guard_snippet":"Cambiar a 'Recorridos clave'","potential_consequence":"Inconsistencia de idioma"},
  {"lens":"consistency","location":"FR-14 vs NFR-6","trigger_condition":"Eliminación de Medición sin definir si es lógica o física","guard_snippet":"Definir borrado lógico o qué conserva la auditoría","potential_consequence":"Pérdida de trazabilidad clínica"},
  {"lens":"prose","location":"UJ-2","trigger_condition":"'pulso' en lugar de 'frecuencia cardíaca'","guard_snippet":"Usar término del Glosario","potential_consequence":"Desvío del Glosario"},
  {"lens":"prose","location":"§1, §2.1, UJ-1","trigger_condition":"Alternancia entre 'Usuario' y 'paciente'","guard_snippet":"Usar 'Usuario' de forma consistente","potential_consequence":"Términos no exactos según el propio PRD"},
  {"lens":"prose","location":"FR-12","trigger_condition":"Frase redundante sobre bloqueo de lanzamiento","guard_snippet":"Consider: reformular en una oración","potential_consequence":"Lectura confusa"},
  {"lens":"prose","location":"FR-12","trigger_condition":"Marca [OUT_OF_RANGE_CONFIRMED] confundible con [ASSUMPTION]","guard_snippet":"Consider: identificador sin corchetes","potential_consequence":"Confusión entre marcas del documento y estados del producto"},
  {"lens":"edge-case","location":"FR-1 y FR-2","trigger_condition":"Cita retrospectiva creada como SCHEDULED pasaría a MISSED","guard_snippet":"Indicar estado inicial para citas pasadas","potential_consequence":"Citas ya ocurridas marcadas como omitidas"},
  {"lens":"traceability","location":"Supuestos en FR-4, NFR-5, SM-1, SM-2, SM-3","trigger_condition":"Metas numéricas sin [ASSUMPTION]; el brief sí las marcaba","guard_snippet":"Añadir marca y entrada en §10","potential_consequence":"Metas aceptadas como hechos"},
  {"lens":"traceability","location":"FR-2; FR-16","trigger_condition":"Requisitos sin Realiza UJ o sin métrica asociada","guard_snippet":"Asociar a UJ-3 o anotar la ausencia de métrica","potential_consequence":"Trazabilidad incompleta"},
  {"lens":"traceability","location":"SM-1","trigger_condition":"Valida FR-14 (eliminación), sin relación directa con la métrica","guard_snippet":"Quitar FR-14 de SM-1","potential_consequence":"Métrica mal atribuida"},
  {"lens":"consistency","location":"FR-10 y Glosario","trigger_condition":"'Contexto' frente a 'Contexto de medición'","guard_snippet":"Unificar término","potential_consequence":"Campo implementado con dos nombres"},
  {"lens":"structure","location":"NFR-2","trigger_condition":"Detalle de arquitectura en un requisito de producto","guard_snippet":"Mover a addendum.md o a la arquitectura","potential_consequence":"El PRD decide arquitectura sin que se le haya pedido"}
]
```
