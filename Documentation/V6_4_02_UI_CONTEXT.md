# V6.4 — 02: Contexto visual de cada instrucción

Fecha: 2026-12-02  
Rama: `feature/opencode-continuation`  
Estado: **COMPLETADO**

## 1. Causa raíz identificada
`TutorialStepDefinition` definía `RequireTabletOpen`, `TabletRequirement`, `RequiredTabletPage`, `RequirePointer` y `RequireNearStation`, pero ni `TutorialEngine` ni `TutorialDirector` los evaluaban antes de iniciar la narración de un paso. Como consecuencia:
- Tras enseñar cómo abrir la tablet (`GEN_07`), el paso `GEN_08` (panel de objetivos del HUD) comenzaba a narrarse y resaltarse aunque la tablet siguiera abierta tapando el HUD.
- Pasos que requerían pestaña `TICKETS` (`RequiredTabletPage = 1`), cursor activo (`F1`) o proximidad a estación comenzaban su audio antes de que el jugador tuviera el contexto visible.

## 2. Solución implementada
- **`Assets/Scripts/Tutorial/TutorialModels.cs`:** Añadida `EffectiveTabletRequirement` y `HasVisualContext(TutorialContext ctx)` para validar de forma centralizada pausa, bloqueos de front-end, estado abierto/cerrado de tablet, pestaña requerida, disponibilidad de cursor, proximidad a estación, visibilidad del HUD y control del personaje.
- **`Assets/Scripts/Tutorial/TutorialEngine.cs`:** Añadido `IsWaitingForContext` y `PendingStep`. Un paso no dispara `OnStepStarted` (ni reproduce su audio) hasta que tanto `StartCondition` como `HasVisualContext` son verdaderos; además `AutoAdvanceOnAudioEnd` exige `HasVisualContext(Context)` para no avanzar mientras el jugador no ve la interfaz correspondiente.
- **`Assets/Scripts/Tutorial/TutorialSpotlightOverlay.cs`:**
  - Añadido `ShowContextRecovery(...)` para guiar al jugador a preparar el contexto previo (cerrar tablet con `TAB`, abrir tablet con `TAB`, cambiar a la pestaña requerida, activar cursor con `F1`, o acercarse a la estación) **sin reproducir anticipadamente el audio del paso**.
  - Añadido `SetErrorHint(string)` para mostrar retroalimentación breve en rojo cuando una entrada o selección no es válida.
  - Ampliado `ApplyEffectiveTargetAndPrompt()` con los estados `4` (cerrar tablet) y `5` (activar cursor `F1`).
- **`Assets/Scripts/Tutorial/TutorialDirector.cs`:** `SyncOverlayAndWorldMarker()` invoca `ShowContextRecovery` cuando `engine.IsWaitingForContext` es true y muestra `TutorialWorldMarker` si falta proximidad a la estación.

## 3. Verificación
- **Compilación Unity:** `recompile_status` → `completed`, `compilationFailed: false`, `errors: []`.
- **Pruebas automatizadas:** `./Tests/Mission/Run.ps1` → **122/122 PASS**.
- **Siguiente paso:** **TASK_03 — Corrección de superposiciones** (`V6_4_03_OVERLAP_FIX.md`).
