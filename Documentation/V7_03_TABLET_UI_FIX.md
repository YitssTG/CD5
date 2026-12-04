# V7.03 — Corrección de franja inferior de tablet

## Causa verificada en código

`RoleTerminalUI.Design.cs` creaba `Device footer` entre y=.001 y .018 del panel de 900 unidades: 15,3 unidades de alto, fuente 14 con `FieldUI.Text` autoajustable hasta 11,2. La barra de progreso ocupaba y=.015–.045 y cruzaba la franja. En la tablet 3D (`TabletPresentation`, WorldSpace 1440x900, ancho físico .26 m, foco .42 m) esos caracteres se proyectan aún más pequeños. El `RectMask2D` del panel y `NoWrap` ausente permitían recorte/encogimiento. La UI de minijuego puede ocupar el borde inferior. No hay `LayoutGroup` en este footer: el problema está en las anclas y fuente del texto generado.

## Cambio acotado

- Footer funcional abreviado sin perder atajos: `TAB Guardar · F1 Cursor · F2 Chat · F3 Equipo`; 27 pt fijos, blanco, línea única, alineación vertical central; área x=.04–.96, y=.015–.07.
- Barra de progreso trasladada a x=.04–.61, y=.08–.11; error a x=.04–.57, y=.12–.165. La barra no cubre el botón secundario (x=.65–.96); error queda bajo el identificador (y=.17–.24).
- Footer oculto solo durante vistas de minijuego que usan esa zona (SQL/Brute/Memory, Phishing, IP). Las pestañas de tickets, historial, tutorial y operaciones estándar conservan el footer.
- Sin cambios en `TabletPresentation`, `FieldUI`, Canvas, vistas, sprites, .meta o misiones. Respaldo en `AgentBackups/V7-Tablet-20261203/`.

## Verificación pendiente

Inspeccionar Game View con tablet física de ambos roles en operaciones/tickets/historial/tutorial y minijuegos a 1280x720, 1920x1080 y 1366x768. Comprobar que la línea no llega a `Ellipsis`, los botones permanecen clicables y el texto es legible a distancia real. Unity CLI no pudo conectar al Editor en este entorno (`STATUS_DESCRIPTOR_UNREADABLE`); por tanto no se afirma validación visual. Si la proyección sigue demasiado pequeña, ajustar tamaño físico/foco de pantalla con evidencia de cámara, sin aumentar ciegamente toda la UI.
