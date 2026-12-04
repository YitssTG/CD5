# V7.3 — Autoridad y tráfico de Signal Trace

`CooperativeIncident.SignalTrace` añade estado `[Networked]` al mismo `NetworkBehaviour`, sin cambiar el Runner, Photon Fusion Shared ni Photon Voice. `StateAuthority` posee el reloj, la celda, la dirección, la fase, el intento y la acreditación. El Pentester envía `TraceStart`, `TraceTurn` por giro y `TraceLeave` al cerrar/pausar; **no hay RPC por frame**. La interpolación visual y SFX son locales.

Cada entrada lleva incidente y cada giro/salida lleva serie. La autoridad valida fase Phishing, paso 1, equipo listo, jugador activo con rol Pentester, proximidad para iniciar/girar, dirección válida, secuencia creciente y máximo una orden por paso. Una colisión, salida/reinicio o reentrada rota la serie; resultados anteriores se descartan. Un cliente sin `StateAuthority` no acredita éxito. La desconexión interrumpe la misión y aborta el estado en curso. El informe exige `TraceValidatedIncident == IncidentNumber` y no puede adelantarse sólo con RPC de envío.

El estado replicado añade campos para etapa, posición y control temporal. Se eligió coste constante para permitir que un cliente nuevo observe la fase, sin replicar cada celda del mapa: los tres circuitos están en código común. La compatibilidad con `ValidateMissionNetworkBudget()` y la serialización real del Weaver **no pudieron comprobarse después de V7.3** porque Unity CLI devuelve `STATUS_DESCRIPTOR_UNREADABLE` en el sandbox. Ejecutar el validador del Editor desde PowerShell interactivo; ver QA.

Riesgos a comprobar con dos clientes: latencia al girar cerca de un cruce, visibilidad del estado tras reconexión, autoridad cuando el propietario del objeto cambia, reintentos tras cierre/pausa y consistencia del nodo en el informe. No se afirma prueba real de red.
