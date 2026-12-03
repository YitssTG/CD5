# V6.1 — TASK_03: Rediseño visual de controles

Fecha: 2026-12-01  
Rama: `feature/opencode-continuation`  
Estado: **COMPLETADA**

## 1. Cambios realizados

- **`Assets/Scripts/Tutorial/TutorialModels.cs`:**
  - Agregado `TutorialControlPromptKind` (`None`, `MoveWasd`, `LookMouse`, `SprintShiftWasd`, `InteractE`, `VoiceV`, `TabletTab`) y propiedad `ControlPrompt` en `TutorialStepDefinition`.
- **`Assets/Scripts/Tutorial/TutorialControlPromptView.cs` (nuevo):**
  - Vista centrada en pantalla (`anchorMin/anchorMax = (0.5, 0.5)`) dentro del `CanvasScaler` (`1920x1080`, `matchWidthOrHeight = 0.5`) para adaptarse a distintas resoluciones sin bloquear clics ni cámara (`raycastTarget = false`, `CanvasGroup.blocksRaycasts = false`).
  - **Distribución real de teclado:**
    - `MoveWasd`: teclas `W` arriba y `A`, `S`, `D` abajo en T invertida.
    - `LookMouse`: indicador `◄ MOUSE ►`.
    - `SprintShiftWasd`: `SHIFT` + `W/A/S/D`.
    - `InteractE`: tecla `E`.
    - `VoiceV`: tecla `V`.
    - `TabletTab`: `TAB` + `F1` (cursor).
  - Iluminación en tiempo real al pulsar cada tecla mediante `Keyboard.current` y `Mouse.current`, barra de progreso para acciones continuas, confirmación verde `✓ COMPLETO` y animación suave de desvanecimiento (`alpha` 1 → 0).
- **`Assets/Scripts/Tutorial/TutorialInputTracker.cs`:**
  - `MoveAccumulatedSeconds` y `SprintAccumulatedSeconds` exigen desplazamiento real del jugador (`Vector3.Distance > 0.002f` cuando existe `playerTransform`) además de la entrada de movimiento.
- **`Assets/Scripts/Tutorial/TutorialSpotlightOverlay.cs` y `TutorialDirector.cs`:**
  - Integración de `TutorialControlPromptView` en `ShowStep`, `LateUpdate`, `Hide` y `NotifyStepCompleted`.
  - Sin scrim oscuro durante el entrenamiento de controles libres (`!hasHole` mantiene los 4 scrims en alfa 0).
- **`Assets/Scripts/Tutorial/TutorialStepsGeneral.cs`:**
  - Asignado `ControlPrompt` correspondiente en `GEN_02..GEN_07`.

## 2. Verificación realizada

- `unity command script recompile` / `recompile_status`: `completed`, `failed: false`, `compilationFailed: false`.
- `unity command console get --since 83 --level error`: `0` errores nuevos (`cursor: 91`).
- `Tests/Mission/Run.ps1`: **114/114 PASS** (con stubs de Engine/Fusion).

## 3. Próximo paso

**TASK_04 — Eliminar la dependencia de botones Continuar** (`Documentation/V6_1_04_ACTION_PROGRESS.md`).
