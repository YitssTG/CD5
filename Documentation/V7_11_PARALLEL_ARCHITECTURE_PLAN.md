# V7.11 — Estrategia incremental de arquitectura paralela para V7.2

**Solo diseño.** No se cambió `CooperativeIncident`, `CurrentStep`, tickets, tutorial, Photon ni estados de red en V7.1. Esta propuesta precisa `V7_04_COOPERATIVE_FLOW.md` tras inspeccionar los RPC y el tutorial reales.

## Decisión de arquitectura

Conservar `CurrentStep` como **cursor de hitos del incidente y compatibilidad**. Añadir estados laterales autorizados por tarea independiente, sin crear una segunda campaña completa por rol. El motivo: SQL tiene siete pasos serializados cuya posición está fijada en `CyberDefenseValidation.Validate()`, ticket y tutorial; Phishing tiene cuatro pasos cuyo índice usa el tutorial. Sustituir el cursor de golpe multiplicaría regresiones. El modelo futuro es un grafo acíclico de hitos: cada actividad lateral puede progresar en paralelo y una barrera consulta resultados, nunca avanza `CurrentStep` por sí sola.

### Datos mínimos propuestos en `CooperativeIncident` parcial

- Identidad: `IncidentNumber` existente y un `ParallelFlowVersion`/modo de sesión fijado por StateAuthority al empezar. No aceptar resultados de una versión o incidente anterior.
- SQL: `PreliminaryIpState` (idle/running/solved/locked), semilla/serie/timer ya existentes en IP Tracker si se reutiliza sin duplicar matriz; `PreliminaryIpSolvedIncident` o booleano reseteado en `ResetSession`; `AdminServiceAssessment` solo si existe una decisión educativa verificable. El resultado IP es **evidencia**, no permiso de contención.
- Phishing futuro: `SignalPhase`, `SignalNodeValidated`, `RoutingState/Seed/CorrectMask`, `CircuitState/Seed/Validated`. Mantener estado compacto; tableros y efectos derivables localmente de semilla/versión. No sincronizar cada celda, animación o trazo por frame.
- Ticket: conservar `IncidentTicket`, `TicketState`, `TicketUnlockedVersion` e historial; cada aceptación se liga a `Ticket.Version`. No extender la semántica SQL a Phishing sin una validación de reporte propia.
- Revisiones: `Revision` global sigue protegiendo comandos de pasos legados; tareas laterales usan `IncidentNumber` + serie/nonce por tarea. Sus pulsaciones no deben incrementar `Revision` global, porque hoy IP lo hace y puede invalidar un `RPC_Submit` simultáneo del Pentester. La UI observa una revisión de tarea o sus campos de red, no solo `Revision`.

## Reglas de autorización y barreras

| Barrera | Condiciones autoritativas | Efecto |
|---|---|---|
| SQL informe | Brute resuelto + SQL Diagnosis correcta + ticket válido del Pentester | `CurrentStep` pasa a revisión como hoy |
| SQL contención | ticket actual desbloqueado/aceptado + IP preliminar resuelta para el mismo incidente/servicio + rol Admin/proximidad | habilita `contain` sin repetir IP; el ticket devuelto revoca aceptación, no el rastreo |
| SQL reparación | contención completada | Simón Dice actual, sin adelantar verificación |
| SQL resolución | Simón Dice completado + verificación técnica Pentester; confirmar servicio Admin si se introduce hito de ambos | `Phase.Complete` solo en StateAuthority |
| Phishing reporte | Inspection correcta + tres fases Signal Trace acreditadas | ticket de hallazgos versionado; no autocompletar por UI local |
| Phishing contención | ticket Phishing revisado/aceptado + Routing 4/4 + Circuit Repair válido | Admin puede contener/recuperar |
| Phishing resolución | contención + prueba técnica Pentester + prueba de acceso Admin | `Phase.Complete` por autoridad |

En la migración, IP Tracker deja de ser puerta de Phishing **solo después** de que Routing/Circuit y su barrera estén probados. Hasta entonces se conserva la puerta actual. No crear circularidad: alerta inicial da acceso a rastreo/routing; diagnóstico da acceso a informe; informe aceptado y resultado Admin convergen en contención.

## Cómo adaptar el código sin romper lo existente

1. **Contrato y pruebas primero:** añadir pruebas del grafo de dependencias y de dos solicitudes de roles distintos en el mismo tick. Fijar que un resultado lateral no cambie `CurrentStep`, `TicketState`, `Phase` ni `Revision` global. `MissionNetworkBudget` se comprueba tras cada campo `[Networked]`.
2. **Capa lateral inerte:** nuevo parcial de `CooperativeIncident` con estado de tareas y funciones de consulta (`CanStartPreliminaryIp`, `CanContainSql`, etc.), aún deshabilitado. `ResetSession`, `Interrupt`, replay y cambio de rol limpian estado. Mantener `RoleManager` y Fusion Shared como autoridad única; Photon Voice intacto.
3. **SQL libre:** habilitar IP preliminar desde inicio activo para modo no estricto, reutilizando reglas y vista IP. Sustituir la condición `IpIsGated(CurrentStep)` solo en `IpValid`/`ShouldShow` para ese modo; conservar validación de rol, estación, semilla, intentos, serie y temporizador. Al resolver, almacenar hito persistente del incidente; `RPC_Submit(contain)` exige además ticket aceptado y servicio concordante. No usar `IpAccessStep == CurrentStep+1` como prueba universal. Mantener rama heredada en entrenamiento.
4. **UI separada:** `RoleTerminalUI` muestra objetivo del rol local y estado complementario del compañero; no tomar `TryGetStep` como única fuente para vista de IP preliminar. Si Admin termina pronto, puede contrastar servicio y preparar contención; si P termina pronto, puede revisar su evidencia/ticket y preparar verificación. Ninguna tarea de relleno. No añadir Canvas sobre tablet.
5. **Phishing por hitos:** mantener por ahora los índices 0=Inspection, 1=reporte, 2=contención, 3=verificación para no romper tutorial. Signal Trace bloquea el envío del paso 1 hasta fase 3; Routing y Circuit corren en sidecar desde alerta. Añadir revisión Phishing explícita por versión antes del paso 2, con reglas propias; la generación automática actual de ticket en `ApplyAnswer` se sustituye solo cuando esa revisión esté probada. Después migrar la puerta IP de Phishing.
6. **Verificación compartida:** introducir evidencia diferenciada de prueba técnica y servicio, con `PlayerRef` del rol y misma versión de incidente. El paso final solo se resuelve cuando ambas están acreditadas. Los errores/reintentos de un rol no borran hito independiente del otro.

## Tutorial estricto: decisión de compatibilidad

`TutorialDirector.StartQueueForRole` ordena `ADM_03_CODE/ADM_04` **antes** de `ADM_05..09`; estos últimos dependen de `IpGateActive`, `IpAccessOpen`, `CurrentStep>=5`. Si el IP preliminar se completa al inicio del primer SQL, ese entrenamiento puede quedar sin contexto o completarse por accidente. `PEN_10` depende de Brute. `TutorialPersistence` usa `PlayerPrefs` local, que no es estado de autoridad.

V7.2 debe introducir un modo de flujo fijado al inicio del incidente para **ambos** clientes: entrenamiento legado cuando cualquiera todavía requiere el tutorial estricto; paralelo para sesión libre/repetición cuando ambos roles ya completaron su entrenamiento. La intención local de entrenamiento se comunica al StateAuthority antes de iniciar; el modo se publica en red y no cambia a mitad de incidente. Es una transición temporal: la primera partida SQL aún puede tener esperas, declaradas como deuda de tutorial. En la fase posterior de tutorial, reordenar/reescribir sus condiciones para enseñar IP preliminar al inicio con los 44 clips preservados y entonces hacer el flujo paralelo predeterminado. No usar solo `PlayerPrefs` local como autorización de acciones o éxito de minijuego. Investigar antes el síntoma de tutorial ausente, sin borrar persistencia a ciegas.

## Concurrencia, fallos y red

Cada RPC lateral verifica `HasStateAuthority`, `Phase.Active`, `TeamReady`, `IncidentNumber`, `PlayerRef` activo, rol, proximidad cuando corresponda, estado/serie de tarea y límites de frecuencia. `Operating`/`OperationTimer` globales siguen en pasos legados posteriores a la barrera; no bloquean la otra actividad lateral durante investigación. Los eventos `MissionRecord` son hitos, no pulsaciones; capacidad 64 eventos/16 tickets y texto 64 deben revisarse para campaña extendida. Evitar RPC por frame, replicar solo estado compacto y medir `NetworkBehaviourWeavedAttribute.WordCount` con `ValidateMissionNetworkBudget()`.

Ticket devuelto: invalidar solo aceptación y autorización derivada de esa versión; conservar IP/routing/circuit si son independientes y del mismo incidente. Intentos agotados: cooldown local de tarea, sin detener compañero ni romper `CurrentStep`. Desconexión/reconexión: política existente `Phase.Interrupted`, sin reanudar automáticamente; reset de timers, holds, seeds y flags en nueva sesión. RPC duplicado o tardío: rechazo por incidente + serie/versión; éxito acreditado una vez. Cambio de roles en replay: reset completo. La voz comunica hipótesis sin transportar estado de victoria.

## Orden exacto recomendado para iniciar V7.2 tras aprobación

1. Cerrar QA V7.1 en Editor: recompilación, consola, validadores, capturas físicas en tres resoluciones, Play Mode. Registrar el estado del tutorial ausente.
2. Añadir pruebas de barreras y concurrencia con stubs; conservar las 139 actuales. Definir `FlowMode` y contratos de hito en documentación/diagrama de datos.
3. Implementar sidecar SQL inerte y reset/interrupt/replay; validar budget/weaving.
4. Habilitar IP preliminar en modo libre, actualizar vista y gate SQL; probar ticket devuelto, carrera de `Revision`, dos clientes y tutorial legado.
5. Añadir UI de objetivos paralelos; medir tiempos de espera con dos clientes. Solo después iniciar la implementación de nuevos minijuegos Phishing.

**Criterio de salida:** SQL libre permite IP y diagnóstico en paralelo, no permite contención sin ticket válido y rastreo, mantiene tutorial estricto en modo legado, conserva 0 errores Editor y pasa pruebas de red/QA de dos clientes. Si no se logra el acceso al Editor, V7.2 no debe declarar cerrado el cambio de red.
