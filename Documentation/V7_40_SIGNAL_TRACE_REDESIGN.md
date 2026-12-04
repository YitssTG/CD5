# V7.5.2 — Rediseño de Signal Trace

## Recuperado de Antigravity

SignalTraceRules conserva el identificador SignalTrace y define tres placas estáticas de 14×10, 16×12 y 18×14. Los obstáculos rectangulares son chips, resistencias y condensadores; la vista los construye desde map.Obstacles, que también determina las celdas bloqueadas. Los espacios restantes son transitables y FindRoute valida que cada placa sea resoluble. La velocidad sube de 2,5 a 3,0 y 3,45 celdas/s. No se dibuja la ruta de FindRoute.

La señal avanza automáticamente, admite WASD y flechas, y solo gira en ejes ortogonales. CooperativeIncident.SignalTrace.cs aplica movimiento, colisión con placa y propio rastro, reinicio de la fase y acreditación del nodo en StateAuthority de Fusion. La vista incorpora puertos, brillo, partículas, indicadores de fase y descarga al chocar.

## Completado por Codex

SignalTraceView ahora une visualmente las celdas visitadas con un trazo y extiende un tramo hasta la cabeza interpolada. El destello usa la última posición visible antes de borrar el rastro del serial anterior. Se respaldó el archivo previo en AgentBackups/V7_5_2_Codex_20261204. El propio rastro sigue siendo sólido para la autoridad, por lo que tocarlo provoca el mismo fallo que tocar un componente o borde.

La referencia de VLSI describe una línea en movimiento continuo de inicio a salida, tres fases y fallo al tocar algo distinto de la salida: https://gta.fandom.com/wiki/Hacking#VLSI_Circuit_Breaker_2.0 . El vídeo aportado es https://www.youtube.com/watch?v=MCFBoHgw7kY . La colisión con el propio rastro es coherente con esa mecánica y se implementa aquí de forma explícita; la fuente textual no especifica la estructura interna del historial.

## Límite pendiente

El historial completo de trayectoria vive en StateAuthority y la vista local reconstruye los segmentos observados por snapshots. Una pérdida de snapshots que salte una curva puede dejar un tramo visual sin reconstruir; no cambia la colisión autoritativa. Requiere prueba real con latencia y captura Play Mode para confirmar suavidad, proporciones, descarga y legibilidad. La compilación C# externa pasó; falta la compilación real posterior en el Editor.