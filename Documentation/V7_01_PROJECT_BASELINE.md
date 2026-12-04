# V7.01 — Línea base del proyecto

Fecha 2026-12-03. Rama `feature/opencode-continuation`, HEAD `e0eed49`; no commits posteriores a ese hash. Se leyeron `AGENTS.md`, `AI_HANDOFF.md`, `PROJECT_STATUS.md`, `CHANGELOG_AI.md`, reportes V5 y V6, auditorías V6.5 y skills Unity CLI/Pipeline. La documentación previa se contrastó con `CooperativeIncident`, definiciones y vistas actuales.

## Estado Git previo

Había cambios anteriores en `.plastic/*`, `Assets/Resources/FieldTerminalMono.asset`, fallback de LiberationSans y `ProjectSettings/MultiplayerManager.asset`; también directorios/archivos no seguidos `AgentBackups`, `AgentReports`, `AgentScripts`, `Assets/_Recovery`, `Screenshots`, `UI_Reference`, `opencode.json` y un archivo de nombre anómalo `sets Packages ProjectSettings Tests Documentation AGENTS.md`. No se modificaron ni limpiaron. Tras iniciar V7, los únicos scripts editados por esta etapa son `RoleTerminalUI.cs` y `RoleTerminalUI.Design.cs`. Respaldo previo: `AgentBackups/V7-Tablet-20261203/`.

## Implementación vigente confirmada

Unity 6000.3.9f1, URP, Fusion Shared, Photon Voice. `RoleManager` asigna roles y confirma `GameStarted` en StateAuthority. `CooperativeIncident` mantiene `CurrentStep` único, `Revision`, `Phase`, `Ticket`, registro circular 64 eventos/16 tickets y estado de Brute, Memory e IP; recibe RPC de ambos clientes y valida rol, proximidad y fase. SQL usa siete pasos serializados en `SQLInjection.asset`; Phishing usa `SqlInjectionFlow.BuildPhishing()` de cuatro pasos. Los minijuegos se ven dentro de `RoleTerminalUI` montada en `TabletPresentation.LocalScreen` WorldSpace de 1440x900.

## Riesgos de expansión

- `CurrentStep` singular bloquea progreso paralelo y gobierna `ShouldShow`, `IpGateActive`, tutorial y UI. Cambiarlo sin máquina de estados por rol rompe validaciones y guía.
- `Valid()` rechaza acciones mientras `Operating` sea true; una operación de un rol puede bloquear RPC del otro. `Revision` global invalida solicitudes simultáneas o rápidas.
- IP se genera solo cuando el paso actual es contención y su permiso `IpAccessStep == CurrentStep + 1` es efímero; no representa rastreo preliminar persistente.
- Phishing produce un ticket automático al contestar el paso 1; no existe revisión con devolución como en SQL. Su secuencia actual solo tiene Inspection como minijuego principal.
- `MissionNetworkBudget` tiene capacidades fijas. Añadir tableros, progreso o eventos exige medir bytes y frecuencia en Fusion Shared, no sincronizar posiciones/animación por frame.
- Desconexión interrumpe la sesión; reconexión no la reanuda. Los nuevos estados deben resetearse y no acreditar éxito tras interrupción.
- Tutorial estricto Admin termina en `ADM_09` cuando `IpGateActive`/`IpAccessOpen` corresponden al paso 4 SQL; adelantar IP puede impedir inicio o fin del entrenamiento. Hay observación pendiente: el tutorial dejó de aparecer en pruebas recientes; persistencia o regresión sin confirmar. Conservar 44 MP3, `TutorialPersistence` y audios.
