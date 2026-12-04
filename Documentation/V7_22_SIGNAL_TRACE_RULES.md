# V7.3 — Reglas y mapas de Signal Trace

Tres mapas diseñados mediante segmentos ortogonales fijos: 11×9 a 1,8 celdas/s, 13×11 a 2,25 celdas/s y 15×13 a 2,8 celdas/s. La entrada, la salida, la dirección inicial y los componentes se derivan de datos constantes. El mapa no se regenera por intento ni se mueve mientras se juega; sólo cambia al superar una fase.

La señal avanza una celda en cada tick temporal de la autoridad. Las direcciones son derecha=0, abajo=1, izquierda=2, arriba=3. El jugador elige un giro antes del siguiente avance. Un paso a un muro, componente o borde causa colisión, contador de choque y regreso a la entrada de la misma fase tras 0,75 s. Una salida válida espera 0,9 s y abre el mapa siguiente. La tercera salida acredita `NODO-PH-07`.

`SignalTraceRules.FindRoute()` recorre el grafo abierto con BFS sólo para validación y pruebas; la UI no dibuja la solución. Las pruebas recorren los tres mapas, confirman llegada, firmas estables y longitud creciente. El tiempo teórico del camino mínimo es aproximadamente 73 s sin choques ni reacción humana; 60–120 s sigue siendo una meta de balance pendiente de juego real. Las rotaciones de 90° y retorno no están prohibidas; la geometría y el tiempo hacen que un giro errado pueda producir choque. No hay cronómetro de fallo global ni límite de intentos.

La acreditación depende de que `StateAuthority` avance hasta la salida final. `TraceValidatedIncident` queda ligado al número de incidente; un replay lo limpia. Se rechazan direcciones fuera de 0–3, series y secuencias obsoletas, movimientos duplicados en el mismo paso y acciones de otro rol. La UI interpola localmente la señal sin enviar posición por red.
