# V6.2 — 01: Análisis del flujo real de sesión, interfaces y estados

Fecha: 2026-12-01  
Rama: `feature/opencode-continuation`  
Estado: **COMPLETADO**

## 1. Flujo real desde creación de sala hasta ambos incidentes

1. **Menú principal y salas (`Menu.unity` / `CyberFrontEnd.cs` + `CyberFrontEnd.Rooms.cs`):**
   - `Page 0` (`Bienvenida`) → `Page 1` (`Menú principal`) → `Page 2` (`Perfil`) → `Page 3` (`Salas`).
   - Al crear o unirse a una sala (`FusionConnection.CreateOperation` / `JoinRoom`), Fusion conecta y carga `Game.unity` (con `Environment 1.unity` aditivo).
2. **Selección de roles (`Game.unity`, `Page 4: Roles` / `CyberFrontEnd.Roles.cs`):**
   - `RoleManager` inicia con `GameStarted = false` y `CooperativeIncident` con `Phase = MissionPhase.Waiting`, `IncidentNumber = 0`.
   - `CyberFrontEnd.Update()` mantiene el canvas bloqueante (`CyberFrontEnd.IsBlocking == true`), el cursor libre (`CursorLockMode.None`) y `HeatSessionUI.RefreshGameplayInput()` bloquea `StarterAssetsInputs` (`IsBlocked = true`).
   - Cuando un jugador pulsa un rol (`ADMINISTRADOR` / `PENTESTER`), `RoleManager.LocalRole` cambia **antes** de que haya 2 jugadores o se pulse `CONFIRMAR ROL`.
   - Al tener 2 jugadores en roles distintos y ambos pulsar `CONFIRMAR ROL`, `RoleManager` activa `GameStarted = true` y `CooperativeIncident.ResetSession()` pasa a `Phase = MissionPhase.Tutorial` (`IncidentNumber = 1`, `IsPhishing = false`).
3. **Informe de misión (`Page 5: Briefing` / `CyberFrontEnd.Briefing.cs`):**
   - `CyberFrontEnd.Update()` muestra `Page 5` mientras `Phase == MissionPhase.Tutorial` (`IsBlocking == true`, controles bloqueados).
   - Cada jugador pulsa **`INICIAR SIMULACIÓN`**, que invoca `CooperativeIncident.Instance.ConfirmTutorial(false)` (`RPC_Tutorial`).
   - Solo cuando **ambos** jugadores pulsan `INICIAR SIMULACIÓN` (`PentesterReady && AdminReady`), `CooperativeIncident` cambia a `Phase = MissionPhase.Active`, `Stage = IncidentEngine.StageFor(Steps, 0)`.
4. **Simulación activa (`Phase == MissionPhase.Active`):**
   - `CyberFrontEnd.Update()` desactiva su canvas (`CyberFrontEnd.IsBlocking == false`).
   - `HeatSessionUI.RefreshGameplayInput()` habilita los controles locales (`StarterAssetsInputs.IsBlocked = false`, `CursorLockMode.Locked`) y `GetPlayerCameraAndControls.Spawned()` habilita `ThirdPersonController` tras 1 frame.
   - **Incidente 1 — SQL Injection (`IsPhishing = false`):**
     - `step 0 (scan)` Pentester: identifica `SRV-01` → completa **Brute Force vertical** → avanza a `step 1`.
     - `step 1 (evidence)` Pentester: completa **SQL Diagnosis** → avanza a `step 2`.
     - `step 2 (ticket)` Pentester: envía ticket `TK-*` → `step 3`.
     - `step 3 (review)` Administrador: desbloquea con `TK-*` y acepta → `step 4`.
     - `step 4 (contain)` Administrador: completa **IP Tracker** y ejecuta contención → `step 5`.
     - `step 5 (repair)` Administrador: completa **Simón Dice 5x5** (`MinigameKind.Memory`, sin segundo IP Tracker) → `step 6`.
     - `step 6 (verify)` Pentester: verificación independiente → `Stage = Resolved`, `Phase = MissionPhase.Complete` (`MissionExitReport`).
5. **Transición a Incidente 2 — Phishing (`IsPhishing = true`):**
   - Ambos jugadores votan `RequestPhishing()` (`RPC_NextIncident`) → `IsPhishing = true`, `ResetSession()` → `IncidentNumber = 2`, `Phase = MissionPhase.Tutorial` (`Briefing` del incidente 002, `CyberFrontEnd.IsBlocking = true`).
   - Tras pulsar ambos `INICIAR SIMULACIÓN`, `Phase = MissionPhase.Active`:
     - `step 0 (phish_evidence)` Pentester: inspecciona correo en `PhishingInspectionView`.
     - `step 1 (phish_report)` Pentester: envía reporte (ticket automático).
     - `step 2 (phish_contain)` Administrador: completa **IP Tracker** y contiene.
     - `step 3 (phish_verify)` Pentester: verifica → `Stage = Resolved`, `Phase = MissionPhase.Complete`.

## 2. Causa raíz del fallo crítico

`TutorialDirector.Update()` reaccionaba en cuanto `rm.LocalRole != RoleType.SinAsignar`, sin verificar `rm.GameStarted`, `mission.Phase == MissionPhase.Active`, `!CyberFrontEnd.IsBlocking` ni que el avatar local estuviera listo y controlable (`ThirdPersonController.enabled && !StarterAssetsInputs.IsBlocked`). Además, cuando el tutorial figuraba completado en `PlayerPrefs`, llamaba automáticamente a `ConfirmPreMissionReady(true)` durante `MissionPhase.Tutorial`, saltándose la pulsación explícita de `INICIAR SIMULACIÓN`.
