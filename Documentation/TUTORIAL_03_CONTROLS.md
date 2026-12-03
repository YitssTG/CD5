# TUTORIAL 03 — Controles básicos y navegación (FASE 03)

Fecha: 2026-12-01  
Rama: `feature/opencode-continuation`  
Estado de la fase: **COMPLETADA**

## 1. Archivos creados y modificados

- [TutorialStepsGeneral.cs](file:///D:/UNITY/TesisCybersecurity/CB5/Assets/Scripts/Tutorial/TutorialStepsGeneral.cs) (nuevo): define los 9 pasos generales (`GEN_01` a `GEN_09`):
  1. `GEN_01`: Bienvenida al Centro de Datos (`AllowManualContinue`).
  2. `GEN_02`: Movimiento básico `W, A, S, D` (`MoveAccumulatedSeconds >= 0.75s`).
  3. `GEN_03`: Control de cámara con mouse (`LookAccumulatedDegrees >= 25°`).
  4. `GEN_04`: Correr con `Shift izquierdo` + `W, A, S, D` (`SprintAccumulatedSeconds >= 0.45s`).
  5. `GEN_05`: Interacción con estaciones `E` (`InteractedThisStep`).
  6. `GEN_06`: Comunicación por voz `V` Push-to-Talk (`VoiceHeldSeconds >= 0.35s`, resalta `HUD_TEAMMATE_VOICE`).
  7. `GEN_07`: Uso de la Tablet `TAB` / `F1` (`TabletToggledThisStep || TabletVisible`).
  8. `GEN_08`: Panel de objetivos (resalta `HUD_OBJECTIVE`, `AllowManualContinue`).
  9. `GEN_09`: Estabilidad y conexión (resalta `HUD_CONNECTION`, `AllowManualContinue`).
- [TutorialInputTracker.cs](file:///D:/UNITY/TesisCybersecurity/CB5/Assets/Scripts/Tutorial/TutorialInputTracker.cs) (nuevo): muestrea controles reales desde `StarterAssetsInputs`, `InputSystem` (`Keyboard.current`), `Camera.main` y `RoleTerminalUI` hacia `TutorialContext`.
- [MissionHudView.cs](file:///D:/UNITY/TesisCybersecurity/CB5/Assets/Scripts/Incidents/UI/MissionHudView.cs): registra `HUD_OBJECTIVE`, `HUD_CONNECTION` y `HUD_TEAMMATE_VOICE` en `TutorialTargetRegistry`.
- [MissionWorldPresentation.cs](file:///D:/UNITY/TesisCybersecurity/CB5/Assets/Scripts/Incidents/UI/MissionWorldPresentation.cs): registra `WORLD_SERVER_01` (`ServidorRed`) y `WORLD_CONSOLE_ADMIN` (`ConsolaControl`) en `TutorialTargetRegistry`.
- [Run.ps1](file:///D:/UNITY/TesisCybersecurity/CB5/Tests/Mission/Run.ps1) y [MissionTests.cs](file:///D:/UNITY/TesisCybersecurity/CB5/Tests/Mission/MissionTests.cs): añadidas 10 pruebas (`TutorialStepsGeneralSelfTests`, **103/103 PASS**).

## 2. Decisiones técnicas

- Todas las teclas mostradas coinciden con los bindings reales de `StarterAssets.inputactions` (`WASD`, mouse, `Left Shift`, `V`, `E`), `RoleTerminalUI` (`TAB`, `F1`) y `HeatSessionUI` (`ESC`).
- Ningún paso de acción avanza por tiempo transcurrido; todos exigen entrada/desplazamiento real o confirmación explícita en pasos informativos (`GEN_01`, `GEN_08`, `GEN_09`).

## 3. Pruebas ejecutadas y resultados reales

- `Tests/Mission/Run.ps1`: **103/103 PASS** (incluyendo `TutorialStepsGeneralSelfTests`).
- `unity command script recompile` / `recompile_status`: `completed`, `failed: false`, `compilationFailed: false`.
- `unity command console get -- --since 1027 --level error`: `0` errores nuevos (`consoleErrors: 0`).

## 4. Errores conocidos y limitaciones

- Los audios `GEN_01..GEN_09` quedan referenciados por `VoiceClipId`; la reproducción de MP3 y subtítulos se conecta en FASE 06, y el orquestador en escena en FASE 07.

## 5. Próximo paso exacto

- **FASE 04 — Entrenamiento Pentester (`TUTORIAL_04_PENTESTER.md`):** implementar los pasos `PEN_01` a `PEN_13`, registrar targets de la tablet y de `BruteForceView`/`SqlDiagnosisView`/`PhishingInspectionView`, y proteger el temporizador de `BruteForce` durante la explicación inicial.
