## WebGL itch.io — recuperación (2026-12-04)

Rama `feature/webgl-itchio`. Build Web generada por Codex en `Builds/WebGL-ItchIO/` (57,40 MiB, 5 archivos), sin ZIP, sin validadores re-ejecutados y sin QA de navegador. Claude auditó por lectura (sin terminal). Con autorización del usuario se añadió `Environment 2` como cuarta escena del perfil Web y `/Builds/` a `.gitignore`, por edición de texto, sin compilar ni probar; la build existente hay que reconstruirla. Detalle y comandos pendientes en [WEBGL_03_BUILD_REPORT.md](WEBGL_03_BUILD_REPORT.md); pruebas en [WEBGL_04_MULTIPLAYER_QA.md](WEBGL_04_MULTIPLAYER_QA.md).

## V7.5.6 — Tablet UX guiada (2026-12-04)

Rama feature/tablet-ux-guided-v7.5.6. Circuit Repair conserva la pieza visible con marco de selección, Simón usa ayuda lateral compacta y las vistas de juego ocultan Ver detalles. Tickets prioriza estado, remitente, incidente y acción. Las ocho guías locales observan el progreso existente. Compilación Unity, validadores y 316 comprobaciones con stubs pasan. [Reporte y pendientes](V7_5_6_TABLET_UX_GUIDED.md).

## V7.5.5 — Segunda iteración Minimal Tech (2026-12-04)

Tema mate para tablet y marcos de los ocho minijuegos, Open Sans general y datos técnicos monoespaciados. Diagnóstico con decisiones obligatorias en tarjetas, código de ticket destacado, estados y controles compactos. Auditoría de reglas y callbacks sin cambios funcionales adicionales. [Informe](V7_5_5_07_MINIMAL_TECH_ITERATION_2.md).

## V7.5.5 — Fast UX (2026-12-04)

Rama feature/fast-ux-v7.5.5 desde el respaldo V7.5.4 776a9b5 publicado. Tablet con resumen y detalles, historial compacto, ayuda opcional de ocho vistas y Routing de tres fases 3×5, 4×6, 5×7. Harness 316 comprobaciones con stubs y compilación Unity verificados. Pendiente QA cooperativo y ES/EN. [Diseño](V7_5_5_01_FAST_UX_DESIGN.md) y [QA](V7_5_5_06_QA.md).

## V7.5.4 — Pulido visual (2026-12-04)

Ajustes de legibilidad, alineación, separación de elementos, contraste y aviso de éxito de la tablet y los ocho minijuegos. Previsualización de la fase 5 de Network Routing y exportación de capturas por resolución. Validación del Editor y 321 comprobaciones con stubs. [Informe y QA](V7_5_4_VISUAL_POLISH.md).

## 2026-12-04 — V7.5.3 cierre Codex → Antigravity

- `NetworkRoutingRules.cs`, `CooperativeIncident.NetworkRouting.cs`, `NetworkRoutingView.cs`, `Tests/Mission/MissionTests.cs`: progresión corregida a 5 fases (`3→5`, `4→6`, `5→7`, `6→8`, `7→9`), empaquetado de 7 orígenes en 28 bits (`PackSubmission`/`UnpackSubmission`, `PackLockedDestinations`) y distribución adaptable.
- `CircuitRepairView.cs`: `AspectRatioFitter` 1:1 para el tablero 5×5 y conectores de borde exterior para Fuente (`F`) y Destinos (`D`).
- `PhishingInspectionView.cs`, `SignalTraceView.cs`: ajuste de margen izquierdo (`48f`) y fallback de sprite para `phaseDots`.
- Documentación `V7_5_3_01`–`V7_5_3_08` completada; `Tests/Mission/Run.ps1` **321/321 PASS**, Unity Editor recompilado (`compilationFailed=false`), `ValidateAll8Views.Run()` `8_VIEWS_OK; catalog=OK`, `Validate()` y `ValidateMissionNetworkBudget()` `true`, consola `0` errores nuevos (cursor `464`), capturas Play Mode actualizadas.

## 2026-12-04 — V7.5.2, continuidad Antigravity → Codex

- Antigravity: conservó cuatro atlas fuente, creó 297 recortes con importadores Sprite y catálogo; integró arte en ocho vistas y rediseñó Signal Trace. Añadió tests de misión hasta 299 comprobaciones y dejó AgentScripts/ValidateAll8Views.cs. Los archivos se mantienen locales.
- Codex: respaldó y ajustó SignalTraceView.cs (rastro continuo y destello de choque) y CircuitRepairView.cs (marcadores de extremos abiertos, pulso, giro de puerto). Creó V7_39–V7_44 y actualizó documentación de traspaso.
- Comprobado: 299/299 tests con stubs, C# externa 0 errores/34 advertencias, verificación de 297 .meta/importadores, git diff --check. Unity CLI no pudo leer el descriptor desde sandbox; validación real del Editor, capturas y partida de dos clientes quedan pendientes. No se cambiaron paquetes, 44 audios, Photon, rama ni se generó build.

# AI change log — CyberDefenseCoop

## 2026-12-04 — V7.5 Circuit Repair

- Respaldo previo en `Documentation/Backups/V7_5_CircuitRepair_20261204_022832/`.
- Nuevos: `Assets/Scripts/Incidents/CircuitRepairRules.cs`, `Assets/Scripts/Roles/CooperativeIncident.CircuitRepair.cs`, `Assets/Scripts/Incidents/UI/CircuitRepairView.cs` y sus `.meta`.
- Modificados: `CooperativeIncident.cs` (`ResetCircuitRepair`, `AbortCircuitRepair`), `RoleTerminalUI.cs` (`circuitRoot`/`circuitView`, `OnSfxCue` ampliado, secuencia Admin `Network Routing -> Circuit Repair`), `RoleTerminalUI.Design.cs` (`ApplyDesign` y progreso Admin en dashboard), `Tests/Mission/Run.ps1` y `Tests/Mission/MissionTests.cs` (+44 pruebas).
- Documentación nueva: `V7_31_CIRCUIT_REPAIR_IMPLEMENTATION.md` a `V7_35_CIRCUIT_REPAIR_QA.md`; actualizados `AI_HANDOFF.md`, `PROJECT_STATUS.md`, `CHANGELOG_AI.md`, `V7_MASTER_PLAN.md`.
- Verificación posterior: harness `284/284 PASS` (stubs), C# externa `0 errores / 34 advertencias`, Editor `recompile_status=completed`, `Validate()=true`, `ValidateMissionNetworkBudget()=true`, `CircuitRepairView.Build()=true`, consola `0 errores nuevos` (cursor `187`). No se tocaron 44 MP3, paquetes, escenas, prefabs ni V7.6.

## 2026-12-04 — V7.4 Network Routing

- Respaldo previo en `Documentation/Backups/V7_4_NetworkRouting_20261204_021748/`.
- Nuevos: `Assets/Scripts/Incidents/NetworkRoutingRules.cs`, `Assets/Scripts/Roles/CooperativeIncident.NetworkRouting.cs`, `Assets/Scripts/Incidents/UI/NetworkRoutingView.cs` y sus `.meta`.
- Modificados: `CooperativeIncident.cs` (`ResetNetworkRouting`, `AbortNetworkRouting`), `RoleTerminalUI.cs` (`routingRoot`/`routingView`, `OnSfxCue`, visibilidad simultánea en Phishing), `RoleTerminalUI.Design.cs` (`ApplyDesign` con `routingVisible` y progreso en dashboard), `Tests/Mission/Run.ps1` y `Tests/Mission/MissionTests.cs` (+43 pruebas).
- Documentación nueva: `V7_26_NETWORK_ROUTING_IMPLEMENTATION.md` a `V7_30_NETWORK_ROUTING_QA.md`; actualizados `AI_HANDOFF.md`, `PROJECT_STATUS.md`, `CHANGELOG_AI.md`, `V7_MASTER_PLAN.md`.
- Verificación posterior: harness `240/240 PASS` (stubs), C# externa `0 errores / 34 advertencias`, Editor `recompile_status=completed`, `Validate()=true`, `ValidateMissionNetworkBudget()=true`, `NetworkRoutingView.Build()=true`, consola `0 errores nuevos` (cursor `176`). No se tocaron 44 MP3, paquetes, escenas, prefabs ni V7.5.

## 2026-12-04 — V7.3 Signal Trace

- Confirmación del usuario para V7.2 previa a esta edición: Editor `ready`, recompilación `up_to_date` sin fallo, validadores `true`, cero errores nuevos desde cursor 109; cursor 132, 11 warnings. Se actualizó `V7_20_PARALLEL_QA.md`.
- Nuevos `SignalTraceRules.cs`, `SignalTraceView.cs`, `CooperativeIncident.SignalTrace.cs` y sus `.meta`. Integración Phishing en `CooperativeIncident.cs`, `SqlInjectionFlow.cs`, `RoleTerminalUI.cs` y `RoleTerminalUI.Design.cs`. Harness `Run.ps1` y `MissionTests.cs` ampliados. Respaldos `Documentation/Backups/V7_3_Signal_20261204_014722/`.
- Reportes `V7_21_SIGNAL_TRACE_IMPLEMENTATION.md` a `V7_25_SIGNAL_TRACE_QA.md`; actualizados AI_HANDOFF, PROJECT_STATUS, V7_MASTER_PLAN y V7_20.
- Verificación V7.3: harness 197/197 con stubs, C# externa 0 errores/34 advertencias, `git diff --check` sin errores. Unity CLI sandbox `STATUS_DESCRIPTOR_UNREADABLE`; Editor/Weaver/validadores posteriores, visual y dos clientes pendientes. No push, merge, build de juego ni V7.4.

## 2026-12-04 — V7.2 SQL paralelo

- `CooperativeIncident.cs`: modo de sesión por dos votos de tutorial completado, doble verificación SQL y barrera de cierre; `CurrentStep` y ticket existentes conservados.
- `CooperativeIncidentIpTracker.cs`: rastreo preliminar Admin desde inicio SQL libre, resultado autoritativo por incidente, revisión propia por serie sin invalidar `Revision` global; contención mantiene ticket aceptado.
- `IpTrackerView.cs`, `RoleTerminalUI.cs`, `RoleTerminalUI.Design.cs`: objetivos, estado del compañero, progreso individual/cooperativo, aviso de ticket durante IP y comprobación Admin.
- `Tests/Mission/Run.ps1`, `MissionTests.cs`, `EngineStubs.cs`: escenarios de intercalación, devoluciones, rol, duplicados, desconexión y tutorial legado; 164/164 con stubs. C# externa 0 errores/34 advertencias.
- Reportes V7_16–V7_20; respaldo previo en `Documentation/Backups/V7_2_Parallel_20261204_011929/`. Sin cambios de paquete, escena, prefab, MP3, Photon Voice ni minijuegos nuevos. Editor y dos clientes pendientes.

## 2026-12-04 — V7.1.1 hotfix de runtime

- Respaldo previo en `Documentation/Backups/V7_11_Runtime_20261204_010917/`.
- `CyberButtonFeedback.cs`: elimina `AudioSource` estático y `??` sobre componente Unity; fuente propia por Canvas con SFX y antirrebote conservado.
- `Network Runner.prefab`: `usePrimaryRecorder=0`; el avatar local registra por `VoiceNetworkObject` el Recorder asignado. Sin edición del paquete Photon.
- `Code:104`/`ServerLogic`: un solo episodio con motivo exacto sin confirmar; no se cambió red.
- C# externa 0 errores/34 advertencias; misión 139/139 con stubs; `git diff --check` sin errores. Editor y dos clientes pendientes. Guía en `V7_15_HOTFIX_QA.md`.
- Creados `V7_12_RUNTIME_ERROR_AUDIT.md`, `V7_13_BUTTON_AUDIO_FIX.md`, `V7_14_PHOTON_VOICE_AUDIT.md`, `V7_15_HOTFIX_QA.md`. Sin push, build, paquetes ni V7.2.


## 2026-12-02 — V6.5 auditoría independiente y correcciones puntuales

- `TutorialDirector.cs`, `TutorialStepsAdmin.cs`, `RoleTerminalUI.cs`: al devolver un ticket, Admin vuelve a esperar la nueva versión/código en `ADM_03_CODE`, sin conservar desbloqueo de versión devuelta; mensaje de espera en tablet.
- `PhishingInspectionView.cs`, `TutorialDirector.cs`, `TutorialStepsPentester.cs`: tip de phishing valida la máscara real del paso autorizado, no sólo cuatro marcas; contador queda neutral hasta confirmación de misión.
- `TutorialStepsGeneral.cs`, `TutorialStepsCooperative.cs`: textos GEN_01 y COOP_01 coherentes con simulación ya activa. MP3 originales intactos.
- `Tests/Mission/MissionTests.cs`: seis regresiones nuevas; resultado final **139/139 con stubs**. `dotnet build Assembly-CSharp.csproj --no-restore`: **0 errores, 34 advertencias**. Unity CLI localizado fuera de PATH: recompilación Editor sin errores; `Validate()`, presupuesto de red y `ValidateV6Final.Run()` correctos. Play Mode Menu con frames 3529→4250, captura `Screenshots/V6_5_menu.png`, 0 errores nuevos (cursor 423→441), detenido y auto tick restaurado.
- Nueve documentos V6.5 y respaldo `AgentBackups/Tutorial-V6_5-20261202/`. No se alteraron networking, paquetes, escenas, prefabs ni `.meta`. Inspección visual de gameplay/tablet/minijuegos y dos clientes reales pendientes.

## OpenCode — IP Tracker integration (2026-12-01)

- Work only on `feature/opencode-continuation`.
- Created local backup `AgentBackups/IpTrackerIntegration-20261201` before editing.
- Preserved previous Claude/Codex changes; no push, merge, reset, restore, branch change, package update, file deletion, or GUID change.
- Reused existing `CooperativeIncidentIpTracker`, `IpTrackerRules`, `IpTrackerView`, `RoleTerminalUI`, `RoleTerminalUI.Design`, `CooperativeIncident`, `RoleManager`, `PlayerRole`, `FusionConnection`, `Photon Fusion Shared`, `Photon Voice`.
- `RoleTerminalUI.Build()` creates local `IP Tracker` child inside existing tablet `panel`; no external canvas.
- `RoleTerminalUI.Refresh()` calls `IpTrackerView.ShouldShow`, `IpTrackerView.Refresh`, `m.IpStatusText`, hides incompatible operations while active, keeps tabs/navigation.
- `RoleTerminalUI.Design.ApplyDesign` adjusted `ipVisible`, hides `dashboard`/`operationSteps`/`ticketMeta`, excludes IP child buttons from base styling.
- `SQLInjection.asset` serializes `ipTracker` `enabled=1`, `requireForContainment=1`, `requireForRecovery=0`, `targetIp=192.168.001.042`, `rows=8`, `columns=8`, `scrollSpeed=1.1`, `timeSeconds=35`, `maxAttempts=3`, `wrongSelectionPenaltySeconds=3`, `lockoutSeconds=10`, `successPoints=5`, `lockoutPenaltyPoints=5`.
- SQL requires IP before `contain`; no second request before `repair`. Phishing requires IP before `phish_contain`. `ResetIpTracker` resets `IpAccessStep` on `ResetSession`. No incident auto-resolution; no extra score.
- `Tests/Mission/Run.ps1` adds `IpTrackerRules.cs`, `CooperativeIncidentIpTracker.cs`, `CooperativeIncident.Memory.cs`, `PhishingMemoryRules.cs`; no packages.
- `EngineStubs` adds `Random`, `Mathf.Clamp`, `Mathf.FloorToInt`.
- `MissionTests` uses real `RPC_IpStart`/`RPC_IpPick` for gated `contain` and `phish_contain`, keeps `requireForRecovery=false` in test `IncidentDefinition`, fixes Phishing Admin/Pentester role calls, adds IP Tracker deterministic/target/incorrect/scroll/gate/reset checks.
- Created `Documentation/AI_HANDOFF.md`, `CHANGELOG_AI.md`, `PROJECT_STATUS.md`, `TEST_REPORT.md`.

## Validation status

- Backup created.
- Code/config/test harness edits applied.
- Unity recompilation, console, `CyberDefenseValidation.Validate()`, `Tests/Mission/Run.ps1`, network budget, Play Mode/two-client checks: see `TEST_REPORT.md`; no success claimed before execution.


## Claude — etapa 1 (2026-12-01)

- `Tests/Mission/MissionTests.cs`: corregido el tramo de campana de Phishing (roles de las llamadas `RPC_IpStart`, `RPC_IpPick`, `RPC_Submit` pasos 2 y 3) y anadidas 3 comprobaciones de seguridad de IP Tracker. Motivo: la prueba usaba el rol equivocado tras el swap de roles. Backup en `AgentBackups/`.
- `Documentation/*`: actualizados con resultados reales.
- Sin cambios en escenas, prefabs, paquetes ni GUID. Sin cambios de rama.

## Claude — etapa 2 (2026-12-01)

- `Assets/Scripts/Incidents/UI/PhishingMemoryArt.cs`: inicializacion robusta de `sprites` (arreglo vacio entregado por Unity). Motivo: impedia construir la tablet. Copia en `AgentBackups/PhishingMemoryArt.cs.post-claude-fix.copy`.
- `Assets/Scripts/Roles/RoleTerminalUI.cs`: `Overview` muestra `IpStatusText()` al Pentester cuando el Admin tiene el acceso bloqueado.
- Sin cambios en escenas, prefabs, paquetes ni GUID. Sin cambios de rama.

## Gameplay Update V5 — Fase 01: Simón Dice (2026-12-01)

- `Assets/Scripts/Incidents/PhishingMemoryRules.cs`: actualizado de 3x3 (9) a 5x5 (`GridSize = 5`, `Cells = 25`), manteniendo 3 rondas de 3, 4 y 5 posiciones y textos de recuperación/integridad del servidor.
- `Assets/Scripts/Roles/CooperativeIncident.Memory.cs`: `IsMemoryStep` habilitado para cualquier incidente cuyo paso use `MinigameKind.Memory`; `RPC_MemoryAction` y `RPC_MemoryPress` restringidos exclusivamente a `RoleType.Admin` con validación de autoridad e incidente/revisión.
- `Assets/Scripts/Incidents/UI/PhishingMemoryView.cs`: matriz 5x5 con casillas oscuras e iluminación cian, `Color.Lerp`/escala suave en `Update()`, barras de ronda y puntos de secuencia, bloqueo durante reproducción, reintentos sin bloqueo permanente, textos en español y evento `OnSfxCue` (`select`, `hit`, `error`, `win`).
- `Tests/Mission/MissionTests.cs`: añadidas 4 comprobaciones deterministas para Simón Dice 5x5 (77 PASS, 0 FAIL).
- Sin cambios en escenas, prefabs, paquetes ni GUID. Sin cambios de rama.

## Gameplay Update V5 — Fase 02: Brute Force vertical (2026-12-01)

- `Assets/Scripts/Incidents/BruteForceRules.cs`: reglas deterministas de Brute Force vertical (5 columnas, 7 filas visibles, 35s iniciales, 3 intentos, -3s por error, velocidad progresiva por columna y progreso).
- `Assets/Scripts/Roles/CooperativeIncident.BruteForce.cs`: estado sincronizado (`BruteState`, `BruteSerial`, `BruteSeed`, `BruteLockedMask`, `BruteActiveCol`, `BruteAttempts`, `BruteMisses`, `BruteStartedAt`, `BruteDeadline`, `BruteLockout`) y RPCs `RPC_BruteStart` / `RPC_BruteStop` validados por autoridad para `RoleType.Pentester`.
- `Assets/Scripts/Incidents/UI/BruteForceView.cs`: vista dentro de la tablet con 5 columnas en desplazamiento continuo, letra roja objetivo, franja central fija, atajo `Espacio`/`Enter`, indicadores de tiempo/intentos/progreso y `OnSfxCue`.
- `Assets/Scripts/Incidents/MinigameDefinition.cs`: añadido `MinigameKind.BruteForce = 5`.
- `Assets/Scripts/Roles/CooperativeIncident.cs`, `RoleTerminalUI.cs`, `RoleTerminalUI.Design.cs`: enganche de `ResetBruteForce`, `TickBruteForce`, protección en `RPC_Submit` y montaje en la tablet.
- `Tests/Mission/Run.ps1`, `Tests/Mission/MissionTests.cs`: añadidas 4 comprobaciones de Brute Force (81 PASS, 0 FAIL).

## Gameplay Update V5 — Fase 03: Integración cooperativa (2026-12-01)

- `Assets/Scripts/Roles/SQLInjection.asset` y `Assets/Scripts/Incidents/SqlInjectionFlow.cs`: paso `scan` (0) configurado con `MinigameKind.BruteForce` (Pentester) y paso `repair` (5) con `MinigameKind.Memory` / Simón Dice (Administrador).
- `Assets/Scripts/Roles/CooperativeIncident.BruteForce.cs` y `RoleTerminalUI.cs`: exige identificar `SRV-01` antes de iniciar Brute Force en SQL Injection.
- `Assets/Editor/CyberDefenseValidation.cs`: excluidos `MinigameKind.Memory` y `MinigameKind.BruteForce` de la validación de `options.Length` (usan matriz 5x5 y 5 columnas).
- `Tests/Mission/MissionTests.cs`: recorrido completo de SQL Injection actualizado para validar Brute Force tras `SRV-01`, Simón Dice 5x5 en recuperación, aislamiento de roles y bloqueo en `RPC_Submit` (86 PASS, 0 FAIL).

## Gameplay Update V5 — Fase 04: Validación de IP Tracker (2026-12-01)

- Validada la configuración de `IP Tracker` en `SQLInjection.asset` (8x8, `192.168.001.042`, 35s, 3 intentos, solo contención) y la coexistencia de las 5 vistas en `RoleTerminalUI.Build()` mediante `AgentScripts/ValidateFase04.cs`. Sin cambios de código necesarios en IP Tracker.

## Gameplay Update V5 — Fase 05: Pulido de UI, animaciones y retroalimentación (2026-12-01)

- `Assets/Scripts/Incidents/UI/BruteForceView.cs`: interpolación vertical continua de las letras dentro de cada columna.
- `Assets/Scripts/Roles/RoleTerminalUI.cs`: ocultamiento limpio del dashboard/pasos al mostrar `BruteForceView` o `PhishingMemoryView`; conexión de `PlayMinigameSfx` a `OnSfxCue` (`select`, `hit`, `error`, `timer`, `win`) reutilizando los clips de `MissionPresentationConfig`.

## Gameplay Update V5 — Fase 06: Pruebas cooperativas (2026-12-01)

- Validación final tras la última edición: `Tests/Mission/Run.ps1` (86/86 PASS), `CyberDefenseValidation.Validate()`, `ValidateMissionNetworkBudget()`, `ValidateFase04.cs` y Play Mode en Editor (0 errores nuevos en consola). Pendiente: prueba en vivo con dos clientes del mismo build (Photon Fusion Shared + Photon Voice).

## Gameplay Update V5.1 — Fluidez y diseño sonoro (2026-12-01)

- `Assets/Scripts/Incidents/UI/BruteForceView.cs`: desplazamiento continuo por `Time.unscaledDeltaTime`, `RectMask2D` por columna, reciclaje continuo sin saltos, cache de caracteres `CharCache`, actualización condicional de textos y feedback inmediato al pulsar `Espacio`/`Enter`.
- `Assets/Scripts/Incidents/UI/MissionPresentationConfig.cs` y `Assets/Resources/MissionPresentation.asset`: añadidos y asignados los 9 `AudioClip` de `Assets/Sfx/sfx tesis/`.
- `Assets/Scripts/Roles/RoleTerminalUI.cs`: audio 2D local con guardas/cooldowns para abrir/cerrar tablet y PC, botones, alertas, minijuegos (`PlayMinigameSfx`) y bucle de escáner durante `m.Operating`.
- `Assets/ThesisUI/Scripts/CyberButtonFeedback.cs`: clic 2D con cooldown en botones de menús/frontend.
- `Assets/Scripts/Incidents/UI/MissionWorldPresentation.cs`: bucles 3D ambientales en `ServidorRed`, `ElectricHumAudio` y `ConsolaControl` sin duplicar `AudioSource`.
- `Documentation/SFX_MAPPING.md` y `Documentation/GAMEPLAY_V5_1_REPORT.md`: inventario completo y reporte de V5.1.

## Gameplay Update V5.2 — Ambientación 3D de sala de servidores (2026-12-01)

- `Assets/Scripts/Incidents/UI/MissionPresentationConfig.cs` y `Assets/Resources/MissionPresentation.asset`: añadidos parámetros configurables bajo `[Header("Server Room 3D Ambience")]` (`serverRoomVolume=0.16`, `min=4.5`, `max=24`, `spread=120`; `electricHumVolume=0.11`, `min=1`, `max=8.5`, `spread=35`; `computerVolume=0.13`, `min=1`, `max=9`, `spread=45`).
- `Assets/Scripts/Incidents/UI/MissionWorldPresentation.cs`: calibración espacial según la sala real de `Environment 1` (`19.04 m × 15.21 m`), curva de atenuación `Custom` suave hasta `0` en `maxDistance`, `dopplerLevel=0`, `priority=200`, `LoadAudioData()` previo a `Play()`, posicionamiento del zumbido eléctrico a media altura del rack (`y=1.2`), y suscripción a `SceneManager.sceneLoaded` en `OnEnable`/`OnDisable` manteniendo guarda anti-duplicados de `AudioSource`.
- `Documentation/SFX_MAPPING.md`, `AI_HANDOFF.md`, `PROJECT_STATUS.md`, `CHANGELOG_AI.md` y `GAMEPLAY_V5_2_REPORT.md`: actualizados con las métricas reales y pruebas ejecutadas.

## Gameplay Update V5.3 — Sistema unificado de configuración de audio (2026-12-01)

- `Assets/Heat - Complete Modern UI/Audio/_Mixer.mixer`: añadidos grupos `Ambience` y `Voice` bajo `Master` y expuestos sus parámetros `"Ambience"` y `"Voice"`.
- `Assets/Scripts/Incidents/UI/MissionPresentationConfig.cs` y `Assets/Resources/MissionPresentation.asset`: añadido y asignado `audioMixer` (`_Mixer.mixer`).
- `Assets/ThesisUI/Scripts/CyberAudioSettings.cs`: nuevo gestor único de volumen (`Master`, `Music`, `SFX`, `UI`, `Ambience`, `Voice`) con persistencia en `PlayerPrefs`, conversión lineal→dB (`<= 0.0001 → -80 dB`), `AudioListener.volume = 1f`, `ResetToDefaults()` y vinculación automática de `Photon.Voice.Unity.Speaker` al grupo `Voice`.
- `Assets/ThesisUI/Scripts/CyberFrontEnd.Pages.cs`: `Settings()` ampliado con 5 sliders (`Master`, `SFX`, `Music`, `Ambience`, `Voice`) + botón `Restaurar audio`, eliminando `AudioListener.volume = v`.
- `Assets/ThesisUI/Scripts/HeatSessionUI.cs`: `BindPauseAudio` desactiva `UIManagerAudio`, vincula `Master/Music/SFX/UI Volume` y clona `Ambience Volume` y `Voice Volume` con `SliderManager`, sincronizando al abrir `Escape` con `SetValueWithoutNotify`.
- `Assets/Scripts/Roles/RoleTerminalUI.cs`, `Assets/Scripts/Incidents/UI/IpTrackerView.cs`, `Assets/ThesisUI/Scripts/CyberButtonFeedback.cs`, `Assets/Scripts/Incidents/UI/MissionWorldPresentation.cs`: asignados `AudioMixerGroup` (`SFX` y `Ambience`).
- `Documentation/GAMEPLAY_V5_3_AUDIO_SETTINGS.md` y docs actualizados.

## CyberDefenseCoop V6 — FASE 01: Motor de tutorial (2026-12-01)

- `Assets/Scripts/Tutorial/TutorialModels.cs`, `TutorialContext.cs`, `TutorialPersistence.cs`, `TutorialEngine.cs`: creado el motor modular de cola de instrucciones, contexto en tiempo real, persistencia por rol en `PlayerPrefs` y bloqueo selectivo de acciones (manteniendo `ESC`/pausa activos).
- `Tests/Mission/Run.ps1`, `Tests/Mission/MissionTests.cs`: añadidas 7 pruebas unitarias (`TutorialEngineSelfTests`, 93/93 PASS).
- `Documentation/TUTORIAL_01_CORE.md`, `AI_HANDOFF.md`, `PROJECT_STATUS.md`, `CHANGELOG_AI.md`: actualizados.

## CyberDefenseCoop V6 — FASE 02: Spotlight, resaltado y bloqueo selectivo (2026-12-01)

- `Assets/Scripts/Tutorial/TutorialTargetRegistry.cs`, `TutorialSpotlightOverlay.cs`, `TutorialWorldMarker.cs`, `TutorialGate.cs`: sistema visual de spotlight adaptativo a `RectTransform` con scrim de 4 cuadrantes, marco animado, flecha, tarjeta de instrucciones, marcador 3D (`LineRenderer`) y compuerta `TutorialGate`.
- `Documentation/TUTORIAL_02_HIGHLIGHT.md`, `AI_HANDOFF.md`, `PROJECT_STATUS.md`, `CHANGELOG_AI.md`: actualizados.

## CyberDefenseCoop V6 — FASE 03: Controles básicos y navegación (2026-12-01)

- `Assets/Scripts/Tutorial/TutorialStepsGeneral.cs`, `TutorialInputTracker.cs`: 9 pasos `GEN_01..GEN_09` con detección real de WASD, cámara, Shift, `E`, `V` y `TAB`/`F1`.
- `MissionHudView.cs`, `MissionWorldPresentation.cs`: registro de `HUD_OBJECTIVE`, `HUD_CONNECTION`, `HUD_TEAMMATE_VOICE`, `WORLD_SERVER_01`, `WORLD_CONSOLE_ADMIN`.
- `Tests/Mission/Run.ps1`, `Tests/Mission/MissionTests.cs`: añadidas 10 pruebas (`TutorialStepsGeneralSelfTests`, **103/103 PASS**).
- `Documentation/TUTORIAL_03_CONTROLS.md`, `AI_HANDOFF.md`, `PROJECT_STATUS.md`, `CHANGELOG_AI.md`: actualizados.

## CyberDefenseCoop V6 — FASE 04: Entrenamiento Pentester (2026-12-01)

- `Assets/Scripts/Tutorial/TutorialStepsPentester.cs`: 13 pasos `PEN_01..PEN_13` (rol Pentester, `Server01`, pestañas de tablet, `SRV-01`, Brute Force con protección de temporizador en `PEN_06..PEN_09`, SQL Diagnosis, tickets y Phishing).
- `Assets/Scripts/Roles/CooperativeIncident.BruteForce.cs`: soporte `bruteTutorialHold` y `RPC_BruteTutorialHold` para pausar el temporizador durante la explicación inicial.
- `RoleTerminalUI.cs`, `BruteForceView.cs`: registro de targets (`TABLET_TABS`, `TABLET_PRIMARY_ACTION`, `SQL_DIAGNOSIS_PANEL`, `PHISHING_INSPECT_PANEL`, `BRUTE_CENTER_BAND`, `BRUTE_STOP_BTN`, `BRUTE_ACTIVE_COL`).
- `Tests/Mission/EngineStubs.cs`, `Run.ps1`, `MissionTests.cs`: `NetworkRunner.DeltaTime` y 4 pruebas (`TutorialStepsPentesterSelfTests`, **107/107 PASS**).
- `Documentation/TUTORIAL_04_PENTESTER.md`, `AI_HANDOFF.md`, `PROJECT_STATUS.md`, `CHANGELOG_AI.md`: actualizados.

## CyberDefenseCoop V6 — FASE 05: Entrenamiento Administrador (2026-12-01)

- `Assets/Scripts/Tutorial/TutorialStepsAdmin.cs`: 15 pasos `ADM_01..ADM_15` (rol Admin, `ConsolaAdmin`, recepción/revisión de tickets `TK-*`, IP Tracker con protección de temporizador en `ADM_05..ADM_08`, contención, Simón Dice 5x5, verificación y Phishing).
- `Assets/Scripts/Roles/CooperativeIncidentIpTracker.cs`: soporte `ipTutorialHold` y `RPC_IpTutorialHold` para pausar el temporizador durante la explicación inicial.
- `IpTrackerView.cs`, `PhishingMemoryView.cs`: registro de targets (`IP_TRACKER_TARGET`, `IP_TRACKER_MATRIX`, `IP_TRACKER_SELECTOR`, `IP_TRACKER_PRIMARY_BTN`, `SIMON_GRID`, `SIMON_ROUND_BAR`, `SIMON_START_BTN`).
- `Tests/Mission/Run.ps1`, `MissionTests.cs`: añadidas 4 pruebas (`TutorialStepsAdminSelfTests`, **111/111 PASS**).
- `Documentation/TUTORIAL_05_ADMIN.md`, `AI_HANDOFF.md`, `PROJECT_STATUS.md`, `CHANGELOG_AI.md`: actualizados.

## CyberDefenseCoop V6 — FASE 06: Instructor, 44 audios, subtítulos y AudioMixer (2026-12-01)

- `Assets/Scripts/Tutorial/TutorialVoiceCatalog.cs` y `Assets/Resources/TutorialVoiceCatalog.asset`: indexados los 44 MP3 reales de `Assets/Sfx/TutorialVoice/` sin mover assets ni alterar GUID.
- `Assets/Scripts/Tutorial/TutorialVoicePlayer.cs` y `TutorialSpotlightOverlay.cs`: reproducción 2D sin solapamientos ruteada a `Instructor`, botón `Repetir` y barra de subtítulos sincronizada con `step.Instruction`.
- `_Mixer.mixer`, `CyberAudioSettings.cs`, `CyberFrontEnd.Pages.cs`, `HeatSessionUI.cs`: añadido canal `Instructor` (`Slider_InstructorVolume`) en configuración y pausa.
- `Documentation/TUTORIAL_06_AUDIO.md`, `AI_HANDOFF.md`, `PROJECT_STATUS.md`, `CHANGELOG_AI.md`: actualizados.

## CyberDefenseCoop V6 — FASE 07: Networking, persistencia y sincronización cooperativa (2026-12-01)

- `Assets/Scripts/Tutorial/TutorialStepsCooperative.cs`: 7 pasos `COOP_01..COOP_07`.
- `Assets/Scripts/Tutorial/TutorialDirector.cs` y `RoleTerminalUI.cs`: orquestación completa en escena, sincronización con `ConfirmTutorial` (`PentesterReady` / `AdminReady`), persistencia por rol en `TutorialPersistence`, retención segura de temporizadores y botón `Repetir tutorial guiado`.
- `Tests/Mission/Run.ps1`, `MissionTests.cs`: añadidas 3 pruebas (`TutorialStepsCooperativeSelfTests`, **114/114 PASS**).
- `Documentation/TUTORIAL_07_NETWORKING.md`, `AI_HANDOFF.md`, `PROJECT_STATUS.md`, `CHANGELOG_AI.md`: actualizados.

## CyberDefenseCoop V6 — FASE 08: Pruebas y pulido (2026-12-01)

- Verificación integral tras la última edición: `Tests/Mission/Run.ps1` (**114/114 PASS**), `AgentScripts/ValidateV6Final.cs` (`steps=44; catalog=44; mixer=Instructor; validation=OK`), `CyberDefenseValidation.Validate()` y `ValidateMissionNetworkBudget()` OK, compilación sin errores y Play Mode en Editor con `0` errores nuevos en consola.
- `Documentation/TUTORIAL_08_QA_REPORT.md`, `AI_HANDOFF.md`, `PROJECT_STATUS.md`, `CHANGELOG_AI.md`: actualizados.


## CyberDefenseCoop V6.1 — Corrección y pulido del tutorial guiado (2026-12-01)

- `Assets/Scripts/Tutorial/TutorialVoicePlayer.cs`: añadidos `Pause()`, `Resume()`, `IsPaused`, `HasLoadedClip`, `HasFinishedCurrentClip` para reanudar audio desde su posición anterior y detectar fin real de narración.
- `Assets/Scripts/Tutorial/TutorialSpotlightOverlay.cs`: añadido `SetPaused(bool)` sin desactivar el `AudioSource`, eliminada la barra de subtítulos (`SubtitleBar`), integrado `TutorialControlPromptView`, re-resolución dinámica de `activeTargetId` y soporte `WorldSpace` en `TryGetUiTargetRect`.
- `Assets/Scripts/Tutorial/TutorialControlPromptView.cs` (nuevo): panel centrado de controles (`WASD`, `MOUSE`, `SHIFT+WASD`, `E`, `V`, `TAB+F1`) con iluminación en tiempo real, progreso, confirmación verde `✓ COMPLETO` y fade-out suave sin bloquear entrada.
- `Assets/Scripts/Tutorial/TutorialModels.cs`, `TutorialContext.cs`, `TutorialEngine.cs`, `TutorialInputTracker.cs`: añadidos `TutorialControlPromptKind`, `AutoAdvanceOnAudioEnd`, detección de desplazamiento real, `TabletPageChangedThisStep`, `StepAudioFinished`, `CurrentStep`, `TicketState`, `TicketUnlocked`, `TicketSubmitted`, `BruteRunning`, `MemoryStarted`, `MemoryInputPhase`.
- `Assets/Scripts/Tutorial/TutorialDirector.cs`: preservación de estado en pausa, protección contra reinicio al avanzar de incidente y cola ordenada según flujo real (`GEN` → `PreMissionRole` → `COOP_01` → `InMissionContextual` + `COOP_02..07`).
- `Assets/Scripts/Tutorial/TutorialStepsGeneral.cs`, `TutorialStepsPentester.cs`, `TutorialStepsAdmin.cs`, `TutorialStepsCooperative.cs`: eliminada la dependencia de `AllowManualContinue` en los 44 pasos.
- `Assets/Scripts/Roles/RoleTerminalUI.cs`, `CooperativeIncident.BruteForce.cs`, `CooperativeIncidentIpTracker.cs`, `Assets/ThesisUI/Scripts/HeatSessionUI.cs`: añadido `RoleTerminalUI.TabletPage`, tope de `45s` en `StateAuthority` para `bruteTutorialHold` / `ipTutorialHold`, y `Time.timeScale = 1f` en `HeatSessionUI.OnPauseOpened()`.
- `Tests/Mission/MissionTests.cs` y `Documentation/V6_1_01..07_*.md`: 115/115 PASS y documentación por tarea.

## CyberDefenseCoop V6.2 — Inicio tras simulación y auditoría de flujo/44 pasos (2026-12-01)

- `Assets/Scripts/Tutorial/TutorialDirector.cs`: bloqueo estricto hasta `GameStarted && MissionPhase.Active && !CyberFrontEnd.IsBlocking && !HeatSessionUI.IsPaused` y avatar local controlable; eliminada la auto-confirmación en `MissionPhase.Tutorial`.
- `Assets/Scripts/Tutorial/TutorialModels.cs` y `TutorialEngine.cs`: añadido `SkipCondition` para omitir pasos superados sin reproducir audio.
- `Assets/Scripts/Tutorial/TutorialStepsCooperative.cs`, `TutorialStepsPentester.cs`, `TutorialStepsAdmin.cs`: corregido `COOP_01` y añadidas `SkipCondition`.
- `Tests/Mission/MissionTests.cs` y `Documentation/V6_2_01..05_*.md`: **118/118 PASS** y reportes V6.2.

## CyberDefenseCoop V6.3 — Tutorial detallado por microacciones (2026-12-02)

- `Assets/Scripts/Tutorial/TutorialModels.cs`, `TutorialContext.cs`, `TutorialSpotlightOverlay.cs`: añadidos `AudioGroupId` (audio único por actividad), `RequireTabletOpen`, `RequiredTabletPage`, `RequireNearStation`, estado granular de formularios y posicionamiento lateral de tarjeta cuando el target es alto.
- `Assets/Scripts/Roles/RoleTerminalUI.cs`, `SqlDiagnosisView.cs`, `PhishingInspectionView.cs`: registro individual de targets (`TABLET_TAB_0..3`, `TABLET_IDENTIFIER_INPUT`, `TABLET_OPTION_0`, `TICKET_FIELD_*`, `TICKET_EVIDENCES`, `TICKET_COMMENT_INPUT`, `ADMIN_REPORT_CARDS`, `SQL_MATRIX`, `SQL_CONFIRM_BTN`, `PHISHING_MAIL_LINES`, `PHISHING_CONFIRM_BTN`) y propiedades de lectura.
- `Assets/Scripts/Tutorial/TutorialStepsPentester.cs`, `TutorialStepsAdmin.cs`, `TutorialDirector.cs`: `BuildDetailed()` (`24` microacciones Pentester + `2` de verificación; `19` microacciones Admin) enseñando cada campo antes del botón final.
- `Tests/Mission/MissionTests.cs` y `Documentation/V6_3_01..08_*.md`: **122/122 PASS**, compilación, `Validate()`, `ValidateMissionNetworkBudget()`, `ValidateV6Final.cs` y Play Mode (`consoleErrors=0`).


## CyberDefenseCoop V6.4 — Tutorial estricto y transición a juego autónomo (2026-12-02)

- Respaldo previo creado en `AgentBackups/Tutorial-V6_4-20261202/`.
- `Assets/Scripts/Incidents/UI/SqlDiagnosisView.cs`: expuesta `IsValidSelection` (`Count() == Required && Mask() == 7`).
- `Assets/Scripts/Tutorial/TutorialModels.cs` & `TutorialEngine.cs`: añadidos `RequireHudVisible`, `RequirePlayerControl`, `RequireActiveTarget`, `HasVisualContext`, `IsWaitingForContext`, `PendingStep`, `RevertToStepId` y `RevertCondition`.
- `Assets/Scripts/Tutorial/TutorialContext.cs` & `TutorialDirector.cs`: cálculo real de `ServerIdMatch`, `SqlMarkedValid`, `AdminTicketCodeMatch`, `PhishingMarkedValid`, `HasCursorAvailable`, `HudVisible`, `HasPlayerControl`, `IsUiBlocking`; entrenamiento estricto hasta `PEN_10`/`ADM_09` y transición automática a `StartAutonomousTips()` (`isAutonomousMode`).
- `Assets/Scripts/Tutorial/TutorialSpotlightOverlay.cs`: añadidos `ShowContextRecovery`, `SetErrorHint`, `ClearTargetVisuals`, `IsUiTargetAvailable`, volteo de flecha superior, colocación de tarjeta sin solapar target/flecha/`TutorialControlPromptView`, y desactivación de scrim cuando `NonInvasive == true`.
- `Assets/Scripts/Tutorial/TutorialStepsGeneral.cs`, `TutorialStepsPentester.cs`, `TutorialStepsAdmin.cs`: condiciones estrictas, `ErrorHint`, `BuildStrict()` y `BuildAutonomousTips()`.
- `Tests/Mission/MissionTests.cs` y `Documentation/V6_4_01..07_*.md`: **133/133 PASS**, compilación Unity sin errores, `Validate()`/`ValidateMissionNetworkBudget()`/`ValidateV6Final.Run()` OK, Play Mode `consoleErrors=0`.

## V7 — Fase 01 y planificación Fase 02 (2026-12-03)

Rama `feature/opencode-continuation`, HEAD inicial `e0eed49`. Auditoría: cinco minijuegos distintos; IP Tracker se reutiliza en Phishing y Simón Dice pertenece a SQL. Corrección acotada del footer en `Assets/Scripts/Roles/RoleTerminalUI.cs` y `RoleTerminalUI.Design.cs`; respaldo `AgentBackups/V7-Tablet-20261203/`. Documentos `V7_MASTER_PLAN.md` y `V7_01` a `V7_08` generados. No se cambiaron misiones, networking, paquetes, tutorial, escenas ni audio.

Pruebas: `Tests/Mission/Run.ps1` 139/139; `dotnet build Assembly-CSharp.csproj --no-restore -clp:ErrorsOnly` con ruta SDK explícita: 0 errores, 34 advertencias. El primer build sin override falló por permisos del SDK Windows. Unity CLI `status --project-path` devolvió `STATUS_DESCRIPTOR_UNREADABLE`; `console status` respondió una vez con cursor 21 y `consoleErrors=0`, pero `script recompile_status`, `script eval Validate()` y `console get` devolvieron `EDITOR_NOT_READY`. Recompilación Editor, validadores, Play Mode, capturas y dos clientes pendientes. Tutorial ausente en últimas pruebas: persistencia o regresión sin confirmar; conservar 44 MP3 y entrenamiento estricto.

Próximo paso: restablecer acceso directo Unity CLI/Pipeline al Editor, guardar cursor de consola, recompilar, validar y capturar tablet física en ambos roles y resoluciones. Esperar aprobación del diseño `V7_04_COOPERATIVE_FLOW.md` antes de implementar fases 03–12.

## V7.1 — cierre técnico parcial y preparación V7.2 (2026-12-04)

Se leyeron los nueve documentos V7 y los pendientes de `AI_HANDOFF.md`. Unity está abierto (procesos 6000.3.9f1); CLI 1.1.0 y Pipeline 1.0.1. La cuenta de este sandbox es `codexsandboxoffline`; `Library/Pipeline/.unity-pipeline-port` existe y se actualiza, pero `Get-Content`/`Get-Acl` dan acceso denegado. `unity status` devuelve `STATUS_DESCRIPTOR_UNREADABLE`; `unity pipeline editors` reconoce CB5 pero `isReachable=false`. `EDITOR_NOT_READY` no permite afirmar recarga/compilación fallida. No se cambiaron permisos ni se reinició Unity. Comandos exactos para PowerShell interactivo en `Documentation/V7_09_EDITOR_CONNECTION.md`.

QA de tablet: respaldo `AgentBackups/V7_1-Tablet-20261204/`; único cambio de código en `Assets/Scripts/Roles/RoleTerminalUI.Design.cs`, footer 38 con texto funcional abreviado y área sin cruce con botones/barra. Medición aproximada con JetBrains Mono: 1069.4×54.9 unidades para caja 1324.8×56.7. No hubo capturas, Play Mode ni validación visual real de ninguno de los roles/resoluciones; matriz pendiente en `Documentation/V7_10_TABLET_VISUAL_QA.md`. Las vistas de los cinco minijuegos tienen feedback propio por código.

Pruebas V7.1: `Tests/Mission/Run.ps1` 139/139 PASS (stubs Fusion); `dotnet build Assembly-CSharp.csproj --no-restore` con `TargetPlatformSdkPath`/`TargetPlatformDisplayName` explícitos, último resultado 0 errores y 34 advertencias. Compilación real del Editor, consola tras cambio, `CyberDefenseValidation.Validate()`, `ValidateMissionNetworkBudget()` y Play Mode no ejecutables desde este sandbox. Sin prueba real de dos clientes. `ProjectSettings/ProjectSettings.asset` apareció modificado en el árbol compartido; no se editó ni revertió por esta tarea.

Plan V7.2 en `Documentation/V7_11_PARALLEL_ARCHITECTURE_PLAN.md`: mantener `CurrentStep` y añadir hitos laterales por tarea y barreras de autoridad, separar revisiones para evitar carreras, preservar tickets y modo de tutorial legado hasta migración. Ninguna refactorización ni minijuego nuevo implementado. Próximo paso exacto: ejecutar comandos de V7_09 en PowerShell del usuario que abrió Unity, cerrar QA visual V7_10, y solo tras aprobación del diseño iniciar las pruebas/sidecar SQL de V7.2.
