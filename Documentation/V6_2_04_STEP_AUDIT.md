# V6.2 — 04: Auditoría individual de las 44 instrucciones

Fecha: 2026-12-01  
Rama: `feature/opencode-continuation`  
Estado: **COMPLETADO**

## 1. Mejoras estructurales aplicadas para evitar bloqueos e instrucciones adelantadas

1. **`SkipCondition` en `TutorialStepDefinition` y `TutorialEngine`:**
   - Si un jugador (o su compañero) ya superó una etapa de la misión antes de que la cola del tutorial alcance ese paso contextual, `EnterStep()` y `Tick()` evalúan `SkipCondition` mientras esperan `StartCondition` y saltan el paso superado **sin reproducir su audio** ni mostrar instrucciones obsoletas.
2. **Corrección de `COOP_01`:**
   - Anteriormente `CompletionCondition` incluía `|| ctx.MissionPhase == MissionPhase.Active`. Al iniciarse ahora el tutorial en `MissionPhase.Active`, `COOP_01` se habría autocompletado en 1 frame cortando su audio. Se ajustó a `ctx => ctx.StepAudioFinished` con `AutoAdvanceOnAudioEnd = true`.
3. **Controles visuales centrados y sin botón `Continuar` ni subtítulos:**
   - `TutorialControlPromptView` permanece centrado (`anchor = (0.5, 0.5)`, `anchoredPosition = (0, -10)`), no bloqueante (`blocksRaycasts = false`), con confirmación verde y fade-out.
   - Los 44 pasos tienen `AllowManualContinue == false` y no existe barra inferior de subtítulos.

## 2. Tabla de auditoría de los 44 pasos

### Generales (`GEN_01..GEN_09`, Ambos roles)
| ID | Audio | Target / Prompt | Inicio | Finalización | Resultado |
|---|---|---|---|---|---|
| `GEN_01` | `GEN_01` | Tarjeta | Inicio simulación (`Active` + controlable) | `AutoAdvanceOnAudioEnd` | OK |
| `GEN_02` | `GEN_02` | Centro `WASD` | Secuencial | `MoveAccumulatedSeconds >= 0.75f` | OK |
| `GEN_03` | `GEN_03` | Centro `MOUSE` | Secuencial | `LookAccumulatedDegrees >= 25f` | OK |
| `GEN_04` | `GEN_04` | Centro `SHIFT+WASD` | Secuencial | `SprintAccumulatedSeconds >= 0.45f` | OK |
| `GEN_05` | `GEN_05` | Centro `E` | Secuencial | `InteractedThisStep` | OK |
| `GEN_06` | `GEN_06` | Centro `V` + `HUD_TEAMMATE_VOICE` | Secuencial | `VoiceHeldSeconds >= 0.35f` | OK |
| `GEN_07` | `GEN_07` | Centro `TAB / F1` | Secuencial | `TabletToggledThisStep \|\| TabletVisible` | OK |
| `GEN_08` | `GEN_08` | `HUD_OBJECTIVE` | Secuencial | `AutoAdvanceOnAudioEnd` | OK |
| `GEN_09` | `GEN_09` | `HUD_CONNECTION` | Secuencial | `AutoAdvanceOnAudioEnd` | OK |

### Pentester (`PEN_01..PEN_13`)
| ID | Audio | Target | Inicio | Skip si superado | Finalización |
|---|---|---|---|---|---|
| `PEN_01` | `PEN_01` | Tarjeta | Secuencial | — | `AutoAdvanceOnAudioEnd` |
| `PEN_02` | `PEN_02` | `WORLD_SERVER_01` | Secuencial | — | `IsNearStation` |
| `PEN_03` | `PEN_03` | `TABLET_TABS` | `TabletVisible \|\| Active` | — | `TabletPageChangedThisStep \|\| StepAudioFinished` |
| `PEN_04` | `PEN_04` | `TABLET_PRIMARY_ACTION` | `Active && !IsInPhishing && !ServerIdentified` | `IsInPhishing \|\| ServerIdentified \|\| CurrentStep >= 1` | `ServerIdentified` |
| `PEN_05` | `PEN_05` | `BRUTE_STOP_BTN` | `ServerIdentified && !BruteForceSolved && !BruteRunning` | `IsInPhishing \|\| BruteForceSolved \|\| CurrentStep >= 1 \|\| BruteRunning` | `BruteRunning \|\| BruteForceFirstHit \|\| BruteForceSolved` |
| `PEN_06` | `PEN_06` | `BRUTE_CENTER_BAND` | `IsInBruteForce && !BruteForceSolved` | `IsInPhishing \|\| BruteForceSolved \|\| CurrentStep >= 1` | `BruteForceFirstHit \|\| BruteForceSolved \|\| StepAudioFinished` |
| `PEN_07` | `PEN_07` | `BRUTE_ACTIVE_COL` | `IsInBruteForce && !BruteForceSolved && !BruteForceFirstHit` | `IsInPhishing \|\| BruteForceFirstHit \|\| BruteForceSolved \|\| CurrentStep >= 1` | `BruteForceFirstHit \|\| BruteForceSolved \|\| StepAudioFinished` |
| `PEN_08` | `PEN_08` | `BRUTE_STOP_BTN` | `IsInBruteForce && !BruteForceSolved && !BruteForceFirstHit` | `IsInPhishing \|\| BruteForceFirstHit \|\| BruteForceSolved \|\| CurrentStep >= 1` | `BruteForceFirstHit \|\| BruteForceSolved \|\| StepAudioFinished` |
| `PEN_09` | `PEN_09` | `BRUTE_STOP_BTN` | `IsInBruteForce && !BruteForceSolved` | `IsInPhishing \|\| BruteForceSolved \|\| CurrentStep >= 1` | `BruteForceFirstHit \|\| BruteForceSolved` |
| `PEN_10` | `PEN_10` | Tarjeta | `IsInBruteForce && !BruteForceSolved` | `IsInPhishing \|\| BruteForceSolved \|\| CurrentStep >= 1` | `BruteForceSolved` |
| `PEN_11` | `PEN_11` | `SQL_DIAGNOSIS_PANEL` | `IsInSqlDiagnosis && CurrentStep == 1` | `IsInPhishing \|\| CurrentStep >= 2` | `!IsInSqlDiagnosis \|\| CurrentStep >= 2` |
| `PEN_12` | `PEN_12` | `TABLET_PRIMARY_ACTION` | `!IsInPhishing && CurrentStep == 2` | `IsInPhishing \|\| CurrentStep >= 3 \|\| TicketSubmitted` | `CurrentStep >= 3 \|\| TicketSubmitted` |
| `PEN_13` | `PEN_13` | `PHISHING_INSPECT_PANEL` | `IsInPhishing && CurrentStep <= 1` | `IsInPhishing && CurrentStep >= 2` | `IsInPhishing && (CurrentStep >= 2 \|\| StepAudioFinished)` |

### Administrador (`ADM_01..ADM_15`)
| ID | Audio | Target | Inicio | Skip si superado | Finalización |
|---|---|---|---|---|---|
| `ADM_01` | `ADM_01` | Tarjeta | Secuencial | — | `AutoAdvanceOnAudioEnd` |
| `ADM_02` | `ADM_02` | `WORLD_CONSOLE_ADMIN` | Secuencial | — | `IsNearStation` |
| `ADM_03` | `ADM_03` | `TABLET_PRIMARY_ACTION` | `!IsInPhishing && CurrentStep == 3 && Submitted && !Unlocked` | `IsInPhishing \|\| CurrentStep >= 4 \|\| TicketUnlocked` | `TicketUnlocked \|\| CurrentStep >= 4` |
| `ADM_04` | `ADM_04` | `TABLET_PRIMARY_ACTION` | `!IsInPhishing && CurrentStep == 3 && TicketUnlocked` | `IsInPhishing \|\| CurrentStep >= 4 \|\| Accepted` | `CurrentStep >= 4 \|\| TicketState == Accepted` |
| `ADM_05..08` | `ADM_05..08` | `IP_TRACKER_*` | `IsInIpTracker && !IpTrackerSolved` | `IpTrackerSolved \|\| IsInPhishing \|\| CurrentStep >= 5` | `IpTrackerSolved \|\| StepAudioFinished` (`FreezeMinigameTimer = true`) |
| `ADM_09` | `ADM_09` | `IP_TRACKER_PRIMARY_BTN` | `IsInIpTracker && !IpTrackerSolved` | `IpTrackerSolved \|\| IsInPhishing \|\| CurrentStep >= 5` | `IpTrackerSolved` |
| `ADM_10` | `ADM_10` | `TABLET_PRIMARY_ACTION` | `!IsInPhishing && IpTrackerSolved && CurrentStep == 4` | `IsInPhishing \|\| CurrentStep >= 5 \|\| Contained` | `CurrentStep >= 5 \|\| IncidentStage == Contained` |
| `ADM_11` | `ADM_11` | `SIMON_START_BTN` | `IsInMemory && !MemorySolved && !MemoryStarted` | `IsInPhishing \|\| MemoryStarted \|\| MemorySolved \|\| CurrentStep >= 6` | `MemoryStarted \|\| MemorySolved` |
| `ADM_12` | `ADM_12` | `SIMON_GRID` | `IsInMemory && !MemorySolved` | `IsInPhishing \|\| MemorySolved \|\| CurrentStep >= 6` | `MemoryInputPhase \|\| MemorySolved \|\| StepAudioFinished` |
| `ADM_13` | `ADM_13` | `SIMON_ROUND_BAR` | `IsInMemory && !MemorySolved` | `IsInPhishing \|\| MemorySolved \|\| CurrentStep >= 6` | `MemorySolved` |
| `ADM_14` | `ADM_14` | `HUD_OBJECTIVE` | `!IsInPhishing && (MemorySolved \|\| Verification)` | `IsInPhishing \|\| IncidentStage == Resolved` | `AutoAdvanceOnAudioEnd` |
| `ADM_15` | `ADM_15` | `TABLET_PRIMARY_ACTION` | `IsInPhishing && CurrentStep >= 2` | — | `IsInPhishing && (CurrentStep >= 3 \|\| StepAudioFinished)` |

### Cooperativos (`COOP_01..COOP_07`, Ambos roles)
| ID | Audio | Target | Inicio | Skip si superado | Finalización |
|---|---|---|---|---|---|
| `COOP_01` | `COOP_01` | Tarjeta | Secuencial | — | `StepAudioFinished` (corregido en V6.2) |
| `COOP_02` | `COOP_02` | `HUD_TEAMMATE_VOICE` | `MissionPhase == Active` | — | `AutoAdvanceOnAudioEnd` |
| `COOP_03` | `COOP_03` | Tarjeta | `!IsInPhishing && (Step == 2 \|\| 3)` | `IsInPhishing \|\| CurrentStep >= 4` | `AutoAdvanceOnAudioEnd` |
| `COOP_04` | `COOP_04` | Tarjeta | `!IsInPhishing && CurrentStep == 4` | `IsInPhishing \|\| CurrentStep >= 5` | `AutoAdvanceOnAudioEnd` |
| `COOP_05` | `COOP_05` | Tarjeta | `!IsInPhishing && CurrentStep == 5` | `IsInPhishing \|\| CurrentStep >= 6` | `AutoAdvanceOnAudioEnd` |
| `COOP_06` | `COOP_06` | Tarjeta | `!IsInPhishing && (Step >= 6 \|\| Verification)` | `IsInPhishing \|\| Resolved` | `Resolved \|\| IsInPhishing \|\| StepAudioFinished` |
| `COOP_07` | `COOP_07` | Tarjeta | `Resolved \|\| IsInPhishing` | — | `AutoAdvanceOnAudioEnd` |
