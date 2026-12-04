# V7.06 — Network Routing (diseño, sin implementación)

**Rol/incidente:** Administrador / Phishing. Reconstruye rutas autorizadas entre cuatro servicios de origen y cuatro destinos. Correspondencia oculta y fija por partida; no usar colores como pista de la solución.

Referencia de mecánica: [Sala de servidores, GTA Fandom](https://gta.fandom.com/es/wiki/Sala_de_servidores) describe cuatro nodos por lado y conexiones por deducción; se adapta solo la estructura del reto, con estética y reglas propias de CyberDefenseCoop.

## Mecánica y controles

Seleccionar origen y luego destino con clic/teclado. Dibujar cuatro curvas visibles, con estilo de pendiente y terminales etiquetados (no solo color). Cada origen ocupa un destino y viceversa; elegir un destino ya ocupado por una conexión no fijada debe pedir reemplazar/seleccionar otra, nunca producir dos ocupantes. Antes de probar pueden cambiarse conexiones no fijadas. Botón **Probar conexiones** habilitado solo con cuatro pares. La autoridad marca correctos como fijos; los incorrectos se liberan. Completa cuando los cuatro son correctos. La solución no cambia en ningún intento de la sesión.

## Reglas, estados, intentos

`Ready -> Editing -> Checking -> Feedback -> Editing/Validated`; `Aborted` por sesión interrumpida. Cuatro comprobaciones iniciales antes de una penalidad y pausa breve; después se restablece cupo de comprobaciones con la **misma** solución, sin bloqueo irreversible. No hay temporizador duro inicial; tiempo objetivo tentativo 40–70 s. La UI muestra comprobaciones disponibles, aciertos fijados y pendientes. Si resta un único origen/destino, el jugador aún debe confirmarlo; no se concede éxito solo por descarte automático.

## Generación y solvencia

Semilla determinada por autoridad (incidente + versión o semilla explícita). Fisher–Yates produce una permutación de `[0,1,2,3]`; validar que longitud=4, todos los índices 0..3 y sin duplicados. Los rótulos de nodos son independientes de la solución; cada par tiene explicación educativa en datos de misión para el feedback final, pero no se revela antes del chequeo. Reproducir la misma permutación al reabrir tablet o reintentar; permitir fijar pares correctos reduce el espacio hasta 1 sin ciclos. Pruebas exhaustivas de las 24 permutaciones y entradas duplicadas.

## Autoridad e integración

Estado local de selección/curvas. En cada prueba, cliente envía vector de cuatro destinos (valores 0..3) con `IncidentNumber`, versión/semilla y número de comprobación; StateAuthority verifica rol, estación, cuatro pares válidos, cupo y devuelve máscara de aciertos y contador. Solo la autoridad acredita cuatro aciertos y `RoutingValidation`. No enviar RPC por hover/dibujo/frame. Debe sobrevivir al ticket devuelto; se invalida al reiniciar incidente, cambiar rol o desconectar. Habilita preparación de Circuit Repair, no contención final hasta informe Pentester aceptado.

## UI, audio y pruebas

Dentro de la tablet: cuatro nodos por lado con etiquetas legibles, curvas diferenciables incluso si se cruzan, aciertos verdes con icono de candado, pendientes cian y error rojo con texto; botón Probar y contador. Animaciones breves y SFX de click, prueba, acierto/error. Instrucción visual breve sin nuevos diálogos. Probar 24 permutaciones, asignación duplicada, edición/fijación, cuatro fallos y nuevo cupo, paquete duplicado, cliente malicioso, rol incorrecto, pérdida de conexión, devolución de reporte, 1280x720/1920x1080/1366x768 y presupuesto RPC.
