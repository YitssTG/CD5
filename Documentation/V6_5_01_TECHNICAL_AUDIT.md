# V6.5 — Auditoría técnica independiente

Alcance: lectura de `TutorialDirector`, `Engine`, `Context`, `Models`, `Persistence`, `InputTracker`, `SpotlightOverlay`, `ControlPromptView`, `VoicePlayer`, `VoiceCatalog`, `TargetRegistry`, las cuatro familias de pasos, `RoleTerminalUI`, `CooperativeIncident`, vistas SQL/Phishing/Brute/IP, flujo de misión, FrontEnd, HUD y pausa. No equivale a una partida real.

## Hallazgos con evidencia

| ID | Gravedad | Evidencia y causa raíz | Efecto | Solución / estado |
|---|---|---|---|---|
| T01 | P1 | `CooperativeIncident.RPC_ReviewTicket`: al devolver, `TicketState=Returned`, `CurrentStep=2`. `TutorialStepsAdmin.CreateAdm04Read/CreateAdm04Review` no tenían retorno; `TutorialDirector.UpdateContext` consideraba desbloqueada la versión devuelta. | Admin permanecía en revisión de un reporte cuya acción ya no estaba disponible; tras reenviar una versión nueva podía quedar esperando el estado equivocado. | Corregido: volver a `ADM_03_CODE`, esperar versión nueva y mostrar espera en `RoleTerminalUI.Tickets`. Prueba de regresión del motor. |
| T02 | P2 | `TutorialStepsCooperative.BuildPreMissionReady` se ejecuta con `MissionPhase.Active`, pero su texto decía que las confirmaciones iniciarían la misión. `TutorialStepsGeneral.GEN_01` también situaba el aprendizaje antes de iniciar. | Narración visual contradice el estado del jugador. | Textos UI corregidos. MP3 pendientes de contraste y posible reemplazo. |
| T03 | P2 | `TutorialStepsPentester.CreatePen13Inspect` cerraba la ayuda con cuatro marcas cualesquiera; `TutorialDirector` calculaba `PhishingMarkedValid` con `MarkedCount==4`. `IncidentEngine.TryResolveAnswer` exige la máscara exacta. | La ayuda podía declararse terminada con una selección que la misión rechaza. | Corregido: la vista compara contra `MinigameSelection.CorrectMask` del paso autorizado; error genérico sin revelar respuesta. La autoridad de Fusion sigue validando. |
| T04 | P2 | `TutorialInputTracker.Sample` suma `VoiceHeldSeconds` por `inputs.pushToTalk` y otra vez por `Keyboard.current.vKey`; también puede sumar giro de cámara por input y yaw. | Controles se confirman antes del umbral indicado; impacto pedagógico, no de misión. | Pendiente de medición funcional antes de tocar captura de input. |
| T05 | P2 | `GEN_05` se completa con `input.interact` o pulsar E en cualquier lugar, sin comprobar que una estación respondió. | El jugador puede creer que aprendió la interacción sin haberla realizado. | Pendiente: UX de prueba manual; evitar acoplar este paso a una estación inaccesible. |
| T06 | P2 | `TutorialModels.RequireActiveTarget` existe pero `HasVisualContext` no consulta `TutorialTargetRegistry`; el overlay admite target ausente y sigue la voz. | Una instrucción puede empezar sin resaltado si el registro todavía no existe o la vista está oculta. | Pendiente de validación visual de targets antes de introducir un bloqueo que pueda crear interbloqueos. |
| T07 | P2 | `TutorialSpotlightOverlay` ubica tarjeta por candidatos y comprueba `CanvasGroup`, pero sólo se capturó Game View del menú a 1280×720; no se vio tutorial de gameplay ni se midieron cortes a distintas resoluciones. | Superposición/escalado no descartados. | Guía de QA visual preparada; no se declara aprobado. |

No se observó evidencia de P0 en la inspección ni en el harness, pero no se descarta un bloqueo en una partida real. P3: reducir microacciones informativas consecutivas de minijuegos sólo tras observación de jugadores; no se implementó.

## Invariantes revisados

- `PEN_04_INPUT` usa coincidencia de ID, `ADM_03_CODE` coincidencia de código y `PEN_11_CLUES` selección SQL válida. El paso puede revertir si se invalida antes de confirmar. El backend también verifica ID/código/evidencias.
- El fin estricto depende de `BruteState == Solved` o acceso IP concedido por la autoridad; no de un clic local. `PEN_10` y `ADM_09` son los últimos pasos estrictos. La marca de `PlayerPrefs` se escribe al finalizar esa cola.
- `SetBruteTutorialHold` y `SetIpTutorialHold` usan RPC de rol autorizado y tope de 45 s; `TutorialDirector` libera ambas retenciones en salida, pausa de fase, fin de cola y destrucción. Su comportamiento con desconexión debe observarse en dos clientes.
- `TutorialVoicePlayer` usa un único `AudioSource`, `Stop()` previo a `PlayClip()` y pausa/reanudación. `AudioGroupId` evita repetir clip entre microacciones. No se ha escuchado una partida para comprobar ritmo real.
- `TutorialGate` no está conectado a controles de producción (`rg TutorialGate Assets -g '*.cs'` sólo encuentra gate/director). El entrenamiento estricto consiste en la cola obligatoria, no en bloquear físicamente todas las acciones anticipadas.
- `BuildAutonomousTips` es secuencial y opcional (`NonInvasive`, `Omitir`); no se deben forzar decisiones correctas en la etapa libre.

## Dependencias y límite de confianza

`CooperativeIncident` conserva Photon Fusion Shared, RPC a StateAuthority y estado autorizado. `RoleTerminalUI` conserva la tablet física y sus vistas; `CyberFrontEnd` controla salas, roles y briefing; `HeatSessionUI` controla pausa y cursor. No se modificaron red, escenas, prefabs, paquetes ni reglas del minijuego. Unity CLI se localizó después en el perfil y la recompilación del Editor terminó sin errores; `Validate()`, presupuesto de red y `ValidateV6Final.Run()` devolvieron éxito. Play Mode sólo cubrió la escena Menu, no una partida de dos clientes. `dotnet build Assembly-CSharp.csproj --no-restore` también terminó con 0 errores.
