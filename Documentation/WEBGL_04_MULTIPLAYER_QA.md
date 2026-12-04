# WebGL 04 — QA multijugador y de navegador

Fecha: 2026-12-04. Rama: `feature/webgl-itchio`.

## Estado

**Ninguna prueba de esta matriz se ha ejecutado.** La sesión que preparó este documento no pudo abrir la build en un navegador. Todas las filas están en PENDIENTE. Una build que compila no demuestra que se pueda jugar; este documento existe para registrar lo observado de verdad.

## Preparación

1. Reconstruir la build con el perfil corregido (H1 de `WEBGL_01_COMPATIBILITY.md`, `Environment 2` incluido) y empaquetar (`WEBGL_03_BUILD_REPORT.md`).
2. Servir con `python Tools\WebGL\PackageWebGL.py serve --port 8765` y abrir `http://localhost:8765/` en Chrome o Edge. No usar `file://`.
3. Para dos clientes, usar **dos ventanas visibles** (por ejemplo Chrome y Edge, o dos perfiles). Una pestaña en segundo plano puede suspenderse y desconectar al jugador, y dos pestañas del mismo navegador comparten el micrófono.
4. Con auriculares, para evitar eco entre clientes en la misma máquina.
5. Abrir DevTools (F12) en cada cliente y anotar errores de consola y de red.
6. Repetir la parte crítica en una página borrador o restringida de itch.io, dentro del iframe real.

## Matriz de pruebas

Resultado: PENDIENTE, OK, FALLO o N/A. Escribir la evidencia (captura, línea de consola, tiempo medido).

| ID | Prueba | Criterio de éxito | Resultado | Evidencia |
| --- | --- | --- | --- | --- |
| A1 | Carga inicial | Aparece "Iniciar juego"; la barra llega al 100 %; sin errores en consola | PENDIENTE | |
| A2 | Tiempo hasta el menú | Medir con caché vacía y con caché | PENDIENTE | |
| A3 | Menú principal y perfil | Se muestran y responden los botones; el perfil se guarda | PENDIENTE | |
| A4 | Persistencia | Tras recargar, ajustes y progreso del tutorial se conservan (H3) | PENDIENTE | |
| B1 | Conexión a Photon Cloud | Se listan salas; sin errores de WebSocket | PENDIENTE | |
| B2 | Crear sala | La sala aparece para el segundo cliente | PENDIENTE | |
| B3 | Unirse por nombre o código | El segundo cliente entra a la sala | PENDIENTE | |
| B4 | Selección de roles | Cada cliente elige un rol distinto; el estado se sincroniza | PENDIENTE | |
| B5 | Sincronización de jugadores | Cada cliente ve y oye al otro; el movimiento coincide | PENDIENTE | |
| B6 | Reconexión o salida | Salir y volver al menú no deja la sesión colgada | PENDIENTE | |
| C1 | Movimiento y cámara | WASD, ratón, captura y liberación del cursor | PENDIENTE | |
| C2 | Teclas del navegador | Tab, F1, F2, F3, Esc, Enter y flechas no activan acciones del navegador ni desplazan la página (`WEBGL_01`) | PENDIENTE | |
| C3 | Pausa con Esc | Comprobar si Esc abre la pausa con el puntero bloqueado y en pantalla completa | PENDIENTE | |
| C4 | Cambio de entorno (H1) | Con `Environment 2` en la build, el botón Switch Scene alterna entre ambos entornos sin errores, para el cliente que lo pulsa y para el otro; probar también con un cliente Windows y otro Web si es posible | PENDIENTE | |
| D1 | Tablet física | Se abre con Tab y se cierra; las cuatro pestañas navegan | PENDIENTE | |
| D2 | Incidente y tickets | El incidente llega a ambos roles; envío y recepción de tickets | PENDIENTE | |
| D3 | Código de autorización | Se emite, se introduce y se valida | PENDIENTE | |
| E1 | Brute Force (Pentester) | Reglas, controles y éxito iguales a Windows | PENDIENTE | |
| E2 | SQL Diagnosis (Pentester) | Idem | PENDIENTE | |
| E3 | Phishing Inspection (Pentester) | Idem | PENDIENTE | |
| E4 | Signal Trace (Pentester) | Idem, incluidas colisión y reinicio de fase | PENDIENTE | |
| E5 | IP Tracker (Administrador) | Idem | PENDIENTE | |
| E6 | Simón Dice (Administrador) | Idem | PENDIENTE | |
| E7 | Network Routing (Administrador) | Tres fases: 3 orígenes y 5 destinos; 4 y 6; 5 y 7 | PENDIENTE | |
| E8 | Circuit Repair (Administrador) | Idem | PENDIENTE | |
| E9 | Cooperación entre roles | Un par completa una misión de principio a fin | PENDIENTE | |
| F1 | Audio | Música, efectos y los 44 audios del tutorial suenan; el primer clic desbloquea el audio | PENDIENTE | |
| F2 | Permiso de micrófono | El botón "Habilitar micrófono" concede el permiso y no queda bloqueado | PENDIENTE | |
| F3 | Photon Voice | Un cliente oye al otro con V (push to talk) | PENDIENTE | |
| F4 | Voice en iframe de itch.io | Mismo resultado dentro de la página borrador de itch.io | PENDIENTE | |
| F5 | Segundo plano | Qué pasa a los 30 y 60 segundos con la pestaña oculta | PENDIENTE | |
| G1 | Pantalla completa | El botón entra y sale; el cursor y el audio siguen funcionando | PENDIENTE | |
| G2 | Rendimiento | FPS en menú, partida y minijuegos; memoria tras 10 minutos | PENDIENTE | |
| G3 | Tamaños de ventana | 1280×720, 1366×768 y 1920×1080 sin elementos cortados | PENDIENTE | |

## Registro de errores

| Fecha | ID | Síntoma | Causa | Corrección | Estado |
| --- | --- | --- | --- | --- | --- |
| | | | | | |

## Cierre

La build solo se considera funcional cuando A, B, D, E y F pasan con dos clientes reales y F4 pasa en itch.io. Registrar aquí los resultados reales y copiar el resumen a `PROJECT_STATUS.md`.
