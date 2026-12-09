---
title: PRD — Personal Health & Vital Signs Tracker
status: final
created: 2026-12-08
updated: 2026-12-08
project: ZebMedic
source_brief: _bmad-output/planning-artifacts/briefs/brief-ZebMedic-2026-12-08/brief.md
---

# PRD: Personal Health & Vital Signs Tracker
*Nombre de trabajo — confirmar.*

## 0. Propósito del documento

Este PRD está dirigido al propietario del producto, a los diseñadores y arquitectos, y a los flujos BMAD posteriores (`bmad-ux`, `bmad-architecture`, `bmad-create-epics-and-stories`). Deriva del Product Brief `brief-ZebMedic-2026-12-08`. Los términos del Glosario se usan de forma exacta en todo el documento. Los supuestos se marcan inline como `[ASSUMPTION]` y se indexan en la sección 10.

## 1. Visión

El Personal Health & Vital Signs Tracker permite a una persona llevar en un solo lugar sus **citas médicas**, sus **planes de medicamentos** y sus **mediciones de presión arterial y frecuencia cardíaca** tomadas en casa. El producto convierte datos dispersos en un historial estructurado y en un **Resumen de consulta** exportable.

Su valor está en la rapidez y en el contexto: registrar una medición o una toma en segundos y dejar constancia de las condiciones en que se hizo. Así, la consulta médica parte de datos fiables en lugar de la memoria del Usuario.

El producto **registra y muestra**; no emite diagnósticos ni recomendaciones clínicas automatizadas.

## 2. Usuario objetivo

### 2.1 Trabajos a realizar (JTBD)

- Cuando tengo una cita próxima, quiero ver su fecha, profesional y notas de preparación para llegar listo.
- Cuando tomo un medicamento, quiero marcarlo en segundos para saber si lo tomé o lo omití.
- Cuando me tomo la presión, quiero guardar el valor con su contexto (brazo, postura, relación con la medicación) para que sea comparable.
- Cuando voy a mi consulta, quiero entregar un resumen claro de mis tendencias y de mi adherencia.

### 2.2 No usuarios (v1)

- Cuidadores o familiares con acceso a los datos de otra persona (fase posterior).
- Profesionales de salud que gestionan pacientes desde su propia cuenta.

### 2.3 Recorridos clave

- **UJ-1. Ana prepara su consulta de control.**
  - **Persona y contexto:** Ana, 58 años, hipertensa, controla su presión en casa cada mañana.
  - **Estado de entrada:** Abre la app dos días antes de su cita.
  - **Recorrido:** Revisa su próxima cita en la vista de inicio → consulta el historial de mediciones de las últimas dos semanas → revisa la adherencia de su medicamento → toca "Exportar resumen" → selecciona el período.
  - **Clímax:** Ve en un solo documento sus valores, sus tomas registradas y las omisiones.
  - **Resolución:** Lleva el resumen impreso o en PDF a la consulta.
  - **Caso límite:** Si no tiene mediciones en el período, el resumen lo indica explícitamente en lugar de mostrar un promedio vacío.

- **UJ-2. Luis registra su dosis de la mañana sin conexión.**
  - **Persona y contexto:** Luis, 67 años, toma un antihipertensivo cada 24 horas, vive en una zona con conectividad intermitente.
  - **Estado de entrada:** Sin conexión a internet, la app ya abierta.
  - **Recorrido:** Abre la vista de Hoy → toca la toma pendiente → marca `TAKEN` → toma su presión → ingresa sistólica, diastólica y frecuencia cardíaca → guarda.
  - **Clímax:** Ambos registros quedan guardados sin pedir conexión y aparecen como "Medición pendiente de sincronizar".
  - **Resolución:** Al recuperar conexión, la app sincroniza sin duplicar registros.

- **UJ-3. Marta registra una cita por telemedicina.**
  - **Persona y contexto:** Marta, 45 años, recibe una cita de telemedicina con su cardiólogo.
  - **Recorrido:** Crea la cita con modalidad `TELEMEDICINE`, agrega notas ("llevar últimas 3 mediciones") y, tras la fecha, cambia el estado a `COMPLETED`.
  - **Caso límite:** Si no se marca como completada, pasa a `MISSED` al cerrar el día de la cita sin cambios `[ASSUMPTION]`.

## 3. Glosario

- **Usuario** — Persona titular de sus propios datos de salud en el producto. Un Usuario tiene cero o más Citas, Planes de medicamento y Mediciones.
- **Cita médica** (`MedicalAppointment`) — Cita programada con un profesional de salud. Tiene especialidad, profesional, sede o institución, Modalidad, fecha y hora, Estado de cita y notas de preparación.
- **Modalidad** — `IN_PERSON` (presencial) o `TELEMEDICINE` (telemedicina).
- **Estado de cita** — `SCHEDULED`, `COMPLETED`, `CANCELLED` o `MISSED`.
- **Plan de medicamento** (`MedicationPlan`) — Indicación de un fármaco con dosis, unidad, frecuencia en horas, fecha de inicio, fecha de fin opcional y dosis restantes. Genera Tomas.
- **Toma** (`IntakeLog`) — Registro de una dosis programada de un Plan de medicamento, con Estado de toma y momento en que se registró.
- **Toma pendiente** — Toma generada por el sistema que aún no tiene Estado de toma. Pasa a un Estado de toma final cuando el Usuario la registra.
- **Estado de toma** — `TAKEN` (tomada), `SKIPPED` (omitida) o `POSTPONED` (pospuesta). `POSTPONED` es un estado intermedio: la Toma se reprograma y debe recibir `TAKEN` o `SKIPPED` en su nuevo momento.
- **Medición** (`VitalSignReading`) — Registro de presión sistólica, presión diastólica, frecuencia cardíaca, Brazo, Postura, Contexto de medición y `measuredAt`. Una Medición pertenece a un único Usuario.
- **Medición pendiente de sincronizar** — Medición guardada sin conexión que aún no se ha enviado al almacenamiento central.
- **Medición eliminada** — Medición marcada como borrada por el Usuario. Sale de las vistas y del Resumen de consulta, pero se conserva con la fecha del cambio (NFR-6).
- **Brazo** — `LEFT` o `RIGHT`.
- **Postura** — `SEATED_REST`, `SUPINE` o `STANDING`.
- **Contexto de medición** — `BEFORE_MEDICATION`, `AFTER_MEDICATION`, `MORNING_FASTING`, `EVENING` o `UNSPECIFIED`.
- **Historial unificado** — Línea de tiempo única con Citas, Tomas y Mediciones del Usuario.
- **Resumen de consulta** — Documento exportable con Mediciones, tendencias y adherencia de un período definido.
- **Adherencia** — Proporción de Tomas de un período con Estado de toma `TAKEN`, sobre el total de Tomas programadas del período (FR-9).
- **Rango de plausibilidad** — Intervalo de valores aceptados para capturar cada campo numérico de una Medición. No es un criterio clínico (ver FR-12).

## 4. Funcionalidades

### 4.1 Citas médicas

**Descripción:** El Usuario crea, consulta y actualiza Citas médicas. La vista de próximas citas aparece en la pantalla de inicio. Realiza UJ-1 y UJ-3.

**Requisitos funcionales:**

#### FR-1: Crear cita médica
El Usuario puede crear una Cita médica indicando especialidad, profesional, sede o institución, Modalidad, fecha y hora (ISO 8601) y notas de preparación opcionales. Realiza UJ-3.
- La fecha y hora son obligatorias.
- Una Cita médica con fecha futura se crea con Estado de cita `SCHEDULED`.
- Una Cita médica con fecha pasada (registro retrospectivo) se crea directamente como `COMPLETED` o `CANCELLED`, nunca como `SCHEDULED` `[ASSUMPTION]`.

#### FR-2: Actualizar estado de cita
El Usuario puede cambiar el Estado de cita a `COMPLETED` o `CANCELLED`. Una Cita sin cambio manual pasa a `MISSED` al terminar su día `[ASSUMPTION]`. Realiza UJ-3.
- Una Cita `CANCELLED` o `COMPLETED` no puede volver a `SCHEDULED`.

#### FR-3: Listar próximas citas
La pantalla de inicio muestra las Citas médicas en estado `SCHEDULED` ordenadas por fecha, destacando la cita más próxima. Realiza UJ-1.

#### FR-4: Editar notas de preparación
El Usuario puede editar las notas de una Cita médica en cualquier estado.

**Requisitos no funcionales de la funcionalidad:**
- Una Cita médica debe poder crearse en menos de 30 segundos `[ASSUMPTION]` con los campos mínimos (especialidad, fecha y hora).

**Notas:** `[NOTE FOR PM]` El catálogo de especialidades puede ser libre en MVP o cerrado; decidir en diseño.

### 4.2 Planes de medicamento y tomas

**Descripción:** El Usuario define Planes de medicamento. El sistema genera las Tomas programadas según la frecuencia. El Usuario registra el Estado de toma de cada una y el sistema calcula la Adherencia. Realiza UJ-1 y UJ-2.

#### FR-5: Crear plan de medicamento
El Usuario puede crear un Plan de medicamento con fármaco, dosis, unidad, frecuencia en horas, fecha de inicio, fecha de fin opcional y dosis restantes.
- La frecuencia es un entero entre 1 y 168 horas `[ASSUMPTION]`.
- La dosis restante no puede ser negativa.

#### FR-6: Generar tomas programadas
El sistema genera las Tomas según la frecuencia y el rango de fechas del Plan. Cada Toma nace como Toma pendiente hasta que el Usuario la registre.

#### FR-7: Registrar estado de toma
El Usuario puede marcar una Toma como `TAKEN` o `SKIPPED` en no más de dos toques desde la vista de Hoy, y como `POSTPONED` indicando además el nuevo momento. Realiza UJ-2.
- Al marcar `TAKEN`, la dosis restante del Plan disminuye en una unidad de dosis.
- Una Toma `POSTPONED` queda reprogramada para un nuevo momento que el Usuario indica.

#### FR-8: Alertar inventario bajo
Cuando las dosis restantes de un Plan de medicamento son iguales o menores a la cantidad correspondiente a 7 días de tomas, la app muestra un aviso informativo `[ASSUMPTION]`.

#### FR-9: Calcular adherencia
El sistema calcula la Adherencia de un Plan para un período: número de Tomas con Estado de toma `TAKEN` dividido por el total de Tomas programadas del período. Las Tomas que al cierre del período siguen `POSTPONED` o Toma pendiente cuentan como no tomadas `[ASSUMPTION]`.

**Requisitos no funcionales de la funcionalidad:**
- Las Tomas deben poder marcarse sin conexión (ver NFR-4).

**Notas:** Los recordatorios con notificación push quedan fuera de MVP (ver sección 5).

### 4.3 Mediciones en casa

**Descripción:** El Usuario registra Mediciones de presión arterial y frecuencia cardíaca con su contexto. El sistema valida cada valor contra los Rangos de plausibilidad. Realiza UJ-1 y UJ-2.

#### FR-10: Registrar medición
El Usuario puede registrar una Medición con presión sistólica, presión diastólica, frecuencia cardíaca, Brazo, Postura, Contexto de medición y `measuredAt`. Los campos de presión y frecuencia son obligatorios; Brazo, Postura y Contexto de medición tienen valor por defecto `UNSPECIFIED` cuando no se indican.

#### FR-11: Valor de medida por defecto
`measuredAt` se prellena con la fecha y hora actuales y puede editarse. No puede ser una fecha futura. Se permiten fechas pasadas para registros retrospectivos `[ASSUMPTION]`.

#### FR-12: Validar rangos de plausibilidad
La app valida cada campo numérico contra su Rango de plausibilidad antes de guardar y muestra un mensaje explicativo si está fuera de rango. Los rangos de la tabla son de captura y no son criterios clínicos. Son valores propuestos por el equipo a partir de criterios de plausibilidad de dispositivos domésticos; no provienen de una fuente verificada `[ASSUMPTION]`. Requieren validación clínica por un profesional de salud antes del lanzamiento (bloqueante).

| Campo | Rango de plausibilidad | Unidad |
|---|---|---|
| Presión sistólica | 70 – 250 | mmHg |
| Presión diastólica | 40 – 150 | mmHg |
| Frecuencia cardíaca | 30 – 220 | lpm |

- La sistólica debe ser mayor que la diastólica; si no lo es, la Medición no se guarda.
- Una Medición fuera de rango no puede guardarse sin corrección, salvo que el Usuario confirme explícitamente el valor atípico. En ese caso la Medición queda con estado `VALOR_ATIPICO_CONFIRMADO` `[ASSUMPTION]`.

#### FR-13: Mostrar contexto junto al valor
Cada Medición muestra su Brazo, Postura y Contexto de medición en el Historial unificado y en el Resumen de consulta, para que las lecturas sean comparables.

#### FR-14: Editar o eliminar medición
El Usuario puede editar una Medición propia. Puede eliminarla con confirmación. La eliminación es lógica: la Medición pasa a Medición eliminada, sale de las vistas y del Resumen de consulta, y se conserva con fecha del cambio (NFR-6).

**Requisitos no funcionales de la funcionalidad:**
- Registrar una Medición completa debe tomar menos de 15 segundos en pruebas de usabilidad (ver SM-2).
- La app no emite clasificaciones clínicas (por ejemplo, "hipertensión") sobre los valores.

#### FR-20: Aviso de no sustitución médica
La app muestra de forma visible y permanente un aviso de que los valores registrados no sustituyen una evaluación médica. Realiza UJ-1 y UJ-2. *(Numerado fuera de orden para conservar los IDs ya referenciados.)*

### 4.4 Historial unificado

**Descripción:** Vista cronológica de Citas médicas, Tomas y Mediciones del Usuario. Realiza UJ-1.

#### FR-15: Ver historial unificado
El Usuario puede ver todos sus registros en una línea de tiempo, filtrable por tipo (Cita, Toma, Medición) y por rango de fechas. Las Mediciones eliminadas no aparecen.

#### FR-16: Ver detalle de registro
Al tocar un registro se muestra su detalle completo, incluido el contexto de medición cuando aplica.

### 4.5 Resumen de consulta

**Descripción:** Documento exportable con datos de un período, pensado para llevar a la consulta. Realiza UJ-1.

#### FR-17: Generar resumen de consulta
El Usuario puede generar un Resumen de consulta para un período seleccionado. Incluye:
- Tabla de Mediciones con fecha, hora, valores y contexto.
- Promedio, mínimo y máximo de presión y frecuencia por período, presentados como datos descriptivos.
- Adherencia por Plan de medicamento en el período.
- Próximas Citas médicas.

#### FR-18: Exportar resumen
El Resumen de consulta puede exportarse como PDF o imprimirse `[ASSUMPTION]`. La exportación funciona sin conexión.

#### FR-19: Aviso de datos insuficientes
Si el período no tiene Mediciones, el Resumen lo indica explícitamente y no muestra promedios.

**Notas:** Ningún elemento del Resumen de consulta contiene interpretación clínica, semáforos de riesgo ni recomendaciones. `[NOTE FOR PM]` Confirmar con un profesional de salud el formato del resumen.

## 5. No objetivos (explícitos)

- El producto no diagnostica, clasifica riesgos ni recomienda tratamientos ni dosis.
- El producto no reemplaza la historia clínica electrónica ni se integra con sistemas de instituciones en v1.
- El producto no hace monitoreo en tiempo real en v1.
- El producto no comparte datos entre cuentas en v1.
- El producto no gestiona telemedicina; solo registra la Modalidad de la Cita.
- El producto no envía recordatorios push en v1. La vista de Hoy es el único punto de atención en MVP.

## 6. Alcance del MVP

### 6.1 Dentro del alcance
- Citas médicas (FR-1 a FR-4).
- Planes de medicamento y Tomas (FR-5 a FR-9).
- Mediciones con validación de Rangos de plausibilidad (FR-10 a FR-14, FR-20).
- Historial unificado (FR-15, FR-16).
- Resumen de consulta exportable (FR-17 a FR-19).
- Registro sin conexión y sincronización posterior (NFR-4).

### 6.2 Fuera del alcance del MVP
- Cuentas para cuidadores o familiares (fase posterior).
- Recordatorios push avanzados.
- Integración con dispositivos Bluetooth.
- Mediciones adicionales (glucosa, peso, SpO₂).
- Integración con historias clínicas o portales institucionales.
- Monetización y planes de pago `[ASSUMPTION]`.

## 7. Métricas de éxito

**Primarias**
- **SM-1:** Mediciones registradas por Usuario activo por semana. Meta: ≥ 4 `[ASSUMPTION]`. Valida FR-10, FR-12.
- **SM-2:** Tiempo mediano de registro de una Medición completa. Meta: ≤ 15 s `[ASSUMPTION]`. Valida FR-10, FR-11.
- **SM-3:** Tasa de registro de Tomas: porcentaje de Tomas de 4 semanas que salen de Toma pendiente. Meta: ≥ 80 % `[ASSUMPTION]`. Valida FR-7. Mide disciplina de registro, no adherencia.

**Secundarias**
- **SM-4:** Usuarios que exportan al menos un Resumen de consulta antes de su próxima Cita. Valida FR-17, FR-18.
- **SM-5:** Retención a 30 días de usuarios con al menos un registro. Valida FR-1, FR-7, FR-10.
- **SM-6:** Adherencia mediana de Tomas por Usuario en 4 semanas. Meta a definir con profesional de salud; referencia de partida ≥ 80 % `[ASSUMPTION]`. Valida FR-9. Mide la toma real, no el registro.

**Contramétricas (no optimizar)**
- **SM-C1:** Valores atípicos confirmados por el Usuario. Mide si la validación se está saltando. Contrarresta SM-1.
- **SM-C2:** Tiempo de registro menor a 3 segundos en una Medición. Puede indicar datos incompletos o errores. Contrarresta SM-2.

**Calidad (no negociable)**
- **SM-Q1:** Cero valores fuera de Rango de plausibilidad guardados sin confirmación explícita (pruebas automatizadas).
- **SM-Q2:** Cero pérdidas de registros en pruebas de conectividad intermitente.

## 8. Requisitos no funcionales transversales

- **NFR-1 Privacidad y normativa (Colombia):** Los datos de salud son datos sensibles bajo la Ley 1581 de 2012. Se cifran en tránsito y en reposo. Las notas de Cita médica llevan además cifrado a nivel de campo con clave propia. Solo el Usuario accede a sus datos. Los requisitos de historia clínica y conservación de datos deben verificarse con asesoría jurídica antes del lanzamiento `[ASSUMPTION]`.
- **NFR-2 Validación:** Toda entrada numérica se valida antes de guardarse, según FR-12.
- **NFR-3 Accesibilidad:** Cumplimiento de WCAG 2.1 AA `[ASSUMPTION]`. Tamaños de toque mínimos de 44 px y texto escalable.
- **NFR-4 Sin conexión (PWA):** La app web progresiva (PWA) es instalable en el teléfono. Las funciones de registro (Tomas, Mediciones, Citas) funcionan sin conexión y sincronizan sin duplicar registros al recuperar conexión. Cada registro tiene un identificador único. Si un mismo registro se edita en dos dispositivos sin conexión, gana la última edición según la hora en que el servidor la recibe (no el reloj del dispositivo), y la versión anterior se conserva en la auditoría (NFR-6) `[ASSUMPTION]`.
- **NFR-5 Rendimiento:** La vista de Hoy y el registro de una Medición responden en menos de 300 ms `[ASSUMPTION]` en un dispositivo de gama media.
- **NFR-6 Auditoría de cambios:** Cada edición o eliminación lógica de una Medición o Toma conserva fecha y hora del cambio.
- **NFR-7 Lenguaje:** Textos de la app sin lenguaje diagnóstico ni alarmista.
- **NFR-8 Autenticación:** El acceso requiere cuenta con inicio de sesión seguro (contraseña con almacenamiento hash y opción de segundo factor en fases posteriores `[ASSUMPTION]`). Las sesiones expiran por inactividad.

## 9. Preguntas abiertas (resueltas el 2026-12-08)

1. **Plataforma:** Web como PWA instalable (decidido). Ver NFR-4.
2. **Jurisdicción:** Colombia (decidido). Ver NFR-1.
3. **Validación clínica:** Se usarán guías públicas por ahora. La validación por un profesional de salud queda pendiente y es bloqueante para el lanzamiento. Ver FR-12.
4. **Acceso:** Cuenta con inicio de sesión (decidido). Ver NFR-8.
5. **Notas de cita:** Cifrado a nivel de campo (decidido). Ver NFR-1.

**Decisiones de revisión (2026-12-08):** Adherencia = Tomas `TAKEN` sobre el total de Tomas programadas (FR-9), con SM-3 midiendo registro y SM-6 midiendo adherencia. Eliminación de Mediciones lógica (FR-14). Rangos de plausibilidad tomados como supuesto (FR-12).

**Pendiente:** verificar con asesoría jurídica las obligaciones de la Ley 1581 y las normas de historia clínica aplicables en Colombia; decidir el proveedor de autenticación; validación clínica de los rangos de plausibilidad.

## 10. Índice de supuestos

- FR-1 — Registro retrospectivo de citas pasadas, con estado inicial `COMPLETED` o `CANCELLED`.
- FR-2 — Una Cita sin cambio pasa a `MISSED` al terminar su día.
- UJ-3 — Mismo supuesto de `MISSED`.
- FR-4 — Crear una cita en menos de 30 segundos.
- FR-5 — Frecuencia de 1 a 168 horas.
- FR-8 — Umbral de inventario bajo en 7 días de tomas.
- FR-9 — Las tomas `POSTPONED` o pendientes al cierre del período cuentan como no tomadas.
- FR-12 — Rangos de plausibilidad (sistólica 70–250, diastólica 40–150, frecuencia 30–220) propuestos por el equipo, sin fuente verificada; validación clínica pendiente y bloqueante. Confirmación explícita de valores atípicos con estado `VALOR_ATIPICO_CONFIRMADO`.
- FR-18 — Exportación a PDF o impresión.
- NFR-1 — Obligaciones de Ley 1581 e historia clínica en Colombia por verificar con asesoría jurídica.
- NFR-3 — Cumplimiento WCAG 2.1 AA.
- NFR-5 — Respuesta en menos de 300 ms.
- NFR-8 — Autenticación con contraseña hash y sesión que expira por inactividad; segundo factor en fases posteriores.
- SM-1 — Meta de al menos 4 mediciones por semana.
- SM-2 — Meta de 15 segundos o menos.
- SM-3 — Meta de tasa de registro de al menos 80 %.
- SM-6 — Meta de adherencia a definir con profesional de salud; referencia de partida ≥ 80 %.
- FR-11 — Se permiten fechas pasadas para registros de Mediciones retrospectivos.
- NFR-4 — Resolución de conflictos de sincronización: gana la última edición según la hora de recepción en el servidor; la anterior se conserva en la auditoría.
- Sección 6.2 — Monetización fuera de MVP.
