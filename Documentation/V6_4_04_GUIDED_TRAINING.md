# V6.4 — 04: Narraciones, entrenamiento general y entrenamiento estricto por rol

Fecha: 2026-12-02  
Rama: `feature/opencode-continuation`  
Estado: **COMPLETADO**

## 1. Narraciones y transiciones (TASK_04)
- Se conservan los 44 audios originales en `Assets/Sfx/TutorialVoice/` (`GEN_01..09`, `PEN_01..13`, `ADM_01..15`, `COOP_01..07`) vinculados en `TutorialVoiceCatalog.asset` y reproducidos por `TutorialVoicePlayer` a través del grupo `Instructor` del `AudioMixer`.
- `TutorialVoicePlayer` mantiene una única narración activa (`Stop()` antes de `PlayClip()`), pausa/reanuda desde su posición exacta al pulsar `Escape` (`Pause()` / `Resume()`) y conserva `Repeat()`.
- `TutorialSpotlightOverlay` no reinicia la narración al abrir/cerrar la tablet o cambiar entre estados de recuperación (`lastPlayedAudioGroup` persistente), ni al volver de pausa.
- `TutorialEngine` no reproduce el audio de un paso hasta que tanto `StartCondition` como `HasVisualContext` se cumplen.

## 2. Entrenamiento general obligatorio (TASK_05)
- `TutorialStepsGeneral.Build()` (`GEN_01..GEN_09`) inicia únicamente tras comenzar la simulación (`GameStarted && MissionPhase.Active && !CyberFrontEnd.IsBlocking && IsLocalPlayerControllable`).
- `TutorialControlPromptView` muestra controles centrados e iluminados en tiempo real (`WASD`, `MOUSE`, `SHIFT+WASD`, `E`, `V`, `TAB+F1`) con confirmación verde `✓ COMPLETO` y fade-out suave.
- Tras `GEN_07` (abrir tablet), `GEN_08` y `GEN_09` exigen `TabletRequirement = Closed` y `RequireHudVisible = true`, por lo que primero se pide cerrar la tablet con `TAB` antes de explicar el HUD.

## 3. Entrenamiento estricto del Pentester (TASK_06)
- `TutorialStepsPentester.BuildStrict()` guía paso a paso hasta superar **Brute Force vertical** (`PEN_01` → `PEN_02` Server01 → `PEN_03` pestañas → `COOP_01` → `PEN_04_INPUT` `SRV-01` → `PEN_04` conectar → `PEN_05` iniciar Brute Force → `PEN_06..08` explicación con retención segura de temporizador de 45s max → `PEN_09` primer acierto → `PEN_10` completar las 5 columnas y confirmar `BruteForceSolved`).

## 4. Entrenamiento estricto del Administrador (TASK_07)
- `TutorialStepsAdmin.BuildStrict()` guía paso a paso hasta superar **IP Tracker** (`ADM_01` → `ADM_02` ConsolaAdmin → `COOP_01` → `COOP_02` → espera contextual no bloqueante del ticket del Pentester → `ADM_03_CODE` código exacto `TK-*` → `ADM_03` desbloquear → `ADM_04_READ` → `ADM_04` aceptar/devolver → `ADM_05..08` explicación de IP Tracker con retención segura → `ADM_09` completar rastreo y confirmar `IpTrackerSolved`).

## 5. Verificación
- **Pruebas automatizadas:** `./Tests/Mission/Run.ps1` → **122/122 PASS**.
- **Siguiente paso:** **TASK_08 & TASK_09 — Transición a juego autónomo y cooperación** (`V6_4_05_FREE_GAMEPLAY.md`).
