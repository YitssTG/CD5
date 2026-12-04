# V7.2 — QA y comprobaciones pendientes

## Cierre posterior confirmado por el usuario (antes de V7.3)

Desde PowerShell interactivo: Editor `ready`; recompilación `up_to_date`, `failed=false`, `compilationFailed=false`; `CyberDefenseValidation.Validate()` y `ValidateMissionNetworkBudget()` devolvieron `true`; cero errores nuevos desde cursor 109, cursor nuevo 132, `consoleErrors=0` y `consoleWarnings=11`. Estos son resultados **confirmados por el usuario después de V7.2**; no validan Signal Trace. Permanecen pendientes QA visual, clics repetidos, dos clientes Fusion y Photon Voice. La QA de V7.3 está en `V7_25_SIGNAL_TRACE_QA.md`.

## Resultados disponibles

| Verificación | Resultado | Alcance |
| --- | --- | --- |
| Unity CLI del usuario, previo a V7.2 | Editor `ready`; recompilación `up_to_date`, `failed=false`, `compilationFailed=false`; `CyberDefenseValidation.Validate()` y `ValidateMissionNetworkBudget()` dieron `true`; cero errores nuevos desde cursor 98, cursor nuevo 109, `consoleErrors=0`. | **Confirmado por el usuario antes de editar V7.2.** No valida los nuevos campos ni la UI paralela. |
| Compilación C# después de V7.2 | `dotnet build Assembly-CSharp.csproj --no-restore`: 0 errores, 34 advertencias. | Compilación externa; sin importación del Editor ni Weaver de Fusion. |
| Harness de misión después de V7.2 | `Tests/Mission/Run.ps1`: **164/164** con stubs. | Cubre flujo paralelo y regresiones previas; no hay dos clientes, voz, UI ni autoridad distribuida reales. |
| Unity CLI desde Codex | `status --project-path ... --format json`: `STATUS_DESCRIPTOR_UNREADABLE`. | Sandbox sin lectura del descriptor. No se detuvo Play Mode ni se alteraron permisos. |

Las nuevas pruebas comprueban consentimiento de ambos roles, conservación del flujo estricto cuando sólo uno ha terminado su tutorial, IP simultánea con Brute Force, envío y devolución del ticket durante IP, serie IP obsoleta, selección errónea, rol incorrecto, revisión, contención sin cada barrera, doble resultado, reparación, verificación en ambos órdenes, replay y desconexión. El flujo Phishing previo y las 139 comprobaciones anteriores permanecen en el harness.

## Comandos en PowerShell interactivo

Ejecutar después de terminar normalmente cualquier sesión Play Mode activa. No limpiar consola. Esperar `recompile_status` completado antes de los validadores; consultar la consola desde el cursor previo 109 y guardar el cursor nuevo.

```powershell
$unityCli = 'C:\Users\carra\AppData\Local\Unity\bin\unity.exe'
$project = 'D:\UNITY\TesisCybersecurity\CB5'
& $unityCli status --project-path $project --format json
& $unityCli command script recompile --project-path $project --format json
& $unityCli command script recompile_status --project-path $project --format json
& $unityCli command script eval 'CyberDefenseValidation.Validate(); return true;' --project-path $project --format json
& $unityCli command script eval 'CyberDefenseValidation.ValidateMissionNetworkBudget(); return true;' --project-path $project --format json
& $unityCli command console get --since 109 --level error --project-path $project --format json
& $unityCli command console status --project-path $project --format json
```

## Prueba cooperativa real requerida

1. Dos clientes sin MPPM. Primera sesión con tutorial estricto pendiente en cualquiera de los roles: comprobar flujo legado y sus condiciones de finalización. Luego sesión con ambos tutoriales completados: confirmar modo paralelo.
2. Admin inicia IP antes de que Pentester termine Brute Force. Pentester avanza, envía reporte mientras IP corre; Admin abre TICKETS, devuelve un reporte incorrecto y revisa su corrección. Comprobar que IP mantiene serie/tiempo y que no aparece un rechazo por revisión obsoleta.
3. Intentar contener sólo con IP y sólo con ticket aceptado: ambos deben fallar. Con las dos evidencias, contener, completar Simón Dice y verificar en los dos órdenes: Admin primero y Pentester primero. Repetir clics para comprobar ausencia de premios o eventos dobles.
4. Fallar IP, agotar intentos, desconectar un jugador, volver a crear sesión y cambiar roles. Comprobar interrupción y estado limpio. Repetir Phishing legado.
5. Inspeccionar la tablet de ambos roles, errores y minijuegos a 1280×720, 1366×768 y 1920×1080; capturar evidencias si el Editor lo permite. Escuchar clics y Photon Voice en ambos sentidos y tras reconexión. Medir esperas obligatorias; objetivo 20–30 s, todavía sin dato real.

**Estado de salida:** implementación y pruebas externas terminadas; validación Editor, Weaver, UI y dos clientes pendientes. No declarar V7.2 validada en red ni empezar Signal Trace antes de cerrar esas comprobaciones.
