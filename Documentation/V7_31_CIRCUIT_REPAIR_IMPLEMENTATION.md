# V7.5 — Implementación de Circuit Repair

Fecha: 2026-12-04. Rama: `feature/opencode-continuation`. Alcance: V7.5 Circuit Repair (octavo minijuego, cuarto exclusivo del Administrador); no se inició V7.6.

## Entrega

- `Assets/Scripts/Incidents/CircuitRepairRules.cs`: generación determinista de árbol de expansión 5×5 por semilla (`BuildBoard`), 1 fuente (`F`) + 3 destinos (`D`) en hojas, desorden inicial garantizando tablero no resuelto, rotación horaria de 90° (`RotateMask`), evaluación BFS de propagación y extremos abiertos (`Evaluate`), y empaquetado de 25 rotaciones en dos enteros (`PackRotations`/`UnpackRotations`).
- `Assets/Scripts/Roles/CooperativeIncident.CircuitRepair.cs`: estado `[Networked]` compacto y validación por `StateAuthority` (`RPC_CircuitStart`, `RPC_CircuitCheck`, `RPC_CircuitRestart`) con secuencia anti-duplicados, habilitado tras validar Network Routing (`CircuitAvailable`) y sin incrementar `Revision` global.
- `Assets/Scripts/Incidents/UI/CircuitRepairView.cs`: tablero 5×5 integrado dentro del `panel` de `RoleTerminalUI`, piezas con segmentos N/E/S/O y giro animado de 90°, iluminación cian/verde al recibir señal desde la fuente, badges `F`/`D`, botones `INICIAR`, `COMPROBAR CIRCUITO` y `REINICIAR TABLERO`, y eventos `OnSfxCue`.
- `CooperativeIncident.cs`, `RoleTerminalUI.cs` y `RoleTerminalUI.Design.cs`: enganche de `ResetCircuitRepair()`/`AbortCircuitRepair()`, suscripción a `CircuitRepairView.OnSfxCue`, flujo secuencial Admin en Phishing (`Network Routing` -> `Circuit Repair` -> `IP Tracker` temporal hasta V7.6), HUD y dashboard.
- `Tests/Mission/Run.ps1` y `Tests/Mission/MissionTests.cs`: 44 nuevas pruebas automatizadas (`284/284` totales con stubs).

Respaldo previo: `Documentation/Backups/V7_5_CircuitRepair_20261204_022832/`. Los tres scripts nuevos tienen `.meta` generados por Unity. No se tocaron los 44 MP3 del tutorial, paquetes, escenas, prefabs ni V7.6.

## Audio y sonidos adicionales sugeridos

`CircuitRepairView` dispara eventos `OnSfxCue` (`select`, `connect`, `disconnect`, `dest`, `reset`, `error`, `win`) conectados a `RoleTerminalUI.PlayMinigameSfx` bajo el grupo `SFX`. Para pulido sonoro futuro, el usuario puede producir clips dedicados para:
1. Giro mecánico de nodo/pieza (90°).
2. Energización de tramo eléctrico (`connect`).
3. Desconexión / pérdida de flujo (`disconnect`).
4. Activación de nodo destino (`dest`).
5. Reinicio de tablero (`reset`) y restauración completa de circuito (`win`).
