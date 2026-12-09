---
name: ZebMedic Vitals
description: Identidad visual del Personal Health & Vital Signs Tracker. Tranquila, clara y legible para uso diario en casa. Sin lenguaje alarmista ni decorativo. [ASSUMPTION] Propuesta inicial de Fast path, pendiente de aprobación.
status: final
colors:
  surface-base: '#F7F9FA'
  surface-raised: '#FFFFFF'
  ink-primary: '#1B2A33'
  ink-secondary: '#4A5A63'
  ink-disabled: '#8A979E'
  primary: '#0B6E74'
  primary-on: '#FFFFFF'
  border-hairline: '#D9E1E5'
  status-pending: '#1B2A33'
  status-done: '#0B6E74'
  status-attention: '#7A4A00'
  surface-base-dark: '#11191D'
  surface-raised-dark: '#1A2429'
  ink-primary-dark: '#EEF3F5'
  ink-secondary-dark: '#B3C1C8'
  primary-dark: '#4FB8BE'
typography:
  title:
    fontFamily: system-ui
    fontSize: 24px
    fontWeight: 600
  body:
    fontFamily: system-ui
    fontSize: 18px
    fontWeight: 400
  label:
    fontFamily: system-ui
    fontSize: 16px
    fontWeight: 500
  value:
    fontFamily: system-ui
    fontSize: 40px
    fontWeight: 600
    note: 'Cifras de presión y pulso. Tabular numbers.'
rounded:
  sm: 8px
  md: 16px
spacing:
  '1': 4px
  '2': 8px
  '3': 12px
  '4': 16px
  '5': 24px
  '6': 32px
---

## Brand & Style

Un registro de salud debe sentirse como una libreta bien ordenada: calma, clara y confiable. No es una app de fitness ni de motivación. No celebra, no compara y no alarma. [ASSUMPTION]

El estilo sigue esa idea. Superficies limpias, mucho espacio, texto grande y pocas decoraciones. El color sirve para orientar la acción principal, no para clasificar valores.

## Colors

- **Superficie base (`surface-base`)** es el fondo general. Claro y neutro para no cansar la vista.
- **Tinta primaria (`ink-primary`)** es el texto principal. Contraste alto sobre superficies claras.
- **Primario (`primary`)** se usa solo para la acción principal y para confirmar que un registro quedó guardado. Nunca para decorar.
- **Estados (`status-*`)** se distinguen por texto y forma, nunca solo por color (ver Accessibility Floor en EXPERIENCE.md).
- **Atención (`status-attention`)** se reserva para avisos de inventario bajo y valores fuera de rango. No se usa rojo de error para no alarmar.

Todos los pares texto/fondo deben cumplir contraste WCAG 2.1 AA (4.5:1 para texto normal, 3:1 para texto grande y componentes). Los valores exactos se verifican en pruebas antes de cerrar el diseño. [ASSUMPTION]

## Typography

Fuente del sistema para máxima legibilidad y soporte de tamaño de texto del dispositivo. Texto de cuerpo en 18 px como mínimo. Las cifras de presión y pulso usan `value` (40 px) para lectura rápida. No se usan mayúsculas sostenidas ni tipos decorativos.

## Layout & Spacing

Escala 4 / 8 / 12 / 16 / 24 / 32 px. Una columna en móvil. Márgenes laterales de 16 px. Botones y filas con altura mínima de 44 px.

En la pantalla Hoy, la acción pendiente más próxima ocupa el lugar superior. La acción de medir es la más grande de la pantalla.

## Elevation & Depth

Sin sombras para jerarquía. Las tarjetas se distinguen del fondo por tono (`surface-raised`) y por un borde `border-hairline`.

## Shapes

`rounded/md` (16 px) para tarjetas y campos de medición. `rounded/sm` (8 px) para filas y botones secundarios. Sin formas circulares para superficies.

## Components

- **Tarjeta de cita** — `surface-raised`, título en `title`, fecha y hora en `label`, modalidad como texto (presencial / telemedicina).
- **Botón de estado de toma** — tres botones de texto: `Tomada`, `Omitida`, `Pospuesta`. Tamaño de 48 px de alto. El estado seleccionado usa `primary` con texto `primary-on` y una marca de texto `✓ Tomada`.
- **Campo de medición** — etiqueta arriba (`label`), valor en `value`, unidad a la derecha (mmHg, lpm). Teclado numérico nativo.
- **Selector de brazo y postura** — segmentado con texto, dos o tres opciones visibles a la vez.
- **Aviso de no sustitución médica** — texto en `body` con `ink-secondary`, fijo al pie de la pantalla de medición.
- **Indicador de guardado** — texto `Guardado.` en `status-done`, con marca de texto y no solo color.

## Do's and Don'ts

| Hacer | No hacer |
|---|---|
| Texto junto a cada estado (`Tomada`, `Pendiente`) | Depender solo de color para indicar estado |
| Un color de acción principal | Colores por tipo de valor (verde / rojo) que sugieran diagnóstico |
| Texto de 18 px como mínimo | Texto pequeño o gris claro para información importante |
| Botones de 44 px o más | Iconos sin texto para acciones de salud |
| Mensajes calmados y específicos | Signos de exclamación, emojis o lenguaje alarmista |
