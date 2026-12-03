# Inventario y mapeo de SFX TESIS — CyberDefenseCoop

Fecha: 2026-12-01  
Carpeta original (sin mover, renombrar ni eliminar archivos): `Assets/Sfx/sfx tesis/`  
Configuración centralizada: `Assets/Resources/MissionPresentation.asset` (`MissionPresentationConfig`)

> [!NOTE]
> Los archivos de audio fueron identificados mediante su nombre de archivo y los metadatos de `AudioClip` leídos desde Unity (`length`, `frequency`, `channels`), ya que las herramientas de línea de comandos no reproducen audio directamente.

## Inventario de archivos (`Assets/Sfx/sfx tesis/`)

| Archivo | Duración / Formato | Evento asignado | Volumen | Tipo | Ubicación de implementación | En uso |
|---|---|---|---|---|---|---|
| `sfx servers - open tablet.wav` | 0.50 s · 48 kHz · 2 ch | Abrir tablet (`TAB` / botón) | 0.38 | 2D (local) | `RoleTerminalUI.Open(true)` (`!pc`) | Sí |
| `sfx servers - close tablet.wav` | 0.79 s · 48 kHz · 2 ch | Cerrar tablet / terminal (`TAB` / `ESC` / Cerrar) | 0.32 | 2D (local) | `RoleTerminalUI.Open(false)` | Sí |
| `sfx servers - server open.wav` | 0.68 s · 48 kHz · 2 ch | Abrir PC / estación de servidor (`E`) | 0.38 | 2D (local) | `RoleTerminalUI.Open(true)` (`pc == true`) | Sí |
| `sfx servers - touch beep.wav` | 1.73 s · 48 kHz · 2 ch | Clic en botones de menús, pestañas, tablet y selección (`select`) en Brute Force / Simón Dice | 0.20–0.22 (cooldown 50–60 ms) | 2D (local) | `RoleTerminalUI.PlayUiBeep`, `RoleTerminalUI.PlayMinigameSfx`, `CyberButtonFeedback.OnPointerClick` | Sí |
| `sfx servers - alerta.wav` | 2.71 s · 48 kHz · 2 ch | Eventos de error de misión (`MissionEventKind.Error`) y `error` en Brute Force / Simón Dice | 0.30 (cooldown 150 ms) | 2D (local) | `RoleTerminalUI.OnEvent`, `RoleTerminalUI.PlayMinigameSfx` | Sí |
| `sfx servers - sacaner.wav` | 17.87 s · 48 kHz · 2 ch | Bucle durante operación temporizada activa del jugador local (`m.Operating`) | 0.22 (loop, detenido al terminar/cancelar) | 2D (local) | `RoleTerminalUI.Update` (`scannerSound`) | Sí |
| `sfx servers - serverroom.wav` | 57.10 s · 48 kHz · 2 ch | Ambiente 3D continuo de sala de servidores | 0.16 (loop, Custom `4.5`–`24 m`, spread `120°`, prio `200`, doppler `0`) | 3D (`spatialBlend = 1`) | `MissionWorldPresentation` en `Server01` (`ServidorRed`) | Sí |
| `sfx servers - zumbido electrico.wav` | 11.05 s · 48 kHz · 2 ch | Zumbido eléctrico 3D sutil en rack de servidor | 0.11 (loop, Custom `1`–`8.5 m`, spread `35°`, prio `200`, doppler `0`) | 3D (`spatialBlend = 1`) | `MissionWorldPresentation` en hijo `ElectricHumAudio` (`y=1.2`) de `Server01` | Sí |
| `sfx servers - computer.wav` | 114.47 s · 48 kHz · 2 ch | Ambiente 3D continuo de estación/computadora | 0.13 (loop, Custom `1`–`9 m`, spread `45°`, prio `200`, doppler `0`) | 3D (`spatialBlend = 1`) | `MissionWorldPresentation` en `ConsolaAdmin` (`ConsolaControl`) | Sí |

## Notas de diseño sonoro y red

- **Sin interferencia con Photon Voice:** Todos los bucles 3D operan a volumen bajo (`0.11`–`0.16`), con prioridad `200` (inferior a `128` de voz/UI), `dopplerLevel = 0` y atenuación `Custom` suave hasta `0` en `maxDistance` ajustada a la sala real (`19.04 m × 15.21 m`).
- **Canales `_Mixer.mixer` (V5.3):** `RoleTerminalUI`, `IpTrackerView` y `CyberButtonFeedback` → `SFX`; `MissionWorldPresentation` → `Ambience`; `Heat Pause Menu/Audio Manager` → `UI`; `Photon.Voice.Unity.Speaker` → `Voice` (solo reproducción local); todo bajo `Master` (`CyberAudioSettings`).
- **Audio local de UI:** Ningún sonido de UI, tablet o minijuego se envía por RPC; cada cliente reproduce sus propios eventos locales.
- **Diferenciación de retroalimentación:** `error` usa `alert` (`pitch 0.95`), `hit` usa `notification` (`pitch 1.12`), `win` usa `notification` (`pitch 1.22`), `timer` usa `click` (`pitch 1.15`, vol `0.16`) y `select` usa `touchBeep` (`pitch 1.0`, vol `0.20`).
- **IP Tracker:** Conserva sus tonos procedurales locales en `IpTrackerView` sin duplicar `AudioSource`.
