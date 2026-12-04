# V7.05 — Signal Trace (diseño, sin implementación)

**Rol/incidente:** Pentester / Phishing. Tres fases consecutivas. Objetivo narrativo: seguir la actividad del enlace malicioso hasta el nodo comprometido. Tiempo objetivo total 60–120 s en pruebas, sin límite duro inicial para evitar bloquear la misión.

## Mecánica y controles

Circuito 2D fijo por fase, sin piezas móviles. La señal avanza automáticamente a velocidad constante entre centros de celda. WASD o flechas solicitan dirección; se admite una orden pendiente y se aplica en el próximo centro si el camino existe. No hay cuerpo, crecimiento ni autocolisión de Snake. No se rotan piezas ni cables. Entrada y salida inequívocas; colisión con pared/componente reinicia solo la fase actual tras feedback breve. Se puede pausar/cerrar tablet sin acreditar éxito; definir explícitamente si el reloj local se pausa con el menú, conservando el tiempo de misión de Fusion.

## Reglas, estados y dificultad

`Ready -> Running -> CollisionFeedback -> Ready` o `Running -> PhaseComplete -> NextReady`; al terminar fase 3, `Validated`. Si se interrumpe sesión, `Aborted`. Fases preconfiguradas con mapas diferentes y solución versionada. Inicial: caminos de 8–12, 12–18 y 18–25 giros; velocidad sugerida 3, 3.5 y 4 celdas/s, ajustable con telemetría. El ancho de corredor empieza en 2 celdas donde sea posible y termina en 1. No generar obstáculos en tiempo de juego. Reintentos ilimitados con coste de tiempo y penalidad acotada tras varios choques; reiniciar solo posición/rumbo de la fase, nunca mapas ni fases superadas.

## Tableros y solvencia

Preferir tres mapas autorados en datos, estáticos y revisables, con entrada, salida, muros, componentes y trayectoria de referencia. En importación/editor: BFS sobre celdas transitables confirma entrada/salida conectadas; simulación con giros en centros confirma que la ruta de referencia se completa a las velocidades configuradas; comprobar que cada componente bloqueante se refleja en colisión y que la salida no es accesible fuera de ruta. Registrar checksum y versión. Si se añade generación procedural en el futuro, generar primero ruta y luego obstáculos, correr mismo validador y descartar semilla no resoluble.

## Autoridad e integración

La autoridad de `CooperativeIncident` fija mapa/fase/semilla, inicio y resultado. El cliente dibuja interpolación y efectos. Enviar solo cambios de dirección con secuencia/fase y tick, no RPC por frame; StateAuthority avanza el cursor con el mismo grid discreto y valida colisión/salida. Alternativa si latencia perjudica: enviar trazado compacto de giros al final y reproducirlo en autoridad con límites temporales; nunca aceptar un booleano local de victoria. Estado de red: fase, intento, secuencia, tick inicial, resultado/nodo; sin sincronizar partículas. Duplicados y paquetes tardíos se rechazan por incidente/fase/secuencia. Al completar fase 3, emitir `SignalNode` como evidencia para reporte Phishing, sin habilitar contención por sí sola. Desconexión interrumpe, cierre de vista conserva hito autoritativo.

## UI, audio y pruebas

Vista dentro de la tablet existente, paleta `FieldUI`, señal de alto contraste, entrada/salida con forma e icono además de color, fase `1/3..3/3`, instrucción visual breve, destello/sonido de choque y éxito con SFX existentes si encajan; no crear narración definitiva. Probar BFS y replay de cada mapa, giros simultáneos/rápidos, colisión al borde, reintento, pausa, tablet cerrada, latencia, RPC duplicado, rol incorrecto, transición de fase, reconexión y presupuesto de red. Medir tiempos P50/P90 y choques; ajustar a 60–120 s sin prometerlo antes de prueba.
