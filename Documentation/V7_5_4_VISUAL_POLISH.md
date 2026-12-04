# V7.5.4 — Pulido visual de CyberDefenseCoop

Rama `feature/visual-polish-v7.5.4`, base V7.5.3, Unity 6000.3.9f1. El alcance comprende la presentación local de la tablet y sus ocho minijuegos. Se reutilizaron FieldTerminalMono y los sprites del catálogo SharedUI.

## Tablet y feedback

| Interfaz | Hallazgo y corrección |
| --- | --- |
| Operaciones | Se centraron el encabezado, las etiquetas de tarjeta y los estados cortos. Las descripciones dinámicas se anclaron arriba a la izquierda para mantener un punto de lectura estable. |
| Tickets | El formulario y el área desplazable comparten el panel de SharedUI. Se conserva la superficie de entrada del scroll y se ajustaron la jerarquía tipográfica y los márgenes del dashboard que presenta los tickets. |
| Historial | El contenido desplazable usa el mismo panel de SharedUI y la fuente monoespaciada. Se conserva el ajuste de altura al contenido y la alineación superior para los registros largos. |
| Tutorial | Las tarjetas comparten encabezados centrados y bloques de instrucciones alineados a la izquierda. |
| Franja inferior y progreso | AutoSize acotado para accesos rápidos y etiqueta de progreso. La franja usa una sola línea con elipsis como respaldo. |
| Completado | El aviso usa un panel verde de SharedUI con texto claro, negrita y centrado. Durante la animación ocupa el espacio del título y deja visibles las pestañas, el tablero y las acciones. Las transiciones de éxito y la duración de la animación se conservaron. |

## Ocho minijuegos

| Vista | Hallazgo y corrección |
| --- | --- |
| Brute Force | El marco horizontal se calcula con el mismo inicio, separación y ancho que las cinco columnas. Conserva la posición vertical basada en la fila central. Las letras se centran con márgenes nulos y AutoSize acotado. |
| SQL Diagnosis | Se ajustaron los márgenes de las celdas, se centraron reloj, encabezado y contador, y se dio un anclaje superior estable a las pistas que cambian al seleccionar una fila. |
| IP Tracker | Se ordenaron el temporizador, las penalizaciones, el servidor y los indicadores laterales. La matriz conserva sus cifras centradas y su tamaño adaptado a la celda. La segunda ronda separó mejor el rótulo y la dirección del borde del panel. |
| Simón Dice | Se reforzó la diferencia entre el reposo y las luces de la secuencia. Los números mantienen contraste y tamaño acotado en las 25 celdas. |
| Phishing Inspection | Las etiquetas tienen un espacio propio, separado de la banda reservada al icono. La segunda ronda dispuso el marcador, el tipo y el valor en la misma línea cuando caben, con ajuste natural para textos más largos. |
| Signal Trace | Se centraron los indicadores de la cabecera y se redujo la intensidad del halo. Se conservan la geometría del rastro, la animación de movimiento y los controles. |
| Network Routing | Se reservaron franjas independientes para iconos, candados y nombres. Los candados y el color muestran el estado fijado, y los cables se dibujan en su capa posterior. Se conservan las cinco fases 3×5, 4×6, 5×7, 6×8 y 7×9. |
| Circuit Repair | El tablero y las casillas conservan el ajuste cuadrado 1:1. Se amplió el espacio de las insignias de fuente y destino y se retiraron sus márgenes internos para mantenerlas visibles junto con los conectores. |

La revisión incluyó anclajes, márgenes de TMP, orden de capas, el ajuste de proporción de Circuit Repair, el CanvasScaler de referencia y la interacción del scroll. El cambio se concentra en código de presentación. Las reglas, temporizadores, Photon, escenas, prefabs, paquetes y los 44 audios del tutorial quedaron fuera de los cambios.

## Archivos modificados

- `Assets/Scripts/Roles/RoleTerminalUI.cs` y `RoleTerminalUI.Design.cs`.
- `Assets/Scripts/Incidents/UI/FieldUI.cs` y las ocho clases de vista: `BruteForceView.cs`, `SqlDiagnosisView.cs`, `IpTrackerView.cs`, `PhishingMemoryView.cs`, `PhishingInspectionView.cs`, `SignalTraceView.cs`, `NetworkRoutingView.cs` y `CircuitRepairView.cs`.
- `Assets/Editor/V753VisualPreview.cs`, reutilizado con menú V7.5.4, separación de capturas por resolución y una vista adicional de Network Routing fase 5.
- Este informe, `AI_HANDOFF.md`, `PROJECT_STATUS.md` y `CHANGELOG_AI.md`.

## Capturas

Los PNG se guardan en [Screenshots/V7_5_4](../Screenshots/V7_5_4/). La primera ronda contiene nueve imágenes a 1113×506. La segunda ronda generó 27 PNG, nueve a 1280×720, nueve a 1366×768 y nueve a 1920×1080. Cada resolución incluye las ocho vistas y la fase 5 de Network Routing. Las vistas previas se construyen con datos locales representativos en Play Mode.

## Verificaciones

- Unity Pipeline directo: recompilación completada, `compilationFailed=false` y `errors=[]`.
- `ValidateAll8Views.Run()` a través del menú del Editor: `8_VIEWS_OK; catalog=OK`.
- La consola se consultó sin limpiarla. El intervalo inicial 25→118 registró dos errores del transporte Pipeline durante las pruebas de comandos, correspondientes a un nombre de comando incorrecto y a una respuesta HTTP cerrada. El tramo final 118→127 terminó sin entradas nuevas de error. Se revisaron las nueve imágenes de cada resolución solicitada y se verificaron las dimensiones de los PNG.
- Harness de misión: **321 comprobaciones** con stubs de Unity y Fusion. Se ejecutó una copia en memoria del script con el SDK y las referencias .NET 10 disponibles en el equipo. El script del repositorio conserva su requisito de .NET 9.
- `git diff --check` correcto. Los dos cambios locales iniciales de `ProjectSettings` se conservaron. El Editor actualizó sus archivos de seguimiento locales bajo `.plastic` durante la revisión.

## Limitaciones y pruebas pendientes

El ejecutable de Unity CLI y los skills de Unity CLI/Pipeline no se localizaron en este equipo. Se usó el transporte local del Pipeline instalado, fijado al descriptor del proyecto. La compilación externa mediante `dotnet build --no-restore` quedó bloqueada por la falta de `project.assets.json`. La compilación válida proviene del Editor.

Falta recorrer las cuatro pestañas y comprobar los avisos de éxito durante una partida. Quedan pendientes la comprobación ES/EN en sesión, arrastre de scroll y navegación, cables activos y bloqueados de fase 5, y la partida cooperativa de dos clientes con Fusion Shared y Photon Voice. Las capturas y el validador de construcción de vistas cubren presentación y creación de componentes.
