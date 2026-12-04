## Actualización de segunda iteración

La segunda iteración aplica superficies mates y tipografía general sans serif a los marcos y controles de las ocho vistas. Los sprites especializados y las mecánicas conservan su implementación. [Informe vigente](V7_5_5_07_MINIMAL_TECH_ITERATION_2.md).

# V7.5.5 — UX de minijuegos

| Vista | Instrucción principal y ayuda |
| --- | --- |
| Brute Force | Detén las letras en el recuadro. ESPACIO, ENTER o clic. Tras dos errores aparece un consejo de observación de la columna activa. |
| SQL Diagnosis | Selecciona las tres evidencias del ataque. Se mantienen las explicaciones educativas al seleccionar filas. |
| IP Tracker | Encuentra la IP objetivo. Controles resumidos y consejo contextual tras errores repetidos. |
| Simón Dice | Repite la secuencia. La ayuda describe el orden y las tres rondas. |
| Phishing Inspection | Identifica las cuatro señales sospechosas. El dominio oficial permanece visible. |
| Signal Trace | Guía la señal hasta el destino. La ayuda explica giros y obstáculos. |
| Network Routing | Conecta los servidores correctos. La ayuda describe las tres fases y los aciertos fijados. |
| Circuit Repair | Gira las piezas y restaura la energía. La ayuda explica F, tres D y extremos abiertos. |

Cada vista incorpora ? y un panel con cierre explícito. La consulta conserva el tablero activo y los relojes avanzan. Los botones, sprites, animaciones, señales de sonido y condiciones de éxito de las vistas siguen conectados a su implementación original.

El aviso de completado usa mensajes breves, se retira automáticamente y deja la navegación disponible. Los sonidos de acierto ya conectados a OnSfxCue se conservan.
