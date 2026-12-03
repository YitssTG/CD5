# V6.5 — Cooperación y casos extremos

| Caso | Comportamiento esperado por código | Evidencia / riesgo pendiente |
|---|---|---|
| Un jugador avanza más rápido | Cada `TutorialDirector` es local y usa rol propio; `CooperativeIncident` lleva misión compartida. | La cola salta pasos ya superados mientras espera, pero no reevalúa todos los skips en pasos activos. Probar anticipaciones con dos clientes. |
| Pentester acaba Brute antes | Puede pasar a SQL y ticket; Admin espera paso 3. | No se ve dependencia circular de misión. `ADM_16` propuesto para orientar espera, aún sin clip ni código. |
| Admin espera reporte | `ADM_03_CODE` espera `CurrentStep==3 && Submitted`. | Sin nueva voz; tarjeta puede estar oculta en `IsWaitingForStartCondition`. Tablet muestra estado. Probar si el jugador entiende que debe esperar. |
| Ticket rechazado | Autoridad vuelve a paso 2 y nuevo envío incrementa versión. | T01 corregido: Admin vuelve a `ADM_03_CODE`, no acepta código viejo como completado, tablet informa espera. Prueba de motor 139/139. Falta partida real. |
| Tablet repetida / pestaña anticipada | Estado de página y contexto se reevalúan; no se pierde formulario al cerrar. | Confirmar targets y que audio de grupo no se reinicia con aperturas repetidas. |
| Escape | Overlay pausa voz; `HeatSessionUI` conserva tiempo de red. | Probar posición de reproducción y temporizador; no se ejecutó Play Mode. |
| Minijuego perdido / intentos agotados | Brute e IP tienen estados Failed/Locked y reintento temporal, Simon permite reintento. | Comprobar que retenciones no mantienen reloj parado por encima del máximo de 45 s. |
| Desconexión/reconexión | `CooperativeIncident` interrumpe sesión; `TutorialDirector.ResetAndHideSession` libera holds. | Harness cubre interrupción lógica, no reingreso Photon/Voice. Prueba real obligatoria. |
| Siguiente incidente | `IncidentNumber` cambia sin reiniciar cola local; FrontEnd muestra briefing; modo autónomo persiste por rol. | Comprobar que ninguna voz SQL pendiente suena sobre briefing Phishing. |
| Repetición voluntaria | Botón `Repetir tutorial guiado` llama `ReplayForCurrentRole`; no borra `PlayerPrefs`. | Verificar si la repetición durante una fase avanzada salta pasos obsoletos y no bloquea la misión. |

No se introdujeron cambios de red. `RPC_BruteTutorialHold`/`RPC_IpTutorialHold` comprueban rol, incidente y autoridad; el estado temporal se libera en reset de minijuego y por `TutorialDirector` al salir. La prueba con dos clientes debe observar el reloj en ambos lados y el estado del segundo jugador, especialmente durante pausas, bloqueo temporal y desconexión.
