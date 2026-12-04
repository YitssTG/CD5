# V7.5.5 — Segunda iteración Minimal Tech UI

## Alcance y dirección visual

Rama feature/fast-ux-v7.5.5. Se aplicó la restricción prioritaria de rediseño exclusivo de UI/UX. El HTML UI_Reference/CB5_FastUI_V7_5_5.html sigue ausente. La paleta y la descripción de interacción aprobadas en el encargo guiaron la implementación.

La estructura de la tablet usa fondo #0B151C, superficies #13262F, bordes #29414B, acento #5EEAD4, confirmación #4ADE80, advertencia #FBBF24, error #F87171, texto #E2E8F0 y texto secundario #94A3B8.

Open Sans Regular SDF ya estaba incluido en el proyecto y se asignó mediante una referencia explícita de presentación. Inter no está disponible. La fuente FieldTerminalMono se conserva para IP, matriz, columnas y código de ticket. Se retiraron los fondos luminosos generales de tarjetas, botones y ayudas. Los sprites especializados de piezas, conectores, puertos, señal, obstáculos y tableros siguen presentes.

## Cuatro pestañas

- Operaciones presenta una franja de incidente y servidor, un objetivo principal, una tarjeta lateral del compañero y una franja de siguiente acción. Las acciones siguen dependiendo de los botones y permisos existentes. Los detalles mantienen su acceso original.
- Tickets muestra el código compartido como encabezado destacado. El resumen usa filas compactas para incidente, servidor, prioridad, estado, remitente y recomendación. El código de desbloqueo sigue siendo obligatorio cuando lo exige el flujo existente. ACEPTAR TICKET y RECHAZAR utilizan los callbacks originales.
- Historial mantiene la cronología compacta con marcas de resultado, horas relativas y rol. Los registros completos continúan en detalles.
- Tutorial muestra seis filas de controles reales con etiquetas de teclas y descripción breve del rol. Las explicaciones extensas se consultan mediante detalles. Se conserva el método de tutorial, sus decisiones, requisitos y audios.

Un indicador ámbar en Tickets señala una versión de reporte nueva hasta que se visita la pestaña. Su seguimiento es local y se reinicia al cambiar de incidente.

## Diagnóstico educativo

Las cuatro decisiones de diagnóstico, prioridad, recomendación y servicio permanecen obligatorias. Se presentan como una cuadrícula 2×2 con selección explícita. Las cuatro evidencias conservan su selección múltiple y el comentario continúa siendo opcional. El botón ENVIAR AL ADMIN utiliza la misma validación TicketRules.IsValid y el mismo método SendTicket con todos sus argumentos.

La instrucción de eliminar decisiones manuales en el adjunto queda subordinada a la restricción prioritaria del usuario. La presentación compacta conserva las decisiones y la validación educativa.

## Ocho minijuegos

Se aplicó el lenguaje mate a cabeceras generales, controles, superficies compartidas y ayudas. Los números de matrices y los indicadores pequeños mantienen márgenes adaptados. Los tableros que animan su color conservan un tinte neutro del botón para mantener visibles sus estados activos. Los botones principales usan un acento sólido y los deshabilitados mantienen contraste legible. El feedback de foco usa un borde discreto.

Los ocho minijuegos siguen construyéndose con sus clases originales. Network Routing conserva las tres fases 3×5, 4×6 y 5×7. Las reglas y los archivos de autoridad de esta iteración coinciden con el estado de partida de la sesión.

## Archivos de presentación

| Archivo | Cambio |
| --- | --- |
| Assets/Scripts/Incidents/UI/FieldUI.cs | Tema MinimalTechUI y aplicación a marcos, textos y controles generales. |
| Assets/Scripts/Incidents/UI/MissionPresentationConfig.cs | Referencia de fuente general de tablet. |
| Assets/Resources/MissionPresentation.asset | Referencia al Open Sans existente. |
| Assets/Scripts/Roles/RoleTerminalUI.Design.cs | Superficies mates, jerarquía de tarjetas, controles compactos, código y aviso de ticket nuevo. |
| Assets/Scripts/Roles/RoleTerminalUI.cs | Distribución visual del diagnóstico, etiquetas de envío/revisión, contraste y banner. |
| Assets/Scripts/Incidents/UI/IncidentReportView.cs | Resumen de ticket en seis filas. |
| Assets/ThesisUI/Scripts/CyberButtonFeedback.cs | Opción visual por instancia para reducir el brillo del foco. |
| Assets/Editor/V753VisualPreview.cs | Capturas de ambos roles, formulario y estados de reporte usando componentes reales con datos locales. |

Se conservan los cambios locales previos de fuentes regeneradas, ajustes del Editor, URP y .plastic.

## Auditoría funcional

Se reconstruyó el estado inicial de las ocho vistas desde Git y el diff guardado. El código situado fuera de la construcción UI coincide con ese estado, con la única diferencia visual del color del número iluminado de Simón Dice: texto oscuro sobre la casilla activa para mejorar el contraste. La comparación del diff actual con el capturado al iniciar esta iteración confirma que los cambios previos de reglas, autoridad de Routing y pruebas de misión coinciden. No se añadieron cambios a RPC, Photon Fusion, Voice, reglas de otros minijuegos, escenas, prefabs, paquetes ni audio.

El método de tutorial se comparó con el original, descontando el acceso de detalles ya añadido en la primera iteración. Coincide. SendTicket, UnlockTicket, ReviewTicket y TicketRules.IsValid conservan sus llamadas y argumentos. Los callbacks locales de los cuatro campos mantienen sus dominios 3/3/3/2 y las evidencias siguen usando los cuatro bits originales.

## QA y cobertura

- Tests/Mission/Run.ps1 pasa 316 comprobaciones con stubs de Unity/Fusion.
- Unity recompila y los validadores de ocho vistas, configuración y presupuesto de red pasan.
- La auditoría de reglas y callbacks pasa. git diff --check pasa.
- Las ayudas abren y cierran en las diez vistas de minijuego incluidas las fases de Routing, con Time.timeScale en 1.
- Los callbacks de selección recorren los dominios originales 3/3/3/2. Los cuatro campos empiezan sin selección y las cuatro evidencias alternan correctamente los bits, sin asignación automática.
- Se generaron y revisaron 66 capturas principales, 22 por resolución, y dos capturas adicionales de ayuda y contraste activo. Se comprobaron las dimensiones de los 68 PNG.
- La consola no registró errores nuevos entre los cursores 385 y 809 durante la recompilación y las capturas. La revisión preservó el historial de consola.
- Las capturas y pruebas de apertura/cierre usan Play Mode con datos representativos locales. La recepción real de un ticket requiere una sesión Fusion con dos clientes.
- Pipeline informa únicamente Main Editor.
- Pendientes de sesión real: envío, recepción, desbloqueo, aceptación/devolución y actualización del compañero, gameplay de ambos roles y recorrido de las traducciones ES/EN.

Las capturas de esta iteración se guardan en [Screenshots/V7_5_5_MinimalTech](../Screenshots/V7_5_5_MinimalTech/). La rama queda preparada para revisión.
