# V6.1 — TASK_02: Eliminación de subtítulos del tutorial

Fecha: 2026-12-01  
Rama: `feature/opencode-continuation`  
Estado: **COMPLETADA**

## 1. Cambios realizados

- **`Assets/Scripts/Tutorial/TutorialSpotlightOverlay.cs`:**
  - Eliminada la barra de subtítulos inferior (`SubtitleBar`, `BuildSubtitleBar()`, `subtitleRect`, `subtitleBodyText`, `audioStatusText`) que transcribía la voz del instructor.
  - Conservados:
    - Narración del instructor (`TutorialVoicePlayer` + `TutorialVoiceCatalog` intactos).
    - Tarjeta compacta de instrucción breve (`InstructionCard`, `titleText`, `instructionText`).
    - Contador de paso / objetivo (`stepCounterText`).
    - Botón `Repetir` (`repeatButton` / `RepeatAudio()`).
    - Resaltados interactivos (4-quad scrim, marco cian pulsante y flecha).
  - Agregada propiedad `IsAudioPlaying` para permitir el seguimiento de estado de narración sin mostrar barra de subtítulos.
- **`Assets/Scripts/Tutorial/TutorialVoiceCatalog.cs` y `Assets/Resources/TutorialVoiceCatalog.asset`:**
  - Conservados intactos sin eliminar diálogos ni referencias.

## 2. Verificación realizada

- `unity command script recompile` / `recompile_status`: `completed`, `failed: false`, `compilationFailed: false`.
- `unity command console get --since 75 --level error`: `0` errores nuevos (`cursor: 83`).

## 3. Próximo paso

**TASK_03 — Rediseño visual de controles** (`Documentation/V6_1_03_CONTROL_VISUALS.md`).
