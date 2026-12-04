# V7.5.3 — 05. Pulido de Circuit Repair 5×5

## Alcance
Corrección de la relación de aspecto del tablero 5×5 y de los conectores direccionales sobre Fuente (`F`) y Destinos (`D`) en `Assets/Scripts/Incidents/UI/CircuitRepairView.cs`.

## Problemas corregidos
1. **Piezas estiradas/desproporcionadas al rotar 90°**: el contenedor del tablero tenía relación rectangular, lo que distorsionaba las casillas al girar. Se añadió `AspectRatioFitter` (`AspectMode.FitInParent`, `aspectRatio = 1f`) en `Circuit 5x5 board` dentro de `Circuit 5x5 container` para garantizar casillas 1:1 cuadradas en cualquier resolución.
2. **Conectores que ocultaban indicadores `F` y `D`**: los segmentos `pipeSegments` en celdas de Fuente y Destino cubrían desde el centro (`.50f`) hasta el borde (`.98f`), tapando los iconos de chip. Se ajustaron con `SetSegmentBounds(...)` para dibujarse únicamente en el borde exterior (`.76f..99f` / `.01f..24f`) cuando existe sprite de chip, manteniendo el icono y la insignia `F`/`D` (negrita, tamaño 20) totalmente visibles.

## Verificación
- `ValidateAll8Views.Run()`: `CircuitRepairView.Build()` OK.
- Captura en Play Mode (`Screenshots/V7_5_3_Preview_CircuitRepair.png`): tablero 5×5 perfectamente cuadrado, piezas proporcionadas, `F` y los 3 `D` sin obstrucciones y botón `COMPROBAR CIRCUITO` con contraste correcto.
