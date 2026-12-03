# TUTORIAL 07 — Networking, persistencia y sincronización cooperativa (FASE 07)

Fecha: 2026-12-01  
Rama: `feature/opencode-continuation`  
Estado de la fase: **COMPLETADA**

## 1. Archivos creados y modificados

- [TutorialStepsCooperative.cs](file:///D:/UNITY/TesisCybersecurity/CB5/Assets/Scripts/Tutorial/TutorialStepsCooperative.cs) (nuevo): define los 7 pasos cooperativos (`COOP_01` a `COOP_07`: coordinación de equipo, comunicación `V`/`F2`, flujo de ticket `TK-*`, contención dependiente de IP Tracker, recuperación Simón Dice 5x5, verificación independiente y transición a Phishing).
- [TutorialDirector.cs](file:///D:/UNITY/TesisCybersecurity/CB5/Assets/Scripts/Tutorial/TutorialDirector.cs) (nuevo): orquestador de escena que conecta `TutorialEngine`, `TutorialSpotlightOverlay`, `TutorialWorldMarker`, `TutorialInputTracker`, `TutorialGate`, `TutorialPersistence` (`PlayerPrefs` por rol), `RoleManager` y `CooperativeIncident`:
  - Inicia automáticamente el tutorial si el rol local no lo ha completado o al entrar en `MissionPhase.Tutorial`.
  - Habilita `Omitir` únicamente cuando `TutorialPersistence.IsRoleCompleted(activeRole)` es verdadero.
  - Sincroniza `ConfirmTutorial(skipped)` (`RPC_Tutorial` → `PentesterReady` / `AdminReady`) sin modificar el presupuesto de red ni la autoridad de Photon Fusion Shared.
  - Mantiene la congelación segura de temporizadores (`SetBruteTutorialHold` / `SetIpTutorialHold`) solo durante los pasos marcados con `FreezeMinigameTimer`.
- [RoleTerminalUI.cs](file:///D:/UNITY/TesisCybersecurity/CB5/Assets/Scripts/Roles/RoleTerminalUI.cs): inicializa `TutorialDirector.EnsureExists()` al construir la tablet y añade el botón `Repetir tutorial guiado` en la pestaña `TUTORIAL`.
- [Run.ps1](file:///D:/UNITY/TesisCybersecurity/CB5/Tests/Mission/Run.ps1) y [MissionTests.cs](file:///D:/UNITY/TesisCybersecurity/CB5/Tests/Mission/MissionTests.cs): añadidas 3 pruebas (`TutorialStepsCooperativeSelfTests`, verificando 7 pasos cooperativos y 44 `VoiceClipId` únicos = 9 + 13 + 15 + 7).

## 2. Pruebas ejecutadas y resultados reales

- `Tests/Mission/Run.ps1`: **114/114 PASS**. Usa stubs de Fusion/Unity.
- `unity command script recompile_status`: `completed`, `failed: false`, `compilationFailed: false`.
- `CyberDefenseValidation.Validate()` y `CyberDefenseValidation.ValidateMissionNetworkBudget()`: `true`.

## 3. Próximo paso exacto

- **FASE 08 — Pruebas y pulido (`TUTORIAL_08_QA_REPORT.md`):** ejecutar verificación integral en Editor (compilación, consola, `CyberDefenseValidation`, `Tests/Mission/Run.ps1`, validación de los 44 clips del catálogo y Play Mode en escena) y cerrar la documentación final de V6.
