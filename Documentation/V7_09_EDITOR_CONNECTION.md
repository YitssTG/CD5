# V7.09 — Conexión del Editor en V7.1

Fecha: 2026-12-04. Unity 6000.3.9f1 está abierto; no se reinició ni cerró. Unity CLI 1.1.0 en `C:\Users\carra\AppData\Local\Unity\bin\unity.exe`; `com.unity.pipeline` 1.0.1 presente. No se cambiaron paquetes ni permisos.

## Diagnóstico reproducible

- `whoami` desde este entorno: `laptop-vg8jciis\codexsandboxoffline`, cuenta distinta de la sesión interactiva que ejecuta Unity. Se observaron tres procesos `Unity.exe`; no se atribuyeron sin evidencia a proyecto/clone concretos.
- El descriptor de Pipeline es `D:\UNITY\TesisCybersecurity\CB5\Library\Pipeline\.unity-pipeline-port`. Sus metadatos son visibles (945 bytes; fecha de modificación renovada), pero `Get-Content` devuelve `UnauthorizedAccessException`; `Get-Acl` también da acceso denegado. **No se imprimió su contenido**, que podría contener credenciales de conexión.
- `unity status --project-path ... --format json` devuelve `STATUS_DESCRIPTOR_UNREADABLE` y cero instancias visibles. `unity pipeline editors --format json` reconoce CB5 abierto, paquete 1.0.1, servidor `isReachable=false`, `safeMode=null` (no demuestra que Safe Mode sea falso). Esta evidencia identifica una barrera de lectura del descriptor, no un Editor cerrado.
- En V7, `console status` respondió una vez con cursor 21 y `compilationFailed=false`, pero `script recompile_status`, `script eval Validate()` y `console get` terminaron con `EDITOR_NOT_READY`. En V7.1 no se pudo recuperar una conexión estable. `EDITOR_NOT_READY` significa que el CLI agotó la espera de un Editor que aceptara comandos; en este entorno no prueba por sí solo que siga compilando. No hay evidencia suficiente para separar recarga real de la imposibilidad de leer/conectar al descriptor.
- `unity pipeline editors` emitió aviso `AGENT_PLUGIN_AVAILABLE` con sugerencia de `unity setup codex`; **no se ejecutó** por la restricción de no instalar/configurar MCP o plugins.

## Comandos exactos para PowerShell interactivo

Ejecutar en una ventana de PowerShell **del mismo usuario que abrió Unity**, sin elevar privilegios ni cambiar ACL. No pegar el contenido del descriptor en el chat.

```powershell
$projectPath = 'D:\UNITY\TesisCybersecurity\CB5'
$unityCli = 'C:\Users\carra\AppData\Local\Unity\bin\unity.exe'
$descriptorPath = Join-Path $projectPath 'Library\Pipeline\.unity-pipeline-port'
try { $null = [IO.File]::ReadAllText($descriptorPath); 'Descriptor legible' } catch { 'Descriptor no legible: ' + $_.Exception.Message }
& $unityCli status --project-path $projectPath --format json
& $unityCli command editor status --project-path $projectPath --format json
& $unityCli command console status --project-path $projectPath --format json
```

Si `status` dice `ready` y `editor status` dice Play Mode detenido, continuar:

```powershell
& $unityCli command script recompile --project-path $projectPath --format json
& $unityCli status --until-ready --project-path $projectPath --format json
& $unityCli command script recompile_status --project-path $projectPath --format json
& $unityCli command script eval 'CyberDefenseValidation.Validate(); return true;' --project-path $projectPath --format json
& $unityCli command script eval 'CyberDefenseValidation.ValidateMissionNetworkBudget(); return true;' --project-path $projectPath --format json
& $unityCli command console get --since 0 --level error --project-path $projectPath --format json
```

Guardar el `cursor` devuelto por `console status` y reemplazar `--since 0` por ese número al recoger **errores nuevos**; `--since 0` sirve solo para inspección inicial. No usar `console clear`. Si el descriptor es legible pero el Editor no llega a `ready`, comprobar en la ventana de Unity el indicador de importación/compilación y Safe Mode; anotar el primer error de consola. No reiniciar como primer intento. Si falla solo en este sandbox y funciona en esa ventana, la barrera es la cuenta/ACL aislada; no cambiar permisos globales ni desactivar el sandbox.

Para Play Mode, comprobar primero `editor status`; si ya está jugando, no detener una sesión ajena. Si está detenido y no hay errores:

```powershell
& $unityCli command editor set_auto_tick --enabled true --project-path $projectPath
& $unityCli command editor.playmode start --project-path $projectPath
& $unityCli status --until-ready --project-path $projectPath --format json
& $unityCli command script eval 'return UnityEngine.Time.frameCount;' --project-path $projectPath --format json
```

Leer `Time.frameCount` dos veces con separación breve para confirmar avance. Al finalizar **solo la sesión iniciada por estos comandos**:

```powershell
& $unityCli command editor.playmode stop --project-path $projectPath
& $unityCli command editor set_auto_tick --enabled false --project-path $projectPath
& $unityCli command console get --since 0 --level error --project-path $projectPath --format json
```

No se ejecutaron esos comandos de Play Mode desde el sandbox. Sustituir `--since 0` por el cursor guardado. Las capturas y la inspección por rol están detalladas en `V7_10_TABLET_VISUAL_QA.md`.
