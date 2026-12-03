# TUTORIAL 06 — Instructor, 44 audios, subtítulos y AudioMixer (FASE 06)

Fecha: 2026-12-01  
Rama: `feature/opencode-continuation`  
Estado de la fase: **COMPLETADA**

## 1. Archivos creados y modificados

- [TutorialVoiceCatalog.cs](file:///D:/UNITY/TesisCybersecurity/CB5/Assets/Scripts/Tutorial/TutorialVoiceCatalog.cs) y `Assets/Resources/TutorialVoiceCatalog.asset` (nuevos): catálogo `ScriptableObject` en `Resources` que indexa los **44 clips MP3** originales de `Assets/Sfx/TutorialVoice/` (`GEN_01..09`, `PEN_01..13`, `ADM_01..15`, `COOP_01..07`) sin mover archivos ni alterar `.meta`/GUID.
- [TutorialVoicePlayer.cs](file:///D:/UNITY/TesisCybersecurity/CB5/Assets/Scripts/Tutorial/TutorialVoicePlayer.cs) (nuevo): reproductor 2D con un único `AudioSource` ruteado al grupo `Instructor` de `_Mixer.mixer` (con respaldo `Voice`), detención previa antes de reproducir para evitar solapamientos, y `Repeat()` / `Stop()`.
- [TutorialSpotlightOverlay.cs](file:///D:/UNITY/TesisCybersecurity/CB5/Assets/Scripts/Tutorial/TutorialSpotlightOverlay.cs): integrada barra inferior de **subtítulos** (`SubtitleBar`, `raycastTarget = false`, etiqueta `INSTRUCTOR` + estado de audio + texto exacto de `step.Instruction` sin transcripciones inventadas) y reproducción automática / botón `Repetir` conectado a `TutorialVoicePlayer`.
- [\_Mixer.mixer](file:///D:/UNITY/TesisCybersecurity/CB5/Assets/Heat%20-%20Complete%20Modern%20UI/Audio/_Mixer.mixer): añadido grupo `Instructor` bajo `Master` y parámetro expuesto `"Instructor"`.
- [CyberAudioSettings.cs](file:///D:/UNITY/TesisCybersecurity/CB5/Assets/ThesisUI/Scripts/CyberAudioSettings.cs), [CyberFrontEnd.Pages.cs](file:///D:/UNITY/TesisCybersecurity/CB5/Assets/ThesisUI/Scripts/CyberFrontEnd.Pages.cs) y [HeatSessionUI.cs](file:///D:/UNITY/TesisCybersecurity/CB5/Assets/ThesisUI/Scripts/HeatSessionUI.cs): añadido canal `CyberAudioChannel.Instructor` (`Slider_InstructorVolume`) en el gestor unificado de audio, menú principal y menú de pausa (`Escape`).

## 2. Pruebas ejecutadas y resultados reales

- `SetupPhase06Audio.Run()` (`AgentScripts/SetupPhase06Audio.cs`): `mixerGroup=1; catalogClips=44`, `diagnostics=[]`.
- `unity command script recompile_status`: `completed`, `failed: false`, `compilationFailed: false`.

## 3. Próximo paso exacto

- **FASE 07 — Networking, persistencia y sincronización cooperativa (`TUTORIAL_07_NETWORKING.md`):** crear `TutorialStepsCooperative.cs` (`COOP_01` a `COOP_07`), crear el orquestador `TutorialDirector.cs` que conecta `TutorialEngine` + `TutorialSpotlightOverlay` + `TutorialWorldMarker` + `TutorialInputTracker` + `CooperativeIncident` + `RoleManager` + `TutorialPersistence`, sincronizar la preparación cooperativa `PentesterReady` / `AdminReady` sin modificar la autoridad de Fusion Shared ni exceder el presupuesto de red.
