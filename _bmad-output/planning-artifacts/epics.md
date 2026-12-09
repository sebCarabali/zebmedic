---
status: final
stepsCompleted: [step-01-validate-prerequisites, step-02-design-epics, step-03-create-stories, step-04-final-validation]
inputDocuments:
  - _bmad-output/planning-artifacts/prds/prd-ZebMedic-2026-12-08/prd.md
  - _bmad-output/planning-artifacts/ux-designs/ux-ZebMedic-2026-12-08/DESIGN.md
  - _bmad-output/planning-artifacts/ux-designs/ux-ZebMedic-2026-12-08/EXPERIENCE.md
  - _bmad-output/planning-artifacts/architecture/architecture-ZebMedic-2026-12-08/ARCHITECTURE-SPINE.md
---

# ZebMedic - Epic Breakdown

## Overview

Este documento descompone los requisitos del PRD final, la especificación UX (DESIGN.md y EXPERIENCE.md) y la arquitectura (ARCHITECTURE-SPINE.md, AD-1 a AD-16) en épicas e historias implementables. Cada historia referencia los FR, NFR y UJ que cubre, los AD que la gobiernan y su contrato previo (AD-14).

## Requirements Inventory

### Functional Requirements

FR1 (FR-1): Crear cita médica con especialidad, profesional, sede, modalidad, fecha y hora, y notas. Estado inicial SCHEDULED; citas pasadas se crean como COMPLETED o CANCELLED.
FR2 (FR-2): Cambiar estado de cita a COMPLETED o CANCELLED; sin cambio al terminar el día pasa a MISSED. No puede volver a SCHEDULED.
FR3 (FR-3): Listar próximas citas SCHEDULED ordenadas por fecha, destacando la más próxima.
FR4 (FR-4): Editar notas de preparación en cualquier estado.
FR5 (FR-5): Crear plan de medicamento (fármaco, dosis, unidad, frecuencia 1–168 h, fechas, dosis restantes no negativas).
FR6 (FR-6): Generar tomas programadas según frecuencia; cada toma nace como Toma pendiente.
FR7 (FR-7): Registrar estado de toma TAKEN o SKIPPED en dos toques desde Hoy; POSTPONED pide nueva hora. TAKEN descuenta dosis restante.
FR8 (FR-8): Aviso de inventario bajo cuando quedan 7 días de dosis o menos.
FR9 (FR-9): Calcular adherencia = TAKEN / total de tomas programadas del período; POSTPONED o pendientes al cierre cuentan como no tomadas.
FR10 (FR-10): Registrar medición (sistólica, diastólica, frecuencia, brazo, postura, contexto, measuredAt). Campos de presión y frecuencia obligatorios.
FR11 (FR-11): measuredAt se prellena con la hora actual, es editable, no puede ser futura; se permiten registros retrospectivos.
FR12 (FR-12): Validar contra rangos de plausibilidad (sistólica 70–250, diastólica 40–150, frecuencia 30–220) antes de guardar; sistólica mayor que diastólica; valor atípico confirmado con estado VALOR_ATIPICO_CONFIRMADO.
FR13 (FR-13): Mostrar brazo, postura y contexto junto al valor en historial y resumen.
FR14 (FR-14): Editar medición propia; eliminar con confirmación mediante borrado lógico.
FR15 (FR-15): Historial unificado (citas, tomas, mediciones) filtrable por tipo y fecha; excluye mediciones eliminadas.
FR16 (FR-16): Ver detalle de cualquier registro del historial.
FR17 (FR-17): Generar resumen de consulta por período: tabla de mediciones con contexto, promedios descriptivos, adherencia por plan y próximas citas.
FR18 (FR-18): Exportar resumen a PDF o imprimir, también sin conexión.
FR19 (FR-19): Si el período no tiene mediciones, indicarlo y no mostrar promedios.
FR20 (FR-20): Aviso visible y permanente de que los valores no sustituyen una evaluación médica.

### NonFunctional Requirements

NFR1 (NFR-1): Privacidad y normativa Colombia (Ley 1581): datos de salud cifrados en tránsito y reposo; notas de cita con cifrado de campo; solo el Usuario accede a sus datos.
NFR2 (NFR-2): Toda entrada numérica se valida antes de guardarse, según FR12.
NFR3 (NFR-3): Accesibilidad WCAG 2.1 AA; toques de 44 px mínimo; texto escalable.
NFR4 (NFR-4): PWA instalable; registro, tomas y citas funcionan sin conexión; sincronización sin duplicados; última edición gana según la hora de recepción del servidor, con la versión anterior en auditoría.
NFR5 (NFR-5): La vista de Hoy y el registro de medición responden en menos de 300 ms en gama media.
NFR6 (NFR-6): Cada edición o eliminación lógica conserva fecha y hora del cambio.
NFR7 (NFR-7): Textos sin lenguaje diagnóstico ni alarmista.
NFR8 (NFR-8): Inicio de sesión seguro: OAuth con Google como principal, respaldo con email y contraseña; sesiones que expiran por inactividad.

### Additional Requirements

- AR1 (AD-1, AD-2): Arquitectura hexagonal con DDD en la API .NET; el BFF y la PWA no contienen reglas de negocio; dependencias solo hacia el dominio.
- AR2 (AD-3): Agregados MedicalAppointment, MedicationPlan (con IntakeLog) y VitalSignReading, cada uno con un único dueño; Id de IntakeLog determinista UUIDv5(PlanId, ScheduledAt).
- AR3 (AD-4): Mutaciones offline-first mediante comandos que escriben en IndexedDB y cola de salida en una transacción local; la UI no escribe directo.
- AR4 (AD-5): Ids UUIDv7 generados en cliente; escrituras remotas idempotentes; audit_log append-only; borrado gana si llega después de una edición.
- AR5 (AD-6): Rangos de plausibilidad como VitalRange en el dominio; exportados como JSON versionado y empaquetados en el build de la PWA; endpoint GET /reference/vital-ranges para actualizaciones.
- AR6 (AD-7): TLS 1.2+; cifrado de disco; AES-256-GCM con envelope encryption para notas; respaldos cifrados antes de salir de Colombia, con claves gestionadas en Colombia; logs sin datos de salud.
- AR7 (AD-8): La API es dueña de la identidad; OIDC con PKCE en el BFF; JWT de vida corta con refresh token rotado; cookie HttpOnly, Secure, SameSite=Strict; sin tokens en localStorage.
- AR8 (AD-9): Filtro global por UserId en toda consulta de la API; pruebas de aislamiento entre dos cuentas.
- AR9 (AD-10): Borrado lógico con DeletedAt; auditoría de cada cambio.
- AR10 (AD-11): Sin clasificaciones diagnósticas en el dominio ni en textos.
- AR11 (AD-12): SOLID, arquitectura limpia y patrones de diseño nombrados por historia.
- AR12 (AD-13): Una clase por archivo.
- AR13 (AD-14): Contratos OpenAPI aprobados antes de implementar; cliente TypeScript generado para la PWA.
- AR14 (AD-15): GitFlow con main y develop; ramas feature/<id>-<desc> desde origin/develop; integración por PR; Conventional Commits.
- AR15 (AD-16): CI con GitHub Actions en PR; CD a staging desde develop y a prod desde tags con aprobación; imágenes Docker por SHA en OCIR Bogotá; escaneo de vulnerabilidades.
- AR16: Hosting en Oracle Cloud Bogotá (sa-bogota-1), con una sola zona de disponibilidad; respaldos cifrados a una región fuera de Colombia. El destino está por definir y el primer respaldo externo se activa solo tras asesoría jurídica (Ley 1581).
- AR17: Sin plantilla de inicio: la historia 1 de la épica 1 es configuración del repositorio y de los tres proyectos.

### UX Design Requirements

UX-DR1: Aplicar los tokens de color de DESIGN.md en claro y oscuro, con contraste WCAG AA en todos los pares texto/fondo.
UX-DR2: Aplicar la escala tipográfica (cuerpo 18 px mínimo, título 24 px, valor 40 px) con fuente del sistema.
UX-DR3: Aplicar la escala de espaciado 4/8/12/16/24/32 px y márgenes laterales de 16 px en móvil.
UX-DR4: Barra inferior de cinco destinos (Hoy, Medir, Citas, Medicación, Historial) con estado activo visible y altura mínima de 56 px.
UX-DR5: Tarjeta de cita con título, fecha y hora, modalidad como texto y nota visible.
UX-DR6: Botones de estado de toma (Tomada, Omitida, Pospuesta) con aria-pressed, altura de 48 px y deshacer durante 5 s.
UX-DR7: Campo de medición con teclado numérico, unidad visible y aviso de fuera de rango con texto y borde.
UX-DR8: Selectores segmentados para brazo, postura y contexto con roles radiogroup.
UX-DR9: Aviso permanente de no sustitución médica en la pantalla de medición y en el resumen.
UX-DR10: Indicador "Guardado." y etiqueta "Pendiente de sincronizar" como texto, nunca solo color.
UX-DR11: Diálogos de confirmación para la eliminación lógica y para la eliminación definitiva, con los textos definidos en EXPERIENCE.md.
UX-DR12: Estados vacíos con textos definidos: sin citas, sin mediciones en el período, inventario bajo y error de sincronización.
UX-DR13: Resumen de consulta: tabla de mediciones con contexto, promedios descriptivos, adherencia y botones de PDF e imprimir.
UX-DR14: Accesibilidad: foco visible, región en vivo para cambios de estado, movimiento reducido y orden de foco según lectura.
UX-DR15: Diseño responsive: una columna en móvil; dos columnas desde 768 px; marco máximo de 1080 px, y 1200 px desde 1100 px.
UX-DR16: Modo oscuro según la preferencia del sistema.

### FR Coverage Map

FR1: Epic 3 - Crear cita médica.
FR2: Epic 3 - Cambiar estado de cita a COMPLETED o CANCELLED; MISSED automático.
FR3: Epic 3 - Listar próximas citas SCHEDULED.
FR4: Epic 3 - Editar notas de preparación.
FR5: Epic 4 - Crear plan de medicamento.
FR6: Epic 4 - Generar tomas programadas.
FR7: Epic 4 - Registrar TAKEN, SKIPPED o POSTPONED desde Hoy.
FR8: Epic 4 - Aviso de inventario bajo.
FR9: Epic 4 - Calcular adherencia.
FR10: Epic 5 - Registrar medición.
FR11: Epic 5 - measuredAt prellenado, editable, no futuro.
FR12: Epic 5 - Validación de plausibilidad.
FR13: Epic 5 - Mostrar brazo, postura y contexto.
FR14: Epic 5 - Editar y eliminar medición con confirmación.
FR15: Epic 6 - Historial unificado filtrable.
FR16: Epic 6 - Detalle de cualquier registro.
FR17: Epic 6 - Resumen de consulta por período.
FR18: Epic 6 - Exportar o imprimir resumen, también sin conexión.
FR19: Epic 6 - Período sin mediciones sin promedios.
FR20: Epic 5 y Epic 6 - Aviso permanente de no sustitución médica.

NFR y requisitos transversales:
- NFR1 (privacidad, cifrado): Epic 1 (tránsito y disco), Epic 2 (campo y envelope), Epic 3 (notas).
- NFR2 (validación numérica): Epic 5.
- NFR3 (WCAG 2.1 AA, toques de 44 px, texto escalable): Epic 1, y criterio de aceptación en todas las épicas.
- NFR4 (PWA offline, sincronización): Epic 2.
- NFR5 (menos de 300 ms): Epic 4 (Hoy) y Epic 5 (registro de medición).
- NFR6 (fecha y hora de cada cambio): Epic 2.
- NFR7 (textos no alarmistas): criterio de aceptación en todas las épicas; Epic 6 para el resumen.
- NFR8 (OAuth con respaldo email y contraseña, sesión por inactividad): Epic 1.

## Epic List

### Epic 1: Acceder de forma segura e instalar la app
Entro con Google o con email y contraseña, instalo la PWA y veo la barra inferior con sus cinco destinos.
**FRs covered:** ninguno directamente. Base técnica y de experiencia.
**Requisitos:** NFR-8, NFR-1, NFR-3, AR1, AR7, AR8, AR13, AR14, AR15, AR16 (solo hosting), AR17.
**UX:** UX-DR1 a UX-DR4, UX-DR14 a UX-DR16.

### Epic 2: Registrar sin conexión y sincronizar
Registro datos sin señal, y al volver la conexión se sincronizan sin duplicados.
**FRs covered:** ninguno directamente. Base técnica de sincronización.
**Requisitos:** NFR-4, NFR-6, AR3, AR4, AR6, AR9, AR10, AR11, AR12, AR13.
**UX:** UX-DR10 y el estado de error de sincronización de UX-DR12.
**Respaldos (resuelto):** los respaldos cifrados salen de Colombia, con claves que permanecen en Colombia (AD-7 y la sección Deferred de la arquitectura). Las historias de respaldo no están en este alcance: se escribirán cuando estén definidos el destino y la asesoría jurídica.

### Epic 3: Gestionar mis citas médicas
Creo, consulto, cambio el estado y edito las notas de mis citas, incluidas las pasadas.
**FRs covered:** FR1, FR2, FR3, FR4.
**Requisitos:** AR2 (MedicalAppointment), AR13, NFR-1 (notas cifradas), NFR-7 como criterio de aceptación.
**UX:** UX-DR5 y el estado vacío "sin citas" de UX-DR12.

### Epic 4: Seguir mi medicación y mis tomas
Configuro un plan, registro cada toma en dos toques y veo el inventario bajo.
**FRs covered:** FR5, FR6, FR7, FR8, FR9.
**Requisitos:** NFR-5 (vista de Hoy), AR2 (MedicationPlan e IntakeLog con UUIDv5), AR13.
**UX:** UX-DR6 y el estado de inventario bajo de UX-DR12.

### Epic 5: Registrar mis mediciones de presión y frecuencia
Registro, valido, edito y elimino mediciones, con avisos claros para valores fuera de rango.
**FRs covered:** FR10, FR11, FR12, FR13, FR14, FR20.
**Requisitos:** NFR-2, NFR-5 (registro de medición), AR5, AR13.
**UX:** UX-DR7, UX-DR8, UX-DR9 (parte de medición), UX-DR11.

### Epic 6: Revisar mi historial y preparar el resumen de consulta
Veo mi historial unificado y genero un resumen por período para la consulta, en PDF o impreso, también sin conexión.
**FRs covered:** FR15, FR16, FR17, FR18, FR19, FR20.
**Requisitos:** NFR-7, AR13.
**UX:** UX-DR9 (parte de resumen), UX-DR12 (estado vacío "sin mediciones en el período"), UX-DR13.
**Historia previa:** spike para evaluar la librería de generación de PDF antes de comprometerla.

## Epic 1: Acceder de forma segura e instalar la app

Entro con Google o con email y contraseña, instalo la PWA y veo la barra inferior con sus cinco destinos.

### Story 1.1: Configurar el repositorio, los tres proyectos y GitFlow

As a equipo de desarrollo,
I want un repositorio con los tres proyectos (API .NET, BFF NestJS y PWA Angular) y el flujo GitFlow,
So that cada historia pueda integrarse por PR desde una base común.

**Requisitos:** AR1, AR11, AR12, AR14, AR17

**Acceptance Criteria:**

**Given** un repositorio recién clonado
**When** se siguen los comandos documentados en el README
**Then** la API, el BFF y la PWA compilan y arrancan en local sin errores
**And** `GET /health` de la API responde 200

**Given** las ramas `main` y `develop` del repositorio
**When** un desarrollador crea una rama de historia
**Then** su nombre sigue el formato `feature/<id>-<desc>`
**And** nace desde `origin/develop`

**Given** un commit que no sigue Conventional Commits
**When** se intenta integrar por PR
**Then** la validación rechaza el PR con un mensaje que indica el formato esperado

**Given** la rama `main` protegida
**When** alguien intenta hacer push directo
**Then** GitHub lo rechaza y solo se integra por PR

**Given** la estructura de la API .NET
**When** se ejecuta la prueba de arquitectura
**Then** falla si el dominio referencia código de infraestructura

**Given** la configuración de despliegue
**When** se revisa
**Then** el tráfico exige TLS 1.2 o superior
**And** el disco de PostgreSQL tiene cifrado activado

### Story 1.2: Pipeline de CI en cada PR

As a equipo de desarrollo,
I want que cada PR ejecute automáticamente compilación, pruebas y escaneo de vulnerabilidades,
So that los problemas se detecten antes de integrar.

**Requisitos:** AR13, AR15

**Acceptance Criteria:**

**Given** un PR abierto hacia `develop`
**When** se publica o se actualiza
**Then** GitHub Actions ejecuta compilación, pruebas y lint de la API, el BFF y la PWA

**Given** una prueba que falla
**When** termina el pipeline
**Then** el PR queda bloqueado para integrar
**And** el resultado aparece en el PR con el nombre de la prueba fallida

**Given** una dependencia con una vulnerabilidad de severidad alta o crítica
**When** corre el escaneo
**Then** el pipeline falla e indica el paquete y la versión corregida

**Given** un PR que construye las imágenes Docker
**When** termina el build
**Then** las imágenes se etiquetan con el SHA del commit
**And** no se publican en OCIR desde un PR

### Story 1.3: Desplegar automáticamente a staging desde `develop`

As a equipo de desarrollo,
I want que cada integración a `develop` se despliegue automáticamente a staging,
So that podamos probar los cambios en un entorno parecido a producción.

**Requisitos:** AR15, AR16

**Acceptance Criteria:**

**Given** un PR integrado en `develop` y CI en verde
**When** termina el pipeline
**Then** las imágenes Docker se publican en OCIR Bogotá con el SHA del commit como etiqueta
**And** no se usa la etiqueta `latest`

**Given** las imágenes publicadas
**When** corre el despliegue
**Then** el entorno de staging ejecuta esas imágenes en Oracle Cloud Bogotá (`sa-bogota-1`)

**Given** un despliegue a staging que terminó bien
**When** se consulta `GET /health` del entorno
**Then** responde 200 con el SHA desplegado

**Given** un despliegue a staging que falla
**When** termina el pipeline
**Then** staging sigue con la versión anterior
**And** el fallo queda visible en el pipeline

**Given** las credenciales de OCI y de OCIR
**When** se configura el pipeline
**Then** se guardan como secretos del repositorio
**And** no aparecen en el código ni en los logs

### Story 1.4: Aprobar el contrato OpenAPI y generar el cliente TypeScript

As a equipo de desarrollo,
I want un contrato OpenAPI aprobado antes de implementar y un cliente TypeScript generado a partir de él,
So that la API y la PWA se construyan sobre la misma definición y no diverjan.

**Requisitos:** AR13

**Acceptance Criteria:**

**Given** el contrato inicial de la épica 1 (`GET /health`, estado de sesión y cierre de sesión)
**When** el equipo lo revisa
**Then** se aprueba mediante un PR revisado y queda versionado en el repositorio

**Given** un contrato aprobado
**When** se ejecuta la generación
**Then** se produce el cliente TypeScript que usa la PWA, sin edición manual

**Given** un cambio en el contrato que rompe compatibilidad
**When** corre el CI
**Then** el pipeline falla y lista los cambios incompatibles

**Given** una historia que añade un endpoint nuevo
**When** se abre su PR
**Then** el PR no se integra si el endpoint no aparece en el contrato aprobado

**Given** el cliente TypeScript generado
**When** la PWA lo importa
**Then** compila sin errores
**And** no contiene lógica de negocio, solo tipos y llamadas HTTP

### Story 1.5: Iniciar sesión con Google

As a usuario de ZebMedic,
I want iniciar sesión con mi cuenta de Google,
So that no tenga que crear otra contraseña y mis datos de salud queden protegidos.

**Requisitos:** NFR-8, AR7, AR8

**Acceptance Criteria:**

**Given** que no tengo sesión
**When** abro la app y elijo "Continuar con Google"
**Then** Google me pide autorización y, al aprobar, regreso a la app con la sesión iniciada

**Given** que inicio sesión con Google por primera vez
**When** termina el flujo
**Then** se crea una sola cuenta en la API asociada a mi identidad de Google
**And** si vuelvo a iniciar sesión, no se crea una cuenta nueva

**Given** una sesión iniciada
**When** inspecciono el almacenamiento del navegador
**Then** ningún token aparece en `localStorage` ni en `sessionStorage`
**And** la sesión viaja en una cookie `HttpOnly`, `Secure`, `SameSite=Strict`

**Given** el flujo de autorización
**When** se ejecuta
**Then** usa PKCE

**Given** que cancelo el consentimiento o Google no responde
**When** vuelvo a la app
**Then** veo un mensaje claro, sin lenguaje técnico, y puedo reintentar

### Story 1.6: Iniciar sesión con email y contraseña

As a usuario de ZebMedic,
I want crear una cuenta y entrar con mi email y contraseña,
So that pueda usar la app aunque no tenga cuenta de Google.

**Requisitos:** NFR-8, AR7

**Acceptance Criteria:**

**Given** que no tengo cuenta
**When** me registro con un email y una contraseña válidos
**Then** se crea mi cuenta y queda con la sesión iniciada

**Given** una contraseña que no cumple el mínimo de 10 caracteres `[ASSUMPTION]`
**When** intento registrarme
**Then** veo un mensaje que indica el requisito
**And** la cuenta no se crea

**Given** un email que ya tiene cuenta
**When** intento registrarme con él
**Then** veo un mensaje que me invita a iniciar sesión, sin revelar datos de la cuenta existente

**Given** una cuenta con email y contraseña
**When** inicio sesión con credenciales correctas
**Then** obtengo la misma cookie segura que en la historia 1.5

**Given** un email o una contraseña incorrectos
**When** intento iniciar sesión
**Then** veo un mensaje genérico que no indica cuál de los dos datos falló

**Given** cinco intentos fallidos seguidos `[ASSUMPTION]`
**When** intento iniciar sesión de nuevo
**Then** debo esperar 15 minutos antes de volver a intentarlo

**Given** una contraseña guardada
**When** se inspecciona la base de datos
**Then** aparece solo como hash, nunca en texto plano, con el algoritmo que usa ASP.NET Core Identity (AD-8)

### Story 1.7: Vincular cuenta de email con Google

As a usuario de ZebMedic,
I want que mi cuenta con email y contraseña se vincule con Google cuando uso el mismo email verificado,
So that siempre entre a la misma cuenta con mis datos, sin importar el método que use.

**Requisitos:** NFR-8, AR7

**Acceptance Criteria:**

**Given** una cuenta creada con email y contraseña
**When** inicio sesión con Google usando ese mismo email, y Google confirma que el email es verificado
**Then** ambas formas de acceso quedan vinculadas a la misma cuenta
**And** no se crea una cuenta nueva

**Given** que la vinculación se completó
**When** consulto el registro de auditoría
**Then** aparece la vinculación con fecha, hora y origen (Google)

**Given** una cuenta con el mismo email, pero Google no confirma que el email es verificado
**When** intento iniciar sesión con Google
**Then** no se vincula la cuenta
**And** veo un mensaje claro que me indica que puedo entrar con mi email y contraseña

**Given** una cuenta vinculada
**When** inicio sesión con email y contraseña o con Google
**Then** entro a la misma cuenta con los mismos datos

### Story 1.8: Mantener la sesión segura

As a usuario de ZebMedic,
I want que mi sesión se renueve sola mientras la uso y se cierre cuando dejo de usarla,
So that no tenga que volver a entrar a cada rato, pero mis datos queden protegidos si dejo el teléfono sin supervisión.

**Requisitos:** NFR-8, AR7

**Acceptance Criteria:**

**Given** una sesión iniciada
**When** el token de acceso expira mientras uso la app
**Then** la app obtiene uno nuevo con el refresh token sin pedirme que vuelva a entrar

**Given** un refresh token que ya se usó para renovar
**When** se intenta usar otra vez
**Then** no se entrega ningún token nuevo
**And** se cierran todas las sesiones asociadas a ese refresh token

**Given** una renovación correcta
**When** se entrega el nuevo refresh token
**Then** el anterior queda invalidado

**Given** una sesión sin actividad durante 30 minutos `[ASSUMPTION]`
**When** vuelvo a la app
**Then** debo iniciar sesión de nuevo

**Given** una sesión con actividad reciente
**When** sigo usando la app
**Then** el contador de inactividad se reinicia

**Given** que elijo "Cerrar sesión"
**When** se completa la acción
**Then** la cookie de sesión se borra
**And** el refresh token queda revocado

**Given** registros pendientes de sincronizar en el dispositivo
**When** la sesión se cierra por inactividad o por cierre manual
**Then** los registros se conservan en el dispositivo
**And** se sincronizan al iniciar sesión otra vez

### Story 1.9: Aislar los datos de cada usuario

As a usuario de ZebMedic,
I want que nadie más pueda ver ni modificar mis datos, y yo solo vea los míos,
So that mi información de salud quede protegida aunque haya varios usuarios en la misma plataforma.

**Requisitos:** AR8, NFR-1

**Acceptance Criteria:**

**Given** que la API ejecuta cualquier consulta sobre datos del usuario
**When** la consulta se construye
**Then** incluye automáticamente el filtro por el UserId de la sesión

**Given** una consulta sin un UserId válido
**When** se intenta ejecutar
**Then** falla antes de llegar a la base de datos

**Given** dos cuentas, A y B, con un registro de prueba cada una
**When** A pide el registro de B por su identificador
**Then** recibe 404, igual que si el registro no existiera

**Given** dos cuentas, A y B, con registros de prueba
**When** A pide la lista de sus registros
**Then** la lista no incluye ningún registro de B

**Given** dos cuentas, A y B, con registros de prueba
**When** A intenta modificar el registro de B
**Then** la API responde 404
**And** el registro de B no cambia

**Given** la suite de pruebas en CI
**When** corre
**Then** incluye pruebas de aislamiento entre dos cuentas
**And** esas pruebas fallan si se quita el filtro por UserId

### Story 1.10: Instalar la PWA en el teléfono

As a usuario de ZebMedic,
I want instalar la app en la pantalla de inicio de mi teléfono,
So that pueda abrirla como una app más, sin buscarla en el navegador.

**Requisitos:** NFR-4

**Acceptance Criteria:**

**Given** que visito la app desde un navegador compatible (Chrome o Brave en Android; Safari o Brave en iOS)
**When** la app cumple los requisitos de instalación
**Then** el navegador ofrece la opción de instalarla

**Given** la app instalada
**When** la abro desde su icono
**Then** se abre en pantalla completa, sin la barra del navegador

**Given** la app instalada y sin conexión
**When** la abro
**Then** carga la barra inferior y la pantalla de inicio de sesión
**And** muestra un aviso de que no hay conexión, con texto claro y sin lenguaje alarmista

**Given** una versión nueva desplegada
**When** vuelvo a abrir la app con conexión
**Then** carga la versión nueva sin que pierda los datos que ya están en el dispositivo

**Given** la PWA desplegada en staging
**When** se audita con Lighthouse
**Then** cumple todos los criterios de instalabilidad

### Story 1.11: Barra inferior de cinco destinos

As a usuario de ZebMedic,
I want moverme entre Hoy, Medir, Citas, Medicación e Historial desde una barra inferior,
So that encuentre cada sección sin buscarla y sepa en cuál estoy.

**Requisitos:** UX-DR4, UX-DR14

**Acceptance Criteria:**

**Given** que inicio sesión
**When** entro a la app
**Then** aterrizo en Hoy
**And** la barra muestra cinco destinos en este orden: Hoy, Medir, Citas, Medicación, Historial

**Given** un destino activo
**When** miro la barra
**Then** el destino activo se distingue por texto y forma, no solo por color

**Given** la barra inferior
**When** se mide en pantalla
**Then** tiene al menos 56 px de alto
**And** cada destino tiene un área de toque de al menos 44 px

**Given** que toco un destino
**When** se abre
**Then** muestra su título en la pantalla
**And** su contenido queda vacío hasta la épica que lo implementa

**Given** que navego con teclado
**When** me muevo entre los destinos
**Then** el orden de foco sigue el orden de lectura
**And** el foco visible se distingue con claridad

**Given** un lector de pantalla
**When** recorre la barra
**Then** anuncia cada destino
**And** anuncia cuál está activo

### Story 1.12: Tokens de diseño y modo oscuro

As a usuario de ZebMedic,
I want que los textos, colores y espacios sean legibles y coherentes, y que la app use modo oscuro si mi teléfono lo tiene,
So that pueda leer la app cómodamente a cualquier hora y en cualquier pantalla.

**Requisitos:** UX-DR1, UX-DR2, UX-DR3, UX-DR16

**Acceptance Criteria:**

**Given** los estilos de la app
**When** se revisan
**Then** los colores salen solo de los tokens definidos en `DESIGN.md`, sin valores sueltos

**Given** cualquier par de texto y fondo
**When** corre la prueba automatizada de contraste
**Then** el texto normal cumple 4.5:1 y el texto grande y los componentes cumplen 3:1
**And** la prueba falla si algún par no cumple

**Given** la escala tipográfica
**When** se revisa
**Then** el cuerpo mide al menos 18 px, los títulos 24 px y los valores 40 px
**And** la fuente es la del sistema

**Given** el espaciado
**When** se revisa
**Then** solo se usan 4, 8, 12, 16, 24 y 32 px
**And** los márgenes laterales en móvil son de 16 px

**Given** un teléfono en modo oscuro
**When** abro la app
**Then** se muestra con la paleta oscura

**Given** un teléfono en modo claro
**When** abro la app
**Then** se muestra con la paleta clara

**Given** que aumento el tamaño de texto del sistema
**When** veo la app
**Then** el texto escala sin cortarse ni encimarse

### Story 1.13: Diseño responsive para teléfono, tableta y escritorio

As a usuario de ZebMedic,
I want que la app se adapte a mi teléfono, mi tableta o mi computadora, y que me avise de los cambios de forma accesible,
So that la use cómodamente en cualquier pantalla, y pueda enterarme de lo que pasa aunque use un lector de pantalla.

**Requisitos:** UX-DR15, NFR-3

**Acceptance Criteria:**

**Given** un teléfono (de 360 a 767 px de ancho, por ejemplo 360, 390 y 430 px)
**When** veo la app
**Then** el contenido se muestra en una sola columna con márgenes laterales de 16 px

**Given** una tableta (de 768 a 1099 px de ancho, por ejemplo 768 px en vertical y 1024 px en horizontal)
**When** veo la app
**Then** el contenido se muestra en dos columnas
**And** el marco de contenido mide 1080 px como máximo

**Given** una computadora (1100 px de ancho o más, por ejemplo 1280, 1366 y 1920 px)
**When** veo la app
**Then** el contenido se muestra en dos columnas
**And** el marco de contenido mide 1200 px como máximo

**Given** que giro el teléfono o la tableta
**When** cambia la orientación
**Then** el diseño se reajusta sin perder la pantalla en la que estoy ni los datos que estaba viendo

**Given** un cambio de estado, como "Guardado." o un error
**When** ocurre
**Then** el cambio se anuncia en una región en vivo para lectores de pantalla

**Given** que el sistema tiene activada la opción de reducir movimiento
**When** la app muestra una transición
**Then** la transición no se anima

**Given** cualquier clase de pantalla
**When** se revisan los elementos interactivos
**Then** ninguno tiene un área de toque menor de 44 px

## Epic 2: Registrar sin conexión y sincronizar

Registro mis datos aunque no tenga señal, y al volver la conexión se sincronizan sin duplicados.

### Story 2.1: Guardar registros en el dispositivo sin conexión

As a usuario de ZebMedic,
I want guardar mis registros en el teléfono aunque no tenga señal,
So that nunca pierda una medición o una toma por no tener conexión.

**Requisitos:** NFR-4, AR3, AR4, AR11

**Acceptance Criteria:**

**Given** que no tengo conexión
**When** guardo un registro
**Then** queda guardado en el dispositivo
**And** aparece en la pantalla de inmediato

**Given** un registro que voy a guardar
**When** se escribe
**Then** el registro y su entrada en la cola de salida se escriben en una sola operación
**And** si una de las dos falla, ninguna queda guardada

**Given** un registro guardado sin conexión
**When** la app se cierra de forma inesperada y la vuelvo a abrir
**Then** el registro sigue en el dispositivo
**And** sigue en la cola de salida

**Given** el código de la interfaz
**When** se revisa con una regla de análisis
**Then** ningún componente de interfaz accede a la base local directamente
**And** la regla falla si alguno lo hace

**Given** que el almacenamiento del dispositivo está lleno
**When** intento guardar un registro
**Then** veo un mensaje claro que indica que no se pudo guardar
**And** el registro no se pierde en silencio

### Story 2.2: Identificadores únicos generados en el dispositivo

As a usuario de ZebMedic,
I want que cada registro tenga su propio identificador desde que lo guardo en el teléfono,
So that el servidor reconozca un registro que llega dos veces y no lo duplique.

**Requisitos:** AR4, NFR-4

**Acceptance Criteria:**

**Given** un registro nuevo creado sin conexión
**When** se guarda en el dispositivo
**Then** recibe un identificador UUIDv7 generado en el propio dispositivo

**Given** dos registros creados en momentos distintos
**When** comparo sus identificadores
**Then** son distintos
**And** el de creación anterior es menor que el de creación posterior

**Given** un registro que ya está guardado en el servidor con su identificador
**When** llega otra vez el mismo identificador con el mismo contenido
**Then** el servidor responde con éxito
**And** no crea un registro adicional

**Given** un registro que se sincroniza
**When** llega al servidor
**Then** conserva el mismo identificador que tenía en el dispositivo

**Given** una solicitud sin identificador o con un identificador mal formado
**When** llega al servidor
**Then** el servidor la rechaza con un error de validación

### Story 2.3: Sincronizar al recuperar la conexión

As a usuario de ZebMedic,
I want que mis registros pendientes se envíen solos cuando vuelva la conexión,
So that no tenga que hacer nada para que mis datos lleguen a mi cuenta.

**Requisitos:** NFR-4, AR4

**Acceptance Criteria:**

**Given** registros en la cola de salida y sin conexión
**When** recupero la conexión
**Then** los registros se envían al servidor sin que yo haga nada

**Given** varios registros pendientes
**When** se envían
**Then** se envían en el orden en que se guardaron

**Given** un registro que el servidor confirmó
**When** se actualiza la cola
**Then** ese registro se quita de la cola solo después de la confirmación

**Given** una sincronización interrumpida a la mitad
**When** vuelve la conexión
**Then** los registros ya confirmados no se vuelven a enviar
**And** los pendientes sí se envían

**Given** un mismo registro enviado dos veces por un reintento
**When** llega al servidor
**Then** se guarda una sola vez

**Given** un error temporal del servidor
**When** falla el envío
**Then** el registro sigue en la cola
**And** se reintenta con una espera que aumenta en cada intento

**Given** un registro que el servidor rechaza por validación
**When** llega la respuesta
**Then** el registro se marca como rechazado y se muestra al usuario
**And** no se reintenta en bucle

### Story 2.4: Resolver ediciones en conflicto

As a usuario de ZebMedic,
I want que, si edito un mismo registro desde dos dispositivos, quede la edición que llegó último al servidor,
So that mis datos no se mezclen de forma confusa, y la versión anterior quede guardada en la auditoría.

**Requisitos:** NFR-4, AR4, NFR-6

**Acceptance Criteria:**

**Given** dos ediciones del mismo registro desde dos dispositivos
**When** llegan al servidor
**Then** queda la edición que el servidor recibió último, según su propia hora de recepción y no la del dispositivo

**Given** una edición que queda reemplazada
**When** el servidor aplica la edición más reciente
**Then** la versión reemplazada queda en la auditoría con su fecha y hora de recepción

**Given** un borrado y una edición del mismo registro
**When** el borrado llega después de la edición
**Then** el registro queda borrado

**Given** un registro ya borrado
**When** llega una edición anterior al borrado
**Then** el registro sigue borrado

**Given** un dispositivo cuya edición fue reemplazada
**When** se sincroniza
**Then** muestra el estado actual del registro en el servidor
**And** no conserva una copia duplicada del registro

### Story 2.5: Registrar la auditoría de cada cambio

As a usuario de ZebMedic,
I want que cada cambio a mis registros quede guardado con fecha y hora en un registro que no se puede modificar,
So that pueda confiar en mi historial y revisarlo si algo no cuadra.

**Requisitos:** NFR-6, AR4

**Acceptance Criteria:**

**Given** una creación, edición o borrado de un registro
**When** el cambio se confirma
**Then** se agrega una entrada a la auditoría con el tipo de cambio, el registro afectado y la hora de recepción del servidor

**Given** una entrada de auditoría ya guardada
**When** se intenta modificarla o borrarla
**Then** el sistema lo rechaza

**Given** un cambio que falla a la mitad
**When** se revisa la auditoría
**Then** no existe un cambio guardado sin su entrada de auditoría

**Given** dos cuentas, A y B, con cambios registrados
**When** A consulta su auditoría
**Then** solo ve sus propias entradas

**Given** los registros técnicos de la aplicación (logs)
**When** se revisan
**Then** no contienen valores de salud ni notas

### Story 2.6: Borrar registros y eliminarlos para siempre a mi elección

As a usuario de ZebMedic,
I want que al borrar un registro deje de mostrarse y quede guardado como borrado por un tiempo limitado, y poder eliminarlo para siempre desde mi celular con un aviso antes de confirmar,
So that si me equivoco o necesito revisar el historial, la información no se pierda de inmediato, y yo decido cuándo desaparece para siempre.

**Requisitos:** AR9, NFR-6, UX-DR11

**Acceptance Criteria:**

**Given** un registro que tengo guardado
**When** lo borro
**Then** se marca con la fecha y hora del borrado
**And** deja de aparecer en las listas

**Given** un registro borrado
**When** consulto por su identificador
**Then** la API responde 404

**Given** un registro borrado
**When** intento editarlo
**Then** la API lo rechaza
**And** el registro sigue borrado

**Given** un registro borrado hace 6 meses o más `[ASSUMPTION]`
**When** corre la purga automática
**Then** el registro se elimina definitivamente

**Given** los registros borrados de un usuario que ocupan más de 25 MB `[ASSUMPTION]`
**When** corre la purga automática
**Then** se eliminan los más antiguos hasta que ocupen 25 MB o menos

**Given** un registro en la lista de borrados de Historial
**When** toco "Eliminar definitivamente"
**Then** aparece el diálogo "Se eliminará para siempre de este teléfono y del servidor. No podrás recuperarlo. Quedará solo un registro de que lo eliminaste." con los botones `Cancelar` y `Eliminar definitivamente`

**Given** el diálogo de eliminación definitiva
**When** elijo `Cancelar`
**Then** el registro sigue borrado y no cambia

**Given** el diálogo de eliminación definitiva
**When** confirmo con `Eliminar definitivamente`
**Then** el registro se elimina de la base del servidor y de las copias del dispositivo
**And** no se puede recuperar

**Given** una eliminación definitiva confirmada
**When** consulto el registro de auditoría
**Then** aparece la eliminación definitiva con su fecha y hora, según la historia 2.5

### Story 2.7: Mostrar el estado de guardado y de sincronización

As a usuario de ZebMedic,
I want ver si mi registro ya se guardó y si todavía está pendiente de enviarse,
So that sepa con certeza qué falta por sincronizar y no tenga que adivinarlo.

**Requisitos:** UX-DR10, UX-DR12

**Acceptance Criteria:**

**Given** un registro que acabo de guardar
**When** se confirma en el dispositivo
**Then** aparece el texto "Guardado."

**Given** un registro que aún está en la cola de salida
**When** lo veo en la pantalla
**Then** aparece el texto "Pendiente de sincronizar"

**Given** un registro que el servidor ya confirmó
**When** lo veo en la pantalla
**Then** el texto "Pendiente de sincronizar" ya no aparece

**Given** una sincronización que falla por error temporal
**When** lo veo en la pantalla
**Then** aparece el mensaje de error de sincronización definido en `EXPERIENCE.md`
**And** el mensaje ofrece reintentar

**Given** un registro que el servidor rechazó por validación
**When** lo veo en la pantalla
**Then** aparece el mensaje de rechazo definido en `EXPERIENCE.md`

**Given** que cambia el estado de un registro
**When** ocurre el cambio
**Then** se anuncia en la región en vivo de la historia 1.13

## Epic 3: Gestionar mis citas médicas

Creo, consulto, cambio el estado y edito las notas de mis citas, incluidas las pasadas.

### Story 3.1: Aprobar el contrato OpenAPI de citas

As a equipo de desarrollo,
I want un contrato aprobado para todos los endpoints de citas antes de implementarlos,
So that la API y la PWA construyan las citas sobre la misma definición.

**Requisitos:** FR1, FR2, FR3, FR4, AR13

**Acceptance Criteria:**

**Given** los endpoints de citas (crear, cambiar estado, listar próximas citas y editar notas)
**When** el equipo los revisa
**Then** se aprueban mediante un PR revisado y quedan versionados en el repositorio

**Given** un contrato aprobado
**When** se genera el cliente TypeScript
**Then** incluye los endpoints de citas, sin edición manual

**Given** el endpoint de crear cita
**When** se revisa
**Then** acepta el estado inicial SCHEDULED para citas futuras
**And** acepta COMPLETED o CANCELLED para citas con fecha pasada

**Given** una cita que no existe, está borrada o pertenece a otro usuario
**When** se consulta o se modifica
**Then** el contrato documenta la respuesta 404, igual en todos los casos

**Given** una solicitud con datos fuera de las reglas de validación
**When** se revisa el contrato
**Then** cada endpoint documenta el error de validación que devuelve

### Story 3.2: Crear una cita médica sin conexión

As a usuario de ZebMedic,
I want registrar una cita con su especialidad, profesional, sede, modalidad y fecha, aunque no tenga señal,
So that la tenga siempre a la mano y se sincronice cuando vuelva la conexión.

**Requisitos:** FR1, AR2, NFR-4

**Acceptance Criteria:**

**Given** un formulario con especialidad, profesional, sede, modalidad, fecha y hora
**When** guardo una cita con fecha futura
**Then** la cita queda con estado SCHEDULED

**Given** una modalidad
**When** elijo entre presencial y telemedicina
**Then** solo se aceptan IN_PERSON o TELEMEDICINE

**Given** un campo obligatorio vacío
**When** intento guardar
**Then** la cita no se crea
**And** veo qué campo falta

**Given** que no tengo conexión
**When** guardo una cita
**Then** la cita queda en el dispositivo con el texto "Pendiente de sincronizar"
**And** se sincroniza cuando vuelve la conexión

**Given** una cita que ya se sincronizó
**When** llega al servidor
**Then** conserva el mismo identificador que tenía en el dispositivo

**Given** una fecha y hora que ya pasaron
**When** intento guardar la cita como nueva
**Then** la app no la crea con estado SCHEDULED
**And** me indica usar la opción "Registrar cita pasada" (historia 3.3)

### Story 3.3: Registrar una cita que ya pasó

As a usuario de ZebMedic,
I want registrar una cita que ya ocurrió desde una opción aparte, y marcarla como completada o cancelada,
So that mi historial esté completo aunque no la haya anotado a tiempo.

**Requisitos:** FR1

**Acceptance Criteria:**

**Given** la opción "Registrar cita pasada"
**When** la elijo
**Then** se abre un formulario con especialidad, profesional, sede, modalidad, fecha y hora
**And** debo elegir si la cita fue COMPLETED o CANCELLED

**Given** una cita registrada como pasada
**When** se guarda
**Then** se crea con el estado que elegí
**And** nunca queda con estado SCHEDULED

**Given** que en el formulario de cita pasada pongo una fecha futura
**When** intento guardar
**Then** la app me indica que la fecha debe ser anterior a hoy
**And** la cita no se crea

**Given** que no tengo conexión
**When** registro una cita pasada
**Then** se guarda en el dispositivo y se sincroniza como en la historia 3.2

**Given** una cita registrada como pasada
**When** consulto mis próximas citas
**Then** la cita no aparece en la lista

### Story 3.4: Escribir notas de preparación cifradas

As a usuario de ZebMedic,
I want escribir notas de preparación al crear una cita, y que queden cifradas desde el primer guardado,
So that pueda anotar lo que llevaré a la consulta, y que nadie más pueda leerlo, ni en el servidor ni en mi teléfono.

**Requisitos:** FR4, NFR-1, AR6

**Acceptance Criteria:**

**Given** que creo una cita, sea futura o pasada
**When** escribo notas de preparación
**Then** las notas se guardan junto con la cita

**Given** notas guardadas en el servidor
**When** se inspecciona la base de datos
**Then** el texto aparece cifrado con AES-256-GCM, nunca en claro

**Given** notas guardadas en el dispositivo
**When** se inspecciona el almacenamiento local
**Then** el texto aparece cifrado, nunca en claro

**Given** notas cifradas
**When** se revisa cómo se protege la clave
**Then** la clave de datos está envuelta con una clave gestionada fuera de la base de datos

**Given** una cita sin notas
**When** la guardo
**Then** se acepta sin errores

**Given** un texto de notas de más de 500 caracteres `[ASSUMPTION]`
**When** intento guardarlo
**Then** la app me indica el límite de 500 caracteres
**And** la cita no se crea

**Given** los registros técnicos de la aplicación (logs)
**When** se revisan
**Then** no contienen el texto de las notas

### Story 3.5: Editar las notas y mantenerlas protegidas

As a usuario de ZebMedic,
I want editar las notas de una cita en cualquier estado, y que sigan protegidas al cerrar sesión,
So that pueda actualizar lo que llevaré a la consulta sin dejar mis notas al alcance de otra persona en mi teléfono.

**Requisitos:** FR4, NFR-1, NFR-6

**Acceptance Criteria:**

**Given** una cita en cualquier estado (SCHEDULED, COMPLETED, CANCELLED o MISSED)
**When** edito sus notas
**Then** el cambio se guarda cifrado, tanto en el servidor como en el dispositivo

**Given** una edición de notas que se guardó
**When** consulto el registro de auditoría
**Then** aparece la edición con su fecha y hora
**And** la versión anterior de la nota queda cifrada en la auditoría

**Given** que no tengo conexión
**When** edito las notas de una cita
**Then** el cambio se guarda en el dispositivo, cifrado
**And** se sincroniza como en la historia 2.3

**Given** que cierro sesión
**When** la sesión termina
**Then** las notas del dispositivo no se pueden leer sin volver a iniciar sesión

**Given** un texto de notas de más de 500 caracteres `[ASSUMPTION]`
**When** intento guardar la edición
**Then** la app me indica el límite de 500 caracteres
**And** el cambio no se guarda

**Given** una nota que borro por completo
**When** guardo la edición
**Then** la cita queda sin notas, sin errores

### Story 3.6: Cambiar el estado de una cita

As a usuario de ZebMedic,
I want marcar una cita como completada o cancelada, y que las citas que dejé sin marcar pasen a "no asistida" al terminar su día,
So that mi lista refleje lo que realmente pasó.

**Requisitos:** FR2, NFR-6

**Acceptance Criteria:**

**Given** una cita SCHEDULED
**When** la marco como COMPLETED o CANCELLED
**Then** su estado cambia y el cambio se guarda

**Given** una cita SCHEDULED que no tuvo cambio manual
**When** termina su día
**Then** su estado pasa a MISSED

**Given** una cita COMPLETED o CANCELLED
**When** intento devolverla a SCHEDULED
**Then** la app no ofrece esa opción
**And** la API la rechaza si la solicitud llega igual

**Given** que no tengo conexión
**When** cambio el estado de una cita
**Then** el cambio se guarda en el dispositivo
**And** se sincroniza como en la historia 2.3

**Given** un cambio de estado que se confirmó
**When** consulto el registro de auditoría
**Then** aparece el cambio con su fecha y hora

### Story 3.7: Ver mis próximas citas

As a usuario de ZebMedic,
I want ver mis próximas citas en la pestaña Citas, con la más cercana destacada,
So that sepa de un vistazo qué viene y cuándo.

**Requisitos:** FR3, AR2

**Acceptance Criteria:**

**Given** citas SCHEDULED con fecha futura
**When** abro la pestaña Citas
**Then** se muestran ordenadas por fecha, la más próxima primero

**Given** la cita más próxima
**When** la veo
**Then** se destaca con un texto y una forma visible, no solo con color

**Given** una tarjeta de cita
**When** la veo
**Then** muestra el título, la fecha y la hora
**And** la modalidad aparece como texto: presencial o telemedicina
**And** la nota de preparación aparece visible, si existe

**Given** que no tengo citas próximas
**When** abro la pestaña Citas
**Then** veo el estado vacío "sin citas" con el texto definido en `EXPERIENCE.md`

**Given** citas COMPLETED, CANCELLED o MISSED, o citas con fecha pasada
**When** abro la pestaña Citas
**Then** no aparecen en la lista

**Given** que no tengo conexión
**When** abro la pestaña Citas
**Then** veo las citas guardadas en el dispositivo

### Story 3.8: Ver el calendario mensual de mis citas

As a usuario de ZebMedic,
I want ver un calendario mensual con los días que tienen citas futuras marcados,
So that vea de un vistazo qué días tengo citas próximas, y pueda moverme entre meses.

**Requisitos:** FR3, UX-DR5

**Acceptance Criteria:**

**Given** la pestaña Citas
**When** elijo la vista de calendario
**Then** veo el mes actual
**And** los días con citas futuras aparecen marcados con texto o forma, no solo con color

**Given** citas pasadas, o citas que ya no están en estado SCHEDULED
**When** veo el calendario
**Then** esas citas no se marcan en ningún día

**Given** la vista de calendario
**When** navego a otro mes
**Then** puedo ver meses anteriores y posteriores

**Given** un lector de pantalla
**When** recorre el calendario
**Then** anuncia cada día y cuántas citas futuras tiene

**Given** que no tengo conexión
**When** abro el calendario
**Then** los días se marcan con las citas guardadas en el dispositivo

### Story 3.9: Ver las citas de un día y cambiar de vista

As a usuario de ZebMedic,
I want tocar un día del calendario para ver sus citas, y cambiar entre la lista y el calendario sin perder el mes en el que estaba,
So that pueda revisar un día concreto y volver exactamente a donde estaba.

**Requisitos:** UX-DR5, UX-DR12, NFR-3

**Acceptance Criteria:**

**Given** un día con citas futuras marcado en el calendario
**When** lo toco
**Then** veo la lista de sus citas, con la tarjeta de cada una

**Given** un día sin citas
**When** lo toco
**Then** veo el texto de "sin citas este día" definido en `EXPERIENCE.md`

**Given** la lista de citas de un día
**When** elijo volver al calendario
**Then** vuelvo al mismo mes y al mismo día que había seleccionado

**Given** la vista de calendario en un mes distinto al actual
**When** cambio a la vista de lista y regreso al calendario
**Then** sigo viendo el mismo mes

**Given** cualquier día del calendario
**When** lo reviso
**Then** su área de toque mide al menos 44 px

## Epic 4: Seguir mi medicación y mis tomas

Configuro un plan, registro cada toma en dos toques y veo el inventario bajo.

### Story 4.1: Aprobar el contrato OpenAPI de medicación

As a equipo de desarrollo,
I want un contrato aprobado para los endpoints de planes y tomas antes de implementarlos,
So that la API y la PWA construyan la medicación sobre la misma definición.

**Requisitos:** AR13

**Acceptance Criteria:**

**Given** los endpoints de planes (crear, listar), de tomas (listar por día, registrar estado, reprogramar) y de adherencia por período
**When** el equipo los revisa
**Then** se aprueban mediante un PR revisado y quedan versionados en el repositorio

**Given** un contrato aprobado
**When** se genera el cliente TypeScript
**Then** incluye los endpoints de medicación, sin edición manual

**Given** el endpoint de registrar estado de toma
**When** se revisa
**Then** acepta `TAKEN`, `SKIPPED` y `POSTPONED`, y `POSTPONED` exige el nuevo momento

**Given** un plan o toma que no existe, está borrado o pertenece a otro usuario
**When** se consulta o se modifica
**Then** el contrato documenta la respuesta 404, igual en todos los casos

### Story 4.2: Crear un plan de medicamento sin conexión

As a usuario de ZebMedic,
I want crear un plan con fármaco, dosis, unidad, frecuencia en horas, fechas y dosis restantes,
So that la app me recuerde mis tomas aunque no tenga señal.

**Requisitos:** FR5, AR2, NFR-4

**Acceptance Criteria:**

**Given** el formulario de nuevo plan
**When** guardo con fármaco, dosis, unidad, frecuencia entre 1 y 168 horas, y fecha de inicio
**Then** el plan se guarda en el dispositivo con estado activo
**And** la fecha de fin es opcional

**Given** un plan con dosis restantes
**When** intento guardar un valor negativo
**Then** la app no guarda y muestra el error junto al campo
**And** la API rechaza la misma solicitud

**Given** una frecuencia fuera de 1 a 168 horas o una fecha de fin anterior a la de inicio
**When** intento guardar
**Then** la app no guarda y explica el rango válido con texto, no solo con color

**Given** que no tengo conexión
**When** guardo un plan
**Then** el cambio se guarda en el dispositivo y se sincroniza como en la historia 2.3

**Given** un plan creado
**When** consulto el registro de auditoría
**Then** aparece la creación con su fecha y hora

### Story 4.3: Generar las tomas programadas según la frecuencia

As a usuario de ZebMedic,
I want que la app cree las tomas de mi plan según su frecuencia y rango de fechas,
So that no tenga que recordar cada dosis.

**Requisitos:** FR6, AR2

**Acceptance Criteria:**

**Given** un plan con frecuencia de 24 horas entre dos fechas
**When** se generan sus tomas
**Then** existe una toma por cada momento programado dentro del rango
**And** cada toma nace como Toma pendiente

**Given** un plan ya generado
**When** se vuelven a generar sus tomas en el mismo dispositivo o en otro
**Then** no se crean tomas duplicadas
**And** cada toma conserva el mismo identificador, derivado del plan y de su momento programado

**Given** un plan con fecha de fin opcional vacía
**When** se generan sus tomas
**Then** se generan tomas para los próximos 30 días desde la fecha de inicio o desde hoy, lo que sea posterior

**Given** un plan editado en otro dispositivo
**When** se sincroniza
**Then** las tomas ya registradas no cambian de estado

### Story 4.4: Registrar una toma en dos toques desde Hoy

As a usuario de ZebMedic,
I want marcar una toma pendiente como tomada u omitida desde la vista de Hoy en dos toques,
So that registrar mi medicación tome segundos.

**Requisitos:** FR7, UX-DR6, NFR-4, NFR-5, NFR-6

**Acceptance Criteria:**

**Given** una toma pendiente en la vista de Hoy
**When** toco "Tomada" o "Omitida"
**Then** la toma pasa a ese estado en no más de dos toques
**And** el botón activo muestra `aria-pressed="true"`

**Given** una toma marcada como `TAKEN`
**When** se confirma el registro
**Then** las dosis restantes del plan disminuyen en una dosis
**And** una toma `SKIPPED` no cambia las dosis restantes

**Given** que acabo de marcar una toma
**When** toco "Deshacer" dentro de los 5 segundos
**Then** la toma vuelve a pendiente y las dosis restantes recuperan su valor previo

**Given** la vista de Hoy con tomas pendientes
**When** se abre en un teléfono de gama media
**Then** responde en menos de 300 ms

**Given** que no tengo conexión
**When** marco una toma
**Then** el cambio se guarda en el dispositivo y se sincroniza sin duplicar la toma
**And** la toma muestra "Pendiente de sincronizar" como texto

**Given** un cambio de estado de toma confirmado
**When** consulto el registro de auditoría
**Then** aparece el cambio con su fecha y hora anterior y nueva

### Story 4.5: Reprogramar una toma pospuesta

As a usuario de ZebMedic,
I want marcar una toma como pospuesta e indicar su nueva hora,
So that la app me la vuelva a mostrar cuando la pueda tomar.

**Requisitos:** FR7

**Acceptance Criteria:**

**Given** una toma pendiente
**When** la marco como pospuesta
**Then** la app pide la nueva fecha y hora antes de guardar

**Given** una toma pospuesta con nueva hora indicada
**When** llega esa hora
**Then** la toma vuelve a aparecer en Hoy como pendiente en su nuevo momento

**Given** una toma pospuesta
**When** intento marcarla como tomada o omitida sin pasar por su nueva hora
**Then** la app permite registrar el estado en su nuevo momento, y no antes

**Given** una nueva hora anterior a la actual
**When** intento guardar
**Then** la app no guarda y pide una hora futura

**Given** una toma pospuesta que sigue pospuesta al cierre del período
**When** se calcula la adherencia
**Then** cuenta como no tomada

### Story 4.6: Ver el aviso de inventario bajo

As a usuario de ZebMedic,
I want ver un aviso cuando las dosis restantes de un plan alcancen 7 días o menos,
So that consiga más medicamento a tiempo.

**Requisitos:** FR8, UX-DR12, NFR-7

**Acceptance Criteria:**

**Given** un plan cuyas dosis restantes son iguales o menores a 7 días de tomas
**When** abro la vista de Hoy o la del plan
**Then** veo el aviso de inventario bajo con el texto definido en `EXPERIENCE.md`

**Given** un plan con más de 7 días de dosis restantes
**When** lo reviso
**Then** no se muestra el aviso

**Given** un aviso de inventario bajo
**When** lo leo
**Then** el texto es informativo y no usa lenguaje alarmista (NFR-7)

**Given** que registro tomas `TAKEN` y las dosis restantes bajan del umbral
**When** se guarda el registro
**Then** el aviso aparece sin necesidad de recargar la vista

**Given** un plan sin dosis restantes definidas
**When** lo reviso
**Then** no se muestra el aviso y no se calcula el umbral

### Story 4.7: Ver la adherencia del período

As a usuario de ZebMedic,
I want ver el porcentaje de tomas que tomé en un período por plan,
So that sepa qué tan bien estoy siguiendo mi medicación.

**Requisitos:** FR9, NFR-7

**Acceptance Criteria:**

**Given** un plan con tomas en el período elegido
**When** consulto su adherencia
**Then** veo el número de tomas `TAKEN` sobre el total de tomas programadas del período

**Given** tomas `POSTPONED` o pendientes al cierre del período
**When** se calcula la adherencia
**Then** cuentan como no tomadas

**Given** un plan sin tomas programadas en el período
**When** consulto su adherencia
**Then** la app muestra "sin tomas en este período" en lugar de un porcentaje

**Given** tomas registradas sin conexión
**When** se sincronizan
**Then** la adherencia se recalcula con ellas sin duplicarlas

**Given** la adherencia de un período
**When** la veo
**Then** el texto no usa lenguaje diagnóstico ni alarmista (NFR-7)

## Epic 5: Registrar mis mediciones de presión y frecuencia

Registro, valido, edito y elimino mediciones, con avisos claros para valores fuera de rango.

### Story 5.1: Aprobar el contrato OpenAPI de mediciones y rangos

As a equipo de desarrollo,
I want un contrato aprobado para los endpoints de mediciones y para los rangos de plausibilidad,
So that la API, la PWA y el dominio usen las mismas reglas de captura.

**Requisitos:** FR10, AR5, AR13

**Acceptance Criteria:**

**Given** los endpoints de mediciones (crear, listar, editar, eliminar lógicamente) y `GET /reference/vital-ranges`
**When** el equipo los revisa
**Then** se aprueban mediante un PR revisado y quedan versionados en el repositorio

**Given** el endpoint `GET /reference/vital-ranges`
**When** se revisa la respuesta
**Then** devuelve el JSON versionado de rangos con sistólica 70–250 mmHg, diastólica 40–150 mmHg y frecuencia 30–220 lpm

**Given** un contrato aprobado
**When** se genera el cliente TypeScript
**Then** incluye los endpoints de mediciones y el de rangos, sin edición manual

**Given** que los rangos de plausibilidad aún no tienen validación clínica
**When** se aprueba el contrato
**Then** el documento deja constancia de que la validación clínica por un profesional de salud es requisito previo al lanzamiento

**Given** una medición que no existe, está eliminada o pertenece a otro usuario
**When** se consulta o se modifica
**Then** el contrato documenta la respuesta 404, igual en todos los casos

### Story 5.2: Registrar una medición completa sin conexión

As a usuario de ZebMedic,
I want registrar presión sistólica, diastólica y frecuencia cardíaca con su hora, aunque no tenga señal,
So that guarde mis lecturas en segundos, estén o no conectado.

**Requisitos:** FR10, FR11, NFR-4, NFR-5

**Acceptance Criteria:**

**Given** el formulario de medición
**When** lo abro
**Then** `measuredAt` aparece prellenado con la fecha y hora actuales y puede editarse

**Given** una medición con sistólica, diastólica y frecuencia cardíaca válidas
**When** guardo
**Then** la medición se guarda con Brazo, Postura y Contexto en `UNSPECIFIED` si no los indiqué

**Given** una fecha y hora futuras en `measuredAt`
**When** intento guardar
**Then** la app no guarda y pide una fecha u hora que no sea futura

**Given** una fecha pasada en `measuredAt`
**When** guardo
**Then** la medición se guarda como registro retrospectivo

**Given** que no tengo conexión
**When** guardo una medición
**Then** se guarda en el dispositivo con "Pendiente de sincronizar" como texto
**And** se sincroniza sin duplicarla como en la historia 2.3

**Given** una medición guardada
**When** registro el tiempo de captura en usabilidad
**Then** completarla toma menos de 15 segundos en pruebas con usuarios (SM-2)
**And** la vista de medición responde en menos de 300 ms en gama media (NFR-5)

### Story 5.3: Validar los valores contra los rangos de plausibilidad

As a usuario de ZebMedic,
I want que la app revise cada valor antes de guardarlo,
So that no se guarden cifras imposibles por error de captura.

**Requisitos:** FR12, NFR-2, AR5

**Acceptance Criteria:**

**Given** una sistólica, diastólica o frecuencia dentro de su rango de plausibilidad
**When** guardo
**Then** el valor se acepta sin aviso

**Given** un valor fuera de su rango de plausibilidad
**When** salgo del campo o guardo
**Then** el campo muestra el aviso "Fuera del rango de captura. ¿Confirmas el valor?" con texto y borde, y ofrece `Confirmar` y `Corregir`

**Given** una sistólica igual o menor que la diastólica
**When** intento guardar
**Then** la app no guarda y explica que la sistólica debe ser mayor

**Given** un campo vacío de sistólica, diastólica o frecuencia
**When** intento guardar
**Then** la app no guarda y marca el campo como obligatorio

**Given** los rangos de plausibilidad leídos desde el JSON versionado
**When** la app valida
**Then** usa exactamente los límites de la historia 5.1 y no valores codificados en la vista

**Given** un valor que no es número
**When** lo escribo en el campo
**Then** el campo solo acepta dígitos y muestra la unidad visible

### Story 5.4: Confirmar un valor atípico

As a usuario de ZebMedic,
I want confirmar explícitamente un valor fuera de rango cuando sé que es correcto,
So that mi registro quede tal como lo medí y quede claro que fue confirmado.

**Requisitos:** FR12, UX-DR7

**Acceptance Criteria:**

**Given** un valor fuera de rango con el aviso visible
**When** toco `Confirmar`
**Then** la medición se guarda con estado `VALOR_ATIPICO_CONFIRMADO`

**Given** una medición con estado `VALOR_ATIPICO_CONFIRMADO`
**When** la veo en el historial
**Then** aparece la etiqueta de texto "Valor confirmado" junto al valor

**Given** un valor fuera de rango
**When** toco `Corregir`
**Then** vuelvo al campo con el valor anterior para editarlo y no se guarda nada

**Given** una medición con valor atípico confirmado sin conexión
**When** se sincroniza
**Then** conserva su estado `VALOR_ATIPICO_CONFIRMADO` en el servidor

**Given** una confirmación guardada
**When** consulto el registro de auditoría
**Then** aparece la confirmación con su fecha y hora

### Story 5.5: Ver brazo, postura y contexto junto al valor

As a usuario de ZebMedic,
I want que cada medición muestre dónde, cómo y en qué condición la tomé,
So that mis lecturas sean comparables entre sí.

**Requisitos:** FR13, UX-DR8

**Acceptance Criteria:**

**Given** el formulario de medición
**When** lo reviso
**Then** puedo elegir brazo, postura y contexto de medición con selectores segmentados de rol `radiogroup`

**Given** una medición con brazo, postura y contexto indicados
**When** la veo en el historial
**Then** esos tres datos aparecen junto al valor

**Given** una medición sin brazo, postura ni contexto indicados
**When** la veo
**Then** aparece "No indicado" en cada dato y no se oculta la medición

**Given** los selectores segmentados
**When** navego con teclado o lector de pantalla
**Then** cada opción tiene un nombre accesible y el grupo se anuncia como selección única

### Story 5.6: Editar o eliminar una medición con confirmación

As a usuario de ZebMedic,
I want corregir una medición mía o quitarla de mis vistas con confirmación,
So that mi historial refleje solo lo que quiero conservar.

**Requisitos:** FR14, NFR-6, UX-DR11

**Acceptance Criteria:**

**Given** una medición propia
**When** la edito y guardo
**Then** cambia el valor editado y se conserva la versión anterior en el registro de auditoría con fecha y hora

**Given** una medición propia
**When** toco "Eliminar" en su detalle
**Then** aparece el diálogo "Se quitará de tus vistas y del resumen. Quedará guardada para auditoría." con `Cancelar` y `Eliminar`

**Given** el diálogo de eliminación
**When** elijo `Cancelar`
**Then** la medición no cambia

**Given** el diálogo de eliminación
**When** elijo `Eliminar`
**Then** la medición pasa a eliminada con borrado lógico (`DeletedAt`)
**And** deja de aparecer en el historial y en el resumen de consulta

**Given** una medición eliminada en un dispositivo sin conexión
**When** otro dispositivo la edita después
**Then** prevalece el borrado, según la regla de conflictos de AD-5

**Given** una medición eliminada
**When** consulto el registro de auditoría
**Then** aparece el borrado con su fecha y hora

### Story 5.7: Mostrar el aviso de no sustitución médica en la medición

As a usuario de ZebMedic,
I want ver siempre un aviso de que mis valores no reemplazan una evaluación médica,
So that entienda el alcance de lo que registro.

**Requisitos:** FR20, UX-DR9, NFR-7, AR10

**Acceptance Criteria:**

**Given** la pantalla de medición
**When** la abro
**Then** veo de forma permanente el texto "Los valores no sustituyen una evaluación médica."

**Given** la pantalla de medición en un teléfono con texto escalado
**When** el aviso se muestra
**Then** sigue visible y no queda cortado

**Given** cualquier medición registrada o mostrada
**When** la reviso
**Then** la app no muestra clasificaciones clínicas, como "hipertensión", ni textos alarmistas como "¡Peligro!" (NFR-7)

## Epic 6: Revisar mi historial y preparar el resumen de consulta

Veo mi historial unificado y genero un resumen por período para la consulta, en PDF o impreso, también sin conexión.

### Story 6.1: Evaluar la librería de generación de PDF

As a equipo de desarrollo,
I want un spike que compare las opciones de generación de PDF antes de comprometer una,
So that el resumen de consulta se pueda exportar sin conexión con una dependencia justificada.

**Requisitos:** FR18

**Acceptance Criteria:**

**Given** al menos dos librerías candidatas de generación de PDF
**When** el spike las evalúa
**Then** cada una se prueba generando una tabla de mediciones con contexto y texto en español con caracteres acentuados

**Given** las pruebas del spike
**When** se revisan
**Then** se documenta licencia, tamaño en el build de la PWA, funcionamiento sin conexión y soporte de impresión

**Given** los resultados del spike
**When** el equipo decide
**Then** queda registrada la librería elegida y la razón en un registro de decisión (AD-12, un patrón por historia)

### Story 6.2: Ver el historial unificado con filtros

As a usuario de ZebMedic,
I want ver mis citas, tomas y mediciones en una sola línea de tiempo y filtrarla por tipo y fecha,
So that encuentre cualquier registro sin buscar en cada sección.

**Requisitos:** FR15, UX-DR12

**Acceptance Criteria:**

**Given** citas, tomas y mediciones registradas
**When** abro Historial
**Then** veo los tres tipos en orden cronológico

**Given** el filtro por tipo (Cita, Toma, Medición)
**When** elijo uno o varios
**Then** solo aparecen los tipos elegidos

**Given** el filtro por rango de fechas
**When** elijo un rango
**Then** solo aparecen los registros dentro de ese rango

**Given** una medición eliminada
**When** veo el historial
**Then** no aparece en la lista

**Given** que no tengo conexión
**When** abro Historial
**Then** veo los registros guardados en el dispositivo
**And** los registros sin sincronizar muestran "Pendiente de sincronizar"

**Given** un error de sincronización
**When** abro Historial
**Then** aparece el aviso "No pudimos sincronizar. Tus datos están en este dispositivo."

### Story 6.3: Ver el detalle de cualquier registro del historial

As a usuario de ZebMedic,
I want abrir cualquier registro del historial y ver todos sus datos,
So that revise una cita, una toma o una medición completa.

**Requisitos:** FR16

**Acceptance Criteria:**

**Given** una fila del historial
**When** la toco
**Then** se abre su detalle con todos los datos del registro

**Given** el detalle de una medición
**When** lo veo
**Then** muestra brazo, postura, contexto, `measuredAt` y el estado de confirmación si aplica

**Given** el detalle de una cita o de una toma
**When** lo veo
**Then** muestra estado, fecha y hora, y en las citas las notas de preparación descifradas para mí

**Given** una medición eliminada
**When** intento abrir su detalle desde un enlace o caché
**Then** la app no la muestra y dice que el registro ya no está disponible

### Story 6.4: Generar el resumen de consulta por período

As a usuario de ZebMedic,
I want generar un resumen con mis mediciones, promedios, adherencia y próximas citas en un período,
So that llegue a mi consulta con datos claros.

**Requisitos:** FR17, FR19, FR20, UX-DR13, NFR-7

**Acceptance Criteria:**

**Given** un período con mediciones
**When** genero el resumen
**Then** aparece una tabla con cada medición y su brazo, postura y contexto
**And** aparecen promedios descriptivos de sistólica, diastólica y frecuencia

**Given** un período con planes de medicamento
**When** genero el resumen
**Then** aparece la adherencia de cada plan para ese período (FR-9)

**Given** un período con próximas citas programadas
**When** genero el resumen
**Then** aparecen las citas SCHEDULED dentro del período

**Given** un período sin mediciones
**When** genero el resumen
**Then** aparece "Sin mediciones en este período." y no se muestran promedios

**Given** el resumen generado
**When** lo reviso
**Then** incluye el aviso "Los valores no sustituyen una evaluación médica." (FR-20)
**And** las mediciones eliminadas no aparecen

**Given** que el período por defecto es de dos semanas
**When** abro el resumen
**Then** el período inicial es las últimas dos semanas y puedo cambiarlo

### Story 6.5: Exportar o imprimir el resumen sin conexión

As a usuario de ZebMedic,
I want exportar el resumen a PDF o imprimirlo, también sin conexión,
So that lo lleve a mi consulta aunque no tenga señal.

**Requisitos:** FR18, FR20, UX-DR13, NFR-7

**Acceptance Criteria:**

**Given** un resumen generado
**When** toco "Exportar resumen" y elijo PDF
**Then** se descarga un PDF con la tabla, los promedios, la adherencia, las próximas citas y el aviso de no sustitución

**Given** un resumen generado
**When** toco imprimir
**Then** se abre el diálogo de impresión con el mismo contenido del PDF

**Given** que no tengo conexión
**When** exporto o imprimo un resumen de datos ya guardados en el dispositivo
**Then** el documento se genera sin conexión

**Given** el PDF generado
**When** lo abro
**Then** los textos en español muestran sus acentos correctamente

**Given** un resumen sin mediciones en el período
**When** exporto o imprimo
**Then** el documento dice "Sin mediciones en este período." y no muestra promedios

**Given** el resumen exportado
**When** lo reviso
**Then** no contiene lenguaje diagnóstico ni alarmista (NFR-7)
