# V6.5 — Auditoría UI/UX

## Método y límite

Se inspeccionaron los constructores y condiciones de visibilidad de `RoleTerminalUI` y su parcial `Design`, `TabletPresentation`, `MissionHudView`, `SqlDiagnosisView`, `PhishingInspectionView`, `BruteForceView`, `IpTrackerView`, `PhishingMemoryView`, `HeatSessionUI` y `TutorialSpotlightOverlay`. La ventana Unity `CB5 - Menu` fue detectada por Computer Use, pero estaba minimizada: `activate_window` agotó tiempo y `get_window_state` no encontró superficie de captura. Después Unity CLI capturó la Game View de Menu a 1280×720: `Screenshots/V6_5_menu.png`. La bienvenida es legible y no presenta cortes evidentes en esa resolución. **No hay inspección visual del gameplay ni de tablet/minijuegos ejecutada en V6.5.** Las imágenes de reportes previos no se presentan como evidencia actual.

## Evaluación por interfaz

| Interfaz | Estado por código | Riesgo / comprobación visual pendiente |
|---|---|---|
| Gameplay/HUD | El overlay usa canvas 390, pausa 400; GEN_08/09 exigen tablet cerrada. | Verificar contraste, target HUD real, ausencia de corte en 16:9 y portátil 1366×768. |
| Tablet Pentester | TAB/F1, páginas 0..3, mini juegos en Operaciones; `TutorialTargetRegistry` vincula campo, botón y vistas. | El panel puede estar en pantalla física WorldSpace; confirmar que marco/flecha siguen su proyección cuando cámara y jugador se mueven. |
| Tablet Admin / consola | `OpenLocalTerminal` elige Tickets para Admin; IP está en Operaciones. Recuperación indica pestaña requerida. | Confirmar que se ve la pestaña TICKETS cuando llega reporte y que después la ayuda conduce a OPERACIONES sin cursor inaccesible. |
| Tickets | Formulario exige 4 campos y evidencias; comentario opcional. Admin ve código/reporte. | Verificar tamaños de tarjetas y que el mensaje de devolución nuevo no se corte ni quede detrás de botones. |
| Brute Force | Cinco columnas, máscara de recorte, franja y botón. | Medir tarjeta/scrim durante PEN_06..09 y si la letra activa queda visible a distinta escala. |
| SQL Diagnosis | Matriz y pista lateral; selección inválida no completa la ayuda estricta histórica. | Comprobar que la pista y el feedback no se tapan; color verde de 3 marcas no debe parecer “correcto” si máscara inválida. |
| IP Tracker | IP objetivo, matriz, selector y botón registrados como targets. | Revisar desplazamiento con spotlight y que la tarjeta no cubra la IP; confirmar ratón/teclado con tablet física. |
| Simón Dice | 5×5 y 3 barras de ronda; ayuda posterior no invasiva. | Comprobar lectura de secuencia mientras la tarjeta está visible; evitar voz durante secuencia. |
| Phishing Inspector | Cinco líneas, guía, feedback y botón; V6.5 valida tip contra máscara de misión. | El contador ya no pasa a verde por cualquier 4; sólo verde tras confirmación de misión. Comprobar contraste en Game View. |
| Pausa | Overlay bajo menú y `SetPaused` pausa voz. | Probar Escape durante cada audio/minijuego y regreso exacto sin reiniciar ni abrir tablet por accidente. |

## Corrección visual concreta

En `PhishingInspectionView.Refresh`, el contador pasaba a verde cuando `n==4` aunque la máscara fuera incorrecta. Ahora permanece cian hasta que la misión confirma el diagnóstico (`CurrentStep > 0`), sin revelar cuál de las cuatro marcas es errónea. Su aspecto final sigue pendiente de Game View.

## Matriz mínima para inspección manual

Capturar cada interfaz a 1920×1080 y 1366×768, con tablet abierta/cerrada, cursor F1 encendido/apagado, Escape abierto/cerrado y target activo/deshabilitado. Marcar si tarjeta, flecha, target y botón están simultáneamente visibles y clicables. Incluir Brute, IP y Simón durante animación, no sólo en estado inicial.
