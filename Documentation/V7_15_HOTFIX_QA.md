# V7.1.1 — QA del hotfix

## Resultados ejecutados

| Verificación | Resultado | Límite |
| --- | --- | --- |
| Rama y diff | `feature/opencode-continuation`; cambios de esta tarea en `CyberButtonFeedback.cs` y `Network Runner.prefab`; `git diff --check` sin errores. | El árbol ya tenía modificaciones V7 y otros archivos ajenos, conservados. |
| Compilación externa | `dotnet build Assembly-CSharp.csproj --no-restore -clp:ErrorsOnly -p:TargetPlatformSdkPath=... -p:TargetPlatformDisplayName=Windows`: 0 errores, 34 advertencias. | No sustituye compilación/importación del Editor ni weaving de Fusion. |
| Misión | `Tests/Mission/Run.ps1`: 139/139 con stubs. | No hay UI, AudioSource, Runner ni dos clientes reales. |
| Unity CLI desde Codex | `unity status --project-path D:\UNITY\TesisCybersecurity\CB5 --format json`: `STATUS_DESCRIPTOR_UNREADABLE`, 0 instancias visibles desde el sandbox. | El usuario sí confirmó por su PowerShell interactivo Editor `ready`, Play Mode activo, `compilationFailed=false`, 0 errores nuevos desde cursor 98 **antes de este hotfix**. |

## Pendiente en el PowerShell interactivo del usuario

La sesión Play Mode actual no se detuvo. Al concluirla de forma normal, ejecutar los siguientes comandos. La ruta es la instalación local informada; todos apuntan al proyecto concreto.

```powershell
$unityCli = 'C:\Users\carra\AppData\Local\Unity\bin\unity.exe'
$project = 'D:\UNITY\TesisCybersecurity\CB5'
& $unityCli status --project-path $project --format json
& $unityCli command editor status --project-path $project --format json
& $unityCli command script recompile --project-path $project --format json
& $unityCli command script recompile_status --project-path $project --format json
& $unityCli command console status --project-path $project --format json
& $unityCli command console get --project-path $project --since 98 --level error --format json
& $unityCli command script eval 'CyberDefenseValidation.Validate(); return true;' --project-path $project --format json
& $unityCli command script eval 'CyberDefenseValidation.ValidateMissionNetworkBudget(); return true;' --project-path $project --format json
```

Esperar `recompile_status` completado y `compilationFailed=false` antes de ejecutar los validadores. Si el CLI informa que `--since` o `--level` tienen otra sintaxis, consultar `& $unityCli command console get --help --project-path $project` y repetir. Guardar el cursor nuevo antes de probar. No se ejecutaron los validadores desde Codex después del hotfix.

## Interacción requerida

1. Tras recompilar y volver a Play Mode, pulsar repetidamente botones de `CyberFrontend(Clone)`, incluida navegación entre pantallas. Repetir clics rápidos y lentos; confirmar SFX con volumen activo y silencio al bajar SFX en ajustes.
2. Abrir `Role status screen` en cada rol, cambiar pestañas, entrar y salir de los minijuegos actuales, provocar y cerrar mensajes de error. Confirmar que no aparece `MissingComponentException` ni fuentes duplicadas `Cyber UI click audio` bajo el mismo Canvas.
3. En dos clientes reales, crear sala, asignar un rol a cada jugador, hablar en ambas direcciones, salir y reconectar. Revisar que cada avatar tenga un solo Recorder lógico local y que no aparezca `AddRecorder: recorder already added`.
4. Si reaparece `Code: 104`/`ServerLogic`, guardar ambas consolas completas con hora, acción previa, motivo de salida y estado de cada Runner. Tratar las dos líneas como un solo episodio hasta identificar `DisconnectInfo`.

No hay resultado nuevo de consola, Play Mode posterior al cambio, captura visual, audio escuchado ni partida multijugador verificados desde Codex. No se generó build.

## Resultados V7.1.1 confirmados posteriormente por el usuario

Antes de iniciar los cambios V7.2, el usuario ejecutó desde PowerShell interactivo: Editor ready; recompilación up_to_date, failed=false, compilationFailed=false; `CyberDefenseValidation.Validate()` y `ValidateMissionNetworkBudget()` devolvieron true; cero errores nuevos desde cursor 98, cursor nuevo 109 y consoleErrors=0. Esto valida técnicamente el hotfix V7.1.1 en ese instante. Las pruebas visuales de tablet, clics repetidos y Photon Voice con dos clientes continúan pendientes. Estos resultados **no** se extrapolan a los cambios V7.2.
