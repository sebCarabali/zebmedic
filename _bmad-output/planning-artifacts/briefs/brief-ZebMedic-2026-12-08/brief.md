---
title: Product Brief — Personal Health & Vital Signs Tracker
status: draft
created: 2026-12-08
updated: 2026-12-08
project: ZebMedic
---

# Product Brief: Personal Health & Vital Signs Tracker

> Los elementos marcados con **[ASSUMPTION]** fueron inferidos y deben confirmarse antes de pasar a PRD.

## 1. Declaración del Problema

El seguimiento de la salud personal se dispersa entre notas sueltas, mensajes, calendarios y hojas de cálculo. Tres frentes se ven afectados:

- **Citas médicas:** las fechas, especialidades y notas de preparación quedan en distintos lugares; se pierden citas o llegan sin preparación.
- **Medicamentos:** la adherencia no se registra de forma estructurada; no es fácil saber si una toma fue omitida, pospuesta o si el inventario se está agotando.
- **Mediciones en casa:** presión arterial y frecuencia cardíaca se miden, pero sin contexto (brazo, postura, momento respecto a la medicación) y sin historial consultable.

El costo del *statu quo*: el paciente llega a consulta sin datos fiables, el profesional de salud debe reconstruir la historia de memoria, y las tendencias relevantes (p. ej., presión elevada sostenida o tomas omitidas) se detectan tarde.

**Oportunidad:** una herramienta única, rápida, privada y estructurada que centralice estos tres dominios y produzca un resumen exportable para la consulta.

## 2. Propuesta de Valor

- **Todo en un lugar:** citas, medicamentos y mediciones en un historial unificado.
- **Registro sin fricción:** una medición o toma debe poder registrarse en pocos segundos, incluso con conectividad limitada.
- **Datos con contexto:** cada medición captura brazo, postura, momento del día y relación con la medicación, lo que hace comparables las lecturas.
- **Preparación de consulta:** un resumen exportable con tendencias y adherencia.
- **Privacidad por diseño:** datos de salud tratados como sensibles.
- **Sin diagnósticos automáticos:** la herramienta registra y muestra; no interpreta clínicamente.

## 3. Actores y Casos de Uso Clave

### Actores

| Actor | Rol | Fase |
|---|---|---|
| Paciente / usuario principal | Agenda citas, registra tomas, mide en casa | MVP |
| Cuidador o familiar autorizado | Apoyo en seguimiento y recordatorios | Posterior al MVP |
| Profesional de la salud | Consume el resumen exportado durante la consulta (usuario indirecto) | MVP (vía reporte) |

### Casos de uso clave

1. **Agendar una cita** — registrar especialidad, profesional, sede, modalidad (`IN_PERSON` / `TELEMEDICINE`), fecha/hora y notas de preparación. Estados: `SCHEDULED`, `COMPLETED`, `CANCELLED`, `MISSED`.
2. **Configurar un plan de medicamento** — fármaco, dosis y unidad, frecuencia en horas, fechas de inicio/fin y dosis restantes.
3. **Registrar una toma** — marcar `TAKEN`, `SKIPPED` o `POSTPONED` en segundos.
4. **Registrar una medición en casa** — sistólica, diastólica, frecuencia cardíaca, brazo, postura, contexto y `measuredAt`, con validación de rangos.
5. **Revisar el historial unificado** — citas, tomas y mediciones en una sola línea de tiempo.
6. **Exportar resumen para consulta** — tendencias de presión/pulso y adherencia en un período definido.

## 4. Alcance del MVP vs. Fuera de Alcance

### Dentro del MVP

- Módulo de **Citas médicas** (`MedicalAppointment`) con los campos y estados indicados.
- Módulo de **Medicamentos** (`MedicationPlan`, `IntakeLog`) con registro de tomas e inventario/dosis restantes.
- Módulo de **Mediciones** (`VitalSignReading`) con validación estricta de rangos y registro rápido.
- **Vista consolidada** del historial.
- **Resumen exportable** para consulta médica (formato a definir; ver supuestos).
- Almacenamiento seguro de datos de salud y registro tolerante a baja conectividad.

### Fuera del MVP

- Diagnóstico clínico o recomendaciones automatizadas de tratamiento.
- Acceso de cuidadores/familiares (fase posterior).
- Integración con historias clínicas electrónicas o portales de instituciones.
- Integración con dispositivos de medición Bluetooth (entrada manual en MVP).
- Recordatorios push avanzados y coordinación multiusuario.
- Telemedicina propia (solo se registra la modalidad).
- Mediciones adicionales (glucosa, peso, SpO₂, etc.).

## 5. Supuestos y Riesgos

### Supuestos

- **[ASSUMPTION]** El usuario principal tiene un teléfono o navegador con acceso intermitente a internet; el registro debe funcionar offline con sincronización posterior.
- **[ASSUMPTION]** Las mediciones se ingresan manualmente desde tensiómetro/pulsómetro domiciliario.
- **[ASSUMPTION]** El resumen exportable se genera en PDF o formato imprimible; el formato exacto se decide en el PRD.
- **[ASSUMPTION]** Los rangos de validación seguirán guías clínicas reconocidas y serán revisados por un profesional de salud antes del lanzamiento.
- **[ASSUMPTION]** El MVP es de un solo usuario por cuenta (sin compartir datos).
- **[ASSUMPTION]** Se cumplirá la normativa de datos personales de salud aplicable en la jurisdicción de despliegue (por definir).

### Riesgos

| Riesgo | Impacto | Mitigación propuesta |
|---|---|---|
| Datos de salud expuestos o mal protegidos | Alto | Cifrado en tránsito y en reposo, control de acceso, mínimo de datos, revisión de privacidad antes del lanzamiento |
| Mala interpretación de datos como diagnóstico | Alto | Lenguaje neutral, sin alertas clínicas en MVP, disclaimers visibles |
| Fricción de registro que lleva al abandono | Alto | Captura en pocos toques, valores por defecto (fecha/hora actual), registro offline |
| Rangos de validación incorrectos | Medio-alto | Fuente clínica documentada y validación por profesional |
| Baja adopción por hábito | Medio | Vista de inicio con próxima acción y adherencia visible |
| Alcance que crece hacia funciones clínicas | Medio | Límites de MVP explícitos y revisión en cada fase |

### Preguntas abiertas

- ¿Plataforma principal: web, móvil o ambas?
- ¿Existe un profesional de salud que valide rangos y el formato del resumen?
- ¿Cuál es la jurisdicción de despliegue (determina la normativa aplicable)?
- ¿Se requiere autenticación con cuenta propia o uso local en un solo dispositivo?

## 6. Métricas de Éxito

**Usuario**

- **Tasa de registro semanal de mediciones:** ≥ 4 mediciones/semana en usuarios activos (meta inicial **[ASSUMPTION]**).
- **Tiempo de registro de una medición:** ≤ 15 segundos desde abrir la app (medido en pruebas de usabilidad).
- **Adherencia registrada:** ≥ 80 % de tomas con estado registrado (no vacío) durante 4 semanas.

**Negocio / proyecto**

- **Retención a 30 días** de usuarios que registraron al menos una cita, toma o medición.
- **Uso del resumen exportable:** ≥ 1 exportación por usuario antes de su próxima cita registrada.

**Calidad**

- **Cero validaciones fuera de rango aceptadas** (verificado por pruebas automatizadas).
- **Disponibilidad del registro offline** sin pérdida de datos en pruebas de conectividad intermitente.

## 7. Próximos pasos sugeridos

1. Confirmar los supuestos marcados y responder las preguntas abiertas.
2. Validar rangos clínicos con un profesional de salud.
3. Crear el PRD a partir de este brief (`bmad-prd`).
4. Definir la arquitectura del dominio (DDD: agregados `MedicalAppointment`, `MedicationPlan`/`IntakeLog`, `VitalSignReading`) y el contrato de especificación (SDD).
