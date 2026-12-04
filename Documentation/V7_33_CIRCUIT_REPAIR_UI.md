# V7.5 — UI y UX de Circuit Repair

- **Integración en tablet**: `circuitRoot` es hijo directo de `panel` en `RoleTerminalUI` (anchors `(.02, .01)` a `(.98, .85)`), sin Canvas adicional y con `RectMask2D` en el tablero 5×5.
- **Diseño propio**:
  - Cabecera `CIRCUIT REPAIR / CIRCUITO 5x5` y contador `DESTINOS X/3 · PIEZAS Y/25`.
  - 25 botones táctiles con segmentos direccionales (`Center`, `North`, `East`, `South`, `West`) con `raycastTarget = false` y rotación interpolada en `Update()`.
  - Piezas apagadas en tono neutro/oscuro; piezas con señal desde la fuente iluminadas en cian (y verde al completarse); fuente `F` en verde y destinos `D` diferenciados en rojo/cian según su estado de energía.
  - Panel lateral con instrucciones breves, métricas en vivo (`Destinos activos`, `Piezas con señal`, `Extremos abiertos`) y botones `INICIAR`, `COMPROBAR CIRCUITO`, `REINICIAR TABLERO`.
  - Franja inferior de feedback claro.
- **Cooperación en Dashboard**: mientras el Pentester realiza Inspection o Signal Trace, su tablero muestra el estado del Administrador (`Network Routing` -> `Circuit Repair en curso` -> `Circuit Repair 5x5 completo`).
