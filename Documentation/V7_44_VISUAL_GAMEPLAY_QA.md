# V7.5.2 — QA visual y de jugabilidad

## Evidencia de esta recuperación

- Rama feature/opencode-continuation; se conservaron todos los cambios locales de Antigravity.
- Tests/Mission/Run.ps1: 299/299 comprobaciones aprobadas con stubs de Unity/Fusion. Referencia anterior a V7.5.2: 284/284.
- dotnet build Assembly-CSharp.csproj --no-restore, con TargetPlatformSdkPath y TargetPlatformDisplayName: 0 errores, 34 advertencias.
- git diff --check: sin errores de espacio; Git emite avisos LF/CRLF ajenos a los nuevos archivos.
- 297 derivados con .meta e importación Sprite correcta; 222 referencias de sprites en catálogo.
- AgentScripts/ValidateAll8Views.cs comprueba sprites clave (incluidas las 49 piezas) y construye las ocho vistas antes de devolver 8_VIEWS_OK; no se encontró evidencia de que Antigravity lo ejecutara. Codex no pudo ejecutarlo desde el sandbox.
- Unity CLI status con ruta explícita devolvió STATUS_DESCRIPTOR_UNREADABLE. Por eso NO se acredita compilación real de Unity, Weaver, Build de vistas, validadores, consola posterior al cursor 187, captura de V7.5.2 ni partida de dos clientes.

## Comandos pendientes en PowerShell interactivo del usuario

No limpiar la consola ni imprimir el descriptor. Usar la ruta exacta del proyecto:

~~~powershell
$cli = 'C:\Users\carra\AppData\Local\Unity\bin\unity.exe'
$p = 'D:\UNITY\TesisCybersecurity\CB5'
& $cli status --project-path $p --format json
& $cli command console status --project-path $p --format json
& $cli command editor set_auto_tick --enabled true --project-path $p
& $cli command script recompile --project-path $p
& $cli command script recompile_status --project-path $p --format json
& $cli command script run --file AgentScripts/ValidateAll8Views.cs --entry ValidateAll8Views.Run --project-path $p
& $cli command script eval 'return CyberDefenseValidation.Validate();' --project-path $p
& $cli command script eval 'return CyberDefenseValidation.ValidateMissionNetworkBudget();' --project-path $p
& $cli command console get --project-path $p --format json -- --since 187 --level error
~~~

Guardar el cursor devuelto por console status antes de operar y consultar desde ese cursor al final, además del 187 histórico. Si script run exige otra sintaxis, consultar `& $cli command script run --help --project-path $p` y corregir solo la invocación.

## Prueba personal siguiente

En Play Mode, verificar las ocho vistas en la tablet física a 1280×720, 1366×768 y 1920×1080. Capturar cada vista con `command capture game_view --output-path Screenshots/V7_5_2-<vista>.png --project-path $p` cuando esté visible. Repetir Signal Trace con giro, choque con componente, borde y rastro, reinicio de la misma fase y tres salidas; Network Routing con error/acierto y cuatro intentos; Circuit Repair con giro, pulso, extremos abiertos y restauración.

Después, realizar una partida real de dos clientes con Fusion Shared y Photon Voice: validar roles, autoridad, latencia, desconexión/reconexión, sincronización de aciertos y que el tutorial/44 audios anteriores continúan. Ninguna de estas pruebas en vivo queda acreditada por el harness ni por Build(). No generar build todavía.