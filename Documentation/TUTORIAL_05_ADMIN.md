# TUTORIAL 05 — Entrenamiento Administrador (FASE 05)

Fecha: 2026-12-01  
Rama: `feature/opencode-continuation`  
Estado de la fase: **COMPLETADA**

## 1. Archivos creados y modificados

- [TutorialStepsAdmin.cs](file:///D:/UNITY/TesisCybersecurity/CB5/Assets/Scripts/Tutorial/TutorialStepsAdmin.cs) (nuevo): define los 15 pasos del rol Administrador (`ADM_01` a `ADM_15`):
  1. `ADM_01`: Bienvenida al rol Administrador (`AllowManualContinue`).
  2. `ADM_02`: Ubicación de la estación `ConsolaAdmin` (`WORLD_CONSOLE_ADMIN`, `IsNearStation`).
  3. `ADM_03`: Recepción de reportes/tickets del Pentester (`TABLET_PRIMARY_ACTION`, `AllowManualContinue`).
  4. `ADM_04`: Revisión del ticket `TK-*` (`TABLET_PRIMARY_ACTION`, `AllowManualContinue`).
  5. `ADM_05`: IP Tracker — Acceso protegido (`IP_TRACKER_PRIMARY_BTN`, `FreezeMinigameTimer = true`, `AllowManualContinue`).
  6. `ADM_06`: IP Tracker — Dirección IP objetivo (`IP_TRACKER_TARGET`, `FreezeMinigameTimer = true`, `AllowManualContinue`).
  7. `ADM_07`: IP Tracker — Matriz deslizante (`IP_TRACKER_MATRIX`, `FreezeMinigameTimer = true`, `AllowManualContinue`).
  8. `ADM_08`: IP Tracker — Selector de captura (`IP_TRACKER_SELECTOR`, `FreezeMinigameTimer = true`, `AllowManualContinue`).
  9. `ADM_09`: IP Tracker — Completar rastreo (`IP_TRACKER_PRIMARY_BTN`, `IpTrackerSolved`).
  10. `ADM_10`: Contención del servicio afectado (`TABLET_PRIMARY_ACTION`, `AllowManualContinue`).
  11. `ADM_11`: Simón Dice 5x5 — Inicio del protocolo (`SIMON_START_BTN`, `AllowManualContinue`).
  12. `ADM_12`: Simón Dice 5x5 — Observar secuencia (`SIMON_GRID`, `AllowManualContinue`).
  13. `ADM_13`: Simón Dice 5x5 — Completar 3 rondas (`SIMON_ROUND_BAR`, `MemorySolved`).
  14. `ADM_14`: Solicitud de verificación independiente al Pentester (`HUD_OBJECTIVE`, `AllowManualContinue`).
  15. `ADM_15`: Contención en Phishing (`TABLET_PRIMARY_ACTION`, `AllowManualContinue`).
- [CooperativeIncidentIpTracker.cs](file:///D:/UNITY/TesisCybersecurity/CB5/Assets/Scripts/Roles/CooperativeIncidentIpTracker.cs): añadido soporte `ipTutorialHold` y `RPC_IpTutorialHold` para congelar el temporizador de IP Tracker durante `ADM_05`..`ADM_08` (solo `RoleType.Admin`, sin campos `[Networked]` adicionales).
- [IpTrackerView.cs](file:///D:/UNITY/TesisCybersecurity/CB5/Assets/Scripts/Incidents/UI/IpTrackerView.cs): registrados targets UI `IP_TRACKER_TARGET`, `IP_TRACKER_MATRIX`, `IP_TRACKER_SELECTOR`, `IP_TRACKER_PRIMARY_BTN`.
- [PhishingMemoryView.cs](file:///D:/UNITY/TesisCybersecurity/CB5/Assets/Scripts/Incidents/UI/PhishingMemoryView.cs): registrados targets UI `SIMON_GRID`, `SIMON_ROUND_BAR`, `SIMON_START_BTN`.
- [Run.ps1](file:///D:/UNITY/TesisCybersecurity/CB5/Tests/Mission/Run.ps1) y [MissionTests.cs](file:///D:/UNITY/TesisCybersecurity/CB5/Tests/Mission/MissionTests.cs): añadidas 4 pruebas (`TutorialStepsAdminSelfTests`).

## 2. Pruebas ejecutadas y resultados reales

- `Tests/Mission/Run.ps1`: **111/111 PASS** (incluyendo `TutorialStepsAdminSelfTests`). Usa stubs de Fusion/Unity.
- Compilación y validación en Unity: en verificación tras el último cambio.

## 3. Próximo paso exacto

- **FASE 06 — Instructor, 44 audios, subtítulos y AudioMixer (`TUTORIAL_06_AUDIO.md`):** añadir grupo `Instructor` al `_Mixer.mixer` e integrarlo con `CyberAudioSettings`, crear catálogo de los 44 MP3 en `Assets/Sfx/TutorialVoice/`, reproductor sin solapamientos con `Repetir`, y panel de subtítulos sincronizado con el texto real del paso.
