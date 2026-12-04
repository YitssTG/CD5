# V7.5.6 — Pulido UI/UX y guías locales de tablet

Rama feature/tablet-ux-guided-v7.5.6. Se conservó la base local V7.5.5 que estaba pendiente de commit. El diff de esta iteración se comparó con una captura de ese estado inicial.

## Qué cambió

### Circuit Repair

La selección conserva el sprite normal o energizado, su color y su orientación. Se retiró la variante de sprite oscurecida de selección. Un marco de cuatro lados en color de acento señala la pieza seleccionada, por fuera de la pieza y sus conectores. El marco tiene el centro transparente y sus gráficos permiten pasar los raycasts.

Los indicadores de fuente, destino, energía, extremos abiertos y error mantienen sus datos y condiciones anteriores. La guía indica iniciar, girar/conectar F con tres D y comprobar los extremos. El avance al último paso usa los resultados de comprobación ya publicados por la autoridad.

### Simón Dice

El botón general Ver detalles se oculta cuando se presenta una vista de minijuego. La ayuda de Simón queda en la zona lateral derecha, separada de la grilla. Muestra una instrucción breve según el estado existente de inicio, demostración o entrada. Se puede cerrar con X y recuperar con ?.

### Tickets y Administrador

El código del ticket conserva su encabezado destacado. El resumen se reorganizó en cuatro filas para estado/prioridad, remitente, incidente/servidor y acción recomendada. Se ampliaron los espacios de lectura y se unificó la alineación de etiquetas y valores. El informe completo y las decisiones de enviar, desbloquear, aceptar o rechazar continúan usando sus controles y callbacks originales.

## Sistema de ayuda visual

MinigameGuide es un componente local de presentación. Cada vista le proporciona hitos observados del estado existente. Muestra una sola instrucción, el paso actual y un marco sobre el elemento relevante. El centro del marco queda libre y sus imágenes tienen raycastTarget=false.

| Minijuego | Observaciones utilizadas por la guía |
| --- | --- |
| Brute Force | Inicio autorizado, columnas bloqueadas por acierto y estado resuelto. |
| SQL Diagnosis | Paso de misión que acredita las evidencias y acceso al reporte. |
| IP Tracker | Rastreo en curso y acceso concedido por la autoridad. |
| Simón Dice | Demostración, entrada y completado de la secuencia existente. |
| Phishing Inspection | Inspección acreditada y paso de envío del reporte. |
| Signal Trace | Inicio del rastreo y nodo localizado. |
| Network Routing | Estado activo, aciertos fijados, intentos agotados y validación final. |
| Circuit Repair | Estado activo, destinos acreditados en una comprobación y validación final. |

La guía carece de botón Siguiente. Los clics en la ayuda no acreditan progreso. Al cerrar o abrir la ayuda se conserva el paso observado. Si una selección aún no fue validada por la misión, las guías de SQL y Phishing permanecen en la instrucción de selección/confirmación. Las esperas, errores y reintentos siguen dependiendo del juego original.

Las guías se colocan en los márgenes superiores o en la zona lateral destinada a instrucciones. Cuando ocupan el lugar de una instrucción anterior, esa instrucción se recupera al ocultar la guía. La zona de errores de Brute Force permanece disponible. Los relojes continúan activos.

## Archivos de esta iteración

- Assets/Scripts/Incidents/UI/MinigameGuide.cs y su .meta generado por Unity.
- Assets/Scripts/Incidents/UI/FieldUI.cs.
- Las ocho vistas en Assets/Scripts/Incidents/UI, para configurar la guía y comunicar observaciones.
- Assets/Scripts/Incidents/UI/CircuitRepairView.cs, para el marco de selección y la presentación de la pieza.
- Assets/Scripts/Incidents/UI/IncidentReportView.cs.
- Assets/Scripts/Roles/RoleTerminalUI.Design.cs.
- Assets/Editor/V753VisualPreview.cs.
- Este informe, AI_HANDOFF.md, PROJECT_STATUS.md y CHANGELOG_AI.md.
- Screenshots/V7_5_6_Guided.

## Auditoría de alcance

La comparación contra la base inicial confirma que los diffs de reglas, CooperativeIncident, pruebas de misión, tutorial global, paquetes, escenas, prefabs y audios coinciden con esa base. Se comprobaron 15 manejadores de entrada existentes sin modificaciones. La nueva guía lee resultados y no emite RPC ni escribe estado de misión. Network Routing conserva sus tres fases.

El cambio de Circuit Repair se concentra en su dibujo de selección. Sus manejadores de giro y comprobación, las rotaciones locales, las evaluaciones y el envío a autoridad se conservaron.

## Validaciones realizadas

- Tests/Mission/Run.ps1: 316 comprobaciones con stubs de Unity/Fusion.
- Compilación Unity 6000.3.9f1: completed, failed=false, compilationFailed=false, errors=[].
- ValidateAll8Views.Run(): 8_VIEWS_OK; catalog=OK.
- CyberDefenseValidation.Validate() y ValidateMissionNetworkBudget(): ejecutados sin excepción.
- Auditoría de reglas y manejadores de entrada: correcta. git diff --check pasa.
- Diez configuraciones de guía comprobadas en Play Mode, incluyendo las tres fases de Routing. Los paneles de guía quedan fuera de los rectángulos de tablero.
- Ocultar/reabrir la guía conserva el paso observado. Repetir la misma observación no avanza. Los marcos dejan pasar los raycasts.
- En Circuit Repair se compararon sprite, color y orientación antes y después de seleccionar la misma pieza. Coinciden y el marco de selección tiene el centro transparente.
- Time.timeScale permaneció en 1 durante las comprobaciones locales.
- 69 PNG a 1280×720, 1366×768 y 1920×1080, con dimensiones verificadas. Cada resolución contiene 22 vistas de minijuegos/tablet y un ejemplo de reintento de Routing.

Unity CLI y sus skills no se localizaron. Se utilizó Unity Pipeline directo con el descriptor local comprobado contra la ruta del proyecto. Se conservó el historial de consola. Durante el desarrollo se corrigió una referencia visual a boardRect que no existía en Signal Trace.

La ronda final de recompilación y capturas terminó sin errores nuevos de consola desde el cursor 1045. Pipeline detectó únicamente Main Editor. Se inspeccionaron las 69 capturas.

Las capturas de Play Mode usan los componentes reales con datos locales representativos. Los ejemplos de tickets y estados ayudan a revisar el layout y no constituyen una prueba de intercambio entre clientes.

## Pendientes manuales

- Recorrer la misión completa con ambos roles y dos clientes Fusion Shared + Voice.
- Comprobar la progresión de cada guía mientras la autoridad acepta o rechaza acciones reales, incluidos reintentos y reconexión.
- Confirmar el comportamiento de la tablet física y el cursor durante una partida.
- Revisar las traducciones ES/EN existentes en sesión y la lectura de textos dinámicos excepcionalmente largos.

Las capturas de esta entrega se guardan en [Screenshots/V7_5_6_Guided](../Screenshots/V7_5_6_Guided/).
