## WebGL itch.io — recuperación (2026-12-04)

Rama `feature/webgl-itchio`. Build Web generada por Codex en `Builds/WebGL-ItchIO/` (57,40 MiB, 5 archivos), sin ZIP, sin validadores re-ejecutados y sin QA de navegador. Claude auditó por lectura (sin terminal). Con autorización del usuario se añadió `Environment 2` como cuarta escena del perfil Web y `/Builds/` a `.gitignore`, por edición de texto, sin compilar ni probar; la build existente hay que reconstruirla. Detalle y comandos pendientes en [WEBGL_03_BUILD_REPORT.md](WEBGL_03_BUILD_REPORT.md); pruebas en [WEBGL_04_MULTIPLAYER_QA.md](WEBGL_04_MULTIPLAYER_QA.md).

## V7.5.5 — Segunda iteración Minimal Tech (2026-12-04)

Tema mate para tablet y marcos de los ocho minijuegos, Open Sans general y datos técnicos monoespaciados. Diagnóstico con decisiones obligatorias en tarjetas, código de ticket destacado, estados y controles compactos. Auditoría de reglas y callbacks sin cambios funcionales adicionales. [Informe](V7_5_5_07_MINIMAL_TECH_ITERATION_2.md).

## V7.5.5 — Fast UX (2026-12-04)

Rama feature/fast-ux-v7.5.5 desde el respaldo V7.5.4 776a9b5 publicado. Tablet con resumen y detalles, historial compacto, ayuda opcional de ocho vistas y Routing de tres fases 3×5, 4×6, 5×7. Harness 316 comprobaciones con stubs y compilación Unity verificados. Pendiente QA cooperativo y ES/EN. [Diseño](V7_5_5_01_FAST_UX_DESIGN.md) y [QA](V7_5_5_06_QA.md).

## Estado actualizado V7.5.3 — cierre (2026-12-04)

Completado el pulido global de las 8 vistas, banner `COMPLETADO`, corrección de Network Routing a 5 fases (`3→5`, `4→6`, `5→7`, `6→8`, `7→9`), tablero 1:1 e indicadores `F`/`D` en Circuit Repair, y validación en Unity Editor (`6000.3.9f1`): `321/321 PASS` (stubs), recompilación sin errores, `ValidateAll8Views` = `8_VIEWS_OK; catalog=OK`, `Validate()` y `ValidateMissionNetworkBudget()` = `true`, consola `0` errores nuevos (cursor `464`) y capturas en Play Mode (`V7_5_3_Preview_*.png`). Documentos `V7_5_3_01`–`V7_5_3_08` creados. Pendiente únicamente la prueba en vivo con 2 clientes reales. V7.6 sin iniciar.

## Estado actualizado V7.5.2 — recuperación (2026-12-04)

Antigravity dejó los cuatro atlas originales, 297 sprites derivados y catálogo, rediseño Signal Trace y pulido visual de Routing, Circuit Repair y las cinco vistas restantes. Codex conservó ese trabajo, corrigió el rastro continuo y el efecto de choque, añadió indicadores direccionales de extremos abiertos y pulso visual de corriente, y creó reportes V7_39–V7_44. Automatizado: 299/299 con stubs, C# externa 0 errores/34 advertencias, git diff --check correcto. Unity Editor y dos clientes aún no se verificaron después de estas ediciones por STATUS_DESCRIPTOR_UNREADABLE. Seguir V7_44 para recompilación, ocho vistas, validadores, consola y capturas; preparar la prueba personal del usuario. No iniciar V7.6/V8 ni generar build todavía.

# V7 — Plan maestro (etapa autorizada)

Fecha: 2026-12-03. Rama: `feature/opencode-continuation`, HEAD inicial `e0eed49`.

## Estado actualizado V7.5 (2026-12-04)

V7.5 implementó **Circuit Repair** (tablero 5×5 con propagación BFS desde fuente a 3 destinos, rotación 90°, validación por `StateAuthority` y reinicio con misma semilla) para el Administrador en Phishing tras Network Routing. Con esto los **8 minijuegos** están implementados. Documentación `V7_31` a `V7_35`. Harness `284/284 PASS` (stubs), C# externa `0 errores / 34 advertencias`, compilación Unity Editor `completed`, `Validate()` y `ValidateMissionNetworkBudget()` `true`, `CircuitRepairView.Build()` `true`, cero errores nuevos en consola (cursor `187`). Pendiente: QA visual en tablet y dos clientes reales. **V7.6 Integración cooperativa de Phishing y balance no iniciada.**

## Estado actualizado V7.4 (2026-12-04)

V7.4 implementó **Network Routing** para el Administrador durante Phishing en paralelo con Phishing Inspection y Signal Trace del Pentester: tablero 4×4, solución oculta fija en `StateAuthority`, 4 intentos, fijación de aciertos, liberación de errores y reinicio sin bloqueo permanente. Documentación `V7_26` a `V7_30`. Harness `240/240 PASS` (stubs), C# externa `0 errores / 34 advertencias`, compilación Unity Editor `completed`, `Validate()` y `ValidateMissionNetworkBudget()` `true`, cero errores nuevos en consola (cursor `176`). Pendiente: QA visual en tablet y dos clientes reales. **V7.5 Circuit Repair no iniciada.**

## Estado actualizado V7.3 (2026-12-04)

El usuario confirmó el cierre técnico de V7.2 desde PowerShell interactivo: Editor `ready`, recompilación al día sin fallo, ambos validadores `true`, cero errores nuevos desde cursor 109 y cursor 132. QA visual y dos clientes siguen pendientes.

V7.3 implementó **Signal Trace** para Pentester en Phishing tras Inspection y antes del informe, con tres mapas estáticos resolubles, avance validado por `StateAuthority`, UI dentro de la tablet y reporte ligado al nodo acreditado. Documentación `V7_21` a `V7_25`. Harness con stubs 197/197 y C# externa 0 errores/34 advertencias. Desde el sandbox, Unity CLI sigue devolviendo `STATUS_DESCRIPTOR_UNREADABLE`; compilación real, Weaver, consola, presupuesto de red y QA visual posteriores a V7.3 continúan pendientes. V7.4 Network Routing **no iniciado**.

Las secciones iniciales de este plan describen la primera etapa histórica; esta sección recoge el estado actual.

## Alcance de esta entrega

Fase 01: auditoría de misión y corrección acotada de la franja inferior de la tablet. Fase 02: propuesta de flujo cooperativo y especificación técnica de los tres minijuegos. No se alteran pasos, autoridad, red, tutorial, escenas, prefabs, paquetes ni audio. No se implementan los minijuegos.

## Decisiones de diseño para revisión

1. Separar el progreso del Pentester y Administrador en estados por rol con barreras explícitas de reporte y autorización. Conservar `CooperativeIncident` como autoridad compartida.
2. Permitir IP Tracker preliminar durante la investigación SQL, guardar el resultado como evidencia de rastreo; exigir reporte validado antes de contención. No reutilizar el permiso `IpAccessStep` actual como autorización universal.
3. Phishing: Inspection/Signal Trace en Pentester y Routing/Circuit Repair en Administrador. La restauración definitiva espera diagnóstico validado y conectividad recuperada; verificación por ambos.
4. Reglas deterministas con semilla o tablero de autoridad, sincronizando hitos y resultados; la animación y la interacción visual permanecen locales.
5. Objetivo de balance: ninguna espera obligatoria >20–30 s en operaciones activas, sujeto a telemetría y pruebas con dos clientes.

## Puertas para fases posteriores

Aprobar primero la matriz y los contratos de datos de `V7_04_COOPERATIVE_FLOW.md`. Después: refactorización incremental con pruebas de autoridad y tutorial; Signal Trace; Network Routing; Circuit Repair; integración Phishing; balance; tutorial narrativo y nuevos audios; prueba cooperativa; optimización. No iniciar fases 03–12 en esta sesión.

## Índice

`V7_01_PROJECT_BASELINE.md`, `V7_02_MINIGAME_INVENTORY.md`, `V7_03_TABLET_UI_FIX.md`, `V7_04_COOPERATIVE_FLOW.md`, `V7_05_SIGNAL_TRACE_DESIGN.md`, `V7_06_NETWORK_ROUTING_DESIGN.md`, `V7_07_CIRCUIT_REPAIR_DESIGN.md`, `V7_08_PHASE01_QA.md`.

## V7.1 (2026-12-04)

Diagnóstico de conexión, QA visual pendiente y estrategia incremental V7.2: ver `V7_09_EDITOR_CONNECTION.md`, `V7_10_TABLET_VISUAL_QA.md` y `V7_11_PARALLEL_ARCHITECTURE_PLAN.md`. No se autorizó implementación de fases 03–12.

## V7.2 (2026-12-04)

Implementación incremental SQL completada en C#: rastreo IP preliminar Admin simultáneo a identificación, Brute Force, SQL Diagnosis y ticket del Pentester. La contención conserva la barrera de IP acreditada y reporte aceptado; la verificación final requiere pruebas de ambos roles. `CurrentStep` y la campaña Phishing existente permanecen. El modo paralelo se selecciona para una sesión SQL cuando ambos roles ya completaron el tutorial estricto; la primera sesión sigue el camino legado. Los 44 MP3 y el tutorial no se editaron.

Documentos: `V7_16_PARALLEL_IMPLEMENTATION.md`, `V7_17_SQL_COOPERATIVE_FLOW.md`, `V7_18_NETWORK_AUTHORITY.md`, `V7_19_PARALLEL_UI.md`, `V7_20_PARALLEL_QA.md`. C# externa 0 errores/34 advertencias y harness con stubs 164/164. La compilación, validadores, consola y prueba cooperativa **posteriores** a V7.2 requieren el PowerShell interactivo; el sandbox sigue sin leer el descriptor. V7.3 Signal Trace permanece pendiente de ese QA.
