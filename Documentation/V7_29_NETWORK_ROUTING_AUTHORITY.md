# V7.4 — Autoridad y red de Network Routing

- **Propiedad de la solución**: `routingSolution` vive exclusivamente en `StateAuthority` (`CooperativeIncident.NetworkRouting.cs`) y **no** es `[Networked]`.
- **Estado replicado mínimo**: `RoutingState`, `RoutingSerial`, `RoutingAttemptsLeft`, `RoutingLockedMask`, `RoutingLockedDests` (solo almacena destinos `0..3` ya confirmados; los no confirmados guardan `7`), `RoutingFeedbackSerial`, `RoutingLastCorrect`, `RoutingValidatedIncident`.
- **Sin RPC por frame**: solo se envían `RPC_RoutingStart`, `RPC_RoutingCheck` (al pulsar Comprobar) y `RPC_RoutingRestart` (al reiniciar tras agotar intentos), todos `RpcSources.All -> RpcTargets.StateAuthority`.
- **Validaciones en `StateAuthority`**:
  - Rol exclusivo `RoleType.Admin` y jugador activo `Administrator`.
  - Fase `MissionPhase.Active`, incidente `IsPhishing`, `TeamReady`, proximidad a `ConsolaAdmin` (`IsNear`).
  - Rechazo de `incident != IncidentNumber`, `serial != RoutingSerial`, secuencias duplicadas o fuera de rango (`sequence <= routingLastSequence`), inicios duplicados, y envíos con destinos repetidos o que alteren pares ya fijados.
  - `Revision` global **no** se incrementa en ningún RPC de Network Routing, evitando invalidar acciones simultáneas del Pentester en Phishing Inspection o Signal Trace.
  - Desconexión (`Interrupt` -> `AbortNetworkRouting`) invalida la serie activa sin acreditar resultado; `ResetSession` y `RPC_Replay` limpian todo el estado.
- **Presupuesto de red**: `CyberDefenseValidation.ValidateMissionNetworkBudget()` ejecutado en el Editor tras compilar V7.4 con resultado `true` (dentro del límite de `32768` bytes).
