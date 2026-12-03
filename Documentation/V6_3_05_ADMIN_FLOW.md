# V6.3 — 05: Tutorial detallado del Administrador

Fecha: 2026-12-02  
Rama: `feature/opencode-continuation`  
Estado: **COMPLETADO**

## 1. Cobertura de todas las actividades del Administrador (`TutorialStepsAdmin.BuildDetailed()`)

1. **Pre-misión de rol (`ADM_01..ADM_02`):**
   - `ADM_01`: introducción al rol.
   - `ADM_02`: acercarse a `WORLD_CONSOLE_ADMIN` (`ConsolaAdmin`).
2. **Recepción y desbloqueo de tickets (`ADM_03_CODE` → `ADM_03`):**
   - `ADM_03_CODE`: resalta `TABLET_IDENTIFIER_INPUT` en la pestaña `TICKETS` (`RequiredTabletPage = 1`) hasta introducir el código `TK-*`.
   - `ADM_03`: con `RequireNearStation = true`, resalta `TABLET_PRIMARY_ACTION` (`Abrir reporte completo`).
3. **Lectura y revisión del reporte (`ADM_04_READ` → `ADM_04`):**
   - `ADM_04_READ`: resalta `ADMIN_REPORT_CARDS` para revisar diagnóstico, servicio, sugerencia y evidencias (o pulsar `Ver detalles`).
   - `ADM_04`: con `RequireNearStation = true`, resalta `TABLET_PRIMARY_ACTION` (`Aceptar reporte` / `Solicitar correccion`).
4. **IP Tracker (`ADM_05..ADM_09`):**
   - `ADM_05..08` (`FreezeMinigameTimer = true`, `RequiredTabletPage = 0`): explican `IP_TRACKER_PRIMARY_BTN`, `IP_TRACKER_TARGET`, `IP_TRACKER_MATRIX` e `IP_TRACKER_SELECTOR`.
   - `ADM_09`: captura de la IP objetivo hasta `IpTrackerSolved`.
5. **Contención en SQL Injection (`ADM_10_OPT` → `ADM_10`):**
   - `ADM_10_OPT`: resalta `TABLET_OPTION_0` hasta elegir un servicio (`OverviewOptionSelected`), sin resaltar el botón deshabilitado.
   - `ADM_10`: solo cuando `OverviewOptionSelected` y `RequireNearStation = true` resalta `TABLET_PRIMARY_ACTION` (`Pausar el servicio elegido`).
6. **Simón Dice 5x5 (`ADM_11..ADM_13`):**
   - `ADM_11` (`SIMON_START_BTN`), `ADM_12` (`SIMON_GRID`), `ADM_13` (`SIMON_ROUND_BAR`) con `RequireTabletOpen = true, RequiredTabletPage = 0`.
7. **Verificación (`ADM_14`):** resalta `HUD_OBJECTIVE` indicando coordinar con el Pentester.
8. **Contención en Phishing (`ADM_15_OPT` → `ADM_15`):**
   - `ADM_15_OPT`: espera `IpTrackerSolved`, resalta `TABLET_OPTION_0` hasta seleccionar opción.
   - `ADM_15`: con `OverviewOptionSelected` y `RequireNearStation = true` resalta `TABLET_PRIMARY_ACTION` (`Confirmar decision`).
