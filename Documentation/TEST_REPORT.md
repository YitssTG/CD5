# Test report — CyberDefenseCoop

Date: 2026-12-01. OpenCode IP Tracker stage. Branch `feature/opencode-continuation`. No success claimed before execution.

## Initial audit (before edits)

- Unity `unity status`: `6000.3.9f1`, `ready`, `consoleErrors=0`, `compilationFailed=false`.
- `recompile_status`: `completed`, `failed=false`.
- `CyberDefenseValidation.Validate()` before IP integration: passed.
- `Tests/Mission/Run.ps1` before harness fix: failed `CS0246 IpTrackerSettings`.
- No scene/prefab/GUID/package changes; no console clear.

## Backup

`AgentBackups/IpTrackerIntegration-20261201`: `RoleTerminalUI.cs`, `RoleTerminalUI.Design.cs`, `CooperativeIncidentIpTracker.cs`, `IpTrackerRules.cs`, `IpTrackerView.cs`, `SQLInjection.asset`, `Run.ps1`, `MissionTests.cs`, `EngineStubs.cs`. `Documentation` created after; no backup needed for new files.

## Planned after edits (to fill with results)

1. `unity command script recompile --project-path D:\UNITY\TesisCybersecurity\CB5`
2. `unity command script recompile_status ...`
3. `unity command console status ...` / `console get --level error`; no console clear.
4. `CyberDefenseValidation.Validate()`
5. `CyberDefenseValidation.ValidateMissionNetworkBudget()` / `RoleSystem <= 32768`
6. `./Tests/Mission/Run.ps1`
7. Tablet references: `RoleTerminalUI`, `RoleTerminalUI.Design`, `IpTrackerView`, `FieldTerminalMono`, `ReferenceUI`, `FieldUI`, `MissionPresentation`, `RoleSystem`, `SQLInjection`.
8. Play Mode visual `IP Tracker`, `IpStatusText`, timer/attempts/feedback, no external canvas, Admin-only, controls.
9. Two same-build clients SQL + Phishing if possible; `RPC_Ip*`, no `payload is too large`, no `AssertException`, no duplicate reward.
10. IP Tracker `.NET` tests: deterministic, target, incorrect, scroll/DataStart, `Gates`, `requireForRecovery`, reset, SQL, Phishing.

## Current results

- Edits applied; **validation not yet executed**. No success claimed.
- Exact blocker: none recorded yet.


## Resultados ejecutados por Claude (2026-12-01)

| Prueba | Resultado |
|---|---|
| Compilacion forzada de Unity | 0 errores (7 advertencias antiguas ajenas) |
| `CyberDefenseValidation.Validate()` | Sin excepcion |
| `CyberDefenseValidation.ValidateMissionNetworkBudget()` | Sin excepcion |
| Reglas IP Tracker, 80.000 semillas en 4 tamanos | 0 fallos (existencia, unicidad, alcanzabilidad, rango, determinismo) |
| Posiciones del objetivo en 200 partidas 8x8 | 64 de 64 distintas |
| `Tests/Mission/Run.ps1` (primera ejecucion) | 57 PASS, 1 FAIL: `cooperative phishing path reaches educational summary` |
| `Tests/Mission/Run.ps1` (tras corregir roles en la prueba) | 73 PASS, 0 FAIL, exit 0 |

Causa del fallo: roles intercambiados por una prueba anterior; la prueba enviaba acciones del Administrador con el Pentester. El backend las rechazo bien. Corregida la prueba, no el juego.

**Pendiente (no ejecutado):** Play Mode, tablet fisica, dos clientes SQL, dos clientes Phishing, Photon Voice, latencia/desconexion reales.

### Etapa 2 (2026-12-01)

| Prueba | Resultado |
|---|---|
| `RoleTerminalUI.Build()` en escena de preview (antes del fix) | FALLO: `IndexOutOfRangeException` en `PhishingMemoryArt.Get` (PhishingMemoryArt.cs:12) via `PhishingMemoryView.Button` |
| `PhishingMemoryArt.Get(0..8)` aislado (antes) | 9/9 fallan; `sprites.Length == 0` al cargar el asset |
| Mismo `Build()` tras el fix | OK; IP Tracker dentro del panel, sin canvas propio |
| Capa visual de `IpTrackerView` (preview) | Celdas del recuadro = IP objetivo; `DataStart` consistente con offset fraccionario; todas de 3 digitos |
| Consola tras compilar | 0 errores |

Limite: estas pruebas se ejecutaron en el Editor con objetos de preview; no sustituyen Play Mode ni dos clientes.
