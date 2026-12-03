# Reporte Gameplay Update V5.2 — Ambientación 3D de sala de servidores

Fecha: 2026-12-01  
Rama: `feature/opencode-continuation`

## Contexto y verificación inicial

- No se encontraron archivos de audio nuevos adicionales a los 9 `.wav` de V5.1 en `Assets/Sfx/sfx tesis/` (y no se modificaron ni eliminaron los archivos `.wav` originales ni sus `.meta`).
- Con confirmación del usuario, se calibraron los 3 bucles ambientales 3D existentes (`serverRoomLoop`, `electricHumLoop`, `computerLoop`) según las dimensiones reales medidas en `Assets/Clean Multiplayer Pro/Scenes/Environment 1.unity`.

## Dimensiones medidas en `Environment 1.unity`

- **Sala de servidores (`Playground`):** `19.04 m` de ancho (`X: -9.51` a `+9.53`), `15.21 m` de profundidad (`Z: -38.15` a `-22.94`), altura de muros `3.83 m`, diagonal `~24.4 m`.
- **`Server01` (`ServidorRed`):** `(-8.81, 0.00, -37.44)`, bounds `(1.07, 2.38, 2.13)` en la esquina posterior izquierda; distancia hasta `wall_door` (`19.1 m`).
- **`ConsolaAdmin` (`ConsolaControl`):** `(-6.20, 0.91, -30.62)`, bounds `(0.15, 1.00, 0.68)`, ubicada a `7.36 m` de `Server01`.
- **AudioSources previos en escena:** `0` (sin duplicación con fuentes preexistentes).

## Cambios aplicados

1. **`MissionPresentationConfig.cs` y `Assets/Resources/MissionPresentation.asset`**
   - Añadido bloque `[Header("Server Room 3D Ambience")]` con valores serializados editables:
     - `serverRoomLoop` (`sfx servers - serverroom.wav`): `vol = 0.16`, `min = 4.5 m`, `max = 24 m`, `spread = 120°`.
     - `electricHumLoop` (`sfx servers - zumbido electrico.wav`): `vol = 0.11`, `min = 1.0 m`, `max = 8.5 m`, `spread = 35°`.
     - `computerLoop` (`sfx servers - computer.wav`): `vol = 0.13`, `min = 1.0 m`, `max = 9.0 m`, `spread = 45°`.

2. **`MissionWorldPresentation.cs`**
   - Curva de atenuación `AudioRolloffMode.Custom` (`BuildSmoothRolloff`) para decaimiento suave hasta `0` en `maxDistance` (evitando el piso residual de `Logarithmic` y cubriendo la sala completa de `19.04 m × 15.21 m` hasta la puerta).
   - `dopplerLevel = 0f` (evita cambios de tono al desplazarse junto a los racks) y `priority = 200` (prioridad baja frente a Photon Voice y SFX de UI/minijuegos).
   - `clip.LoadAudioData()` previo a `Play()` y posicionamiento de `ElectricHumAudio` a media altura del rack (`y = 1.2`).
   - Suscripción a `SceneManager.sceneLoaded` en `OnEnable`/`OnDisable` manteniendo la guarda `go.GetComponent<AudioSource>() != null` para no duplicar `AudioSource`.

## Archivos modificados / creados

- [MissionPresentationConfig.cs](file:///D:/UNITY/TesisCybersecurity/CB5/Assets/Scripts/Incidents/UI/MissionPresentationConfig.cs)
- [MissionWorldPresentation.cs](file:///D:/UNITY/TesisCybersecurity/CB5/Assets/Scripts/Incidents/UI/MissionWorldPresentation.cs)
- [MissionPresentation.asset](file:///D:/UNITY/TesisCybersecurity/CB5/Assets/Resources/MissionPresentation.asset)
- [AI_HANDOFF.md](file:///D:/UNITY/TesisCybersecurity/CB5/Documentation/AI_HANDOFF.md), [PROJECT_STATUS.md](file:///D:/UNITY/TesisCybersecurity/CB5/Documentation/PROJECT_STATUS.md), [CHANGELOG_AI.md](file:///D:/UNITY/TesisCybersecurity/CB5/Documentation/CHANGELOG_AI.md), [SFX_MAPPING.md](file:///D:/UNITY/TesisCybersecurity/CB5/Documentation/SFX_MAPPING.md), [GAMEPLAY_V5_2_REPORT.md](file:///D:/UNITY/TesisCybersecurity/CB5/Documentation/GAMEPLAY_V5_2_REPORT.md)

## Validación ejecutada

- `unity command script recompile` / `recompile_status`: `completed`, `failed: false`, `compilationFailed: false`.
- `unity command console get -- --since 378 --level error`: `0` errores nuevos (`consoleErrors: 0`).
- `CyberDefenseValidation.Validate()` y `ValidateMissionNetworkBudget()` + verificación de los 9 `AudioClip` en `MissionPresentationConfig.Load()`: `true` (sin excepciones).
- `Tests/Mission/Run.ps1`: **86/86 PASS** (stubs de Fusion/Unity).
- Play Mode en `Environment 1.unity` (`AgentScripts/VerifyAmbiencePlayMode.cs`): `3` `AudioSource` activos (`Server01`, `ElectricHumAudio`, `ConsolaAdmin`), todos con `playing=True`, `loop=True`, `spatial=1`, `rolloff=Custom`, `doppler=0`, `priority=200` y sin duplicados tras re-habilitar `MissionWorldPresentation`.

## Limitaciones pendientes

- La escucha subjetiva en vivo del balance de volúmenes, transiciones de loop y prueba cooperativa de 2 clientes del mismo build con Photon Voice requiere ejecución manual en build (MPPM y generación de builds excluidos por instrucción).
