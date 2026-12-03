# V6.3 — 02: Sistema de microacciones desacoplado de los 44 audios

Fecha: 2026-12-02  
Rama: `feature/opencode-continuation`  
Estado: **COMPLETADO**

## 1. Arquitectura implementada

- **Desacoplamiento audio ↔ microacciones (`TutorialModels.cs`):**
  - Se mantiene el catálogo de 44 clips (`GEN_01..09`, `PEN_01..13`, `ADM_01..15`, `COOP_01..07`) sin añadir ni eliminar audios.
  - Se añadió `AudioGroupId` a `TutorialStepDefinition`. Varias microacciones visuales secuenciales dentro de una misma actividad comparten el mismo `AudioGroupId` y `VoiceClipId`.
  - `TutorialSpotlightOverlay.ShowStep()` compara `AudioGroupId` contra `lastPlayedAudioGroup` y reproduce el clip **una sola vez** al iniciar la actividad (sin repetirlo en cada microacción, salvo que el jugador pulse `Repetir`).
- **Recuperación automática de interfaz y proximidad (`TutorialModels.cs` + `TutorialSpotlightOverlay.cs`):**
  - `RequireNearStation`: si el jugador se aleja antes de pulsar un botón que exige proximidad, el spotlight apunta temporalmente a su estación en 3D (`WORLD_SERVER_01` o `WORLD_CONSOLE_ADMIN`).
  - `RequireTabletOpen`: si el jugador cierra la tablet en medio de una microacción de tablet, el overlay muestra automáticamente el prompt centrado de `TAB` sin perder progreso ni reiniciar el audio.
  - `RequiredTabletPage` (`0..3`): si el jugador está en otra pestaña de la tablet, el overlay resalta automáticamente `TABLET_TAB_<n>` hasta que cambia a la pestaña requerida.
- **Omisión segura si ya está completado (`SkipCondition`):**
  - Cada microacción declara `SkipCondition` para omitirse sin reproducir audio si el jugador ya completó ese campo/etapa.
- **Estado granular en `TutorialContext.cs`:**
  - `ServerIdTyped`, `SqlMarkedCount`, `TicketDiagnosis`, `TicketSeverity`, `TicketRecommendation`, `TicketSystem`, `TicketEvidenceMask`, `TicketFormValid`, `TicketReturned`, `OverviewOptionSelected`, `AdminTicketCodeTyped`, `AdminDetailsViewed`, `PhishingMarkedCount`.
