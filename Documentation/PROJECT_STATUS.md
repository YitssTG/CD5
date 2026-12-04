## WebGL itch.io — recuperación (2026-12-04)

Rama `feature/webgl-itchio`. Build Web generada por Codex en `Builds/WebGL-ItchIO/` (57,40 MiB, 5 archivos), sin ZIP, sin validadores re-ejecutados y sin QA de navegador. Claude auditó por lectura (sin terminal). Con autorización del usuario se añadió `Environment 2` como cuarta escena del perfil Web y `/Builds/` a `.gitignore`, por edición de texto, sin compilar ni probar; la build existente hay que reconstruirla. Detalle y comandos pendientes en [WEBGL_03_BUILD_REPORT.md](WEBGL_03_BUILD_REPORT.md); pruebas en [WEBGL_04_MULTIPLAYER_QA.md](WEBGL_04_MULTIPLAYER_QA.md).

## V7.5.6 — Tablet UX guiada (2026-12-04)

Rama feature/tablet-ux-guided-v7.5.6. Circuit Repair conserva la pieza visible con marco de selección, Simón usa ayuda lateral compacta y las vistas de juego ocultan Ver detalles. Tickets prioriza estado, remitente, incidente y acción. Las ocho guías locales observan el progreso existente. Compilación Unity, validadores y 316 comprobaciones con stubs pasan. [Reporte y pendientes](V7_5_6_TABLET_UX_GUIDED.md).

## V7.5.5 — Segunda iteración Minimal Tech (2026-12-04)

Tema mate para tablet y marcos de los ocho minijuegos, Open Sans general y datos técnicos monoespaciados. Diagnóstico con decisiones obligatorias en tarjetas, código de ticket destacado, estados y controles compactos. Auditoría de reglas y callbacks sin cambios funcionales adicionales. [Informe](V7_5_5_07_MINIMAL_TECH_ITERATION_2.md).

## V7.5.5 — Fast UX (2026-12-04)

Rama feature/fast-ux-v7.5.5 desde el respaldo V7.5.4 776a9b5 publicado. Tablet con resumen y detalles, historial compacto, ayuda opcional de ocho vistas y Routing de tres fases 3×5, 4×6, 5×7. Harness 316 comprobaciones con stubs y compilación Unity verificados. Pendiente QA cooperativo y ES/EN. [Diseño](V7_5_5_01_FAST_UX_DESIGN.md) y [QA](V7_5_5_06_QA.md).

## V7.5.4 — Pulido visual (2026-12-04)

Implementado el pulido visual de V7.5.4 con FieldTerminalMono y SharedUI. Compilación del Editor y construcción de las ocho vistas verificadas. Pendientes la partida cooperativa, la navegación de tablet y la validación interactiva ES/EN. V7.6 sigue pendiente. [Informe y QA](V7_5_4_VISUAL_POLISH.md).

## Estado V7.5.3 cerrado — 2026-12-04

- **Network Routing**: corregido a 5 fases obligatorias (`3→5`, `4→6`, `5→7`, `6→8`, `7→9` con 2 distractores por fase), empaquetado de 7 orígenes en 28 bits y diseño adaptable en `NetworkRoutingView.cs`.
- **Pulido global y 8 vistas**: botones primarios con texto blanco legible (`FieldUI.cs`), `CircuitRepairView.cs` 1:1 cuadrado con indicadores `F`/`D` sin obstrucciones, `PhishingInspectionView.cs` sin solape de `[  ]`, `SignalTraceView.cs` con indicadores de fase robustos y banner animado `COMPLETADO` en `RoleTerminalUI.cs`.
- **Verificado**: `Tests/Mission/Run.ps1` **321/321 PASS**; Unity Editor `6000.3.9f1` recompilado (`compilationFailed=false`); `ValidateAll8Views.Run()` = `8_VIEWS_OK; catalog=OK`; `CyberDefenseValidation.Validate()` y `ValidateMissionNetworkBudget()` = `true`; consola `0` errores nuevos (cursor `464`); `git diff --check` limpio; 9 capturas reales en Play Mode (`Screenshots/V7_5_3_Preview_*.png`).
- **Pendiente**: prueba manual de 2 clientes reales (MPPM / ParrelSync + Photon Fusion Shared + Voice) y verificación interactiva a 1280×720 y 1366×768. V7.6 sin iniciar.

## Estado V7.5.2 recuperado — 2026-12-04

Implementación local de arte y jugabilidad realizada mayormente por Antigravity: cuatro atlas fuente, 297 sprites derivados, catálogo, ocho vistas integradas; Signal Trace con tres placas y colisión autoritativa con obstáculos/rastro; Routing 4×4/4 intentos; Circuit Repair 5×5/BFS. Codex añadió continuidad al rastro y efectos de extremos abiertos/energía, y documentó el estado en V7_39–V7_44. Los cambios locales se conservaron.

Automatizado: 299/299 tests de misión con stubs, dotnet build 0 errores/34 advertencias, 297/297 importadores derivados con Sprite y .meta, git diff --check limpio. No probado después de V7.5.2 en Editor: recompilación/Weaver, Build() de ocho vistas, validadores, consola, capturas ni dos clientes. Unity CLI bloqueado por STATUS_DESCRIPTOR_UNREADABLE. Cursor histórico anterior: 187. Próximo paso: secuencia manual de V7_44 y prueba personal visual, sin generar build todavía. V7.6/V8 sin iniciar.

# Project status — CyberDefenseCoop

## V7.5 — Circuit Repair (2026-12-04)

- Implementado el cuarto minijuego exclusivo del Administrador (octavo minijuego del proyecto): tablero 5×5 tipo NetWalk / Pipe Connect para Phishing tras Network Routing, en paralelo con Investigation/Signal Trace del Pentester.
- Archivos nuevos: `CircuitRepairRules.cs`, `CircuitRepairView.cs`, `CooperativeIncident.CircuitRepair.cs` con sus `.meta`. Integración en `CooperativeIncident.cs`, `RoleTerminalUI.cs`, `RoleTerminalUI.Design.cs`, `Tests/Mission/Run.ps1` y `Tests/Mission/MissionTests.cs`. Respaldo: `Documentation/Backups/V7_5_CircuitRepair_20261204_022832/`.
- Pruebas posteriores a la última edición: harness **284/284 PASS** (stubs), C# externa **0 errores, 34 advertencias**, Unity Editor recompilación `completed` (`compilationFailed=false`), `CyberDefenseValidation.Validate()` `true`, `ValidateMissionNetworkBudget()` `true`, `CircuitRepairView.Build()` `true`, consola **0 errores nuevos** (cursor `176`→`187`).
- Documentación: `V7_31_CIRCUIT_REPAIR_IMPLEMENTATION.md` a `V7_35_CIRCUIT_REPAIR_QA.md`. Pendiente: QA visual en Play Mode y partida real con dos clientes + Photon Voice. **V7.6 no iniciada.**

## V7.4 — Network Routing (2026-12-04)

- Implementado para Administrador/Phishing en paralelo con Investigation/Signal Trace del Pentester: tablero 4×4 con solución oculta fija en `StateAuthority` (no replicada), selección por clic, 4 intentos, fijación de aciertos (`[FIJA]`), liberación de errores y reinicio conservando la misma solución sin bloqueo permanente.
- Archivos nuevos: `NetworkRoutingRules.cs`, `NetworkRoutingView.cs`, `CooperativeIncident.NetworkRouting.cs` con sus `.meta`. Integración en `CooperativeIncident.cs`, `RoleTerminalUI.cs`, `RoleTerminalUI.Design.cs`, `Tests/Mission/Run.ps1` y `Tests/Mission/MissionTests.cs`. Respaldo: `Documentation/Backups/V7_4_NetworkRouting_20261204_021748/`.
- Pruebas posteriores a la última edición: harness **240/240 PASS** (stubs), C# externa **0 errores, 34 advertencias**, Unity Editor recompilación `completed` (`compilationFailed=false`), `CyberDefenseValidation.Validate()` `true`, `ValidateMissionNetworkBudget()` `true`, `NetworkRoutingView.Build()` `true`, consola **0 errores nuevos** (cursor `165`→`176`).
- Documentación: `V7_26_NETWORK_ROUTING_IMPLEMENTATION.md` a `V7_30_NETWORK_ROUTING_QA.md`. Pendiente: QA visual en Play Mode y partida real con dos clientes + Photon Voice. V7.5 Circuit Repair **no iniciada**.

## V7.3 — Signal Trace (2026-12-04)

- Implementado para Pentester/Phishing después de Inspection, antes del reporte: tres mapas fijos resolubles, movimiento automático con giro, colisión que reinicia fase, éxito validado por autoridad y nodo `NODO-PH-07` incluido en hallazgos. Tablet y SFX integrados. SQL y tutorial estricto conservados; no se tocaron 44 MP3.
- Archivos nuevos: `SignalTraceRules.cs`, `SignalTraceView.cs`, `CooperativeIncident.SignalTrace.cs` con sus `.meta`; cambios acotados en `CooperativeIncident.cs`, `RoleTerminalUI.cs`, `RoleTerminalUI.Design.cs`, `SqlInjectionFlow.cs`, harness. Respaldo `Documentation/Backups/V7_3_Signal_20261204_014722/`.
- Pruebas posteriores a V7.3: harness **197/197** con stubs; C# externa **0 errores, 34 advertencias**; `git diff --check` sin errores. CLI del sandbox: `STATUS_DESCRIPTOR_UNREADABLE`. Editor, validadores, presupuesto de red, QA visual y dos clientes **pendientes para V7.3**. Comandos en `V7_25_SIGNAL_TRACE_QA.md`.
- El usuario confirmó **después de V7.2 y antes de V7.3**: Editor ready, recompilación `up_to_date` sin fallo, `Validate()` y `ValidateMissionNetworkBudget()` true, cero errores nuevos desde cursor 109, cursor 132, 11 warnings. QA visual, clics repetidos, red y Voice siguen pendientes.
- Siguiente paso exacto: cerrar QA de V7.3 desde PowerShell interactivo y dos clientes; revisar balance. V7.4 Network Routing requiere nueva autorización.

## V7.2 — Implementación SQL simultánea (2026-12-04)

- `CurrentStep` y pasos SQL/Phishing preservados. SQL libre: IP Tracker Admin y análisis Pentester simultáneos; resultado IP por incidente separado de aceptación del ticket.
- Modo paralelo sólo si ambos roles comunican tutorial estricto ya completado al confirmar preparación. La sesión estricta mantiene el flujo legado. Dos verificaciones autorizadas por rol cierran SQL libre.
- Tablet muestra objetivo propio, avance de ambos y reporte recibido durante IP. No se añadieron Canvas ni minijuegos.
- 164/164 pruebas de misión con stubs; C# externa 0 errores/34 advertencias. El usuario confirmó validadores y consola en V7.1.1 **antes** de V7.2; los mismos validadores posteriores siguen pendientes por STATUS_DESCRIPTOR_UNREADABLE del sandbox.
- Documentos V7_16–V7_20. Respaldo `Documentation/Backups/V7_2_Parallel_20261204_011929/`. Próximo: QA de Editor, tablet, dos clientes y Voice descrito en V7_20; no iniciar Signal Trace hasta cerrar red/Weaver.

## V7.1.1 — Corrección de runtime (2026-12-04)

- Rama `feature/opencode-continuation`. Respaldo: `Documentation/Backups/V7_11_Runtime_20261204_010917/`.
- `CyberButtonFeedback.cs`: fuente de audio dedicada por Canvas, comprobación de nulidad de Unity y grupo SFX.
- `Network Runner.prefab`: `usePrimaryRecorder=0`; el `VoiceNetworkObject` local registra el `PrimaryRecorder` asignado. Photon Voice y tutorial conservados.
- Historial de 27 errores: 24 excepciones del botón, 1 registro duplicado del Recorder y 2 líneas de un episodio de desconexión `ServerLogic`. Causa de esta última no demostrada; no se alteró Fusion.
- C# externa 0 errores/34 advertencias; misión 139/139 con stubs; `git diff --check` sin errores. Compilación del Editor, validadores, consola nueva y partida de dos clientes pendientes por sandbox y sesión Play Mode activa.
- Reportes `V7_12_RUNTIME_ERROR_AUDIT.md` a `V7_15_HOTFIX_QA.md`. Siguiente paso: QA manual de `V7_15_HOTFIX_QA.md` después de terminar la sesión activa; V7.2 aún no iniciada.


Date: 2026-12-01. Branch: `feature/opencode-continuation`. No push/merge/reset/restore/branch/package changes.

## V6.5 — Auditoría independiente, estado parcial verificado (2026-12-02)

- Documentación creada: `V6_5_00_BASELINE.md`, `V6_5_01_TECHNICAL_AUDIT.md`, `V6_5_02_PLAYER_JOURNEY.md`, `V6_5_03_DIALOGUE_AUDIT.md`, `V6_5_VOICE_SCRIPT.md`, `V6_5_05_UI_UX_AUDIT.md`, `V6_5_06_COOP_EDGE_CASES.md`, `V6_5_07_FIXES.md`, `V6_5_08_QA.md`.
- F01–F04 implementados con respaldo en `AgentBackups/Tutorial-V6_5-20261202/`. Harness con stubs **139/139** y compilación C# **0 errores, 34 advertencias** tras última edición. Catálogo 44/44 GUID válidos.
- Unity CLI localizado fuera de PATH y conectado al Editor: recompilación sin errores, `Validate()`/presupuesto de red/`ValidateV6Final.Run()` correctos; Play Mode Menu con frames en avance, captura 1280×720 y 0 errores nuevos desde cursor 423. No se instaló ni configuró MCP. **Pendiente de QA funcional de gameplay y dos clientes**; no aprobar todavía. Ver `V6_5_08_QA.md`.
- Pendientes T04–T07: umbral de control V, interacción real con E, registro de targets y escalado/posición visual. Resolver sólo tras observar gameplay; no rediseñar a ciegas.

## Initial state received from Claude

Audit found Unity 6000.3.9f1 / `Game` + `Environment 1`, active `Menu`, `RoleSystem`, `RoleManager`, `CooperativeIncident`, `PlayerRole`, `FusionConnection`, `RoleTerminalUI`, `SQLInjection`, `Fusion Shared`, `Photon Voice`, `CyberFrontend`, `CyberFrontEnd`, `MissionHudView`, `TabletPresentation`, `MissionWorldPresentation`, `MissionPresentation`, `MissionExitReport`, `HeatSessionUI`, `ChatSystem`. Unity compiled with `consoleErrors=0`, `compilationFailed=false`. But `CooperativeIncidentIpTracker`, `IpTrackerRules`, `IpTrackerView` existed unconnected while `RPC_Submit` required `IpAccessStep`. `.NET` `Tests/Mission/Run.ps1` failed `CS0246 IpTrackerSettings`. Many Claude changes were uncommitted/untracked; `CLAUDE.md` absent. `AGENTS.md` present. Previous Claude/Codex changes preserved. `AgentBackups`, `AgentReports`, `AgentScripts`, `Documentation` handling noted; no deletes. No package updates. No scene/prefab redesign. No network replacement.

## Current OpenCode changes

See `CHANGELOG_AI.md`. Summary:

- Existing `IpTrackerView` integrated inside `RoleTerminalUI` `IP Tracker` child in `panel`, not external.
- Admin-only `ShouldShow`, `Refresh`, `m.IpStatusText`, `ipVisible`, hide incompatible controls, keep tabs.
- `RoleTerminalUI.Design` `ApplyDesign(...ipVisible)`.
- `SQLInjection.asset` `ipTracker`.
- `IpTrackerSettings.requireForRecovery=0` for SQL production; no second request `repair`; `contain`/`phish_contain` require; reset per incident; Fusion authority unchanged.
- `.NET` harness source list + stubs + `MissionTests` `RPC_Ip*` + IP tests.

## Current known status

- `SQL Injection`: seven steps unchanged; `scan/evidence/ticket/review/contain/repair/verify`; `SRV-01`; `5/3/5/4`; ticket `TK-*`; `TicketRules`; `RPC_Submit`; `TicketState.Accepted`; `RoleTerminalUI`; `SqlDiagnosisView`; `MissionHudView`; `TabletPresentation`. `contain` needs IP; `repair` no new IP; `verify` no IP. Needs validation after current edits.
- `Phishing`: four steps unchanged; `phish_evidence/phish_report/phish_contain/phish_verify`; `PhishingInspectionView`; auto ticket; no `RPC_Ticket/UnlockTicket/ReviewTicket` for Phishing; `RPC_NextIncident`; `SqlCampaignScore`. `phish_contain` needs IP. Needs validation.
- `IP Tracker`: existing backend/rules/view reused; `RPC_IpStart`, `RPC_IpPick`, `RPC_IpCancel`, `IpValid`, `IpAccessStep`, `IpIsGated`, `TrackerSerial`, `TrackerSeed`, `TrackerAttempt`, `TrackerMisses`, `TrackerDeadline`, `TrackerLockout`, `IpStatusText`, `DataStart`, `IpTrackerRules.Build`, `35s`, `3`, `-3s`, `lockout`, `simulated IP`. `requireForRecovery=0`. No auto `RPC_Submit`.
- `RoleSystem` network budget `CyberDefenseValidation.ValidateMissionNetworkBudget`, `32768`, no extra NetworkBehaviour. Needs `Validate()` rerun.
- No `RoleTerminalUI` redesign, no HUD/spawn/roles/rooms/Photon changes; `RoleTerminalUI.Design` only `ipVisible`.
- No scenes/prefabs modified by OpenCode. No GUIDs changed. No packages. `SQLInjection.asset` modified. Docs only + `RoleTerminalUI*`, `SQLInjection`, `Tests`.
- `.plastic`, `Packages`, `ProjectSettings`, untracked Claude assets left untouched.

## Pending

Validation `TEST_REPORT.md`. If blocked, exact blocker recorded. No claim two-client or build unless executed. Next stable presentation path: two same-build clients, Admin IP at `contain`, no second IP `repair`, Phishing `phish_contain`, complete both, no payload/network-budget errors. Do not disable production validation.

## Gameplay Update V5

- **Fase 01 (Simón Dice): COMPLETADA.** Matriz 5x5 en `PhishingMemoryRules` / `CooperativeIncident.Memory` / `PhishingMemoryView` para `RoleType.Admin`, compilada y validada (77/77 pruebas en `Tests/Mission/Run.ps1`, 0 errores de consola, presupuesto de red OK).
- **Fase 02 (Brute Force vertical): COMPLETADA.** 5 columnas verticales en `BruteForceRules` / `CooperativeIncident.BruteForce` / `BruteForceView` para `RoleType.Pentester`, compilada y validada (81/81 pruebas en `Tests/Mission/Run.ps1`, 0 errores de consola, `ValidateMissionNetworkBudget` OK).
- **Fase 03 (Integración cooperativa): COMPLETADA.** Flujo SQL Injection conectado con `SRV-01` -> `Brute Force` (Pentester) -> `SQL Diagnosis` -> Ticket -> `IP Tracker` + Contención (Admin) -> `Simón Dice 5x5` (Admin) -> Verificación (Pentester) -> Phishing. 86/86 pruebas PASS, `CyberDefenseValidation.Validate()` OK.
- **Fase 04 (Validar IP Tracker): COMPLETADA.** Matriz 8x8, IP simulada `192.168.001.042`, 35s, 3 intentos, solo Admin, una vez por incidente y reinicio en Phishing validados; `RoleTerminalUI.Build()` construye las 5 vistas en la tablet sin errores.
- **Fase 05 (Pulir UI, animaciones y retroalimentación): COMPLETADA.** Desplazamiento vertical continuo en Brute Force, ocultamiento de dashboard al abrir minijuegos y conexión de `OnSfxCue` con `AudioSource` de `RoleTerminalUI`.
- **Fase 06 (Pruebas cooperativas): COMPLETADA (Editor + simulación).** 86/86 pruebas cooperativas PASS, `Validate()`, `ValidateMissionNetworkBudget()`, `ValidateFase04.cs` y Play Mode en Editor sin errores nuevos. Pendiente: prueba en vivo con 2 clientes del mismo build (Fusion Shared + Voice).

## Gameplay Update V5.1

- **TASK_01 (Fluidez Brute Force): COMPLETADA.** Desplazamiento continuo independiente del tick de Fusion, sin saltos al reciclar ni al bloquear columnas, y sin asignaciones innecesarias por frame.
- **TASK_02 (SFX TESIS): COMPLETADA.** 9 clips de `Assets/Sfx/sfx tesis/` inventariados en `Documentation/SFX_MAPPING.md` y asignados en `MissionPresentation.asset` (2D UI local en `RoleTerminalUI`/`CyberButtonFeedback` y 3D ambiental en `MissionWorldPresentation`). 86/86 PASS, 0 errores de compilación/consola.

## Gameplay Update V5.2

- **Ambientación 3D sala de servidores: COMPLETADA.** Parámetros espaciales (`volume`, `minDistance`, `maxDistance`, `spread`, curva `Custom` hasta `0`, `dopplerLevel=0`, `priority=200`, `LoadAudioData()` y soporte de carga aditiva via `SceneManager.sceneLoaded`) configurados en `MissionPresentationConfig.cs`, `MissionPresentation.asset` y `MissionWorldPresentation.cs` para la sala real (`19.04 m × 15.21 m`). Validado en compilación, `Tests/Mission/Run.ps1` (86/86 PASS), `CyberDefenseValidation` y Play Mode en `Environment 1` (0 errores nuevos en consola).

## Gameplay Update V5.3

- **Sistema unificado de configuración de audio: COMPLETADO.** `_Mixer.mixer` ampliado con grupos/parámetros `Ambience` y `Voice` bajo `Master`; `CyberAudioSettings.cs` centraliza persistencia (`PlayerPrefs` `Slider_*Volume`), conversión lineal→dB (`-80 dB` en `0%`), `AudioListener.volume = 1f`, ruteo de `RoleTerminalUI`/`IpTrackerView`/`CyberButtonFeedback` (`SFX`), `MissionWorldPresentation` (`Ambience`) y `Speaker` de Photon Voice (`Voice`, solo reproducción local). Sincronización bidireccional sin bucles entre `CyberFrontEnd.Pages` (menú principal) y `HeatSessionUI` / `Heat Pause Menu` (Escape). 86/86 PASS, 0 errores en consola y Play Mode validado en `Menu` y `Game`.

## CyberDefenseCoop V6 — Guided Tutorial System

- **FASE 01 (Inspección y motor de tutorial): COMPLETADA.** Motor modular `TutorialEngine` + `TutorialModels` + `TutorialContext` + `TutorialPersistence` implementado en `Assets/Scripts/Tutorial/`. Controles reales y 44 MP3 de `Assets/Sfx/TutorialVoice/` inventariados. 93/93 PASS en `Tests/Mission/Run.ps1`, 0 errores de compilación/consola. Ver `Documentation/TUTORIAL_01_CORE.md`.
- **FASE 02 (Spotlight, resaltado y bloqueo selectivo): COMPLETADA.** `TutorialTargetRegistry`, `TutorialSpotlightOverlay` (scrim 4-quad adaptativo a `RectTransform`, marco animado, flecha y tarjeta con `Repetir`/`Continuar`/`Omitir`), `TutorialWorldMarker` 3D y `TutorialGate`. Compilado con 0 errores. Ver `Documentation/TUTORIAL_02_HIGHLIGHT.md`.
- **FASE 03 (Controles básicos y navegación): COMPLETADA.** `TutorialStepsGeneral` (`GEN_01`..`GEN_09`), `TutorialInputTracker` (WASD, mouse, Shift, E, V, TAB/F1), registro de targets en `MissionHudView` y `MissionWorldPresentation`. **103/103 PASS**, 0 errores en consola. Ver `Documentation/TUTORIAL_03_CONTROLS.md`.
- **FASE 04 (Entrenamiento Pentester): COMPLETADA.** `TutorialStepsPentester` (`PEN_01`..`PEN_13`), congelación segura de temporizador de Brute Force (`bruteTutorialHold`), registro de targets en `RoleTerminalUI` y `BruteForceView`. **107/107 PASS**, `Validate()` y `ValidateMissionNetworkBudget()` OK, 0 errores en consola. Ver `Documentation/TUTORIAL_04_PENTESTER.md`.
- **FASE 05 (Entrenamiento Administrador): COMPLETADA.** `TutorialStepsAdmin` (`ADM_01`..`ADM_15`), congelación segura de temporizador de IP Tracker (`ipTutorialHold`), registro de targets en `IpTrackerView` y `PhishingMemoryView`. **111/111 PASS**. Ver `Documentation/TUTORIAL_05_ADMIN.md`.
- **FASE 06 (Instructor, 44 audios, subtítulos y AudioMixer): COMPLETADA.** Grupo/parámetro `Instructor` en `_Mixer.mixer` y `CyberAudioSettings` (menú principal y pausa), catálogo `TutorialVoiceCatalog.asset` con los 44 MP3 reales, reproductor sin solapamientos `TutorialVoicePlayer` y subtítulos en `TutorialSpotlightOverlay` usando `step.Instruction`. Ver `Documentation/TUTORIAL_06_AUDIO.md`.
- **FASE 07 (Networking, persistencia y sincronización cooperativa): COMPLETADA.** `TutorialStepsCooperative` (`COOP_01..COOP_07`), orquestador `TutorialDirector` conectado a `CooperativeIncident.ConfirmTutorial`, `TutorialPersistence` (`Omitir` solo tras completar el rol) y botón `Repetir tutorial guiado` en `RoleTerminalUI`. **114/114 PASS**, `Validate()` y `ValidateMissionNetworkBudget()` OK. Ver `Documentation/TUTORIAL_07_NETWORKING.md`.
- **FASE 08 (Pruebas y pulido): COMPLETADA.** `Tests/Mission/Run.ps1` (**114/114 PASS**), `ValidateV6Final.cs` (`steps=44; catalog=44; mixer=Instructor; validation=OK`), Play Mode en Editor y consola con `0` errores. Ver `Documentation/TUTORIAL_08_QA_REPORT.md`. Pendiente manual: prueba en vivo con 2 clientes del mismo build.


## CyberDefenseCoop V6.1 — Corrección y pulido del tutorial guiado

- **TASK_01 (Pausa `Escape`):** Corregido el reinicio al pausar/reanudar (`TutorialVoicePlayer.Pause/Resume`, `TutorialSpotlightOverlay.SetPaused`, `TutorialDirector`, `HeatSessionUI`). Ver `Documentation/V6_1_01_PAUSE_FIX.md`.
- **TASK_02 (Subtítulos):** Eliminada la barra inferior de subtítulos conservando narración, catálogo, tarjeta breve y botón `Repetir`. Ver `Documentation/V6_1_02_SUBTITLES.md`.
- **TASK_03 (Controles visuales):** Creado `TutorialControlPromptView` centrado, adaptable, no bloqueante y con confirmación verde + fade-out para `WASD`, `MOUSE`, `SHIFT+WASD`, `E`, `V`, `TAB+F1`. Ver `Documentation/V6_1_03_CONTROL_VISUALS.md`.
- **TASK_04 (Sin botón `Continuar`):** Los 44 pasos avanzan por acción real o `AutoAdvanceOnAudioEnd` (`AllowManualContinue == false`). Ver `Documentation/V6_1_04_ACTION_PROGRESS.md`.
- **TASK_05 (Auditoría de flujo real):** Reordenado `StartQueueForRole` (`COOP_01` antes de `MissionPhase.Active`, `COOP_02..07` intercalados por etapa real) y corregidas condiciones de `PEN_05..13` / `ADM_03..15`. Ver `Documentation/V6_1_05_TUTORIAL_FLOW.md`.
- **TASK_06 (Spotlight y temporizadores):** Re-resolución dinámica de targets UI/3D, soporte `WorldSpace` y límite seguro de `45s` en `StateAuthority` para `bruteTutorialHold` / `ipTutorialHold`. Ver `Documentation/V6_1_06_SPOTLIGHT.md`.
- **TASK_07 (QA):** **115/115 PASS** en `Tests/Mission/Run.ps1`, `Validate()` + `ValidateMissionNetworkBudget()` OK, `ValidateV6Final.cs` OK, Play Mode y consola con `0` errores nuevos. Ver `Documentation/V6_1_07_QA.md`.

## CyberDefenseCoop V6.2 — Inicio tras simulación y auditoría de flujo/44 pasos

- **Corrección de inicio prematuro y ciclo de vida:** El tutorial inicia únicamente en `MissionPhase.Active` con `GameStarted`, `!CyberFrontEnd.IsBlocking` y avatar local controlable; `SkipCondition` evita bloqueos/audios obsoletos y `COOP_01` espera `StepAudioFinished`. **118/118 PASS**. Ver `Documentation/V6_2_01_SESSION_FLOW.md` .. `V6_2_05_QA.md`.

## CyberDefenseCoop V6.3 — Tutorial detallado por microacciones

- **TASK_01..TASK_08 COMPLETADAS:** Auditoría de interfaces reales, sistema de microacciones (`AudioGroupId`, `RequireTabletOpen`, `RequiredTabletPage`, `RequireNearStation`), descomposición detallada de Tickets (`PEN_12_DIAG..PEN_12`), Pentester (`24 + 2` microacciones) y Administrador (`19` microacciones), registro individual de targets y validación integral (**122/122 PASS**, `Validate()`/`ValidateMissionNetworkBudget()` OK, `ValidateV6Final.cs` OK, Play Mode `consoleErrors=0`). Ver `Documentation/V6_3_01_INTERFACE_AUDIT.md` .. `V6_3_08_QA.md`.


## CyberDefenseCoop V6.4 — Tutorial estricto y transición a juego autónomo

- **TASK_01..TASK_11 COMPLETADAS:** Validación estricta de microacciones (`ServerIdMatch`, `AdminTicketCodeMatch`, `SqlMarkedValid`, `RevertCondition`, `ErrorHint`), contexto visual explícito (`HasVisualContext`, `IsWaitingForContext`, `ShowContextRecovery`), corrección de superposiciones en `TutorialSpotlightOverlay`, entrenamiento estricto hasta primer minijuego (`PEN_10` Brute Force / `ADM_09` IP Tracker) y transición a modo autónomo no invasivo (`NonInvasive`). **133/133 PASS**, `Validate()`/`ValidateMissionNetworkBudget()` OK, `ValidateV6Final.cs` OK y Play Mode `consoleErrors=0`. Ver `Documentation/V6_4_01_STRICT_VALIDATION.md` .. `V6_4_07_QA.md`.

## V7 — Fase 01 y planificación Fase 02 (2026-12-03)

Rama `feature/opencode-continuation`, HEAD inicial `e0eed49`. Auditoría: cinco minijuegos distintos; IP Tracker se reutiliza en Phishing y Simón Dice pertenece a SQL. Corrección acotada del footer en `Assets/Scripts/Roles/RoleTerminalUI.cs` y `RoleTerminalUI.Design.cs`; respaldo `AgentBackups/V7-Tablet-20261203/`. Documentos `V7_MASTER_PLAN.md` y `V7_01` a `V7_08` generados. No se cambiaron misiones, networking, paquetes, tutorial, escenas ni audio.

Pruebas: `Tests/Mission/Run.ps1` 139/139; `dotnet build Assembly-CSharp.csproj --no-restore -clp:ErrorsOnly` con ruta SDK explícita: 0 errores, 34 advertencias. El primer build sin override falló por permisos del SDK Windows. Unity CLI `status --project-path` devolvió `STATUS_DESCRIPTOR_UNREADABLE`; `console status` respondió una vez con cursor 21 y `consoleErrors=0`, pero `script recompile_status`, `script eval Validate()` y `console get` devolvieron `EDITOR_NOT_READY`. Recompilación Editor, validadores, Play Mode, capturas y dos clientes pendientes. Tutorial ausente en últimas pruebas: persistencia o regresión sin confirmar; conservar 44 MP3 y entrenamiento estricto.

Próximo paso: restablecer acceso directo Unity CLI/Pipeline al Editor, guardar cursor de consola, recompilar, validar y capturar tablet física en ambos roles y resoluciones. Esperar aprobación del diseño `V7_04_COOPERATIVE_FLOW.md` antes de implementar fases 03–12.

## V7.1 — cierre técnico parcial y preparación V7.2 (2026-12-04)

Se leyeron los nueve documentos V7 y los pendientes de `AI_HANDOFF.md`. Unity está abierto (procesos 6000.3.9f1); CLI 1.1.0 y Pipeline 1.0.1. La cuenta de este sandbox es `codexsandboxoffline`; `Library/Pipeline/.unity-pipeline-port` existe y se actualiza, pero `Get-Content`/`Get-Acl` dan acceso denegado. `unity status` devuelve `STATUS_DESCRIPTOR_UNREADABLE`; `unity pipeline editors` reconoce CB5 pero `isReachable=false`. `EDITOR_NOT_READY` no permite afirmar recarga/compilación fallida. No se cambiaron permisos ni se reinició Unity. Comandos exactos para PowerShell interactivo en `Documentation/V7_09_EDITOR_CONNECTION.md`.

QA de tablet: respaldo `AgentBackups/V7_1-Tablet-20261204/`; único cambio de código en `Assets/Scripts/Roles/RoleTerminalUI.Design.cs`, footer 38 con texto funcional abreviado y área sin cruce con botones/barra. Medición aproximada con JetBrains Mono: 1069.4×54.9 unidades para caja 1324.8×56.7. No hubo capturas, Play Mode ni validación visual real de ninguno de los roles/resoluciones; matriz pendiente en `Documentation/V7_10_TABLET_VISUAL_QA.md`. Las vistas de los cinco minijuegos tienen feedback propio por código.

Pruebas V7.1: `Tests/Mission/Run.ps1` 139/139 PASS (stubs Fusion); `dotnet build Assembly-CSharp.csproj --no-restore` con `TargetPlatformSdkPath`/`TargetPlatformDisplayName` explícitos, último resultado 0 errores y 34 advertencias. Compilación real del Editor, consola tras cambio, `CyberDefenseValidation.Validate()`, `ValidateMissionNetworkBudget()` y Play Mode no ejecutables desde este sandbox. Sin prueba real de dos clientes. `ProjectSettings/ProjectSettings.asset` apareció modificado en el árbol compartido; no se editó ni revertió por esta tarea.

Plan V7.2 en `Documentation/V7_11_PARALLEL_ARCHITECTURE_PLAN.md`: mantener `CurrentStep` y añadir hitos laterales por tarea y barreras de autoridad, separar revisiones para evitar carreras, preservar tickets y modo de tutorial legado hasta migración. Ninguna refactorización ni minijuego nuevo implementado. Próximo paso exacto: ejecutar comandos de V7_09 en PowerShell del usuario que abrió Unity, cerrar QA visual V7_10, y solo tras aprobación del diseño iniciar las pruebas/sidecar SQL de V7.2.
