# V7.5.3 — 04. Network Routing: Progresión de Cinco Fases

## Alcance
Corrección de la progresión obligatoria de cinco fases con dos destinos distractores por fase en `NetworkRoutingRules.cs`, `CooperativeIncident.NetworkRouting.cs`, `NetworkRoutingView.cs` y `Tests/Mission/MissionTests.cs`.

## Progresión implementada
- **Fase 1**: 3 orígenes y 5 destinos (2 distractores).
- **Fase 2**: 4 orígenes y 6 destinos (2 distractores).
- **Fase 3**: 5 orígenes y 7 destinos (2 distractores).
- **Fase 4**: 6 orígenes y 8 destinos (2 distractores).
- **Fase 5**: 7 orígenes y 9 destinos (2 distractores).

## Cambios técnicos
- **`Assets/Scripts/Incidents/NetworkRoutingRules.cs`**:
  - `MaxSourceCount = 7`, `SourcesByPhase = { 3, 4, 5, 6, 7 }`, `DestinationsByPhase = { 5, 6, 7, 8, 9 }`.
  - 7 etiquetas de origen (`GW-CORREO`, `AUTH-SSO`, `PROXY-WEB`, `REG-SESION`, `DNS-INTERNO`, `API-PAGOS`, `VPN-ACCESO`) y 9 destinos (`RUTA A1`..`RUTA I9`).
  - `PackLockedDestinations` / `GetLockedDestination` ampliados a 7 orígenes (7 × 4 = 28 bits en un único `int`).
  - Nuevos métodos `PackSubmission(phase, mapping)` y `UnpackSubmission(phase, packed)` para empaquetar hasta 7 conexiones en un solo `int`.
- **`Assets/Scripts/Roles/CooperativeIncident.NetworkRouting.cs`**:
  - `RoutingCheck` / `RPC_RoutingCheck` actualizados para recibir `int packedSubmission` (mantiene presupuesto de red compacto y validación estricta en `StateAuthority` con 4 intentos por fase, bloqueo de aciertos y solución oculta).
  - Acredita el minijuego únicamente tras completar las 5 fases.
- **`Assets/Scripts/Incidents/UI/NetworkRoutingView.cs`**:
  - Arreglos de botones, puertos, candados, cables, pulsos y hover ampliados a `MaxSourceCount = 7` y `MaxDestinationCount = 9` con distribución vertical adaptable en `LayoutNodes(phase)` y ajuste tipográfico en fases densas.

## Verificación
- `Tests/Mission/Run.ps1`: pruebas de las 5 fases (3→5, 4→6, 5→7, 6→8, 7→9), empaquetado de 7 orígenes, bloqueo parcial, reinicio tras agotar 4 intentos y desconexión en `PASS`.
- `CyberDefenseValidation.ValidateMissionNetworkBudget()`: `true`.
- Capturas en Play Mode: `Screenshots/V7_5_3_Preview_NetworkRouting.png` (Fase 1: 3×5) y `Screenshots/V7_5_3_Preview_NetworkRouting_Phase5.png` (Fase 5: 7×9).
