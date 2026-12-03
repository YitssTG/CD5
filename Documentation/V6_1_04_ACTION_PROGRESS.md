# V6.1 — TASK_04: Eliminación de botones Continuar

Fecha: 2026-12-01  
Rama: `feature/opencode-continuation`  
Estado: **COMPLETADA**

## 1. Cambios realizados

- **`Assets/Scripts/Tutorial/TutorialModels.cs` y `TutorialEngine.cs`:**
  - Agregado `AutoAdvanceOnAudioEnd` en `TutorialStepDefinition`.
  - `TutorialEngine.Tick()` avanza automáticamente los pasos puramente informativos cuando `Context.StepAudioFinished` es `true`, sin requerir botón `Continuar`.
- **`Assets/Scripts/Tutorial/TutorialVoicePlayer.cs` y `TutorialSpotlightOverlay.cs`:**
  - Agregados `HasLoadedClip`, `HasFinishedCurrentClip` y `HasFinishedAudio(float elapsedSeconds)` para detectar el fin real de la narración (con respaldo temporal seguro si un clip no estuviera cargado).
  - Ningún paso activo utiliza `AllowManualContinue = true`; el botón `Continuar` permanece oculto.
- **`Assets/Scripts/Tutorial/TutorialInputTracker.cs` y `RoleTerminalUI.cs`:**
  - Agregados `RoleTerminalUI.TabletPage`, `TabletPageChangedThisStep` y `StepElapsedSeconds` en `TutorialContext`.
- **Pasos actualizados a progreso por acción real o fin de narración:**
  - `TutorialStepsGeneral.cs`: `GEN_01`, `GEN_08`, `GEN_09` con `AutoAdvanceOnAudioEnd = true`; `GEN_02..GEN_07` por acción real (`WASD`, `Mouse`, `Shift+WASD`, `E`, `V`, `TAB`).
  - `TutorialStepsPentester.cs`: `PEN_01` por audio; `PEN_02..PEN_13` por proximidad, cambio de pestaña, `SRV-01`, inicio/primer acierto/resolución de Brute Force, SQL Diagnosis (`CurrentStep >= 2`), envío de ticket (`CurrentStep >= 3 || TicketSubmitted`) y Phishing.
  - `TutorialStepsAdmin.cs`: `ADM_01` por audio; `ADM_03..ADM_15` por desbloqueo/aceptación de ticket, IP Tracker, contención (`CurrentStep >= 5`), inicio/secuencia/resolución de Simón Dice 5x5, verificación y Phishing.
  - `TutorialStepsCooperative.cs`: `COOP_01..COOP_07` sin `AllowManualContinue`, avanzando por fin de narración y/o transición real de etapa.
- **`Tests/Mission/MissionTests.cs`:**
  - Actualizados los 2 avances de prueba (`GEN_01`, `GEN_08`) para usar `StepAudioFinished = true` en lugar de `ManualContinuePressed = true`.

## 2. Verificación realizada

- `unity command script recompile` / `recompile_status`: `completed`, `failed: false`, `compilationFailed: false`.
- `unity command console get --since 91 --level error`: `0` errores nuevos (`cursor: 99`).
- `Tests/Mission/Run.ps1`: **114/114 PASS** (con stubs de Engine/Fusion).

## 3. Próximo paso

**TASK_05 — Auditoría funcional del flujo del tutorial** (`Documentation/V6_1_05_TUTORIAL_FLOW.md`).
