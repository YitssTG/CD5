# V6.5 — Auditoría de diálogos e instructor

## Evidencia disponible

`Assets/Sfx/TutorialVoice` contiene 44 MP3 (9 GEN, 13 PEN, 15 ADM, 7 COOP). `TutorialVoiceCatalog.asset` contiene 44 entradas; se compararon sus GUID con los `.meta` de los 44 archivos: **0 discrepancias**. `TutorialSteps*` contiene el texto de tarjeta y `VoiceClipId`, pero **no existe una transcripción fiable de los MP3**. Por tanto no se atribuyen frases exactas a los audios ni se certifica su semántica. La escucha, duración real, pronunciación y mezcla quedan pendientes.

## Momento de reproducción

| Grupo | Uso actual por código | Juicio y límite |
|---|---|---|
| GEN_01..09 | Tras `GameStarted`, `MissionPhase.Active`, FrontEnd no bloqueante y avatar controlable. GEN_02..07 esperan acciones; GEN_08..09 esperan tablet cerrada/HUD. | El orden de controles es razonable. GEN_01 tiene nueva tarjeta porque la anterior decía “antes de iniciar”. Se debe escuchar su MP3 y reemplazar si conserva esa frase. GEN_05 confirma tecla E sin interacción efectiva. |
| PEN_01..04 | Rol, estación, pestañas, ID y botón. | PEN_03 exige cambio real de pestaña. PEN_04 se reproduce una vez para entrada y envío; verificar si su audio explica ambas acciones. |
| PEN_05..10 | Inicio y explicación de Brute Force; temporizador retenido sólo en pasos informativos. | PEN_06..08 son tres clips consecutivos antes del primer acierto: medir si son demasiados y si el límite de 45 s alcanza en equipos lentos. PEN_10 comienza tras primer acierto, no después de resolver cinco columnas. |
| ADM_01..04 | Rol, consola, código, revisión. ADM_03/04 se comparten por microacciones. | El rechazo de reporte estaba mal recuperado (T01 corregido). Hace falta una indicación breve del nuevo código; no repetir toda la explicación de revisión. |
| ADM_05..09 | IP objetivo, matriz, selector, captura. | Los cuatro audios informativos se encadenan antes de completar el juego. Medir ritmo y tope de retención de 45 s. ADM_09 no equivale a éxito hasta `IpAccessOpen`. |
| PEN_11..13, ADM_10..15 | Ayudas autónomas posteriores al primer minijuego. | Sólo se usan PEN_11, PEN_12, PEN_13 y ADM_10, ADM_11, ADM_15 como tips en la cola actual. Los demás IDs no se reproducen desde esa cola, aunque permanecen en catálogo y builders detallados. No afirmar que se oyen en el juego actual. |
| COOP_01..07 | `COOP_01` entra en cola estricta; `COOP_02` sólo en Admin. `COOP_03..07` están definidos, pero no se agregan a `StartQueueForRole` V6.4. | La tarjeta antigua de COOP_01 contradijo el estado activo (T02 corregido). Escuchar el clip y reemplazar si dice lo mismo. COOP_03..07 son activos históricos sin uso en el flujo actual; no planear reemplazos urgentes de clips que no suenan. |

## Reglas de reproducción verificadas por código

- `TutorialVoicePlayer.PlayClip` detiene el clip previo y usa un solo `AudioSource`; `Pause`/`Resume` evitan reinicio al usar Escape. `TutorialSpotlightOverlay` recuerda `AudioGroupId` entre microacciones y no arranca el audio del paso mientras `TutorialEngine.IsWaitingForContext`.
- `AutoAdvanceOnAudioEnd` sólo se usa en instrucciones informativas; la misión real usa estado autorizado de Fusion. Si un clip falta, `HasFinishedAudio` permite avanzar tras 2 s; no se agregaron IDs sin archivo al código.
- En el flujo actual, la voz de transición a modo autónomo y la espera tras ticket devuelto no existen como clips específicos. Se proponen en `V6_5_VOICE_SCRIPT.md` con disparos de una sola vez, después de disponer de MP3.

## Revisión de contenido solicitada al propietario de los MP3

Escuchar/transcribir los 44 clips y anotar por ID: texto literal, duración, lugar real de reproducción, si ordena pulsar un control inexistente, si menciona un reloj aún detenido, si revela una respuesta, si la tarjeta coincide, y si se corta por completar la acción antes de terminar. Prioridad de escucha: GEN_01, COOP_01, PEN_04, PEN_05..10, ADM_03..09, PEN_11..13 y ADM_10/11/15. Los demás se conservan de forma provisional; “conservar” no es aprobación acústica.
