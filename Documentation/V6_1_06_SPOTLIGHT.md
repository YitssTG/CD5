# V6.1 — TASK_06: Spotlight preciso y liberación segura de temporizadores

Fecha: 2026-12-01  
Rama: `feature/opencode-continuation`  
Estado: **COMPLETADA**

## 1. Cambios realizados

- **`Assets/Scripts/Tutorial/TutorialSpotlightOverlay.cs`:**
  - `activeTargetId` y `activeIsWorldTarget` se almacenan para re-resolver el elemento dinámicamente en `UpdateLayout()` si el `RectTransform` o `Transform` aún no existía o estaba inactivo al iniciar el paso (p. ej. al abrir la tablet).
  - Limpieza explícita de `activeTargetId`, `activeUiTarget` y `activeWorldTarget` en `Hide()` y `ShowStep()` para evitar resaltados obsoletos.
  - `TryGetUiTargetRect()` usa `targetCanvas.worldCamera ?? Camera.main` cuando el canvas objetivo es `WorldSpace` o `ScreenSpaceCamera`, adaptándose a la tablet 3D y al HUD `ScreenSpaceOverlay`.
  - Los 4 scrims rodean el `hole` con `pad = 10f`, bloqueando solo fuera del objetivo cuando `BlockIrrelevantActions` está activo y permitiendo pulsar el botón resaltado.
  - Recuperación automática al cerrar y abrir la tablet o el menú de pausa (`SetPaused`).
- **`Assets/Scripts/Roles/CooperativeIncident.BruteForce.cs` y `CooperativeIncidentIpTracker.cs`:**
  - La autoridad de red (`StateAuthority`) limita las pausas de entrenamiento (`bruteTutorialHoldUntil`, `ipTutorialHoldUntil`) a un máximo de `45s` por activación y las libera automáticamente en `TickBruteForce()` / `TickIpTracker()` para evitar congelamientos indefinidos.

## 2. Verificación realizada

- `unity command script recompile` / `recompile_status`: `completed`, `failed: false`, `compilationFailed: false`.
- `unity command console get --since 99 --level error`: `0` errores nuevos (`cursor: 107`).

## 3. Próximo paso

**TASK_07 — Validación integral y QA** (`Documentation/V6_1_07_QA.md`).
