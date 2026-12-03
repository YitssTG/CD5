# V6.5 — Guion para ElevenLabs e integración posterior

Este documento **no añade referencias a MP3 ausentes**. El usuario generará las voces. Duraciones nuevas estimadas a ritmo natural de 140–160 palabras/min. Las condiciones propuestas requieren código de integración posterior y una prueba de dos clientes. En las tablas, “fin” significa cerrar la instrucción, nunca otorgar éxito de misión sin autoridad.

## 1. Nuevos audios imprescindibles

| ID | Archivo MP3 exacto | Carpeta de destino | Rol | Etapa | Texto exacto que debe narrarse | Condición de reproducción futura | Condición de finalización | Duración estimada | Prioridad | Justificación |
|---|---|---|---|---|---|---|---|---|---|---|
| GEN_10 | GEN_10.mp3 | `Assets/Sfx/TutorialVoice/General/` | Ambos | GEN_07→08 | Cierra la tablet con Tab. El objetivo que vas a consultar está en el panel del juego. | Tablet abierta al quedar pendiente GEN_08; una vez por sesión. | Tablet cerrada; entonces inicia GEN_08. | 7 s | P1 | Evita explicar HUD oculto; no repetir cada cierre. |
| PEN_14 | PEN_14.mp3 | `Assets/Sfx/TutorialVoice/Pentester/` | Pentester | Tras Brute Force | Acceso completado. Ahora revisa los registros del servidor y distingue las señales de ataque del tráfico normal. | `BruteState.Solved` y paso SQL de evidencias visible; una vez por incidente. | Fin de clip o entrada al diagnóstico. | 8 s | P2 | Hace explícita la transición a SQL sin dictar respuesta. |
| PEN_15 | PEN_15.mp3 | `Assets/Sfx/TutorialVoice/Pentester/` | Pentester | Ticket devuelto | El Administrador devolvió el reporte. Revisa los campos señalados, corrígelo y envía una nueva versión. Comparte el nuevo código. | Cambio autorizado `TicketState` a Returned; una vez por versión. | Fin de clip; misión permanece en ticket. | 9 s | P1 | Orienta la recuperación cooperativa. |
| ADM_16 | ADM_16.mp3 | `Assets/Sfx/TutorialVoice/Admin/` | Administrador | Espera de ticket | El Pentester está preparando el reporte. Puedes explorar y comunicarte mientras esperas; te avisaremos cuando llegue. | Espera en `ADM_03_CODE` con `CurrentStep=2`; una vez por espera, no en bucle. | Nuevo ticket Submitted o fin de espera. | 9 s | P2 | Evita que el Admin interprete la espera como bloqueo. |
| ADM_17 | ADM_17.mp3 | `Assets/Sfx/TutorialVoice/Admin/` | Administrador | Tras IP Tracker | Acceso concedido. Elige la medida de contención según la evidencia del reporte y confirma tu decisión en la consola. | `IpAccessOpen` autorizado, primera llegada a contención. | Fin de clip o contención confirmada. | 9 s | P2 | Separa éxito de minijuego y decisión posterior. |
| COOP_08 | COOP_08.mp3 | `Assets/Sfx/TutorialVoice/Cooperative/` | Ambos | Fin del entrenamiento estricto | Has completado el entrenamiento inicial. Desde ahora decidirás con más autonomía; consulta la ayuda de la tablet cuando la necesites. | Cola estricta finalizada por estado autorizado; una vez por rol y sesión. | Fin de clip; ayudas quedan no invasivas. | 10 s | P1 | Comunica el cambio de reglas pedagógicas. |

## 2. Audios existentes propuestos para reemplazo

La propuesta se basa en la **tarjeta asociada**, no en una transcripción de MP3. Escuchar primero: si el clip ya dice lo correcto, se conserva. No sobrescribir los originales durante V6.5.

| ID | Archivo MP3 exacto | Carpeta de destino | Rol | Etapa | Texto exacto propuesto | Condición de reproducción | Condición de finalización | Duración estimada | Prioridad | Justificación |
|---|---|---|---|---|---|---|---|---|---|---|
| GEN_01 | GEN_01 — Bienvenida.mp3 | `Assets/Sfx/TutorialVoice/General/` | Ambos | Inicio activo | Bienvenido a CyberDefenseCoop. La simulación ya comenzó. Primero practicarás los controles; después conocerás tu función en el equipo. | Simulación Active y avatar controlable. | Fin del clip. | 9 s | P1 | La tarjeta anterior situaba el aprendizaje antes del inicio. |
| COOP_01 | COOP_01.mp3 | `Assets/Sfx/TutorialVoice/Cooperative/` | Ambos | Tras presentación del rol | La operación ya está en marcha. Mantente en contacto con tu compañero: cada rol aporta una parte de la respuesta. | Después de PEN_03 o ADM_02, en Active. | Fin del clip. | 8 s | P1 | El texto anterior anunciaba un inicio futuro que ya ocurrió. |

## 3. Audios opcionales

| ID | Archivo MP3 exacto | Carpeta de destino | Rol | Etapa | Texto exacto que debe narrarse | Condición de reproducción futura | Condición de finalización | Duración estimada | Prioridad | Justificación |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| GEN_11 | GEN_11.mp3 | `Assets/Sfx/TutorialVoice/General/` | Ambos | Referencia de interfaces | El HUD muestra tu objetivo. La tablet reúne operaciones y reportes. La consola física habilita acciones al acercarte. | Sólo al pedir ayuda de referencia, nunca automáticamente en medio de minijuego. | Fin del clip. | 10 s | P3 | Aclara tres superficies sin añadir pasos obligatorios. |
| PEN_16 | PEN_16.mp3 | `Assets/Sfx/TutorialVoice/Pentester/` | Pentester | Error SQL | Esa selección no demuestra el ataque. Relee la pista de cada fila y compara la actividad normal con el acceso indebido. | Primer rechazo SQL; máximo una vez por incidente. | Fin del clip; reintento libre. | 9 s | P3 | Feedback auditivo moderado sin revelar filas correctas. |
| ADM_18 | ADM_18.mp3 | `Assets/Sfx/TutorialVoice/Admin/` | Administrador | Reintento IP | El rastreo se detuvo. Espera a que termine el bloqueo temporal y vuelve a buscar la dirección completa. | Primer agotamiento de intentos IP; una vez por incidente. | Fin del clip; no altera temporizador. | 8 s | P3 | Reduce confusión tras un fallo, sin narrar cada intento. |
| COOP_09 | COOP_09.mp3 | `Assets/Sfx/TutorialVoice/Cooperative/` | Ambos | Verificación final | La respuesta está aplicada. Falta comprobar que el riesgo quedó contenido y que el acceso legítimo sigue funcionando. | Primera entrada autorizada a Verification. | Fin del clip o misión resuelta. | 9 s | P3 | Marca la última responsabilidad compartida. |

## 4. Audios existentes que pueden conservarse provisionalmente

**No hay transcripción fiable:** en “texto” se indica “pendiente de transcripción”, nunca se inventa el contenido. “Conservar” significa que el código no presenta contradicción evidente y que el clip/registro existe; no certifica su contenido audible. Duración real por medir. Carpeta raíz común: `Assets/Sfx/TutorialVoice/`.

| ID | Archivo MP3 exacto | Carpeta de destino | Rol | Etapa | Texto exacto | Reproducción actual | Fin del paso | Duración | Prioridad | Justificación |
|---|---|---|---|---|---|---|---|---|---|---|
| GEN_02 | GEN_02 — Movimiento.mp3 | `General/` | Ambos | Movimiento | Pendiente de transcripción | GEN_02 activo | WASD real | Por medir | P2 | Control básico. |
| GEN_03 | GEN_03 — Cámara.mp3 | `General/` | Ambos | Cámara | Pendiente de transcripción | GEN_03 activo | Giro medido | Por medir | P2 | Control básico. |
| GEN_04 | GEN_04 — Correr.mp3 | `General/` | Ambos | Sprint | Pendiente de transcripción | GEN_04 activo | Shift + movimiento | Por medir | P2 | Control básico. |
| GEN_05 | GEN_05 — Interacción.mp3 | `General/` | Ambos | Interacción | Pendiente de transcripción | GEN_05 activo | Tecla E detectada | Por medir | P2 | Revisar pedagogía T05. |
| GEN_06 | GEN_06 — Comunicación.mp3 | `General/` | Ambos | Voz | Pendiente de transcripción | GEN_06 activo | V mantenida | Por medir | P2 | Control cooperativo. |
| GEN_07 | GEN_07 — Tablet.mp3 | `General/` | Ambos | Tablet | Pendiente de transcripción | GEN_07 activo | Tablet abierta | Por medir | P2 | Explica TAB/F1. |
| GEN_08 | GEN_08 — Objetivos.mp3 | `General/` | Ambos | HUD | Pendiente de transcripción | HUD visible, tablet cerrada | Fin del clip | Por medir | P2 | Contexto visible. |
| GEN_09 | GEN_09 — Estabilidad.mp3 | `General/` | Ambos | HUD red | Pendiente de transcripción | HUD visible, tablet cerrada | Fin del clip | Por medir | P2 | Contexto visible. |
| PEN_01 | PEN_01.mp3 | `Pentester/` | Pentester | Rol | Pendiente de transcripción | Tras GEN_09 | Fin del clip | Por medir | P2 | Presentación. |
| PEN_02 | PEN_02.mp3 | `Pentester/` | Pentester | Server01 | Pendiente de transcripción | Tras PEN_01 | Cercanía | Por medir | P2 | Ubicación. |
| PEN_03 | PEN_03.mp3 | `Pentester/` | Pentester | Pestañas | Pendiente de transcripción | Tablet y cursor listos | Cambio real de pestaña | Por medir | P2 | Navegación. |
| PEN_04 | PEN_04.mp3 | `Pentester/` | Pentester | ID | Pendiente de transcripción | Campo visible; una vez por grupo | Servidor identificado | Por medir | P2 | ID y botón. |
| PEN_05 | PEN_05.mp3 | `Pentester/` | Pentester | Brute inicio | Pendiente de transcripción | Botón iniciar visible | BruteRunning | Por medir | P2 | Inicia juego. |
| PEN_06 | PEN_06.mp3 | `Pentester/` | Pentester | Franja | Pendiente de transcripción | Brute visible | Fin clip/acierto | Por medir | P2 | Mecánica. |
| PEN_07 | PEN_07.mp3 | `Pentester/` | Pentester | Objetivo | Pendiente de transcripción | Brute visible | Fin clip/acierto | Por medir | P2 | Mecánica. |
| PEN_08 | PEN_08.mp3 | `Pentester/` | Pentester | Parada | Pendiente de transcripción | Brute visible | Fin clip/acierto | Por medir | P2 | Mecánica. |
| PEN_09 | PEN_09.mp3 | `Pentester/` | Pentester | Primer acierto | Pendiente de transcripción | Brute visible | Primer acierto autorizado | Por medir | P2 | Práctica. |
| PEN_10 | PEN_10.mp3 | `Pentester/` | Pentester | Final Brute | Pendiente de transcripción | Tras primer acierto | Solved autorizado | Por medir | P2 | Cierre estricto. |
| PEN_11 | PEN_11.mp3 | `Pentester/` | Pentester | SQL | Pendiente de transcripción | Tip en SQL | Selección válida/omitir | Por medir | P2 | Ayuda libre. |
| PEN_12 | PEN_12.mp3 | `Pentester/` | Pentester | Ticket | Pendiente de transcripción | Tip en formulario | Campo elegido/omitir | Por medir | P2 | Ayuda libre. |
| PEN_13 | PEN_13.mp3 | `Pentester/` | Pentester | Phishing | Pendiente de transcripción | Tip en inspector | Máscara válida/omitir | Por medir | P2 | Ayuda libre. |
| ADM_01 | ADM_01.mp3 | `Admin/` | Administrador | Rol | Pendiente de transcripción | Tras GEN_09 | Fin del clip | Por medir | P2 | Presentación. |
| ADM_02 | ADM_02.mp3 | `Admin/` | Administrador | Consola | Pendiente de transcripción | Tras ADM_01 | Cercanía | Por medir | P2 | Ubicación. |
| ADM_03 | ADM_03.mp3 | `Admin/` | Administrador | Código | Pendiente de transcripción | Ticket Submitted y código visible | Desbloqueo autorizado | Por medir | P2 | Repetir sólo por versión. |
| ADM_04 | ADM_04.mp3 | `Admin/` | Administrador | Revisión | Pendiente de transcripción | Reporte desbloqueado | Aceptar/devolver | Por medir | P2 | Decisión. |
| ADM_05 | ADM_05.mp3 | `Admin/` | Administrador | IP acceso | Pendiente de transcripción | IP gate visible | Fin clip/acceso | Por medir | P2 | Mecánica. |
| ADM_06 | ADM_06.mp3 | `Admin/` | Administrador | IP objetivo | Pendiente de transcripción | IP gate visible | Fin clip/acceso | Por medir | P2 | Mecánica. |
| ADM_07 | ADM_07.mp3 | `Admin/` | Administrador | IP matriz | Pendiente de transcripción | IP gate visible | Fin clip/acceso | Por medir | P2 | Mecánica. |
| ADM_08 | ADM_08.mp3 | `Admin/` | Administrador | IP selector | Pendiente de transcripción | IP gate visible | Fin clip/acceso | Por medir | P2 | Mecánica. |
| ADM_09 | ADM_09.mp3 | `Admin/` | Administrador | IP captura | Pendiente de transcripción | IP gate visible | Acceso autorizado | Por medir | P2 | Cierre estricto. |
| ADM_10 | ADM_10.mp3 | `Admin/` | Administrador | Contención | Pendiente de transcripción | Tip tras IP | Opción/omitir | Por medir | P2 | Ayuda libre. |
| ADM_11 | ADM_11.mp3 | `Admin/` | Administrador | Simón Dice | Pendiente de transcripción | Tip en reparación | Inicio/omitir | Por medir | P2 | Ayuda libre. |
| ADM_12 | ADM_12.mp3 | `Admin/` | Administrador | Simón secuencia | Pendiente de transcripción | No en cola V6.4 | N/A | Por medir | P3 | Activo histórico, no borrar. |
| ADM_13 | ADM_13.mp3 | `Admin/` | Administrador | Simón rondas | Pendiente de transcripción | No en cola V6.4 | N/A | Por medir | P3 | Activo histórico, no borrar. |
| ADM_14 | ADM_14.mp3 | `Admin/` | Administrador | Verificación | Pendiente de transcripción | No en cola V6.4 | N/A | Por medir | P3 | Activo histórico, no borrar. |
| ADM_15 | ADM_15.mp3 | `Admin/` | Administrador | Phishing | Pendiente de transcripción | Tip contención | Opción/omitir | Por medir | P2 | Ayuda libre. |
| COOP_02 | COOP_02.mp3 | `Cooperative/` | Ambos | Comunicación | Pendiente de transcripción | Cola Admin en Active | Fin del clip | Por medir | P2 | Coordina roles. |
| COOP_03 | COOP_03.mp3 | `Cooperative/` | Ambos | Ticket | Pendiente de transcripción | No en cola V6.4 | N/A | Por medir | P3 | Activo histórico, no borrar. |
| COOP_04 | COOP_04.mp3 | `Cooperative/` | Ambos | Contención | Pendiente de transcripción | No en cola V6.4 | N/A | Por medir | P3 | Activo histórico, no borrar. |
| COOP_05 | COOP_05.mp3 | `Cooperative/` | Ambos | Recuperación | Pendiente de transcripción | No en cola V6.4 | N/A | Por medir | P3 | Activo histórico, no borrar. |
| COOP_06 | COOP_06.mp3 | `Cooperative/` | Ambos | Verificación | Pendiente de transcripción | No en cola V6.4 | N/A | Por medir | P3 | Activo histórico, no borrar. |
| COOP_07 | COOP_07.mp3 | `Cooperative/` | Ambos | Siguiente incidente | Pendiente de transcripción | No en cola V6.4 | N/A | Por medir | P3 | Activo histórico, no borrar. |

## Integración segura posterior

1. Escuchar y transcribir originales; confirmar sustituciones. Generar MP3 nuevos en una carpeta de revisión ajena a `Assets`, con nombres exactos de las tablas. Revisar volumen, silencios, pronunciación, duración y español natural.
2. Respaldar binarios y `.meta` originales antes de reemplazos aprobados. Importar nuevos archivos sin tocar los 44; dejar que Unity cree los `.meta` nuevos. Reemplazar binario existente sólo tras aprobación expresa, conservando su `.meta`/GUID.
3. Añadir entradas al catálogo únicamente cuando cada MP3 exista, importar y comprobar `TryGetClip`. Implementar disparos de una sola vez con ID/versionado por incidente y sin superposición; la ausencia del clip nunca debe bloquear progreso.
4. Ejecutar compilación/consola Unity, validación de catálogo, Play Mode, mezcla con Photon Voice y partida real con dos clientes. Confirmar que no hay audio durante menú/briefing, Escape reanuda y no se repite entre incidentes.
