# V6.4 — 03: Corrección de superposiciones

Fecha: 2026-12-02  
Rama: `feature/opencode-continuation`  
Estado: **COMPLETADO**

## 1. Causa raíz identificada
1. En `TutorialSpotlightOverlay.cs`, `PositionCardNear` no comprobaba la posición de `arrowRect` ni la de `TutorialControlPromptView` (centrado en pantalla), pudiendo colocar la tarjeta encima de la flecha o de los indicadores de teclas.
2. `arrowRect` siempre se colocaba encima del elemento resaltado (`+ highlightFrame.sizeDelta.y * 0.5f + 22f`), recortándose en objetivos cercanos al borde superior (`HUD_OBJECTIVE`, `HUD_CONNECTION`, pestañas de la tablet).
3. Al cambiar de instrucción no se limpiaban explícitamente `activeUiTarget`/`activeWorldTarget`/`highlightFrame`/`arrowRect` antes de resolver el nuevo objetivo.
4. Sin target (`!hasHole`), `cardRect` usaba coordenadas fijas (`270f, 135f`).
5. No existía validación de `rect.width > 1 && rect.height > 1` y `CanvasGroup.alpha > 0.05f` antes de resaltar un elemento UI.

## 2. Solución implementada (`TutorialSpotlightOverlay.cs`)
- Añadidos `ClearTargetVisuals()` (limpia resaltados y flechas previas antes de cada paso o recuperación) e `IsUiTargetAvailable(RectTransform)` (verifica jerarquía activa, dimensiones válidas y `CanvasGroup.alpha`).
- Volteo automático de `arrowRect` (`▼` → `▲`) hacia abajo cuando el objetivo está cerca del borde superior (`yMax > canvasSize.y - 46f`).
- `PositionCardNear` evalúa 8 posiciones candidatas (abajo, arriba, derecha, izquierda y esquinas) descartando cualquier posición que se solape con el objetivo, la flecha o `TutorialControlPromptView` cuando está activo.
- Eliminadas las coordenadas fijas en `!hasHole` calculando el margen desde `cardRect.sizeDelta`.
- Soporte de `step.NonInvasive` para desactivar el oscurecimiento (`scrim`) en ayudas contextuales posteriores al entrenamiento estricto.

## 3. Verificación
- **Compilación Unity:** `recompile_status` → `completed`, `compilationFailed: false`, `errors: []`.
- **Pruebas automatizadas:** `./Tests/Mission/Run.ps1` → **122/122 PASS**.
- **Siguiente paso:** **TASK_04–07 — Narraciones, transiciones y entrenamiento estricto por rol** (`V6_4_04_GUIDED_TRAINING.md`).
