# Reporte Gameplay Update V5.3 — Sistema unificado de configuración de audio

Fecha: 2026-12-01  
Rama: `feature/opencode-continuation`

## Fase 01 — Inspección del sistema existente

- **Menú principal (`Menu.unity`):** Controlado por `CyberFrontEnd` (`Assets/Resources/CyberFrontend.prefab` + `CyberFrontEnd.Pages.cs`). Tenía un único slider `Volume` conectado directamente a `AudioListener.volume` sin persistencia ni canales.
- **Menú de pausa (`Game.unity` + `Heat Pause Menu.unity`):** Controlado por `HeatSessionUI.cs` sobre la UI de Heat (`Michsky.UI.Heat`). `Heat Pause Menu.unity` ya incluía `UIManagerAudio`, `Audio Manager` (`AudioSource` en grupo `UI`) y 4 `SliderManager` (`Master Volume`, `Music Volume`, `SFX Volume`, `UI Volume`) con claves `PlayerPrefs` `Slider_*Volume`.
- **`_Mixer.mixer` (`Assets/Heat - Complete Modern UI/Audio/_Mixer.mixer`):** Ya existía con los grupos y parámetros expuestos `Master`, `Music`, `SFX` y `UI`.
- **Photon Voice:** `Speaker.prefab` y los `Speaker` remotos utilizan `Photon.Voice.Unity.Speaker` + `AudioSource` (sin `outputAudioMixerGroup` asignado).

## Fase 02 — Canales de audio en `_Mixer.mixer`

| Canal | Grupo `_Mixer` | Parámetro expuesto | Clave `PlayerPrefs` | Fuentes asignadas |
|---|---|---|---|---|
| Master | `Master` | `Master` | `Slider_MasterVolume` | Bus principal (`AudioListener.volume = 1f` fijo para evitar doble atenuación) |
| SFX | `SFX` | `SFX` | `Slider_SFXVolume` | `RoleTerminalUI` (`sound`, `scannerSound`), `IpTrackerView`, `CyberButtonFeedback` |
| Music | `Music` | `Music` | `Slider_MusicVolume` | Disponible para música de menú/gameplay |
| UI | `UI` | `UI` | `Slider_UIVolume` | `Audio Manager` de `Heat Pause Menu` |
| Ambience | `Ambience` (nuevo) | `Ambience` (nuevo) | `Slider_AmbienceVolume` | `MissionWorldPresentation` (`Server01`, `ElectricHumAudio`, `ConsolaAdmin`) |
| Voice | `Voice` (nuevo) | `Voice` (nuevo) | `Slider_VoiceVolume` | `Photon.Voice.Unity.Speaker` (solo reproducción local) |

Conversión lineal → decibelios en `CyberAudioSettings.LinearToDecibels`:
- `linear <= 0.0001f` → `-80f dB` (silencio completo en `0%`).
- `linear > 0.0001f` → `Mathf.Log10(Mathf.Clamp(linear, 0.0001f, 1f)) * 20f`.

## Fase 03 — Vinculación de interfaces y persistencia

- **`CyberAudioSettings.cs`:** Inicializa antes de cargar la primera escena (`[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]`), lee `MissionPresentationConfig.Load().audioMixer`, carga/guarda en `PlayerPrefs`, reaplica valores al cambiar de escena (`SceneManager.sceneLoaded`) y expone `OnVolumeChanged` + `ResetToDefaults()`.
- **Menú principal (`CyberFrontEnd.Pages.cs`):** `Settings()` muestra 5 sliders (`Master`, `SFX`, `Music`, `Ambience`, `Voice`) con porcentaje/`Silenciado` y botón `Restaurar audio`, usando `SetValueWithoutNotify` y bandera `syncing` para evitar bucles.
- **Menú de pausa (`HeatSessionUI.cs`):** `BindPauseAudio` desactiva `UIManagerAudio`, vincula `Master/Music/SFX/UI Volume` y clona el row de `SFX Volume` para `Ambience Volume` (`Ambiente`) y `Voice Volume` (`Voz`) conservando `SliderManager` y el estilo visual de Heat. `OnPauseOpened()` ejecuta `SyncPauseAudioSliders()`.

## Fase 04 — Photon Voice

- `CyberAudioSettings.BindVoiceSpeakers()` busca instancias de `Photon.Voice.Unity.Speaker` al cargar escena y cada `0.75 s` en el runner persistente, asignando su `AudioSource.outputAudioMixerGroup` al grupo `Voice`.
- No modifica `Recorder`, ganancia de micrófono, transmisión ni autoridad de red; afecta únicamente la escucha local.

## Archivos modificados / creados

- [CyberAudioSettings.cs](file:///D:/UNITY/TesisCybersecurity/CB5/Assets/ThesisUI/Scripts/CyberAudioSettings.cs) (nuevo)
- [CyberFrontEnd.Pages.cs](file:///D:/UNITY/TesisCybersecurity/CB5/Assets/ThesisUI/Scripts/CyberFrontEnd.Pages.cs)
- [HeatSessionUI.cs](file:///D:/UNITY/TesisCybersecurity/CB5/Assets/ThesisUI/Scripts/HeatSessionUI.cs)
- [CyberButtonFeedback.cs](file:///D:/UNITY/TesisCybersecurity/CB5/Assets/ThesisUI/Scripts/CyberButtonFeedback.cs)
- [MissionPresentationConfig.cs](file:///D:/UNITY/TesisCybersecurity/CB5/Assets/Scripts/Incidents/UI/MissionPresentationConfig.cs)
- [MissionPresentation.asset](file:///D:/UNITY/TesisCybersecurity/CB5/Assets/Resources/MissionPresentation.asset)
- [MissionWorldPresentation.cs](file:///D:/UNITY/TesisCybersecurity/CB5/Assets/Scripts/Incidents/UI/MissionWorldPresentation.cs)
- [RoleTerminalUI.cs](file:///D:/UNITY/TesisCybersecurity/CB5/Assets/Scripts/Roles/RoleTerminalUI.cs)
- [IpTrackerView.cs](file:///D:/UNITY/TesisCybersecurity/CB5/Assets/Scripts/Incidents/UI/IpTrackerView.cs)
- [_Mixer.mixer](file:///D:/UNITY/TesisCybersecurity/CB5/Assets/Heat%20-%20Complete%20Modern%20UI/Audio/_Mixer.mixer)
- [AI_HANDOFF.md](file:///D:/UNITY/TesisCybersecurity/CB5/Documentation/AI_HANDOFF.md), [PROJECT_STATUS.md](file:///D:/UNITY/TesisCybersecurity/CB5/Documentation/PROJECT_STATUS.md), [CHANGELOG_AI.md](file:///D:/UNITY/TesisCybersecurity/CB5/Documentation/CHANGELOG_AI.md), [SFX_MAPPING.md](file:///D:/UNITY/TesisCybersecurity/CB5/Documentation/SFX_MAPPING.md), [GAMEPLAY_V5_3_AUDIO_SETTINGS.md](file:///D:/UNITY/TesisCybersecurity/CB5/Documentation/GAMEPLAY_V5_3_AUDIO_SETTINGS.md)

## Validación ejecutada

- `unity command script recompile` / `recompile_status`: `completed`, `failed: false`, `compilationFailed: false`.
- `unity command console get -- --since 932 --level error`: `0` errores nuevos (`consoleErrors: 0`).
- `CyberDefenseValidation.Validate()` y `ValidateMissionNetworkBudget()`: OK.
- `Tests/Mission/Run.ps1`: **86/86 PASS** (stubs de Fusion/Unity).
- Play Mode en `Menu.unity` (`AgentScripts/ValidateAudioSystemV53.cs`): `AudioListener.volume=1`, `0% → -80.00 dB`, `0.5 → -6.02 dB`, `Restaurar audio → 0.00 dB`, `TempSpeaker → Voice`.
- Play Mode en `Game.unity` (`AgentScripts/ValidateAudioSystemV53.cs`): `OpenPause=True`, `IsPaused=True`, los 6 `SliderManager` (`Master`, `Music`, `SFX`, `UI`, `Ambience`, `Voice`) sincronizados con `CyberAudioSettings`.

## Limitaciones conocidas

- `ThirdPersonController.cs` (paquete de terceros *Clean Multiplayer Pro*) reproduce pasos/aterrizaje mediante `AudioSource.PlayClipAtPoint(...)`, que en Unity no acepta `AudioMixerGroup`; no se modificó ese script de terceros.
- La prueba en vivo con 2 clientes del mismo build para validar subjetivamente la mezcla de `Voice` con Photon Voice real queda pendiente de ejecución manual (MPPM y builds excluidos).
