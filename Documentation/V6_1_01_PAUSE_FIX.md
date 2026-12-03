# V6.1 — TASK_01: Corrección del reinicio al presionar Escape

Fecha: 2026-12-01  
Rama: `feature/opencode-continuation`  
Estado: **COMPLETADA**

## 1. Causa raíz identificada

1. **Reinicio de audio y paso al abrir/cerrar pausa (`Escape`):**
   - En `TutorialDirector.SyncOverlayAndWorldMarker()`, cuando `engine.Context.IsPaused` era `true`, se ejecutaba `overlay.Hide()`, `lastShownStepId = null` y `wasWaiting = true`.
   - `TutorialSpotlightOverlay.Hide()` detenía el `AudioSource` (`voicePlayer.Stop()`) y desactivaba el `GameObject` (`gameObject.SetActive(false)`), perdiendo la posición de reproducción (`source.time`).
   - Al cerrar el menú de pausa (`IsPaused == false`), `SyncOverlayAndWorldMarker()` detectaba `wasWaiting == true` y volvía a llamar `overlay.ShowStep(...)`, reproduciendo el clip de voz desde `0.0s` (incluido `GEN_01` si el jugador aún estaba en la bienvenida).
2. **Reinicio de cola al cambiar `IncidentNumber`:**
   - `TutorialDirector.Update()` reiniciaba la cola completa (`StartQueueForRole`) cada vez que `mission.IncidentNumber != lastIncidentNumber`, lo cual podía reiniciar el tutorial desde `GEN_01` al avanzar de incidente (SQL Injection → Phishing).
3. **`Time.timeScale` en multijugador:**
   - `HeatSessionUI.OnPauseOpened()` no restauraba `Time.timeScale = 1f` si `PauseMenuManager` intentaba pausar el tiempo global.

## 2. Archivos modificados

- `Assets/Scripts/Tutorial/TutorialVoicePlayer.cs`
  - Agregados `IsPaused`, `CurrentClipId`, `Pause()` (`AudioSource.Pause()`) y `Resume()` (`AudioSource.UnPause()`), conservando `source.time`.
- `Assets/Scripts/Tutorial/TutorialSpotlightOverlay.cs`
  - Agregado `SetPaused(bool paused)` que deshabilita `canvas.enabled` y `raycaster.enabled` sin desactivar el `GameObject` del `AudioSource`, pausando y reanudando `TutorialVoicePlayer`.
  - `Hide()` oculta `canvas`/`raycaster` y detiene audio sin destruir ni duplicar componentes (`GetComponent<TutorialVoicePlayer>() ?? AddComponent<TutorialVoicePlayer>()`).
  - `LateUpdate()` ignora actualizaciones mientras `isPaused` es `true`.
- `Assets/Scripts/Tutorial/TutorialDirector.cs`
  - `Update()` omite `engine.Tick()` mientras `engine.Context.IsPaused` es `true`, conservando el paso actual y los acumuladores de `TutorialContext`.
  - `SyncOverlayAndWorldMarker()` usa `overlay.SetPaused(true/false)` en pausa sin borrar `lastShownStepId` ni reiniciar la narración.
  - La cola solo se inicia al asignar un rol nuevo (si no está completado) o en una nueva sesión `MissionPhase.Tutorial` cuando no hay cola activa, evitando reinicios al cambiar de incidente o abrir/cerrar interfaces.
- `Assets/ThesisUI/Scripts/HeatSessionUI.cs`
  - `OnPauseOpened()` asegura `Time.timeScale = 1f` para no pausar globalmente la sesión multijugador.

## 3. Verificación realizada

- `unity command script recompile` / `recompile_status`: `completed`, `failed: false`, `compilationFailed: false`.
- `unity command console get --since 67 --level error`: `0` errores nuevos (`cursor: 75`).
- `Tests/Mission/Run.ps1`: **114/114 PASS** (con stubs de Engine/Fusion; ejecutado antes del último ajuste menor de `Time.timeScale = 1f` en `HeatSessionUI.cs`, compilación verificada después).

## 4. Próximo paso

**TASK_02 — Eliminar los subtítulos** (`Documentation/V6_1_02_SUBTITLES.md`).
