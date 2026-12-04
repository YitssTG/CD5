# V7.5.3 — 02. Pulido Visual de IP Tracker

## Alcance
Revisión visual y tipográfica de `Assets/Scripts/Incidents/UI/IpTrackerView.cs` dentro de `RoleTerminalUI`.

## Cambios verificados
- Uso de `FieldTerminalMono` y sprites compartidos (`panelTechB`, `cardGreen`, `cardCyan`, `cardSlate`) en la matriz 8×8, panel de IP objetivo, recuadro de ayuda/controles y botones de acción.
- Botón primario `INICIAR RASTREO` heredando estilo de `FieldUI.Style(..., true)` con texto blanco legible sobre fondo oscuro/borde verde.
- Marcador central de selección (`EN EL RECUADRO`) alineado con las 4 celdas de la ventana activa.

## Verificación
- `ValidateAll8Views.Run()`: `IpTrackerView.Build()` OK.
- Captura en Play Mode (`Screenshots/V7_5_3_Preview_IpTracker.png`): matriz 8×8, IP objetivo `192.168.001.042`, panel de controles y botones visibles sin superposiciones.
