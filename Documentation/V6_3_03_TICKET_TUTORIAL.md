# V6.3 — 03: Tutorial detallado de tickets del Pentester

Fecha: 2026-12-02  
Rama: `feature/opencode-continuation`  
Estado: **COMPLETADO**

## 1. Descomposición implementada en `TutorialStepsPentester.BuildDetailed()`

Todos los pasos de redacción comparten `VoiceClipId = "PEN_12"` y `AudioGroupId = "PEN_12"`, por lo que la narración del instructor se reproduce **una sola vez** al abrir la actividad sin repetirse entre campos.

| Orden | ID | Target | Condición de inicio | Condición de salida | Regla |
|---|---|---|---|---|---|
| 1 | `PEN_11_REPORT` | `SQL_CONFIRM_BTN` | `CurrentStep == 2 && TabletPage == 0` | `TabletPage == 1` | Abre pestaña `TICKETS` (o recuperación automática con `RequiredTabletPage = 1`) |
| 2 | `PEN_12_DIAG` | `TICKET_FIELD_DIAGNOSIS` | `CurrentStep == 2` (`page=1`) | `TicketDiagnosis >= 0` | Obligatorio (`-1 → 0..2`) |
| 3 | `PEN_12_SEV` | `TICKET_FIELD_SEVERITY` | `CurrentStep == 2` (`page=1`) | `TicketSeverity >= 0` | Obligatorio (`-1 → 0..2`) |
| 4 | `PEN_12_REC` | `TICKET_FIELD_RECOMMENDATION` | `CurrentStep == 2` (`page=1`) | `TicketRecommendation >= 0` | Obligatorio (`-1 → 0..2`) |
| 5 | `PEN_12_SYS` | `TICKET_FIELD_SYSTEM` | `CurrentStep == 2` (`page=1`) | `TicketSystem >= 0` | Obligatorio (`-1 → 0..1`) |
| 6 | `PEN_12_EVID` | `TICKET_EVIDENCES` | `CurrentStep == 2` (`page=1`) | `TicketEvidenceMask > 0` | Selección múltiple obligatoria |
| 7 | `PEN_12_COMM` | `TICKET_COMMENT_INPUT` | `CurrentStep == 2 && TicketFormValid` | `StepElapsedSeconds >= 2.5f \|\| TicketSubmitted` | **Opcional**: nunca bloquea el envío |
| 8 | `PEN_12` | `TABLET_PRIMARY_ACTION` | `CurrentStep == 2 && TicketFormValid` | `CurrentStep >= 3 \|\| TicketSubmitted` | Solo resalta `Enviar ticket` cuando `TicketRules.IsValid` es `true` |

## 2. Reglas pedagógicas respetadas

- **Sin autocompletar respuestas:** El jugador elige libremente cada campo.
- **Sin resaltar botones deshabilitados:** `PEN_12` tiene `StartCondition = ... && ctx.TicketFormValid`, garantizando que `Enviar ticket` esté habilitado antes de resaltarse.
- **Recuperación automática:** Si el jugador cierra la tablet (`TAB`) o cambia de pestaña, `TutorialSpotlightOverlay` indica cómo volver sin perder los campos ya elegidos.
