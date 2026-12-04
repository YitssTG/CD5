# V7.5 — Autoridad y red de Circuit Repair

- **Estado replicado**: `CircuitState`, `CircuitSerial`, `CircuitSeed`, `CircuitChecks`, `CircuitFeedbackSerial`, `CircuitLastPowered`, `CircuitLastDests`, `CircuitLastOpenEnds`, `CircuitValidatedIncident` (compacto, verificado con `ValidateMissionNetworkBudget()` dentro de `32768` bytes).
- **Sin RPC por clic o frame**: el cliente rota localmente e interpola la animación; únicamente envía `RPC_CircuitStart`, `RPC_CircuitCheck` (25 rotaciones empaquetadas en 2 `int`s = 50 bits) y `RPC_CircuitRestart`.
- **Validaciones en `StateAuthority`**:
  - Rol exclusivo `RoleType.Admin`, jugador activo `Administrator`, `MissionPhase.Active`, `IsPhishing`, `TeamReady`, proximidad a `ConsolaAdmin` y `RoutingValidated == true`.
  - Rechazo de `incident != IncidentNumber`, `serial != CircuitSerial`, secuencias duplicadas/fuera de rango, e inicios duplicados.
  - La autoridad reconstruye el tablero desde `CircuitSeed`, desempaqueta las 25 rotaciones y ejecuta `CircuitRepairRules.Evaluate` (BFS) antes de acreditar `CircuitValidatedIncident` y otorgar puntos.
  - Ningún RPC de Circuit Repair modifica `Revision` global, preservando las acciones simultáneas del Pentester.
  - Desconexión (`AbortCircuitRepair`), `ResetSession` y `RPC_Replay` limpian el estado sin acreditar victorias parciales.
- **Dependencia temporal de IP Tracker en Phishing**: se conserva en V7.5 para no romper el flujo actual de contención ni el tutorial estricto antes de V7.6, donde se migrará de forma controlada a la barrera unificada `Routing + Circuit Repair + Reporte aceptado`.
