# V6.5 — Recorrido del jugador (reconstruido por código)

**Método:** `CyberFrontEnd`, `RoleManager`, `CooperativeIncident`, `RoleTerminalUI`, vistas y pasos del tutorial. No se realizó una partida completa; “ve” y “oye” son expectativas de implementación, no observaciones de dos clientes.

| Momento | Ve y oye según implementación | Debe saber / hacer / control | Error, anticipación y recuperación | Confirmación |
|---|---|---|---|---|
| Menú principal | Bienvenida y páginas de `CyberFrontEnd`; instructor inactivo. | Entrar a salas desde el menú; ratón. | El tutorial no arranca mientras `IsBlocking`. | Cambio a pantalla de salas. |
| Crear/unirse a sala | Lista y controles de sala; sin voz tutorial. | Anfitrión crea; compañero se une. | Conexión fallida debe tratarla FrontEnd/Fusion, sin estado tutorial. | Ambos aparecen en sesión. |
| Roles | Dos roles y confirmación; sin voz tutorial. | Elegir roles distintos y confirmar. | Si falta rol/compañero, `GameStarted` no avanza. | Se abre briefing. |
| Briefing | Página 5 y `INICIAR SIMULACIÓN`; sin instructor. | Cada jugador confirma su propio inicio. | Si uno espera, no hay reloj activo. | `MissionPhase.Active` cuando ambos confirman. |
| Controles básicos | HUD, tarjeta y GEN_01..09. | WASD, ratón, Shift, E, V, TAB, F1. | TAB abierta impide explicar HUD; recuperación pide cerrarla. E puede confirmarse sin estación (T05). | Prompt verde y avance por acción/fin del clip. |
| Objetos y estaciones | Marcador de Server01 o ConsolaAdmin. | Acercarse; E abre estación; TAB abre tablet. | La proximidad se reevalúa; si sale, tarjeta pide regresar. | Estado de cercanía y botón habilitado. |
| Tablet / HUD | Pestañas Operaciones, Tickets, Historial, Tutorial; HUD sólo al cerrar. | TAB abre/cierra, F1 muestra cursor; elegir pestaña. | Context recovery guía página y cursor. Si cierra, mantiene progreso de formulario. | Resaltado del target y cambio de página. |
| Pentester: ID | Etiqueta física, campo de ID y acción `Conectar al servidor`; PEN_04. | Leer ID, teclearlo y estar cerca del servidor. | ID erróneo no completa microacción ni backend; puede corregirlo. | `ServerIdentified` autorizado. |
| Pentester: Brute Force | Cinco columnas y franja central; PEN_05..10. | Iniciar y detener cada carácter en franja con Espacio/Enter/clic. | Fallo/tiempo agota intento y habilita reintento; retención de explicación tiene máximo 45 s. | `BruteState.Solved`; termina entrenamiento estricto. |
| Pentester: SQL | Matriz 6×8 y pistas; ayuda autónoma PEN_11. | Distinguir evidencias de tráfico normal y confirmar 3 filas. | Tres filas incorrectas no superan la misión; feedback y reintento. | `CurrentStep=2`. |
| Pentester: ticket | Formulario de 4 campos, evidencias y comentario opcional; ayuda PEN_12. | Redactar reporte coherente, enviar y comunicar `TK-*`. | Un formulario completo puede ser incoherente; Admin devuelve, Pentester corrige y reenvía; no se revela respuesta automática. | Ticket `Submitted`, nueva versión/código. |
| Admin: espera/revisión | Pestaña Tickets y `ADM_03/04` en entrenamiento estricto. | Esperar reporte, pedir código, desbloquear y contrastar evidencias. | Tras devolución, espera nuevo ticket y nuevo código (T01 corregido). | Ticket aceptado y `CurrentStep=4`. |
| Admin: IP Tracker | IP objetivo, matriz y selector; ADM_05..09. | Iniciar, ubicar 4 octetos, capturar. | Error, tiempo o agotamiento llevan a reintento/bloqueo temporal; autoridad decide. | `IpAccessOpen` autorizado; termina entrenamiento estricto. |
| Admin: contención y Simón | Opciones de servicio, luego matriz 5×5; ayudas autónomas. | Elegir respuesta basada en evidencia; observar y repetir 3 rondas. | Opción mala penaliza; secuencia errónea permite reintentar. | `CurrentStep=6`, verificación pendiente. |
| Pentester: verificación | Operaciones y elección de prueba. | Comprobar seguridad y acceso legítimo. | Respuesta errónea aplica reglas normales de misión. | SQL resuelto y reporte final/transición. |
| Incidente Phishing | Nuevo briefing, Mail Inspector, IP, contención y verificación. | Comparar dominio oficial, señales observables; cooperar. | Cuatro marcas erróneas no cierran la ayuda (T03 corregido); la autoridad rechaza la respuesta. | Reporte, contención y resultado educativo final. |

## Supuestos pedagógicos pendientes

1. `GEN_05` supone que pulsar E equivale a interactuar, aunque el jugador podría estar lejos de una estación.
2. La diferencia entre HUD, tablet y consola física se introduce mediante UI y prompts, pero no se validó con un principiante. Una prueba de cinco participantes debería medir confusión sin ayudas del moderador.
3. El paso de Brute Force/IP a juego autónomo se produce por estado, pero falta una confirmación audible específica de la nueva libertad. El plan de voz incluye esa transición una sola vez por rol.
4. Tras un ticket devuelto, Admin necesita orientación de espera y Pentester entender que el código de la versión reenviada cambia. El texto de Admin ya fue corregido; el nuevo audio queda pendiente.

## Preguntas para QA manual

Para cada fila registrar: captura, clip realmente oído, control utilizado, acción incorrecta, recuperación, indicador de éxito, tiempo hasta entenderlo y si hubo ayuda externa. Repetir con ambos roles y con un jugador que actúe antes de que el otro llegue al mismo punto.
