# V7.4 — UI y UX de Network Routing

- **Contenedor**: `routingRoot` es hijo directo de `panel` en `RoleTerminalUI` (anchors `(.02, .01)` a `(.98, .85)`), sin Canvas adicional ni tablet nueva, protegido con `RectMask2D` en el tablero para evitar desbordamientos.
- **Elementos visibles**:
  - Cabecera `NETWORK ROUTING / ENRUTAMIENTO` y estado `FIJAS X/4 · INTENTOS Y/4`.
  - Cuatro botones de origen a la izquierda y cuatro de destino a la derecha.
  - Líneas de conexión en `linesLayer` detrás de los botones, con `raycastTarget = false` para no interceptar clics, recalculadas en `OnRectTransformDimensionsChange` y `Refresh`.
  - Selección activa en cian; conexiones pendientes en cian/azul; conexiones confirmadas en verde con `[FIJA]` e `interactable = false`; avisos de error en rojo.
  - Panel lateral con instrucciones breves, contador y botones `INICIAR`, `PROBAR CONEXIONES`, `LIMPIAR NO FIJAS` y `REINICIAR INTENTOS`.
  - Franja inferior de feedback claro.
- **Cooperación en Dashboard y HUD**: mientras el Administrador juega Network Routing, el HUD muestra su objetivo y el Dashboard del Pentester refleja `Network Routing: X/4` / intentos durante `CurrentStep == 1`.
- **Audio**: eventos `OnSfxCue` (`select`, `hit`, `error`, `win`) conectados a `RoleTerminalUI.PlayMinigameSfx` bajo el grupo `SFX`. Para futuras mejoras sonoras pueden producirse clips específicos de inserción de conector, pulso de comprobación y desbloqueo de ruta.
