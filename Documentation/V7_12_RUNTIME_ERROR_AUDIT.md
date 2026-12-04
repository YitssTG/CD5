# V7.1.1 — Auditoría de errores de runtime

Fecha: 2026-12-04. Rama: `feature/opencode-continuation`. Alcance: historial de 27 errores comunicado por el usuario; no se obtuvo una exportación íntegra con marcas de tiempo desde el sandbox.

| Registro | Evidencia | Diagnóstico | Acción |
| --- | --- | --- | --- |
| 24 `MissingComponentException` (`CyberFrontend(Clone)` 4, `Role status screen` 20) | `CyberButtonFeedback.OnPointerClick`, anterior línea 52; `GetComponent<AudioSource>() ?? AddComponent<AudioSource>()` | `??` evalúa el wrapper CLR y puede conservar un componente destruido por Unity. Además, la fuente estática cruza ciclos de vida de Canvas dinámicos. | Fuente propia por Canvas, comprobación de nulidad de Unity y configuración SFX. Véase V7_13. |
| `AddRecorder: recorder Recorder already added` | `FusionVoiceClient.VoiceFollowClientStart` registra `PrimaryRecorder` cuando `usePrimaryRecorder=1`; `VoiceNetworkObject.SetupRecorder` toma el mismo `PrimaryRecorder` si el avatar carece de Recorder hijo y lo registra de nuevo. | Doble registro del mismo objeto Recorder, reproducible por lectura del prefab y de ambos caminos de código. | `usePrimaryRecorder=0` en el prefab del Runner; `PrimaryRecorder` continúa asignado y queda a cargo de `VoiceNetworkObject`. Véase V7_14. |
| `DisconnectMessage. Code: 104` y `Kick Player [Player:2][2] from Session: ServerLogic` | Mensajes del mismo episodio de salida, según el reporte; no hay cronología completa ni `DisconnectInfo` del Runner. | Una expulsión o cierre comunicado por servidor/plugin. No alcanza para distinguir salida intencional, error de protocolo, timeout o fallo del proyecto. No se cuentan como dos fallos independientes. | Ningún cambio de red. Capturar contexto con dos clientes. |

`FusionConnection.ReturnToMenuAsync` ejecuta `Runner.Shutdown()` y destruye el Runner; `OnShutdown` evita reentrar cuando `_returningToMenu` es verdadero. `OnPlayerLeft` notifica la salida al incidente y a la lista de sesión. `VoteKickManager` requiere más de dos jugadores para iniciar voto y su salida usa `ReturnToMenu`; no hay evidencia de que haya provocado este registro en una sala de dos.

La documentación de Photon indica que `ServerLogic` puede ser una razón general y que `DisconnectInfo` reúne la causa y el mensaje específicos: [Photon Fusion Disconnect Info](https://doc.photonengine.com/fusion/v2/manual/connection-and-matchmaking/disconnect-info). Para cerrar el diagnóstico se necesitan marcas de tiempo, operación ejecutada por ambos clientes, motivo de `OnShutdown`, `OnDisconnectedFromServer` y `Runner.DisconnectInfo` o logs equivalentes. No se modificó la arquitectura de Fusion.

Respaldos anteriores a los cambios: `Documentation/Backups/V7_11_Runtime_20261204_010917/`.
