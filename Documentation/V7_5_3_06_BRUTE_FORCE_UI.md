# V7.5.3 — 06. Pulido de Brute Force UI

## Alcance
Revisión de `Assets/Scripts/Incidents/UI/BruteForceView.cs`: alineación del recuadro central de acierto, tipografía y legibilidad.

## Estado verificado
- **Recuadro central de acierto**: `centerBand` se posiciona exactamente en `bandY = colY + BruteForceRules.CenterRow * bandH` con altura `bandH = colH / BruteForceRules.VisibleRows`, abarcando las 5 columnas (`.038f`, ancho `.515f`) con marco cian (`targetFrame[0..3]`) y retículas laterales (`reticleRing`).
- **Tipografía y contraste**: títulos, temporizador, intentos y botones (`INICIAR`, `CERRAR`) usan `FieldTerminalMono` y contraste claro sobre fondos oscuros.

## Verificación
- `ValidateAll8Views.Run()`: `BruteForceView.Build()` OK.
- Captura en Play Mode (`Screenshots/V7_5_3_Preview_BruteForce.png`): franja central alineada exactamente con la fila central (`D I N S X`).
