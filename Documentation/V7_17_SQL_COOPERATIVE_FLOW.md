# V7.2 — Flujo SQL cooperativo implementado

| Hito compartido | Pentester | Administrador | Barrera |
| --- | --- | --- | --- |
| Inicio activo / `CurrentStep=0` | Identifica `SRV-01`; Brute Force. | Recibe alerta; abre IP Tracker preliminar desde su tablet. | Ambos pueden actuar sin esperar un resultado del otro. |
| `CurrentStep=1` | SQL Diagnosis. | Continúa IP con la misma serie y temporizador; prepara intervención. | IP no mueve `CurrentStep`. |
| `CurrentStep=2` | Envía ticket; corrige si se devuelve. | Puede seguir IP. | El informe exige el diagnóstico previo. |
| `CurrentStep=3` | Consulta estado del ticket y prepara prueba técnica. | Introduce código, contrasta evidencias, acepta o devuelve; puede alternar con IP. | Revisión y rastreo son independientes. |
| `CurrentStep=4` | Prepara verificación. | Contiene. | Requiere ticket aceptado **e** IP acreditada para el incidente actual. |
| `CurrentStep=5` | Prepara verificación. | Completa Simón Dice. | Contención completada. |
| `CurrentStep=6` | Ejecuta verificación técnica. | Selecciona el servicio comprobado y confirma el acceso legítimo desde su estación. | Ambas confirmaciones, ticket aceptado y servicio concordante; luego resuelve StateAuthority. |

La primera partida de un rol que aún necesita el tutorial estricto mantiene el flujo legado: IP aparece después del ticket aceptado y la verificación SQL conserva el comportamiento anterior. `ParallelReadyMask` se decide al confirmar preparación, antes de iniciar el incidente, y no cambia a mitad de éste. Los 44 MP3 y el tutorial existente no se editaron.

### Fallos, devoluciones y diferencias de velocidad

- IP errónea consume tiempo de su tarea; agotamiento activa el bloqueo propio de IP. El Pentester sigue investigando y puede enviar reporte.
- Si el Admin termina IP primero, ve rastreo completo, estado del Pentester y preparación de contención. La tablet no presenta IP como permiso para contener.
- Si el Pentester envía primero, el Admin puede revisar el ticket mientras IP sigue corriendo. Si el reporte vuelve, se pierde la aceptación de esa versión; IP sigue en curso o acreditada.
- Si el Pentester termina la verificación primero, el incidente permanece activo hasta la comprobación Admin. Si Admin confirma primero, espera la prueba técnica. RPC repetidos no vuelven a acreditar ni puntuar.
- Si falta un jugador, `PlayerDeparted` o `FixedUpdateNetwork` conservan la política de interrupción de sesión. `ResetSession` limpia resultado IP, votos de modo y verificaciones de ambos roles antes de replay o cambio de incidente.

No se han medido tiempos de espera reales con dos jugadores. El objetivo de 20–30 segundos continúa sujeto a balance y observación de partidas.
