# V7.3 — QA de Signal Trace

## Resultados realizados después de la última edición

| Prueba | Resultado | Límite |
| --- | --- | --- |
| `Tests/Mission/Run.ps1` | **197/197 PASS** | Harness C# con stubs de Unity/Fusion; no representa Editor, UI, Weaver ni dos clientes. |
| `dotnet build Assembly-CSharp.csproj --no-restore -clp:ErrorsOnly '-p:TargetPlatformSdkPath=C:\Program Files (x86)\Windows Kits\10' '-p:TargetPlatformDisplayName=Windows'` | **0 errores, 34 advertencias** | Compilación C# externa. Una primera invocación con argumento de ruta mal formado falló por acceso al SDK de usuario; se corrigió la invocación y el build pasó. |
| `git diff --check` | Sin errores de espacios; avisos de normalización CRLF en archivos preexistentes. | No prueba comportamiento. |
| Unity CLI `status --project-path ... --format json` | `STATUS_DESCRIPTOR_UNREADABLE`, acceso denegado al descriptor. | Editor abierto según usuario; desde sandbox no se puede afirmar compilación, consola ni Play Mode de V7.3. |

El harness prueba mapas estáticos resolubles, tres fases, movimiento, colisión y recuperación de fase, éxito de autoridad, informe bloqueado antes del nodo, rol incorrecto, duplicados, series obsoletas, salida/reentrada, desconexión, replay y regresiones SQL. No se midió duración humana ni se hicieron capturas o partida cooperativa real.

## Resultados anteriores confirmados por el usuario

V7.2 **antes de los cambios V7.3**: Editor ready; recompilación `up_to_date`, `failed=false`, `compilationFailed=false`; `CyberDefenseValidation.Validate()` y `ValidateMissionNetworkBudget()` `true`; cero errores nuevos desde cursor 109, nuevo cursor 132; `consoleErrors=0`, `consoleWarnings=11`. Se registran como confirmación del usuario, no como ejecución de este agente ni como validación de V7.3.

## PowerShell interactivo para cerrar V7.3

No detener una sesión Play Mode activa de forma automática. Terminarla normalmente antes de recompilar si sigue en curso. Esperar a que `recompile_status` sea `completed` o `up_to_date`; si hay recarga, repetir sólo esa consulta. No limpiar la consola.

```powershell
$unityCli = 'C:\Users\carra\AppData\Local\Unity\bin\unity.exe'
$project = 'D:\UNITY\TesisCybersecurity\CB5'
& $unityCli status --project-path $project --format json
& $unityCli command script recompile --project-path $project --format json
& $unityCli command script recompile_status --project-path $project --format json
& $unityCli command script eval 'CyberDefenseValidation.Validate(); return true;' --project-path $project --format json
& $unityCli command script eval 'CyberDefenseValidation.ValidateMissionNetworkBudget(); return true;' --project-path $project --format json
& $unityCli command console get --since 132 --level error --project-path $project --format json
& $unityCli command console status --project-path $project --format json
```

## QA funcional y visual pendiente

1. En Editor, entrar a Play Mode y confirmar `playerLoopTicking=true`. Con dos jugadores, completar Phishing Inspection como Pentester; comprobar que el informe sigue bloqueado hasta Signal Trace y que el tablero del Admin muestra el avance del compañero. IP Tracker debe seguir disponible en su paso de contención, después del informe.
2. A 1280×720, 1366×768 y 1920×1080, abrir tablet física y capturar fases 1/2/3, colisión y éxito. Revisar texto completo, contraste, controles, footer, tutorial no invasivo y ausencia de solapes.
3. Usar WASD, flechas y botones; confirmar que el personaje no se desplaza mientras juega, y que vuelve a moverse al cerrar. Pausar/cerrar y reabrir: misma fase desde entrada, sin premio. Fallar en fase 2: debe reiniciarse fase 2.
4. Medir tiempo total de tres fases y latencia del giro en dos clientes Fusion Shared. Enviar informe, comprobar `NODO-PH-07`, rechazo de envío prematuro, contención con requisitos existentes, replay y desconexión. Escuchar SFX, Voice y clics repetidos.

La partida real con dos clientes, Photon Voice, QA visual y validaciones Editor posteriores a V7.3 quedan pendientes. V7.4 no está iniciada.
