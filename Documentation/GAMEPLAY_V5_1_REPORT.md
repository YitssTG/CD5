# Reporte Gameplay Update V5.1 — Fluidez y diseño sonoro

Fecha: 2026-12-01  
Rama: `feature/opencode-continuation`

## TASK_01 — Fluidez de Brute Force vertical

### Causa raíz identificada en `BruteForceView.cs`

1. **Dependencia de `Runner.SimulationTime` por frame:** `Refresh` calculaba `elapsed` usando `Runner.SimulationTime`, que avanza de forma discreta según el tick rate de Photon Fusion y provocaba microsaltos visuales entre ticks.
2. **Discontinuidad al reciclar letras (`frac * .5f` + orden de `slot`):** El desplazamiento vertical multiplicaba `frac` por `0.5f` y mantenía el signo invertido respecto al salto de `CenterSlot`, generando un salto de media celda cada vez que una letra cruzaba el umbral `.5`.
3. **Salto de fase al bloquear columnas:** Calcular `StartOffset + elapsed * ColumnSpeed(col, lockedCount)` hacía que al cambiar `lockedCount` de `n` a `n+1` las columnas restantes saltaran instantáneamente a una nueva posición.
4. **Reconstrucciones de layout y asignaciones por frame:** Se creaban cadenas (`ch.ToString()` y formatos de texto) cada frame aunque el estado/slot no hubiera cambiado.

### Correcciones aplicadas

- **Reloj local de renderizado (`Time.unscaledDeltaTime`):** `BruteForceView` sincroniza `colScrollPos[c]` al iniciar/cambiar `BruteSerial` o `BruteSeed`, y avanza `colScrollPos[c]` suavemente cada frame en `Update()` manteniendo la misma fórmula de velocidad (`BruteForceRules.ColumnSpeed`) y enviando exactamente `BruteForceRules.CenterSlot(colScrollPos[c])` en `RPC_BruteStop`.
- **Reciclaje continuo sin saltos:** Cada columna usa `RectMask2D`; las 7 filas hijas posicionan su `anchorMin`/`anchorMax` mediante `cellY = (VisibleRows - 1 - r - frac) * rowH` con `slot = centerSlot - (r - CenterRow)`.
- **Cero basura de memoria en `Update()`:** Cache estático de caracteres (`CharCache`), actualización de `.text`/`.color` solo cuando cambia `centerSlot` o el estado de bloqueo, y actualización de textos del panel derecho solo cuando cambia `stateKey` o `lastTimerTenths`.
- **Respuesta inmediata al pulsar `Espacio`/`Enter` o clic:** Destello instantáneo en la columna activa y la franja central (`inputFlashUntil`) + señal `OnSfxCue("select")`.

## TASK_02 — Integración de SFX TESIS

- Inventariados los 9 archivos `.wav` en `Assets/Sfx/sfx tesis/` (ver [SFX_MAPPING.md](file:///D:/UNITY/TesisCybersecurity/CB5/Documentation/SFX_MAPPING.md)).
- Ampliado `MissionPresentationConfig` (`Assets/Scripts/Incidents/UI/MissionPresentationConfig.cs`) y asignados los 9 `AudioClip` reales en `Assets/Resources/MissionPresentation.asset`.
- Integrados en `RoleTerminalUI.cs` (2D local: apertura/cierre de tablet y PC, botones, alertas, `OnSfxCue` de minijuegos, bucle de escáner en `Operating`, con guardas anti-repetición y cooldowns), `CyberButtonFeedback.cs` (2D en botones del frontend) y `MissionWorldPresentation.cs` (bucles 3D ambientales en `ServidorRed`, `ElectricHumAudio` y `ConsolaControl` sin duplicar `AudioSource`).

## Archivos modificados

- `Assets/Scripts/Incidents/UI/BruteForceView.cs`
- `Assets/Scripts/Incidents/UI/MissionPresentationConfig.cs`
- `Assets/Scripts/Incidents/UI/MissionWorldPresentation.cs`
- `Assets/Scripts/Roles/RoleTerminalUI.cs`
- `Assets/ThesisUI/Scripts/CyberButtonFeedback.cs`
- `Assets/Resources/MissionPresentation.asset`
- `Documentation/SFX_MAPPING.md`, `Documentation/GAMEPLAY_V5_1_REPORT.md`, `Documentation/AI_HANDOFF.md`, `Documentation/PROJECT_STATUS.md`, `Documentation/CHANGELOG_AI.md`

## Validación ejecutada

- `unity command script recompile` / `recompile_status`: **0 errores de compilación** (`compilationFailed: false`).
- `unity command console get`: **0 errores nuevos en consola** tras los cambios y tras Play Mode.
- `AgentScripts/AssignSfxTesis.cs`: **9/9 clips asignados** en `MissionPresentation.asset`.
- `CyberDefenseValidation.Validate()` y `ValidateMissionNetworkBudget()`: **OK**.
- `Tests/Mission/Run.ps1`: **86/86 PASS** (stubs de Fusion/Unity).
- `editor.playmode start` / `stop`: **0 errores nuevos en consola**.

## Pendientes

- Prueba subjetiva/auditiva en vivo del balance de volúmenes y prueba cooperativa con dos clientes del mismo build (Photon Fusion Shared + Photon Voice; MPPM excluido).
