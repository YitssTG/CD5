# V7.5.3 — 03. Pulido y Fluidez de Signal Trace

## Alcance
Verificación de movimiento continuo, giros ortogonales, rastro conductivo continuo, colisiones exactas con obstáculos y comportamiento con latencia de red en `Assets/Scripts/Incidents/UI/SignalTraceView.cs`, `SignalTraceRules.cs` y `CooperativeIncident.SignalTrace.cs`.

## Revisión técnica
- **Movimiento continuo y sin saltos**: `DrawSignal` interpola la posición visual entre `(TraceX, TraceY)` y la celda siguiente `(nx, ny)` usando `(float)current.Runner.SimulationTime` y `SignalTraceRules.StepSeconds(current.TraceStage)`.
- **Rastro continuo**: `AddTrailSegment` conecta cada paso confirmado y `liveTrailImage` extiende el rastro en tiempo real entre la última celda confirmada y la cabeza interpolada de la señal.
- **Giros y latencia de red**: `Turn(direction)` almacena un giro pendiente (`queuedDirection`) y `TrySendQueuedTurn()` emite como máximo un RPC por paso autoritativo (`localTurnStep != mission.TraceStepCount`), ignorando giros de 180° y evitando inundación de red.
- **Correspondencia de obstáculos**: los obstáculos visuales en `BuildGrid()` se construyen directamente desde `map.Obstacles` (mismas coordenadas que la validación autoritativa en `StateAuthority`).
- **Indicadores de fase**: añadido fallback de sprite en `phaseDots` (`pulseRingGreen` -> `nrNodeDotGreen` -> `stNodeDiamonds[0]`) para evitar rectángulos sólidos cuando falta un sprite opcional.

## Verificación
- `Tests/Mission/Run.ps1`: todas las pruebas de las 3 fases estáticas, colisión, pausa/reanudación, aislamiento de rol y desconexión en `PASS`.
- Captura en Play Mode (`Screenshots/V7_5_3_Preview_SignalTrace.png`): placa PCB, obstáculos, puertos, cruceta direccional, indicadores de fase `1-2-3` y botón `INICIAR RASTREO` legibles.
- Pendiente: prueba interactiva de latencia en partida real de 2 clientes Fusion Shared.
