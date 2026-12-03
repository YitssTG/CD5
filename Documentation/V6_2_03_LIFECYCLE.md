# V6.2 — 03: Auditoría de ciclo de vida, pausa e independencia de roles

Fecha: 2026-12-01  
Rama: `feature/opencode-continuation`  
Estado: **COMPLETADO**

## 1. Ciclo de vida entre pantallas, pausa e incidentes

- **Selección de roles (`MissionPhase.Waiting`):** `TutorialDirector` permanece inactivo (`engine.IsRunning == false`, `overlay` y `worldMarker` ocultos, sin audio).
- **Briefing 001 / 002 (`MissionPhase.Tutorial`):** `CyberFrontEnd.IsBlocking == true`. Si el tutorial aún no ha comenzado, no inicia; si ya estaba en curso al pasar de SQL Injection a Phishing (pasando por `Complete` y `Briefing 002`), se pausa limpiamente (`overlay.SetPaused(true)`, `worldMarker.Hide()`, `SetBruteHold(false)`, `SetIpHold(false)`) sin reiniciar la cola ni repetir pasos completados, y se reanuda al volver a `MissionPhase.Active`.
- **Pausa con `Escape` (`HeatSessionUI.IsPaused`):**
  - `TutorialInputTracker` congela `StepElapsedSeconds` cuando `ctx.IsPaused == true`.
  - `TutorialDirector` detiene `engine.Tick()` mientras está en pausa.
  - `TutorialSpotlightOverlay.SetPaused(true/false)` oculta el canvas del tutorial y pausa/reanuda `TutorialVoicePlayer` (`AudioSource.Pause()` / `UnPause()`) sin reiniciar el paso ni el audio.
- **Independencia de roles:**
  - `TutorialPersistence` guarda claves independientes por rol (`Tutorial_Completed_Pentester` y `Tutorial_Completed_Admin`).
  - Cada cliente ejecuta su propia cola filtrada (`TutorialDirector.StartQueueForRole(activeRole)`) sin afectar al compañero.
  - Si los jugadores intercambian roles al reiniciar (`RequestReplay(true)`), `localRole != activeRole` detecta el nuevo rol al iniciar `MissionPhase.Active` y carga la cola correspondiente si ese rol aún no completó su tutorial.
- **Desconexión / regreso al menú:** `ResetAndHideSession()` detiene el motor y limpia estado local al salir de sala o pasar a `MissionPhase.Interrupted`.
