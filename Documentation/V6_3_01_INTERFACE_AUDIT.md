# V6.3 — 01: Auditoría exhaustiva de interfaces reales y validaciones

Fecha: 2026-12-02  
Rama: `feature/opencode-continuation`  
Estado: **COMPLETADO**

## 1. Resumen de hallazgos críticos

Al inspeccionar `RoleTerminalUI.cs`, `RoleTerminalUI.Design.cs`, `SqlDiagnosisView.cs`, `PhishingInspectionView.cs`, `BruteForceView.cs`, `IpTrackerView.cs`, `PhishingMemoryView.cs`, `IncidentReportView.cs`, `MissionRecords.cs` (`TicketRules`) y `CooperativeIncident.cs`, se detectó que el tutorial V6/V6.1/V6.2 resaltaba botones finales (`TABLET_PRIMARY_ACTION`, paneles completos) sin enseñar los campos previos ni comprobar si el botón estaba realmente habilitado.

## 2. Auditoría detallada por interfaz

### 2.1. Pestañas de Tablet (`RoleTerminalUI.Build`, `page = 0..3`)
- **Rol:** Ambos (`Pentester`, `Admin`).
- **Controles:** `tabs[0]` (`OPERACIONES`), `tabs[1]` (`TICKETS`), `tabs[2]` (`HISTORIAL`), `tabs[3]` (`TUTORIAL`), botón `X` (cerrar).
- **Dependencia:** La tablet debe estar abierta (`RoleTerminalUI.TabletVisible == true`, con `TAB`) y el puntero activo (`F1` o abierta con `E` en estación).

### 2.2. Identificación del servidor (`RoleTerminalUI.Overview`, `page = 0`)
- **Rol:** `Pentester`.
- **Condición de aparición:** `Phase == Active && !IsPhishing && !ServerIdentified`.
- **Controles:**
  - `identifier` (`TMP_InputField`, obligatorio): escribir el ID de la etiqueta física del servidor (`SRV-01`).
  - `primary` (`Conectar al servidor`): invoca `m.Identify(identifier.text)`.
- **Habilitación y validación:** `primary.interactable` exige `m.IsNear(..., Pentester)` y `!Operating && RetryAfter <= 0`. Red (`RPC_Identify`) valida `SRV-01` sin penalización por error.
- **Orden:** Abrir tablet (`page=0`) → acercarse a `Server01` → escribir `SRV-01` en `identifier` → pulsar `Conectar al servidor`.

### 2.3. Brute Force vertical (`BruteForceView`, `page = 0`)
- **Rol:** `Pentester`.
- **Condición:** `Phase == Active && IsBruteForceStep && (IsPhishing || ServerIdentified)`.
- **Controles:** `actionBtn` (`INICIAR` / `DETENER` / `REINTENTAR`), `columnBgs[0..4]`, `centerBand`, `attemptDots[0..2]`, `timerText`/`timerFill`.
- **Orden y habilitación:**
  1. Pulsar `INICIAR` (`actionBtn`, mientras `BruteState == Ready`).
  2. Observar `centerBand` y la letra roja descendente en la columna activa (`BruteActiveCol`).
  3. Pulsar `Espacio`, `Enter`, clic en columna o `DETENER` cuando la letra roja cruce `centerBand` hasta bloquear las 5 columnas (`BruteState == Solved`).

### 2.4. Diagnóstico SQL (`SqlDiagnosisView`, `page = 0`)
- **Rol:** `Pentester`.
- **Condición:** `Phase == Active && !IsPhishing && CurrentStep == 1`.
- **Controles:**
  - `cells[0..47]` (6 filas × 8 columnas: `COMANDO`, `HORARIO`, `SIN CLAVE`, `MIS NOTAS`, `CUENTAS`, `PÚBLICO`): alternan selección de fila y muestran pista en `clue`.
  - `counter`: `EVIDENCIAS MARCADAS: n/3`.
  - `confirm` (`CONFIRMAR EVIDENCIAS (n/3)` → `PREPARAR REPORTE` cuando `CurrentStep == 2`).
- **Habilitación y validación:** `confirm.interactable` exige `count == 3 && near && !Operating && retry <= 0`. Mientras `count != 3`, **`confirm` está deshabilitado**. Las filas correctas son `0, 2, 4` (`mask == 7`).
- **Orden:** Tocar filas para leer pistas y marcar exactamente 3 evidencias de ataque → pulsar `CONFIRMAR EVIDENCIAS` → pulsar `PREPARAR REPORTE` (cambia a `page = 1`).

### 2.5. Generación de Tickets (`RoleTerminalUI.Tickets`, `page = 1`)
- **Rol:** `Pentester`.
- **Condición:** `Phase == Active && !IsPhishing && CurrentStep == 2 && page == 1`.
- **Controles:**
  - `fields[0]` (**Diagnóstico**, obligatorio, inicia `-1`, cicla 0..2).
  - `fields[1]` (**Gravedad**, obligatorio, inicia `-1`, cicla 0..2).
  - `fields[2]` (**Sugerencia**, obligatorio, inicia `-1`, cicla 0..2).
  - `fields[3]` (**Servicio**, obligatorio, inicia `-1`, cicla 0..1).
  - `evidence[0..3]` (**Evidencias**, selección múltiple obligatoria, `evidenceMask > 0`).
  - `comment` (**Comentario**, `TMP_InputField`, **OPCIONAL**, máximo 128 caracteres).
  - `primary` (**Enviar ticket**, `m.SendTicket(...)`).
- **Habilitación y validación:** `primary.interactable` exige `TicketRules.IsValid(diagnosis, evidenceMask, severity, recommendation, system)` (`diagnosis >= 0 && severity >= 0 && recommendation >= 0 && system >= 0 && evidenceMask > 0`) y `!Operating && retry <= 0`. Mientras falte cualquier campo obligatorio, **`Enviar ticket` está deshabilitado**. Si los valores son incoherentes (`!TicketRules.IsCorrect`), el Administrador o la validación de red lo devuelve (`TicketState == Returned`) para corregirlo.

### 2.6. Recepción y Revisión de Tickets (`RoleTerminalUI.Tickets`, `page = 1`)
- **Rol:** `Admin`.
- **Condición:** `Phase == Active && !IsPhishing && CurrentStep == 3 && page == 1 && Ticket.Version > 0`.
- **Controles:**
  - Fase desbloqueo (`TicketUnlockedVersion != t.Version`): `identifier` (código `TK-*`) + `primary` (`Abrir reporte completo`, exige `IsNear` y código exacto).
  - Fase revisión (`TicketUnlockedVersion == t.Version`): `reportView` (tarjetas), `detailsButton` (`Ver detalles`, opcional), `primary` (`Aceptar reporte`) y `secondary` (`Solicitar correccion`), ambos exigen `IsNear`.

### 2.7. IP Tracker (`IpTrackerView`, `page = 0`)
- **Rol:** `Admin`.
- **Condición:** `Phase == Active && IpGateActive` (SQL `step 4` o Phishing `step 2`).
- **Controles:** `ipText` (IP objetivo de 4 octetos), `matrixRect` (matriz deslizante), `selectorRect` (selector cian móvil), `primary` (`INICIAR RASTREO` / `CAPTURAR IP`), `cancel`.
- **Orden:** Pulsar `INICIAR RASTREO` → mover selector (`WASD`/flechas/mouse) sobre la IP objetivo → pulsar `CAPTURAR IP` / `Espacio`.

### 2.8. Contención y Verificación (`RoleTerminalUI.Overview`, `page = 0`)
- **Contención (`Admin`, SQL `step 4` tras IP Tracker, o Phishing `step 2` tras IP Tracker):**
  - Controles: `options[0..N]` (obligatorio elegir una opción) → `primary` (`Pausar el servicio elegido` / `Confirmar decision`).
  - **Habilitación:** `primary.interactable` exige `selection.CanConfirm(...) && IsNear`. Si no hay opción marcada, **`primary` está deshabilitado**.
- **Verificación (`Pentester`, SQL `step 6`, o Phishing `step 3`):**
  - Controles: `options[0..N]` (obligatorio elegir una opción) → `primary` (`Confirmar decision`). Exige `selection.CanConfirm(...) && IsNear`.

### 2.9. Simón Dice 5x5 (`PhishingMemoryView`, `page = 0`)
- **Rol:** `Admin`.
- **Condición:** `Phase == Active && !IsPhishing && CurrentStep == 5` (`IsMemoryStep`).
- **Controles:** `action` (`COMENZAR` / `REINTENTAR`), `cells[0..24]` (bloqueadas durante `Showing`, activas en `Input`), `roundBars[0..2]`.
- **Orden:** Pulsar `COMENZAR` → observar secuencia en cian → repetir 3 rondas (3, 4 y 5 casillas).

### 2.10. Phishing Inspector (`PhishingInspectionView`, `page = 0`)
- **Rol:** `Pentester`.
- **Condición:** `Phase == Active && IsPhishing && (CurrentStep == 0 || CurrentStep == 1)`.
- **Controles:** `clues[0..4]` (5 líneas del correo, selección múltiple), `confirm` (`CONFIRMAR DIAGNÓSTICO` en `step 0`, `ENVIAR REPORTE` en `step 1`).
- **Habilitación:** En `step 0`, `confirm.interactable` exige `near && mask != 0` (si `mask == 0`, está **deshabilitado**; la validación de red exige las 4 señales correctas). En `step 1`, `ENVIAR REPORTE` envía el reporte automático al Administrador.

### 2.11. Historial (`RoleTerminalUI.History`, `page = 2` o `Finished`)
- **Rol:** Ambos.
- **Controles:** `reportView`, `detailsButton`, y al resolver (`Finished`) los botones de menú/repetición/avance a Phishing.
