# V6.2 — 02: Corrección del inicio prematuro del tutorial

Fecha: 2026-12-01  
Rama: `feature/opencode-continuation`  
Estado: **COMPLETADO**

## 1. Cambios implementados

Archivo modificado: `Assets/Scripts/Tutorial/TutorialDirector.cs`

1. **Bloqueo estricto previo a la simulación (`CanStartSimulationTutorial`):**
   - Exige `mission != null && mission.IsOnline && !mission.Finished`.
   - Exige `rm != null && rm.IsOnline && rm.GameStarted`.
   - Exige `localRole == RoleType.Admin || localRole == RoleType.Pentester`.
   - Exige `mission.Phase == MissionPhase.Active` (nunca `Waiting` ni `Tutorial`).
   - Exige `!CyberFrontEnd.IsBlocking && !HeatSessionUI.IsPaused`.
   - Exige `IsLocalPlayerControllable()`: avatar local instanciado con `ThirdPersonController.enabled == true` y `StarterAssetsInputs.IsBlocked == false`.
2. **Eliminación de auto-confirmación en Briefing:**
   - Se eliminó la llamada automática a `ConfirmPreMissionReady(true)` cuando `mission.Phase == MissionPhase.Tutorial`, garantizando que ambos jugadores deban pulsar manualmente `INICIAR SIMULACIÓN` en `CyberFrontEnd.Briefing`.
3. **Ocultamiento garantizado sobre menús y transiciones:**
   - Durante `MissionPhase.Waiting`, `MissionPhase.Interrupted` o desconexión (`!rm.GameStarted`), `ResetAndHideSession()` detiene el motor, limpia `activeRole`, libera bloqueos de temporizadores y oculta `overlay` y `worldMarker`.
   - Durante `MissionPhase.Tutorial` (Briefing 001 o Briefing 002), `MissionPhase.Complete` (`MissionExitReport`) o `CyberFrontEnd.IsBlocking`, no inicia la cola ni muestra controles/audio sobre la interfaz.
   - `ReplayForCurrentRole()` también exige `mission.Phase == MissionPhase.Active && !CyberFrontEnd.IsBlocking`.
