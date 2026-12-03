# V6.4 — 01: Validación estricta de microacciones

Fecha: 2026-12-02  
Rama: `feature/opencode-continuation`  
Estado: **COMPLETADO**

## 1. Causa raíz identificada
Al revisar `TutorialModels.cs`, `TutorialContext.cs`, `TutorialEngine.cs`, `TutorialDirector.cs`, `TutorialStepsGeneral.cs`, `TutorialStepsPentester.cs` y `TutorialStepsAdmin.cs`, se detectaron las siguientes debilidades de validación:
1. **`PEN_04_INPUT` y `ADM_03_CODE`** completaban el paso con cualquier texto no vacío (`ServerIdTyped` / `AdminTicketCodeTyped`), sin comprobar `ServerIdMatch` (`SRV-01`) ni `AdminTicketCodeMatch` (`TK-*`).
2. **`PEN_03`** (navegación por pestañas) permitía avanzar automáticamente al terminar el audio (`|| ctx.StepAudioFinished`) sin que el jugador cambiara de pestaña.
3. **`PEN_11_CLUES`** comprobaba `SqlMarkedCount == 3` en vez de verificar si las 3 filas marcadas eran válidas según las reglas de `SqlDiagnosisView` (`Mask() == 7`).
4. **`ADM_15`** permitía avanzar por `StepAudioFinished` en vez de esperar la confirmación real de red (`CurrentStep >= 3`).
5. **`TutorialEngine`** no tenía mecanismo de reversión (`RevertToStepId` / `RevertCondition`) si una selección previa dejaba de ser válida antes de confirmar.

## 2. Solución implementada
- **`Assets/Scripts/Incidents/UI/SqlDiagnosisView.cs`:** Expuesta la propiedad `IsValidSelection` basada directamente en la regla existente `Count() == Required && Mask() == 7`.
- **`Assets/Scripts/Tutorial/TutorialModels.cs` & `TutorialEngine.cs`:** Añadidos `RevertToStepId` y `RevertCondition` para recuperar el paso previo si una entrada/selección deja de ser válida antes de enviar, además de propiedades de contexto visual (`RequireHudVisible`, `RequirePlayerControl`, `RequireActiveTarget`).
- **`Assets/Scripts/Tutorial/TutorialContext.cs` & `TutorialDirector.cs`:** Calculados en `UpdateContext()` los campos reales `ServerIdMatch` (comparación con `m.Definition.serverId`), `SqlMarkedValid`, `AdminTicketCodeMatch` (comparación con `TicketRules.Code(...)`), `PhishingMarkedValid`, `HasCursorAvailable`, `HudVisible`, `HasPlayerControl` y `IsUiBlocking`.
- **`Assets/Scripts/Tutorial/TutorialStepsGeneral.cs`, `TutorialStepsPentester.cs`, `TutorialStepsAdmin.cs`:**
  - `GEN_07` exige `ctx.TabletVisible`; `GEN_08` y `GEN_09` exigen `TabletRequirement = Closed` y `RequireHudVisible = true`.
  - `PEN_03` exige `ctx.TabletVisible && ctx.TabletPageChangedThisStep` (sin auto-avance por audio).
  - `PEN_04_INPUT` exige `ctx.ServerIdMatch` (con `ErrorHint` si se introduce un ID erróneo) y `PEN_04` revierte a `PEN_04_INPUT` si se borra o invalida el texto.
  - `PEN_11_CLUES` exige `ctx.SqlMarkedValid` (con `ErrorHint` si se marcan 3 filas incorrectas) y `PEN_11` revierte a `PEN_11_CLUES` si deja de ser válido.
  - `ADM_03_CODE` exige `ctx.AdminTicketCodeMatch` (con `ErrorHint` si el código `TK-*` no coincide) y `ADM_03` revierte a `ADM_03_CODE` si deja de coincidir.
  - `ADM_15` exige `ctx.CurrentStep >= 3` (sin auto-avance por audio) y revierte a `ADM_15_OPT` si se pierde la selección.

## 3. Verificación
- **Compilación Unity:** `unity command script recompile` / `recompile_status` → `completed`, `compilationFailed: false`, `errors: []`.
- **Pruebas automatizadas:** `./Tests/Mission/Run.ps1` → **122/122 PASS** (con actualización de `MissionTests.cs` línea 235 para reflejar `TabletVisible=true` al abrir tablet en `GEN_07` y `TabletVisible=false` antes de `GEN_08`).
- **Siguiente paso:** **TASK_02 — Contexto visual de cada instrucción** (`V6_4_02_UI_CONTEXT.md`).
