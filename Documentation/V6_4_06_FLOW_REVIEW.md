# V6.4 — 06: Auditoría integral del flujo real y matriz de trazabilidad

Fecha: 2026-12-02  
Rama: `feature/opencode-continuation`  
Estado: **COMPLETADO**

## 1. Flujo previo a la simulación (bloqueado para tutorial)
1. **Menú principal / Creación de sala / Selección de roles (`CyberFrontEnd.IsBlocking == true`, `MissionPhase.Waiting`):** `TutorialDirector` permanece oculto y detenido (`ResetAndHideSession()`).
2. **Briefing (`MissionPhase.Tutorial`):** `TutorialDirector` pausa/oculta overlay y marcador 3D; no narra ni muestra controles sobre el briefing.
3. **Inicio de simulación y Spawn (`rm.GameStarted && MissionPhase.Active && IsLocalPlayerControllable`):** Arranca el entrenamiento básico obligatorio (`GEN_01..GEN_09`) o el modo autónomo si el rol ya completó su entrenamiento estricto.

## 2. Matriz de trazabilidad completa

| Rol | Etapa | Interfaz requerida | Acción | Validación | Audio | Target | Siguiente paso | Recuperación ante error |
|---|---|---|---|---|---|---|---|---|
| Ambos | `GEN_01` Bienvenida | HUD libre (Tablet cerrada) | Escuchar bienvenida | `StepAudioFinished` | `GEN_01` | — | `GEN_02` | Cierra tablet si estuviera abierta |
| Ambos | `GEN_02` Movimiento | HUD libre (Tablet cerrada) | Desplazamiento real `WASD` | `MoveAccumulatedSeconds >= 0.75f` | `GEN_02` | `ControlPrompt:MoveWasd` | `GEN_03` | Pide cerrar tablet / recuperar control |
| Ambos | `GEN_03` Cámara | HUD libre (Tablet cerrada) | Rotar cámara con mouse | `LookAccumulatedDegrees >= 25f` | `GEN_03` | `ControlPrompt:LookMouse` | `GEN_04` | Pide cerrar tablet |
| Ambos | `GEN_04` Correr | HUD libre (Tablet cerrada) | `Shift + WASD` real | `SprintAccumulatedSeconds >= 0.45f` | `GEN_04` | `ControlPrompt:SprintShiftWasd` | `GEN_05` | Pide cerrar tablet |
| Ambos | `GEN_05` Interacción | HUD libre (Tablet cerrada) | Pulsar `E` | `InteractedThisStep` | `GEN_05` | `ControlPrompt:InteractE` | `GEN_06` | Pide cerrar tablet |
| Ambos | `GEN_06` Voz | HUD visible (Tablet cerrada) | Mantener `V` (PTT) | `VoiceHeldSeconds >= 0.35f` | `GEN_06` | `HUD_TEAMMATE_VOICE` | `GEN_07` | Pide cerrar tablet antes de resaltar |
| Ambos | `GEN_07` Abrir Tablet | Tablet abierta | Pulsar `TAB` (y `F1` cursor) | `TabletVisible` | `GEN_07` | `ControlPrompt:TabletTab` | `GEN_08` | Espera apertura real |
| Ambos | `GEN_08` Objetivos HUD | **Tablet cerrada**, HUD visible | Cerrar tablet → observar HUD | `StepAudioFinished && HasVisualContext` | `GEN_08` | `HUD_OBJECTIVE` | `GEN_09` | Muestra prompt `TAB` para cerrar tablet antes de narrar |
| Ambos | `GEN_09` Conexión HUD | **Tablet cerrada**, HUD visible | Observar panel de red | `StepAudioFinished && HasVisualContext` | `GEN_09` | `HUD_CONNECTION` | `PEN_01` / `ADM_01` | Muestra prompt `TAB` si reabrió tablet |
| Pentester | `PEN_01` Rol | Tablet cerrada | Escuchar rol | `StepAudioFinished` | `PEN_01` | — | `PEN_02` | Pide cerrar tablet |
| Pentester | `PEN_02` Server01 | Escena 3D (Tablet cerrada) | Acercarse a `Server01` | `IsNearStation` | `PEN_02` | `WORLD_SERVER_01` | `PEN_03` | Marcador 3D pulsante en `Server01` |
| Pentester | `PEN_03` Pestañas | Tablet abierta + cursor | Cambiar de pestaña | `TabletVisible && TabletPageChangedThisStep` | `PEN_03` | `TABLET_TAB_1` | `COOP_01` | Pide `TAB` / `F1` si falta |
| Ambos | `COOP_01` Equipo | Activo | Escuchar coordinación | `StepAudioFinished` | `COOP_01` | — | `PEN_04_INPUT` / `COOP_02` | Pausa limpia si `Escape` |
| Pentester | `PEN_04_INPUT` ID | Tablet `page=0` + cursor | Escribir `SRV-01` | `ServerIdMatch` | `PEN_04` | `TABLET_IDENTIFIER_INPUT` | `PEN_04` | `ErrorHint` rojo si texto != `SRV-01` |
| Pentester | `PEN_04` Conectar | Tablet `page=0` + cerca + cursor | Pulsar `Conectar al servidor` | `ServerIdentified` (red) | `PEN_04` | `TABLET_PRIMARY_ACTION` | `PEN_05` | Revierte a `PEN_04_INPUT` si borra ID |
| Pentester | `PEN_05` Brute Init | Tablet `page=0` + cursor | Pulsar `INICIAR` | `BruteRunning \|\| BruteForceSolved` | `PEN_05` | `BRUTE_STOP_BTN` | `PEN_06` | Pide `TAB` / pestaña `0` si salió |
| Pentester | `PEN_06..08` Brute Info | Tablet `page=0` (Brute activo) | Observar franja/letra/tecla | `StepAudioFinished` (timer protegido) | `PEN_06..08` | `BRUTE_CENTER_BAND` / `COL` / `BTN` | `PEN_09` | Tope de retención `45s` |
| Pentester | `PEN_09` Primer acierto | Tablet `page=0` (Brute activo) | Acertar 1.ª columna | `BruteForceFirstHit \|\| BruteForceSolved` | `PEN_09` | `BRUTE_STOP_BTN` | `PEN_10` | Mantiene paso hasta acierto real |
| Pentester | `PEN_10` Completar | Tablet `page=0` (Brute activo) | Completar 5 columnas | `BruteForceSolved` (red) | `PEN_10` | — | **Modo Autónomo** | Reintento normal del minijuego |
| Admin | `ADM_01` Rol | Tablet cerrada | Escuchar rol | `StepAudioFinished` | `ADM_01` | — | `ADM_02` | Pide cerrar tablet |
| Admin | `ADM_02` Consola | Escena 3D (Tablet cerrada) | Acercarse a `ConsolaAdmin` | `IsNearStation` | `ADM_02` | `WORLD_CONSOLE_ADMIN` | `COOP_01` | Marcador 3D en `ConsolaAdmin` |
| Admin | `COOP_02` Espera | Libre (no bloqueante) | Comunicarse mientras llega ticket | `StepAudioFinished` | `COOP_02` | `HUD_TEAMMATE_VOICE` | `ADM_03_CODE` | Espera no bloqueante hasta `TicketState == Submitted` |
| Admin | `ADM_03_CODE` Ticket | Tablet `page=1` + cursor | Escribir `TK-*` exacto | `AdminTicketCodeMatch` | `ADM_03` | `TABLET_IDENTIFIER_INPUT` | `ADM_03` | `ErrorHint` rojo si código != `TK-*` |
| Admin | `ADM_03` Desbloquear | Tablet `page=1` + cerca + cursor | Pulsar `Abrir reporte completo` | `TicketUnlocked` (red) | `ADM_03` | `TABLET_PRIMARY_ACTION` | `ADM_04_READ` | Revierte a `ADM_03_CODE` si borra código |
| Admin | `ADM_04_READ` / `ADM_04` | Tablet `page=1` + cerca | Leer y aceptar/devolver reporte | `CurrentStep >= 4 \|\| TicketState == Accepted` | `ADM_04` | `ADMIN_REPORT_CARDS` / `PRIMARY` | `ADM_05` | Permite devolver ticket si es erróneo |
| Admin | `ADM_05..08` IP Info | Tablet `page=0` (IP Gate) | Observar IP/matriz/selector | `StepAudioFinished` (timer protegido) | `ADM_05..08` | `IP_TRACKER_*` | `ADM_09` | Tope de retención `45s` |
| Admin | `ADM_09` IP Tracker | Tablet `page=0` (IP Gate) | Capturar IP objetivo en matriz | `IpTrackerSolved` (red) | `ADM_09` | `IP_TRACKER_PRIMARY_BTN` | **Modo Autónomo** | Reintento normal del minijuego |
| Ambos | **Autónomo** (SQL Diag, Tickets, Contención, Simón Dice, Verificación, Phishing, Evaluación) | Según etapa | Juego libre + `AYUDA CONTEXTUAL` no invasiva | Reglas reales de `CooperativeIncident` | — (opcional / silencioso) | Según tip (`NonInvasive = true`) | Siguiente incidente / Resumen final | Botón `Omitir` siempre activo; pestaña `TUTORIAL` disponible |
