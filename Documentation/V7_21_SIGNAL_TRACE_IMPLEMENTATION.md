# V7.3 — Implementación de Signal Trace

Fecha: 2026-12-04. Rama: `feature/opencode-continuation`. Alcance: Phishing del Pentester; no se inició V7.4.

## Entrega

- `Assets/Scripts/Incidents/SignalTraceRules.cs`: tres circuitos estáticos, velocidades y búsqueda de ruta para comprobar solvencia.
- `Assets/Scripts/Roles/CooperativeIncident.SignalTrace.cs`: partida y movimientos validados por `StateAuthority`, fases, colisiones, salida, reinicio, desconexión y acreditación única del nodo `NODO-PH-07`.
- `Assets/Scripts/Incidents/UI/SignalTraceView.cs`: cuadrícula y controles WASD/flechas y botones dentro de la tablet, sonido SFX y feedback de fase.
- `CooperativeIncident.cs`, `RoleTerminalUI.cs`, `RoleTerminalUI.Design.cs` y `SqlInjectionFlow.cs`: Signal Trace después de Phishing Inspection y antes del informe. El paso compartido `CurrentStep=1` se conserva; el envío del informe exige `TraceNodeLocated` acreditado. SQL Injection no cambia en V7.3.
- `Tests/Mission/MissionTests.cs` y `Run.ps1`: pruebas de reglas, fases, autoridad, colisiones, salida, informe, reentrada y regresiones.

Respaldo previo: `Documentation/Backups/V7_3_Signal_20261204_014722/`. Los tres scripts nuevos tienen archivos `.meta` con GUID únicos. No se tocaron los 44 MP3, paquetes, escenas ni prefabs.

## Flujo actual

Inspection sigue siendo el primer paso Phishing. Al resolverla, el Pentester ve Signal Trace en la pestaña Operaciones; el Administrador ve el avance. Las tres fases acreditan el nodo y devuelven la vista del informe. El ticket automático conserva sus datos y añade el nodo validado al comentario. La contención mantiene sus puertas actuales, incluido IP Tracker. En V7.3 todavía no existe una actividad nueva equivalente para el Administrador durante el rastreo; Network Routing pertenece a V7.4.

Salir de la tablet o pausarla detiene el recorrido por RPC de autoridad; al regresar se inicia la fase actual desde la entrada. La colisión reinicia sólo la fase actual. Interrupción de sesión invalida la serie activa. La señal nunca se acredita por un estado local de la UI.

## Verificación y límites

`Tests/Mission/Run.ps1`: 197/197 con stubs. `dotnet build Assembly-CSharp.csproj --no-restore`: 0 errores, 34 advertencias. Unity CLI desde sandbox: `STATUS_DESCRIPTOR_UNREADABLE`; por eso la importación/compilación real de Editor y el Weaver de Fusion no están confirmados para V7.3. Ver `V7_25_SIGNAL_TRACE_QA.md`.
