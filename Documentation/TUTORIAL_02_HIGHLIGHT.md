# TUTORIAL 02 — Spotlight, resaltado y bloqueo selectivo (FASE 02)

Fecha: 2026-12-01  
Rama: `feature/opencode-continuation`  
Estado de la fase: **COMPLETADA**

## 1. Archivos creados

- [TutorialTargetRegistry.cs](file:///D:/UNITY/TesisCybersecurity/CB5/Assets/Scripts/Tutorial/TutorialTargetRegistry.cs): registro desacoplado de objetivos UI (`RectTransform`) y 3D (`Transform`) por identificador lógico, con limpieza automática de referencias nulas o inactivas.
- [TutorialSpotlightOverlay.cs](file:///D:/UNITY/TesisCybersecurity/CB5/Assets/Scripts/Tutorial/TutorialSpotlightOverlay.cs): overlay adaptativo (`Canvas` `ScreenSpaceOverlay`, `sortingOrder = 390` por debajo del menú de pausa `400`) con:
  - 4 paneles oscuros (`ScrimTop/Bottom/Left/Right`) que rodean el `RectTransform` objetivo sin bloquear clics sobre el elemento resaltado.
  - Recuadro luminoso animado (`#38CDE8`) + flecha direccional animada.
  - Tarjeta compacta de instrucción posicionada dinámicamente cerca del objetivo y acotada a los bordes de pantalla, con botones `Repetir`, `Continuar ›` (solo en pasos con `AllowManualContinue`) y `Omitir` (solo cuando el rol ya completó el tutorial).
  - Cálculo en tiempo real desde `GetWorldCorners` + `RectTransformUtility.ScreenPointToLocalPointInRectangle` (sin coordenadas fijas).
- [TutorialWorldMarker.cs](file:///D:/UNITY/TesisCybersecurity/CB5/Assets/Scripts/Tutorial/TutorialWorldMarker.cs): marcador 3D pulsante (`LineRenderer` circular cian) sobre estaciones del escenario (`Server01`, `ConsolaAdmin`).
- [TutorialGate.cs](file:///D:/UNITY/TesisCybersecurity/CB5/Assets/Scripts/Tutorial/TutorialGate.cs): puente estático para consultar `IsActionAllowed(actionTag)` y `FreezeMinigameTimer` manteniendo `ESC`/pausa siempre habilitados.

## 2. Decisiones técnicas

- Se eligió un scrim de 4 rectángulos alrededor del hueco del `RectTransform` objetivo en lugar de un shader/stencil personalizado para garantizar compatibilidad total con URP y permitir interacción directa con el botón resaltado mediante `raycastTarget` selectivo.
- `sortingOrder = 390` garantiza que `HeatSessionUI` (`sortingOrder = 400`) siempre pueda abrirse encima con `Escape`.

## 3. Pruebas ejecutadas y resultados reales

- `unity command script recompile` / `recompile_status`: `completed`, `failed: false`, `compilationFailed: false`.
- `unity command console get -- --since 1009 --level error`: `0` errores nuevos (`consoleErrors: 0`).

## 4. Errores conocidos y limitaciones

- En FASE 02 los componentes visuales quedan compilados y listos; el registro de los `RectTransform` concretos del HUD, tablet y minijuegos se conecta en FASE 03, FASE 04 y FASE 05.

## 5. Próximo paso exacto

- **FASE 03 — Controles básicos y navegación (`TUTORIAL_03_CONTROLS.md`):** implementar los 9 pasos generales (`GEN_01` a `GEN_09`: bienvenida, WASD, cámara mouse, carrera Shift, interacción E, voz V, tablet TAB/F1, objetivos HUD y estabilidad/conexión) con detección real de movimiento, rotación de cámara, voz y apertura de tablet.
