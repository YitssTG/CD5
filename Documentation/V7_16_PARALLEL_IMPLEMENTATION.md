# V7.2 — Implementación incremental del flujo paralelo

Fecha: 2026-12-04. Rama `feature/opencode-continuation`. El cursor `CurrentStep` permanece como hito compartido de los siete pasos SQL. Phishing conserva sus cuatro pasos y la puerta IP actual. No se implementaron Signal Trace, Network Routing ni Circuit Repair.

## Modo de sesión

Al confirmar preparación, cada cliente comunica si `TutorialPersistence` ya marca como terminado el entrenamiento estricto de **su** rol. `StateAuthority` registra los dos votos en `ParallelReadyMask`. Solo con ambos votos y SQL activo se habilita `ParallelSqlMode`. El modo queda fijo durante el incidente y se limpia en `ResetSession`; la primera sesión de un rol que todavía completa el tutorial conserva el orden legado. La preferencia local no acredita ningún resultado: todos los RPC de tareas y barreras siguen validados por StateAuthority. La confirmación manual de la tablet no altera esa regla.

## Estado lateral mínimo

Se reutilizaron `TrackerState`, semilla, serie, intentos y temporizador propios de IP Tracker. `PreliminaryIpSolvedIncident` acredita una IP resuelta para el incidente actual. No hay segundo tablero ni RPC nuevo por pulsación. `PentesterVerifiedSql` y `AdminVerifiedSql` acreditan por separado las dos pruebas finales. `CurrentStep`, ticket y el estado de misión conservan su estructura.

En modo paralelo, el Admin puede iniciar IP desde el comienzo activo y mantener el mismo tablero mientras el Pentester identifica servidor, completa Brute Force, diagnostica y envía el ticket. Las pulsaciones de IP se protegen por incidente y `TrackerSerial`; no incrementan `Revision` global, de modo que no invalidan un comando contemporáneo del Pentester. El rastreo no cambia `CurrentStep`, `TicketState` ni `Phase`.

El informe correcto y su aceptación siguen pasando por `RPC_Ticket`, `RPC_UnlockTicket` y `RPC_ReviewTicket`. La contención de SQL exige **ambos**: `TicketState.Accepted` y `IpAccessOpen`, que en el modo paralelo depende de `PreliminaryIpSolvedIncident` y `TrackerState.Granted`. Un ticket devuelto no borra IP; un rastreo fallido no borra el informe. El paso de reparación conserva Simón Dice. En el paso final, Pentester realiza la verificación técnica existente y Admin elige desde su estación el servicio cuyo acceso legítimo comprobó; StateAuthority contrasta esa elección con el ticket aceptado. `Phase.Complete` exige ambas acreditaciones en cualquier orden.

## Archivos y límites

Código: `CooperativeIncident.cs`, `CooperativeIncidentIpTracker.cs`, `RoleTerminalUI.cs`, `RoleTerminalUI.Design.cs`, `IpTrackerView.cs`; harness `Tests/Mission/MissionTests.cs`, `EngineStubs.cs`, `Run.ps1`. Respaldo previo: `Documentation/Backups/V7_2_Parallel_20261204_011929/`. No se cambiaron escenas, prefabs, paquetes, tutorial, audios, Photon Voice ni los minijuegos nuevos. V7.1.1 ya había modificado `Network Runner.prefab` y `CyberButtonFeedback.cs`; sus pendientes siguen abiertos.

## Phishing y V7.3

`ParallelSqlMode` es falso durante Phishing. Los índices y RPC actuales de Phishing permanecen válidos. Signal Trace podrá introducir un resultado lateral del Pentester con `IncidentNumber` y serie de fase; no debe tomar `ParallelReadyMask` como éxito ni alterar `CurrentStep` antes de su barrera de informe. Las tareas futuras del Admin seguirán el mismo patrón de estado compacto y validación autoritativa. Mantener la puerta IP de `phish_contain` hasta que Routing y Circuit tengan una barrera completa y probada.
