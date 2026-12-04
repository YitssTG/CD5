# V7.5.3 — 07. Feedback Animado de Completado

## Alcance
Implementación y verificación del banner animado de `COMPLETADO` para los ocho minijuegos en `Assets/Scripts/Roles/RoleTerminalUI.cs`.

## Funcionamiento verificado
- **`BuildCompletionBanner()`**: crea el panel `Minigame completion` sobre `panel` con sprite `art.cardGreen`, texto centrado verde (`CyberPalette.Green`, tamaño 30) y `CanvasGroup` no bloqueante (`blocksRaycasts = false`, `interactable = false`).
- **`TrackCompletion(CooperativeIncident mission)`**:
  - Detecta transiciones autoritativas una sola vez por éxito confirmado comparando `IncidentNumber`, `CurrentStep` y banderas de progreso (`TrackerState == Granted`, `TraceNodeLocated`, `RoutingValidated`, `CircuitValidated`).
  - Mensajes cubiertos para los 8 minijuegos:
    - Brute Force: `ACCESO RESTAURADO`
    - SQL Diagnosis: `DIAGNÓSTICO VALIDADO`
    - IP Tracker: `ACCESO RESTAURADO`
    - Simón Dice 5×5: `SECUENCIA VALIDADA`
    - Phishing Inspection: `ANÁLISIS CONFIRMADO`
    - Signal Trace: `TRAZADO CORRECTO`
    - Network Routing: `CONEXIÓN VALIDADA`
    - Circuit Repair 5×5: `CIRCUITO RESTAURADO`
  - Animación de entrada/salida en `alpha` y `localScale` (`0.93f -> 1.0f`) durante `1.35s`.

## Verificación
- Revisión de `RoleTerminalUI.cs` (líneas 535–609) y compilación en Unity sin errores.
