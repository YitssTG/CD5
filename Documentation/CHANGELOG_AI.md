# AI change log — CyberDefenseCoop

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
