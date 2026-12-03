# TUTORIAL 01 — Inspección y motor de tutorial (FASE 01)

Fecha: 2026-12-01  
Rama: `feature/opencode-continuation`  
Estado de la fase: **COMPLETADA**

## 1. Hallazgos de inspección

- **Flujo de tutorial y preparación existente:** `CooperativeIncident.cs` ya gestiona `MissionPhase.Tutorial`, `PentesterReady`, `AdminReady` y `RPC_Tutorial(incident, skipped)` para pasar a `MissionPhase.Active` cuando ambos roles confirman. `CyberFrontEnd.Briefing.cs` (página 5) muestra el briefing previo y el botón `INICIAR SIMULACIÓN`.
- **Controles reales verificados (`StarterAssets.inputactions`, `StarterAssetsInputs.cs`, `RoleTerminalUI.cs`, `HeatSessionUI.cs`):**
  - Movimiento: `WASD` / Flechas (`Move`)
  - Cámara: Mouse (`Look` / `<Pointer>/delta`)
  - Correr: `Left Shift` (`Sprint`)
  - Saltar: `Space` (`Jump`)
  - Voz Push-to-Talk: `V` (`PushToTalk` en `VoiceManager.cs`)
  - Interacción con estación/servidor: `E` (`Interact` / `MissionWorldPresentation.TryTarget`)
  - Tablet: `TAB` (abrir/cerrar), `F1` (foco/puntero en tablet)
  - Chat / Equipo / Pausa: `F2` (Chat), `F3` (Equipo), `ESC` (Menú de pausa / cerrar vistas)
- **Audios del instructor verificados (`Assets/Sfx/TutorialVoice/`):** 44 archivos `.mp3` presentes y sin duplicados (`GEN_01`..`GEN_09`, `PEN_01`..`PEN_13`, `ADM_01`..`ADM_15`, `COOP_01`..`COOP_07`).

## 2. Archivos creados y modificados

- [TutorialModels.cs](file:///D:/UNITY/TesisCybersecurity/CB5/Assets/Scripts/Tutorial/TutorialModels.cs) (nuevo): `TutorialRoleScope`, `TutorialPhase`, `TutorialStepDefinition` (ID único, rol, título, instrucción, `VoiceClipId`, `TargetId`, `IsWorldTarget`, `BlockIrrelevantActions`, `AllowedActionTag`, `AllowManualContinue`, `FreezeMinigameTimer`, `NextStepId`, `StartCondition`, `CompletionCondition`).
- [TutorialContext.cs](file:///D:/UNITY/TesisCybersecurity/CB5/Assets/Scripts/Tutorial/TutorialContext.cs) (nuevo): snapshot de estado en tiempo real y acumuladores por paso (`MoveAccumulatedSeconds`, `LookAccumulatedDegrees`, `SprintAccumulatedSeconds`, `VoiceHeldSeconds`, `InteractedThisStep`, `TabletToggledThisStep`, `ManualContinuePressed`).
- [TutorialPersistence.cs](file:///D:/UNITY/TesisCybersecurity/CB5/Assets/Scripts/Tutorial/TutorialPersistence.cs) (nuevo): persistencia por rol en `PlayerPrefs` (`Tutorial_Completed_Pentester`, `Tutorial_Completed_Admin`) marcada solo al completar el tutorial.
- [TutorialEngine.cs](file:///D:/UNITY/TesisCybersecurity/CB5/Assets/Scripts/Tutorial/TutorialEngine.cs) (nuevo): cola modular de instrucciones con filtrado por rol, deduplicación por `Id`, espera segura ante `StartCondition` no cumplida, avance exclusivo por condiciones reales (`CompletionCondition`), repetición (`RepeatCurrentInstruction`) y consulta de bloqueo selectivo (`IsActionAllowed`, permitiendo siempre `escape`/`pause`/`settings`).
- [Run.ps1](file:///D:/UNITY/TesisCybersecurity/CB5/Tests/Mission/Run.ps1) y [MissionTests.cs](file:///D:/UNITY/TesisCybersecurity/CB5/Tests/Mission/MissionTests.cs): añadidas 7 pruebas unitarias (`TutorialEngineSelfTests`).

## 3. Decisiones técnicas

- El motor `TutorialEngine` es C# puro (sin dependencia de `MonoBehaviour`) para permitir pruebas deterministas en `.NET` y reutilización limpia desde un controlador de escena en Unity.
- El progreso local del tutorial no consume ancho de banda ni modifica `RoleSystem` / `CooperativeIncident` en FASE 01; la sincronización `PentesterReady` / `AdminReady` se conectará en FASE 07.
- Se mantiene `RoleType.SinAsignar` coherente con `RoleType.cs`.

## 4. Pruebas ejecutadas y resultados reales

- `Tests/Mission/Run.ps1`: **93/93 PASS** (86 existentes + 7 nuevas de `TutorialEngineSelfTests`: filtrado por rol, deduplicación, bloqueo selectivo permitiendo `escape`, no avance por ticks sin acción real, `RepeatCurrentInstruction`, espera de `StartCondition`, finalización real). Usa stubs de Fusion/Unity.
- `unity command script recompile` / `recompile_status`: `completed`, `failed: false`, `compilationFailed: false`.
- `unity command console get -- --since 998 --level error`: `0` errores nuevos.

## 5. Errores conocidos y limitaciones

- En FASE 01 solo se construyó el motor central y la persistencia; aún no tiene UI visual (spotlight), pasos poblados ni reproducción de los 44 MP3 (se implementan en FASE 02 a FASE 07).

## 6. Próximo paso exacto

- **FASE 02 — Spotlight, resaltado y bloqueo selectivo (`TUTORIAL_02_HIGHLIGHT.md`):** crear el sistema visual de spotlight adaptativo a `RectTransform` y marcadores 3D, tarjeta de instrucción compacta con botón de repetir, y compuerta de bloqueo selectivo manteniendo `ESC` y controles esenciales activos.
