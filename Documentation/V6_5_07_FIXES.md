# V6.5 — Correcciones incrementales

Respaldo previo: `AgentBackups/Tutorial-V6_5-20261202/` (copias de los siete scripts y `MissionTests.cs` antes de sus cambios). No se borraron archivos ni `.meta`; no hubo cambios de paquetes, escenas, prefabs o red.

| Corrección | Causa raíz | Archivos | Resultado y prueba |
|---|---|---|---|
| F01: ticket devuelto | `ADM_04_READ/ADM_04` continuaban activos cuando la autoridad volvía al paso 2. El contexto tomaba `TicketUnlockedVersion` de la versión devuelta como desbloqueo vigente. | `TutorialStepsAdmin.cs`, `TutorialDirector.cs`, `RoleTerminalUI.cs` | Reversión a `ADM_03_CODE`, espera de ticket nuevo y mensaje de espera. Cuatro comprobaciones de motor añadidas a `MissionTests.cs`; harness 139/139. |
| F02: phishing válido | `PEN_13` completaba tip con cuatro marcas cualesquiera, mientras autoridad exige máscara exacta. | `PhishingInspectionView.cs`, `TutorialDirector.cs`, `TutorialStepsPentester.cs` | `IsValidSelection` se calcula desde el `minigame` activo; el tip sólo avanza con selección válida o paso autorizado. Dos comprobaciones añadidas; harness 139/139. No se deshabilita selección equivocada en juego libre. |
| F03: contador de phishing | Cuatro marcas mostraban verde antes de respuesta de misión. | `PhishingInspectionView.cs` | Cian hasta confirmación de misión; verde después. Pendiente inspección visual. |
| F04: momento narrativo | GEN_01/COOP_01 hablaban de iniciar una misión que ya estaba Active. | `TutorialStepsGeneral.cs`, `TutorialStepsCooperative.cs` | Tarjetas coherentes con estado actual. MP3 sin tocar; guion de posible reemplazo documentado. |

Compilación C# generada: `dotnet build Assembly-CSharp.csproj --no-restore` con 0 errores (34 advertencias). Unity CLI se localizó después en `C:\Users\carra\AppData\Local\Unity\bin\unity.exe`; `script recompile_status` terminó sin errores, `Validate()`, presupuesto de red y `ValidateV6Final.Run()` devolvieron éxito. Play Mode sólo se ejecutó en Menu; el tutorial de dos clientes queda pendiente.
