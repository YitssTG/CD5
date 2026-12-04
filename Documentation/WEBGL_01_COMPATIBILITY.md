# WebGL 01 — Compatibilidad (auditoría estática)

Fecha: 2026-12-04. Rama: `feature/webgl-itchio` (HEAD `1e7aefd`, sin commits propios). Revisión hecha por Claude al retomar el trabajo que Codex dejó al agotar su cuota.

## Alcance y límites de esta revisión

La revisión se hizo **leyendo archivos** del proyecto desde una sesión sin terminal. No se ejecutó Unity, Git, PowerShell, Python ni un navegador. En este documento, "verificado" significa comprobado en el código, los ajustes o los artefactos existentes. Todo lo que exige ejecutar algo figura como PENDIENTE y se detalla en `WEBGL_04_MULTIPLAYER_QA.md`. No se modificó código C#, escenas, prefabs, paquetes ni ajustes de Unity.

## Versiones instaladas

| Componente | Versión y fuente | Evidencia de compatibilidad WebGL |
| --- | --- | --- |
| Unity | 6000.3.9f1; WebGL Build Support instalado según `WEBGL_ITCHIO_DEPLOYMENT.md` | Existe una build generada en `Builds/WebGL-ItchIO/`. |
| Photon Fusion | 2.0.12 Stable 1861 (2026-03-19), `Assets/Photon/Fusion/build_info.txt` | Modo Shared, el mismo que usa el proyecto. Photon recomienda Shared para Web (fuente en el documento de despliegue). |
| Photon Realtime | 4.1.8.17 | `LoadBalancingClient.cs` (líneas 839–845 y 1236–1245) cambia a WebSocketSecure bajo `UNITY_WEBGL` cuando el protocolo es UDP o TCP. El prefab `Network Runner` serializa `Protocol: 0` (UDP) con `EnableProtocolFallback: 1`; en el player Web ese valor se sustituye en tiempo de ejecución. |
| Photon Voice | 2.63 (2026-02-23) | Su changelog documenta `WebAudioAudioOut`, `WebAudioMicIn`, AudioWorklet y `ThreadingEnabled` siempre falso en WebGL. |
| URP | 17.3.0 | Paquete oficial de Unity 6. Sombras ajustadas en `WebRenderPipeline.asset`. |
| Input System | 1.18.0 | Paquete oficial. No se auditó el mapa de acciones. |
| Post Processing v2 | 3.5.4 (en `manifest.json`) | PENDIENTE: comprobar qué efectos están activos. En general, WebGL 2 no dispone de compute shaders y algunos efectos de PPv2 dependen de ellos; esto es conocimiento general, no verificado en las escenas. |

Observaciones sobre paquetes (no se modificó nada, por la regla 12 de `AGENTS.md`):

- `com.coplaydev.unity-mcp` apunta a una ruta absoluta de otro equipo (`file:C:/Users/carra/...`). Es solo de Editor y no afecta al player, pero el proyecto no es portable mientras esa ruta no exista.
- `com.veriorpies.parrelsync` y `com.unity.multiplayer.playmode` son herramientas de Editor.
- Photon vive en `Assets/Photon`, no en `manifest.json`.

## Contenido de la build existente (análisis estático del bundle)

Método: se descomprimió `WebGL-ItchIO.data.unityweb` (Gzip), se leyó `data.unity3d` con una herramienta externa (UnityPy) y se buscaron nombres de clase en los metadatos IL2CPP. Esto comprueba **qué se compiló y empaquetó**, no cómo se comporta al ejecutarse.

| Comprobación | Resultado |
| --- | --- |
| Escenas incluidas (`BuildSettings`) | `Menu`, `Game` y `Environment 1`, en ese orden. `Environment 2` no está en la build. |
| Símbolo `CMPSETUP_COMPLETE` | Activo: `InGame_Manager` y `FusionConnection`, que están dentro de `#if CMPSETUP_COMPLETE`, figuran en los metadatos. La lista de símbolos del perfil lo contiene; la instantánea de Player Settings que el mismo asset guarda para la entrada `WebGL` no lo muestra, así que conviene no quitarlo de la lista del perfil. |
| Vistas de minijuegos | `BruteForceView`, `SqlDiagnosisView`, `PhishingInspectionView`, `SignalTraceView`, `IpTrackerView`, `NetworkRoutingView`, `CircuitRepairView` y `PhishingMemoryView` (por nombre de archivo, la de Simón Dice) están presentes, igual que `MinigameGuide`, `MinigameArtCatalog`, `TabletPresentation` y `RoleTerminalUI`. |
| Tutorial | 44 clips de voz presentes: GEN 9, PEN 13, ADM 15 y COOP 7, con 283,7 s y 6,58 MiB de datos. `TutorialDirector`, `TutorialEngine` y `TutorialVoicePlayer` están presentes. |
| Red y voz | `FusionConnection`, `RoleManager`, `PlayerStats`, `VoiceManager`, `VoiceNetworkObject`, `Recorder`, `WebBrowserSupport` y `RetryMicrophone` están presentes. |
| Photon Cloud | `PhotonAppSettings.asset` tiene configurados los App ID de Fusion, Voice y Chat (los valores no se reproducen aquí). `AppVersion` y `FixedRegion` están vacíos, `PeerMode` es 0 (un solo peer) y `ConnectionTimeout` es 10 s. Con `AppVersion` vacío, clientes Windows y Web comparten matchmaking. |

Esto confirma que H1 describía la build existente: el índice 3 no existe en ella. Esa build quedó desactualizada respecto al perfil corregido.

## Hallazgos en el código del proyecto

| ID | Severidad | Hallazgo | Evidencia | Acción recomendada |
| --- | --- | --- | --- | --- |
| H1 | Alta | El botón **Switch Scene** de `GameCanvas` (objeto `Switchtoscene2` en `Game.unity`) llama a `InGame_Manager.SwitchScene()`, que alterna entre los índices de build 2 (Environment 1) y 3 (Environment 2). El perfil Web solo incluye Menu (0), Game (1) y Environment 1 (2). En Web el índice 3 no existe. En Shared Mode, si un cliente Windows cambia de entorno, el cliente Web recibiría una escena que no posee. | `Game.unity`: `environment1: 2`, `environment2: 3`; `m_Scenes` del perfil Web; `InGame_Manager.cs` líneas 63–82. | Decisión del usuario. **Corrección aplicada al perfil (sin compilar ni probar):** `Environment 2.unity` se añadió como cuarta escena de `CyberDefenseCoop Web ItchIO.asset`, tras Environment 1. Así Menu=0, Game=1, Environment 1=2 y Environment 2=3, los mismos índices que la lista global de Windows, de modo que una `SceneRef` por índice significa lo mismo en ambos clientes. Falta reconstruir. No se auditó el contenido de `Environment 2` en busca de APIs problemáticas, ni se midió su peso. |
| H2 | Baja | `Menu.ExitGame()` llama a `Application.Quit()` fuera del Editor. En WebGL no tiene efecto, así que el botón de salir del menú principal no hará nada. | `Menu.cs` líneas 32–39. | Ocultar el botón en Web o aceptarlo. No aplicado. |
| H3 | Media | Ajustes, rebindings, progreso del tutorial, región y `has_pass` usan `PlayerPrefs`. En WebGL se guardan en IndexedDB del origen. En itch.io el juego corre en un iframe de otro dominio y algunos navegadores aíslan o descartan ese almacenamiento. `webGLDataCaching: 1` tiene la misma limitación. | `GameSetting.cs`, `SettingUIHandler.cs`, `TutorialPersistence.cs`, `FusionConnection.cs`, `RoomEntry.cs`. | PENDIENTE: probar en el iframe real si el tutorial se repite o se pierden ajustes entre sesiones. |
| H4 | Info | No se encontró `Thread`, `Task.Run`, `Task.Delay`, `Thread.Sleep`, `.Wait()` ni sockets en `Assets/Scripts` ni en `Assets/Clean Multiplayer Pro/Scripts` (sin contar `Editor Window`). `FusionConnection.cs` usa `async/await` con `Task.Yield()`, `JoinSessionLobby`, `StartGame` y `Shutdown`, que no requieren hilos. | Búsqueda de texto sobre esos directorios. | No se auditaron Photon, TextMesh Pro ni assets de terceros (iPoly3D, RealBlend, Heat UI). |
| H5 | Media | `FusionConnection` y `RoleSelectionUI` fijan `Cursor.lockState` y `Cursor.visible`. En navegadores el bloqueo de puntero exige un gesto del usuario, y Esc lo libera a nivel de navegador sin garantizar que Unity reciba la tecla. | `FusionConnection.cs` líneas 152 y 230; `RoleSelectionUI.cs` línea 87. | PENDIENTE: probar el flujo de Esc, pausa, Tab y recuperación del cursor en la build real. |
| H6 | Baja | El prefab `Network Runner` tiene `NetworkLogging: 1`. En WebGL un registro de red detallado cuesta CPU y llena la consola. | `Network Runner.prefab` línea 87. | Evaluar bajarlo tras el QA. No modificado (reglas 6 y 7 de `AGENTS.md`). |

## Código específico de Web que ya existe

- `Assets/Scripts/Platform/WebBrowserSupport.cs`, compilado solo con `UNITY_WEBGL && !UNITY_EDITOR`: carga `Resources/WebSupport/WebRenderPipeline` y la asigna a `QualitySettings.renderPipeline`; crea el objeto `WebBrowserSupport` (DontDestroyOnLoad) con `RetryMicrophone()`, que reinicia cada `Recorder` con `RecordingEnabled`. No cambia salas ni push-to-talk.
- `Assets/WebGLTemplates/CyberDefenseItch/index.html`: botón de inicio por clic, botones de micrófono y pantalla completa, `devicePixelRatio` limitado a 1,5 y aviso de pestaña en segundo plano. El botón de micrófono pide `getUserMedia`, detiene el stream de prueba y llama a `SendMessage('WebBrowserSupport','RetryMicrophone')`. El nombre del objeto coincide con el de `WebBrowserSupport.cs` (comprobado leyendo ambos archivos).
- `Builds/WebGL-ItchIO/index.html` es la plantilla con los marcadores sustituidos por los nombres de archivo reales; no hay otras diferencias.

## Controles y conflictos con el navegador

| Tecla | Riesgo | Tratamiento actual | Estado |
| --- | --- | --- | --- |
| WASD | Ninguno | — | PENDIENTE de prueba |
| Tab | Mueve el foco de la página | `preventDefault` solo si el canvas tiene el foco | PENDIENTE |
| F1 | Abre la ayuda en algunos navegadores | `preventDefault` con el canvas enfocado | PENDIENTE |
| F2, F3 | F3 abre la búsqueda en algunos navegadores | `preventDefault` con el canvas enfocado; el uso en el juego no se auditó | PENDIENTE |
| Esc | Reservada: sale del bloqueo de puntero y de la pantalla completa | No se puede interceptar | PENDIENTE: comprobar si abre la pausa |
| Enter | Ninguno conocido | — | PENDIENTE |
| Flechas | Pueden desplazar la página si hay scroll | No se cancelan; el canvas mide `100vh - 88px` | PENDIENTE: comprobar si aparece scroll |
| Clic | El primer clic es necesario para foco, audio y bloqueo de puntero | Pantalla "Iniciar juego" | PENDIENTE |
| F11, Ctrl+W y similares | Reservadas por el navegador | No se usan en el juego | — |

Los controles de Windows no se cambiaron. Solo se añadirá una alternativa específica de Web si la prueba real demuestra un conflicto; hoy no hay evidencia de uno, solo riesgos conocidos.

## Photon Voice y micrófono dentro de itch.io

- La documentación oficial de itch.io para juegos HTML no menciona permisos de micrófono ni el atributo `allow` del iframe.
- Mensajes públicos del foro de itch.io reproducen un `allow` del iframe que incluye `microphone`, `fullscreen *`, `autoplay` y `gamepad`, entre otros. Es evidencia de terceros, no una garantía vigente.
- Que funcione en `localhost` no demuestra nada sobre itch.io. La prueba válida es una página borrador o restringida en itch.io con la build real.
- Si el micrófono falla en el iframe, las alternativas compatibles son: abrir el juego en una pestaña propia o en un host propio donde se controle el iframe, o usar voz externa mientras tanto. No se plantea sustituir Photon Voice.
- Photon Voice documenta audio sin interrupción en pestañas en segundo plano, pero la conexión puede suspenderse; la plantilla ya muestra el aviso.
- Safari no figura como compatible con Photon Voice en la documentación consultada por Codex. La build no se declara compatible con móviles.

## Para declarar compatibilidad faltan

1. Reconstruir la build con el perfil corregido (H1) y medir el peso añadido por `Environment 2`.
2. Cargar la build por HTTP local y por itch.io (borrador) y revisar la consola del navegador.
3. Crear y unir salas, elegir roles y jugar con dos clientes.
4. Probar micrófono y Voice entre dos clientes en el iframe real.

Ver `WEBGL_04_MULTIPLAYER_QA.md`.
