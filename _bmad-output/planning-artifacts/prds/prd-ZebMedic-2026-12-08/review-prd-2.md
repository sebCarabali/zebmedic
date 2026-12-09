# Segunda revisión del PRD — Personal Health & Vital Signs Tracker

**Documento revisado:** `prd.md` (estado `draft`, tras las correcciones de `review-prd.md`)
**Fuente de contraste:** `brief-ZebMedic-2026-12-08/brief.md`
**Lentes:** estructura, prosa, consistencia de Glosario, trazabilidad FR/UJ/SM, supuestos sin marcar y claridad.
**Alcance:** solo revisión. No se modificó `prd.md`.

---

## Verificación de hallazgos previos

| Hallazgo previo | Estado |
|---|---|
| 1. Referencia a sección 9 en §0 | Resuelto. Ahora apunta a la sección 10. |
| 2. Tres definiciones de Adherencia | Resuelto. Glosario, FR-9 y SM-3/SM-6 son coherentes. |
| 3. Estados "pendiente" sin definir | Resuelto. Glosario incluye Toma pendiente y Medición pendiente de sincronizar. |
| 4. Reglas sin marcar (FR-5) | Resuelto. Marcado como `[ASSUMPTION]`. |
| 5. Sin valores de rango | Resuelto. Tabla con rangos de plausibilidad, marcada como supuesto. Ver hallazgo nuevo 2 sobre su fuente. |
| 6. NFR-8 fuera de orden | Resuelto. |
| 7. Requisito escondido en nota (§4.3) | Resuelto como FR-20. Ver hallazgo nuevo 1 sobre su numeración. |
| 8. Decisión de alcance en nota (§4.2) | Resuelto. Movida a §5. |
| 9. Duplicación No objetivos / Fuera de alcance | Resuelto en lo esencial. Bluetooth quedó solo en §6.2. |
| 10. Encabezado en inglés | Resuelto. |
| 11. Eliminación ambigua (FR-14 / NFR-6) | Resuelto. Borrado lógico definido en FR-14 y en el Glosario. |
| 12. "pulso" | Resuelto. |
| 13. "paciente" frente a "Usuario" | Resuelto en §1 y en los recorridos. Quedan usos válidos para actores externos en §2.2. |
| 14. Frase redundante en FR-12 | **No resuelto.** Ver hallazgo nuevo 5. |
| 15. Marca `[OUT_OF_RANGE_CONFIRMED]` | Resuelto. Ahora es el estado `VALOR_ATIPICO_CONFIRMADO`. |
| 16. Cita retrospectiva en `SCHEDULED` | Resuelto en FR-1. |
| 17. Metas sin marca de supuesto | Resuelto. FR-4, NFR-5 y SM-1 a SM-3 marcados e indexados. |
| 18. FR-16 sin métrica | Aceptado como decisión. No requiere cambio para MVP. |
| 19. FR-2 sin UJ | Resuelto. |
| 20. SM-1 validaba FR-14 | Resuelto. |
| 21. "Contexto" frente a "Contexto de medición" | Resuelto. |
| 22. Detalle técnico en NFR-2 | Resuelto. NFR-2 ahora remite a FR-12. |

Conclusión: 21 de 22 hallazgos previos están resueltos. Uno (14) quedó pendiente, y el 18 se aceptó como decisión.

---

## Hallazgos nuevos y pendientes (prioridad alta a baja)

### Prioridad alta

| # | Ubicación | Problema | Corrección sugerida |
|---|---|---|---|
| 2 | FR-12 y §10 | El texto dice que los rangos se toman "de guías AHA/ESC". Esas guías clasifican la presión (normal, elevada, hipertensión) y no fijan límites de captura. La fuente declarada no respalda los números. | Reformular: "Valores propuestos por el equipo a partir de criterios de plausibilidad de dispositivos domésticos; la fuente no ha sido verificada y requiere validación clínica." Mantener `[ASSUMPTION]`. |
| 3 | NFR-4 | Falta la regla de conflicto de sincronización. Si una misma Toma o Medición se edita en dos dispositivos sin conexión, el PRD no dice qué gana. Con la cuenta de NFR-8 esto es un caso real. | Agregar una regla marcada como `[ASSUMPTION]`, p. ej. "identificadores únicos por registro; si hay conflicto, gana la última edición con su marca de tiempo y la anterior queda en la auditoría de NFR-6". |

### Prioridad media

| # | Ubicación | Problema | Corrección sugerida |
|---|---|---|---|
| 1 | FR-20 (entre FR-14 y FR-15) | La numeración global salta de FR-14 a FR-20 y luego vuelve a FR-15. Es válido por la regla de IDs estables, pero confunde al lector. | Dejar el ID y añadir una nota, o renumerar FR-20 como FR-15 y correr el resto (requiere actualizar referencias). Decisión de estilo. |
| 4 | FR-10, FR-1 y FR-11 | No se dice si una Medición puede registrarse con fecha pasada. FR-1 sí lo permite para citas, pero FR-11 solo prohíbe fechas futuras y no aclara si las retrospectivas son válidas. | Agregar en FR-11: "Se permiten fechas pasadas para registros retrospectivos `[ASSUMPTION]`". |
| 5 | SM-6 y §10 | SM-6 da una referencia de "≥ 80 %" en el texto, pero el índice dice "meta a definir". Son mensajes distintos para el mismo supuesto. | Alinear: "Meta a definir con profesional de salud; referencia de partida ≥ 80 %". |

### Prioridad baja

| # | Ubicación | Problema | Corrección sugerida |
|---|---|---|---|
| 6 | FR-12 | "lo que es bloqueante para el lanzamiento" repite lo que ya dice §9 y el índice. | Consider: "Requiere validación clínica antes del lanzamiento (bloqueante)." |
| 7 | FR-3 | "con la siguiente visible destacada" es poco claro. | Consider: "destacando la cita más próxima". |
| 8 | FR-7 | "no más de dos toques" puede no cumplirse si POSTPONED exige elegir un nuevo momento. | Consider: aclarar que el límite de dos toques aplica a TAKEN y SKIPPED, y que POSTPONED pide además la nueva hora. |
| 9 | §2.2 y §5 | Ambas secciones excluyen el monitoreo en tiempo real. Es redundancia menor entre "no usuarios" y "no objetivos". | Mantener una sola: §5 para la decisión de producto. |

---

## Resumen

- **Estado de hallazgos previos:** 21 de 22 resueltos. El 14 (frase redundante en FR-12) quedó pendiente y ahora aparece como hallazgo 6.
- **Hallazgos nuevos o pendientes:** 9 (2 de prioridad alta, 3 media, 4 baja).
- **Veredicto:** el PRD está casi listo. Los dos puntos de prioridad alta conviene resolverlos antes de `bmad-architecture`: la fuente de los rangos (hallazgo 2), que puede afectar la validación clínica, y la regla de conflicto de sincronización (hallazgo 3), que afecta el diseño de datos.
- **Fuera de esta revisión:** no se validó contra normativa colombiana ni contra guías clínicas, como indica el PRD.
