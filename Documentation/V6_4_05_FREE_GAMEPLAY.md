# V6.4 — 05: Transición a juego autónomo y sincronización cooperativa

Fecha: 2026-12-02  
Rama: `feature/opencode-continuation`  
Estado: **COMPLETADO**

## 1. Transición a juego autónomo (TASK_08)
- **`TutorialDirector.cs`:** Al completar la cola estricta (`PEN_10` / `BruteForceSolved` para Pentester; `ADM_09` / `IpTrackerSolved` para Administrador):
  1. Se marca el rol como completado en `TutorialPersistence.MarkRoleTutorialCompleted(activeRole)`.
  2. Se liberan todos los bloqueos (`TutorialGate`), oscurecimientos (`scrim`), resaltados y retenciones de temporizador (`SetBruteHold(false)`, `SetIpHold(false)`).
  3. El jugador entra en **modo autónomo** (`isAutonomousMode = true`), donde `StartAutonomousTips(activeRole)` solo presenta ayudas contextuales **no invasivas** (`NonInvasive = true`, sin scrim oscuro, sin bloqueo de acciones, encabezado `AYUDA CONTEXTUAL` y botón `Omitir` siempre disponible) al llegar por primera vez a funciones nuevas (`SQL Diagnosis`, `Tickets`, `Phishing`, `Contención`, `Simón Dice`).
  4. La pestaña `TUTORIAL` (`RoleTerminalUI`, `page == 3`) sigue disponible en cualquier momento con guía de referencia y el botón `Repetir tutorial guiado`.

## 2. Cooperación y sincronización (TASK_09)
- **Independencia de roles sin bloqueos circulares:**
  - El Pentester puede continuar con `SQL Diagnosis` y enviar su ticket inmediatamente después de superar `Brute Force`, aunque el Administrador siga en su entrenamiento.
  - El Administrador espera de forma contextual (sin bloquear movimiento, chat ni exploración) la llegada del reporte para continuar con `TK-*` e `IP Tracker`.
- **Persistencia real por rol:**
  - `TutorialPersistence.MarkRoleTutorialCompleted(activeRole)` solo se invoca al superar el entrenamiento estricto completo (primer minijuego), nunca si el jugador abandona antes.
- **Autoridad de red y presupuesto:**
  - Se conserva `Photon Fusion Shared` y `Photon Voice` sin RPCs por frame ni cambios en `Networked` properties de `RoleSystem`.
  - La transición a Phishing (`IncidentNumber` diferente) no reinicia el entrenamiento estricto.

## 3. Verificación
- **Pruebas automatizadas:** `./Tests/Mission/Run.ps1` → **122/122 PASS**.
- **Siguiente paso:** **TASK_10 — Auditoría integral del flujo real y matriz de trazabilidad** (`V6_4_06_FLOW_REVIEW.md`).
