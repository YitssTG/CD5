# V6.3 — 07: Matriz de trazabilidad del flujo completo

Fecha: 2026-12-02  
Rama: `feature/opencode-continuation`  
Estado: **COMPLETADO**

| Rol | Incidente | Etapa | Pantalla | Microacción | Target | Audio | Condición de entrada | Condición de salida |
|---|---|---|---|---|---|---|---|---|
| Ambos | Pre-misión | Simulación activa | Mundo | `GEN_01..GEN_09` | HUD / Prompts centrados | `GEN_01..09` | `Phase == Active && IsLocalPlayerControllable` | Acción real / fin audio |
| Pentester | SQL | Pre-rol | Mundo / Tablet | `PEN_01..PEN_03` | `WORLD_SERVER_01` / `TABLET_TAB_1` | `PEN_01..03` | Secuencial | `IsNearStation` / cambio tab |
| Admin | SQL | Pre-rol | Mundo | `ADM_01..ADM_02` | `WORLD_CONSOLE_ADMIN` | `ADM_01..02` | Secuencial | `IsNearStation` |
| Ambos | SQL | Coordinación | Mundo | `COOP_01` | Tarjeta | `COOP_01` | Secuencial | `StepAudioFinished` |
| Pentester | SQL | `scan` (step 0) | Tablet `page=0` | `PEN_04_INPUT` | `TABLET_IDENTIFIER_INPUT` | `PEN_04` (1x) | `!ServerIdentified` | `ServerIdTyped` |
| Pentester | SQL | `scan` (step 0) | Tablet `page=0` | `PEN_04` | `TABLET_PRIMARY_ACTION` | `PEN_04` (sin repetir) | `!ServerIdentified` + cerca | `ServerIdentified` |
| Pentester | SQL | `scan` (Brute Force) | Tablet `page=0` | `PEN_05..PEN_10` | `BRUTE_*` | `PEN_05..10` | `ServerIdentified && !BruteForceSolved` | `BruteForceSolved` |
| Pentester | SQL | `evidence` (step 1) | Tablet `page=0` | `PEN_11_CLUES` | `SQL_MATRIX` | `PEN_11` (1x) | `IsInSqlDiagnosis && Step==1` | `SqlMarkedCount == 3` |
| Pentester | SQL | `evidence` (step 1) | Tablet `page=0` | `PEN_11` | `SQL_CONFIRM_BTN` | `PEN_11` (sin repetir) | `SqlMarkedCount==3` + cerca | `CurrentStep >= 2` |
| Pentester | SQL | `ticket` (step 2) | Tablet `page=0→1` | `PEN_11_REPORT` | `SQL_CONFIRM_BTN` | `PEN_11` (sin repetir) | `Step==2 && page==0` | `TabletPage == 1` |
| Pentester | SQL | `ticket` (step 2) | Tablet `page=1` | `PEN_12_DIAG..EVID` | `TICKET_FIELD_*` / `TICKET_EVIDENCES` | `PEN_12` (1x) | `Step==2` | Campo válido seleccionado |
| Pentester | SQL | `ticket` (step 2) | Tablet `page=1` | `PEN_12_COMM` | `TICKET_COMMENT_INPUT` | `PEN_12` (sin repetir) | `TicketFormValid` | `2.5s` / envío (opcional) |
| Pentester | SQL | `ticket` (step 2) | Tablet `page=1` | `PEN_12` | `TABLET_PRIMARY_ACTION` | `PEN_12` (sin repetir) | `TicketFormValid` | `TicketSubmitted` |
| Admin | SQL | `review` (step 3) | Tablet `page=1` | `ADM_03_CODE` → `ADM_03` | `TABLET_IDENTIFIER_INPUT` → `PRIMARY` | `ADM_03` (1x) | `Submitted && !Unlocked` | `TicketUnlocked` |
| Admin | SQL | `review` (step 3) | Tablet `page=1` | `ADM_04_READ` → `ADM_04` | `ADMIN_REPORT_CARDS` → `PRIMARY` | `ADM_04` (1x) | `TicketUnlocked` | `TicketState == Accepted` |
| Admin | SQL | `contain` (step 4) | Tablet `page=0` | `ADM_05..ADM_09` | `IP_TRACKER_*` | `ADM_05..09` | `IsInIpTracker` | `IpTrackerSolved` |
| Admin | SQL | `contain` (step 4) | Tablet `page=0` | `ADM_10_OPT` → `ADM_10` | `TABLET_OPTION_0` → `PRIMARY` | `ADM_10` (1x) | `IpTrackerSolved` → `OptionSelected` | `IncidentStage == Contained` |
| Admin | SQL | `repair` (step 5) | Tablet `page=0` | `ADM_11..ADM_13` | `SIMON_*` | `ADM_11..13` | `IsInMemory` | `MemorySolved` |
| Admin | SQL | `verify` (step 6) | HUD | `ADM_14` | `HUD_OBJECTIVE` | `ADM_14` | `MemorySolved \|\| Verification` | `AutoAdvanceOnAudioEnd` |
| Pentester | SQL | `verify` (step 6) | Tablet `page=0` | `COOP_06` → `PEN_VERIFY_OPT` → `PEN_VERIFY_BTN` | `TABLET_OPTION_0` → `PRIMARY` | `COOP_06` (1x) | `Verification` | `Resolved` |
| Ambos | Transición | `Resolved` / `Phishing` | Mundo | `COOP_07` | Tarjeta | `COOP_07` | `Resolved \|\| IsInPhishing` | `AutoAdvanceOnAudioEnd` |
| Pentester | Phishing | `phish_evidence..report` | Tablet `page=0` | `PEN_13` → `PEN_13_CONFIRM` → `PEN_13_SEND` | `PHISHING_MAIL_LINES` → `CONFIRM_BTN` | `PEN_13` (1x) | `IsInPhishing && Step<=1` | `CurrentStep >= 2` |
| Admin | Phishing | `phish_contain` | Tablet `page=0` | `ADM_15_OPT` → `ADM_15` | `TABLET_OPTION_0` → `PRIMARY` | `ADM_15` (1x) | `IsInPhishing && IpTrackerSolved` | `CurrentStep >= 3` |

## Verificación de invariantes
- Sin botones deshabilitados resaltados como obligatorios (`PEN_11`, `PEN_12`, `ADM_10`, `PEN_VERIFY_BTN`, `PEN_13_CONFIRM`, `ADM_15` exigen condiciones previas cumplidas).
- Sin dependencias circulares ni repetición de audio entre microacciones (`AudioGroupId`).
- Sin inicio prematuro previo a `MissionPhase.Active` ni durante menús (`CyberFrontEnd.IsBlocking`).
