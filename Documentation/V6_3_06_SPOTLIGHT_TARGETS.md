# V6.3 — 06: Registro de targets individuales y precisión del Spotlight

Fecha: 2026-12-02  
Rama: `feature/opencode-continuation`  
Estado: **COMPLETADO**

## 1. Targets individuales registrados

### `RoleTerminalUI.cs`
- Pestañas individuales: `TABLET_TAB_0` (`OPERACIONES`), `TABLET_TAB_1` (`TICKETS`), `TABLET_TAB_2` (`HISTORIAL`), `TABLET_TAB_3` (`TUTORIAL`), además de `TABLET_TABS`.
- Campos y acciones generales: `TABLET_IDENTIFIER_INPUT`, `TABLET_OPTION_0`, `TABLET_PRIMARY_ACTION`, `TABLET_SECONDARY_ACTION`, `TABLET_REPORT_DETAILS`.
- Formulario de tickets: `TICKET_FIELD_DIAGNOSIS`, `TICKET_FIELD_SEVERITY`, `TICKET_FIELD_RECOMMENDATION`, `TICKET_FIELD_SYSTEM`, `TICKET_EVIDENCES`, `TICKET_COMMENT_INPUT`.
- Revisión Admin: `ADMIN_REPORT_CARDS`.

### `SqlDiagnosisView.cs`
- `SQL_MATRIX`, `SQL_CLUE_PANEL`, `SQL_CONFIRM_BTN` (además de `SQL_DIAGNOSIS_PANEL`).

### `PhishingInspectionView.cs`
- `PHISHING_MAIL_LINES`, `PHISHING_CONFIRM_BTN` (además de `PHISHING_INSPECT_PANEL`).

### Targets previos conservados
- `BruteForceView.cs`: `BRUTE_CENTER_BAND`, `BRUTE_STOP_BTN`, `BRUTE_ACTIVE_COL`.
- `IpTrackerView.cs`: `IP_TRACKER_TARGET`, `IP_TRACKER_MATRIX`, `IP_TRACKER_SELECTOR`, `IP_TRACKER_PRIMARY_BTN`.
- `PhishingMemoryView.cs`: `SIMON_GRID`, `SIMON_ROUND_BAR`, `SIMON_START_BTN`.
- `MissionHudView.cs` / `MissionWorldPresentation.cs`: `HUD_OBJECTIVE`, `HUD_CONNECTION`, `HUD_TEAMMATE_VOICE`, `WORLD_SERVER_01`, `WORLD_CONSOLE_ADMIN`.

## 2. Precisión de posicionamiento y recuperación (`TutorialSpotlightOverlay.cs`)

- `PositionCardNear()` ahora coloca la tarjeta debajo o arriba del target, y cuando el target es alto (por ejemplo `SQL_MATRIX`, `IP_TRACKER_MATRIX`, `SIMON_GRID`) la ubica a la derecha o izquierda sin cubrir el elemento resaltado.
- `ApplyEffectiveTargetAndPrompt()` detecta automáticamente si falta proximidad (`RequireNearStation`), si la tablet está cerrada (`RequireTabletOpen`) o si el jugador está en otra pestaña (`RequiredTabletPage`), guiando la recuperación sin reiniciar el paso ni repetir el audio.
