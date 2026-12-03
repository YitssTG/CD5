# V6.1 — TASK_05: Auditoría funcional del flujo real del tutorial

Fecha: 2026-12-01  
Rama: `feature/opencode-continuation`  
Estado: **COMPLETADA**

## 1. Hallazgos de la auditoría del flujo real

Al contrastar `TutorialDirector`, `TutorialSteps*` contra `CooperativeIncident.cs`, `SqlInjectionFlow.cs` y `RoleTerminalUI.cs`, se detectaron y corrigieron los siguientes desajustes:

1. **Orden imposible de `COOP_01..COOP_07`:**
   - Anteriormente, `TutorialDirector.StartQueueForRole()` agregaba `COOP_01..COOP_07` al final de la cola, después de `PEN_13` / `ADM_15` (`IsInPhishing`).
   - Esto impedía que `COOP_01` (confirmación previa a la misión) se ejecutara antes de `MissionPhase.Active` y dejaba `COOP_02..COOP_06` (etapas de SQL Injection) bloqueados hasta después de iniciar Phishing.
   - **Solución:** `StartQueueForRole()` ahora construye la cola en el orden real: `GEN_01..09` → `PreMissionRole` (`PEN_01..03` / `ADM_01..02`) → `COOP_01` → `InMissionContextual` del rol intercalado con `COOP_02..07`.
2. **`PEN_05` completaba en falso y apuntaba al botón equivocado:**
   - `IsInBruteForce` ya era `true` apenas `ServerIdentified` era `true` con la tablet abierta; además apuntaba a `TABLET_PRIMARY_ACTION` cuando `BruteForceView` ya estaba activo con `BRUTE_STOP_BTN` (`INICIAR`).
   - **Solución:** `PEN_05` ahora apunta a `BRUTE_STOP_BTN`, exige `!ctx.BruteRunning` para iniciar y se completa con `BruteRunning || BruteForceFirstHit || BruteForceSolved`.
3. **Condiciones reales por etapa (`CurrentStep`):**
   - `PEN_11` (`CurrentStep == 1` → `>= 2`), `PEN_12` (`CurrentStep == 2` → `>= 3 || TicketSubmitted`), `ADM_03` (`TicketState == Submitted && !TicketUnlocked` → `TicketUnlocked`), `ADM_04` (`TicketUnlocked` → `CurrentStep >= 4`), `ADM_10` (`CurrentStep == 4` → `>= 5`), `ADM_11..13` (`MemoryStarted`, `MemoryInputPhase`, `MemorySolved`).

## 2. Mapa del flujo real (44 audios conservados, sin audios inventados)

### Fase Pre-Misión Básica (`MissionPhase.Tutorial`, Ambos roles)
| Paso | Audio | Interfaz / Target | Condición de inicio | Condición de finalización | Siguiente |
|---|---|---|---|---|---|
| `GEN_01` | `GEN_01` | Tarjeta tutorial | Inicio de sesión/rol | Fin de narración (`AutoAdvanceOnAudioEnd`) | `GEN_02` |
| `GEN_02` | `GEN_02` | Centro `WASD` | Inmediato | Desplazamiento real (`>= 0.75s`) | `GEN_03` |
| `GEN_03` | `GEN_03` | Centro `MOUSE` | Inmediato | Rotación de cámara (`>= 25°`) | `GEN_04` |
| `GEN_04` | `GEN_04` | Centro `SHIFT+WASD` | Inmediato | Carrera real (`>= 0.45s`) | `GEN_05` |
| `GEN_05` | `GEN_05` | Centro `E` | Inmediato | Pulsación de `E` / `interact` | `GEN_06` |
| `GEN_06` | `GEN_06` | Centro `V` + `HUD_TEAMMATE_VOICE` | Inmediato | Mantener `V` (`>= 0.35s`) | `GEN_07` |
| `GEN_07` | `GEN_07` | Centro `TAB / F1` | Inmediato | Abrir/alternar Tablet | `GEN_08` |
| `GEN_08` | `GEN_08` | `HUD_OBJECTIVE` | Inmediato | Fin de narración | `GEN_09` |
| `GEN_09` | `GEN_09` | `HUD_CONNECTION` | Inmediato | Fin de narración | `PEN_01` / `ADM_01` |

### Fase Pre-Misión de Rol (`MissionPhase.Tutorial`)
| Rol | Paso | Audio | Target | Condición de inicio | Condición de finalización | Siguiente |
|---|---|---|---|---|---|---|
| Pentester | `PEN_01` | `PEN_01` | Tarjeta | Tras `GEN_09` | Fin de narración | `PEN_02` |
| Pentester | `PEN_02` | `PEN_02` | `WORLD_SERVER_01` | Tras `PEN_01` | `IsNearStation` | `PEN_03` |
| Pentester | `PEN_03` | `PEN_03` | `TABLET_TABS` | `TabletVisible \|\| Active` | `TabletPageChangedThisStep \|\| StepAudioFinished` | `COOP_01` |
| Admin | `ADM_01` | `ADM_01` | Tarjeta | Tras `GEN_09` | Fin de narración | `ADM_02` |
| Admin | `ADM_02` | `ADM_02` | `WORLD_CONSOLE_ADMIN` | Tras `ADM_01` | `IsNearStation` | `COOP_01` |
| Ambos | `COOP_01` | `COOP_01` | Tarjeta | Fin Pre-Misión Rol | `StepAudioFinished \|\| MissionPhase.Active` (envía `ConfirmTutorial`) | Contextual |

### Fase En Misión (`MissionPhase.Active`, SQL Injection → Phishing)
- **Pentester:** `PEN_04` (`!ServerIdentified` → `ServerIdentified`) → `PEN_05` (`BRUTE_STOP_BTN` → `BruteRunning`) → `PEN_06..09` (`BRUTE_CENTER_BAND` / `BRUTE_ACTIVE_COL` / `BRUTE_STOP_BTN`, timer protegido hasta `BruteForceFirstHit`) → `PEN_10` (`BruteForceSolved`) → `PEN_11` (`SQL_DIAGNOSIS_PANEL` → `CurrentStep >= 2`) → `PEN_12` (`TABLET_PRIMARY_ACTION` → `CurrentStep >= 3 || TicketSubmitted`) → `COOP_02` (`HUD_TEAMMATE_VOICE`) → `COOP_03` (`CurrentStep == 2..3`) → `COOP_04` (`CurrentStep == 4`) → `COOP_05` (`CurrentStep == 5`) → `COOP_06` (`Verification`) → `COOP_07` (`Resolved || IsInPhishing`) → `PEN_13` (`PHISHING_INSPECT_PANEL`).
- **Administrador:** `COOP_02` (`HUD_TEAMMATE_VOICE`) → `ADM_03` (`TicketState == Submitted && !TicketUnlocked` → `TicketUnlocked`) → `ADM_04` (`TicketUnlocked` → `CurrentStep >= 4`) → `ADM_05..08` (`IP_TRACKER_*`, timer protegido) → `ADM_09` (`IpTrackerSolved`) → `ADM_10` (`CurrentStep == 4` → `CurrentStep >= 5`) → `ADM_11` (`SIMON_START_BTN` → `MemoryStarted`) → `ADM_12` (`SIMON_GRID` → `MemoryInputPhase`) → `ADM_13` (`SIMON_ROUND_BAR` → `MemorySolved`) → `ADM_14` (`HUD_OBJECTIVE`) → `COOP_06` → `COOP_07` → `ADM_15` (`TABLET_PRIMARY_ACTION` en Phishing).

## 3. Verificación realizada

- `unity command script recompile` / `recompile_status`: `completed`, `failed: false`, `compilationFailed: false`.
- `unity command console get --since 91 --level error`: `0` errores nuevos (`cursor: 99`).
- `Tests/Mission/Run.ps1`: **114/114 PASS** (con stubs de Engine/Fusion).

## 4. Próximo paso

**TASK_06 — Spotlight preciso y liberación segura de temporizadores** (`Documentation/V6_1_06_SPOTLIGHT.md`).
