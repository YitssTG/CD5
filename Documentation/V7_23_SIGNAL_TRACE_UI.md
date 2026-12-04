# V7.3 — UI y audio de Signal Trace

`SignalTraceView` se construye dentro del panel ya existente de `RoleTerminalUI`; no crea una tablet ni un Canvas nuevos. Ocupa la zona de Operaciones bajo los controles generales. Conserva `FieldUI` y la paleta oscura/cian. Título, `FASE n/3`, cuadrícula, entrada E, salida N, señal cian, obstáculos y componentes, intentos/choques y feedback son visibles en la vista. Los botones direccionales permiten jugar además de WASD/flechas. La ruta correcta no se marca.

La tablet abierta ya bloquea el movimiento del avatar mediante `HeatSessionUI.RefreshGameplayInput()`. La vista sólo lee teclado si la tablet está abierta, no hay campo de texto activo y el juego no está pausado. Cerrar o pausar envía una sola solicitud de salida para la serie activa; la autoridad reinicia la fase al reentrar. La UX exacta de latencia y captura de teclado necesita prueba real.

Los eventos usan clips existentes de `MissionPresentationConfig`: clic de inicio/reinicio, `touchBeep` para giro, `alert` para colisión y `notification` para fase y final. El `AudioSource` local usa `CyberAudioSettings.GetGroup(SFX)`; no altera Photon Voice ni audios del tutorial. Producción de audio pendiente del usuario: pulso de señal corto, choque electrónico breve, transición de fase y localización final, si los clips existentes no resultan distinguibles en QA.

**QA visual pendiente:** ver la tablet física en cámara del Pentester a 1280×720, 1366×768 y 1920×1080; comprobar tamaño del texto, bordes, footer, botones, superposición con ayudas y feedback al fallar/completar. No se generaron capturas desde el sandbox.
