# WebGL 03 — Informe de build

Fecha: 2026-12-04. Rama: `feature/webgl-itchio` (HEAD `1e7aefd`).

## Resumen

La build Web existe y está completa en `Builds/WebGL-ItchIO/`, pero **no está lista para subir**: está desactualizada respecto al perfil (que ahora incluye `Environment 2`), falta reconstruirla, empaquetar el ZIP y ejecutar los validadores. Esta revisión se hizo sin terminal; nada de lo que sigue se ejecutó.

## Estado de la build existente

| Elemento | Estado | Evidencia |
| --- | --- | --- |
| Carpeta de salida | Presente | `Builds/WebGL-ItchIO/` con `index.html` y `Build/` |
| `index.html` en la raíz | Sí | Listado de directorio |
| `Build/` | Sí, 4 archivos | `.data.unityweb`, `.wasm.unityweb`, `.framework.js.unityweb`, `.loader.js` |
| `TemplateData/` | No existe | La plantilla propia no lo usa; no es un error |
| `StreamingAssets/` | No existe | El proyecto no tiene `Assets/StreamingAssets`; la plantilla lo referencia, pero no hay nada que cargar |
| `Builds/CyberDefenseCoop_WebGL.zip` | **No existe** | Falta ejecutar `PackageWebGL.py package` |
| `Builds/WebGL-ItchIO-manifest.json` | **No existe** | Lo genera el mismo comando |
| Log de compilación de la build | No disponible | No se encontró; no se puede citar un resultado de compilación |

Marcas de tiempo (UTC, con la hora local de Lima entre paréntesis):

| Archivo | UTC | Local |
| --- | --- | --- |
| `WebBrowserSupport.cs` | 21:19:03 | 16:19 |
| `WebRenderPipeline.asset` | 21:16:45 | 16:16 |
| Plantilla `index.html` | 21:14:15 | 16:14 |
| Build (`index.html` generado) | 21:31:41 | 16:31 |
| `WEBGL_ITCHIO_DEPLOYMENT.md` | 21:31:15 | 16:31 |
| Perfil `CyberDefenseCoop Web ItchIO.asset` | **21:57:53** | 16:57 |
| `*.csproj` regenerados | 21:57:25 | 16:57 |

La build es posterior a todos los scripts, la plantilla y el asset de URP de Web. El **perfil Web se guardó de nuevo 26 minutos después de la build** y los `.csproj` se regeneraron a la vez, lo que indica que Unity volvió a abrir o reimportar el proyecto. No se puede saber desde aquí si el contenido del perfil cambió entonces. Además, esta revisión añadió `Environment 2` al perfil, de modo que la build existente ya no refleja el perfil y debe reconstruirse.

## Ajustes del perfil Web (leídos del asset)

- Destino `m_BuildTarget: 20` (WebGL). Escenas: `Menu`, `Game`, `Environment 1`, `Environment 2`, en ese orden (la cuarta se añadió en esta revisión; la build existente tiene solo las tres primeras).
- IL2CPP, WebAssembly, `webGLCompressionFormat: 1` (Gzip), Decompression Fallback activo, sin hilos, memoria 256–2048 MB.
- Plantilla `PROJECT:CyberDefenseItch`, `runInBackground: 1`, resolución por defecto 1280×720.
- El valor heredado `webGLMemorySize: 32` no se usa con los campos de memoria inicial y máxima.
- Espacio de color lineal (`m_ActiveColorSpace: 1`).

## Contenido verificado de la build

Leído del bundle sin ejecutar el juego (detalle en `WEBGL_01_COMPATIBILITY.md` y `WEBGL_02_OPTIMIZATION.md`):

- Escenas: `Menu`, `Game`, `Environment 1`. `Environment 2` no está.
- `CMPSETUP_COMPLETE` estaba activo al compilar: `InGame_Manager` y `FusionConnection` están en los metadatos.
- Presentes: las ocho vistas de minijuegos, la tablet, el tutorial, `VoiceManager`, `VoiceNetworkObject`, `Recorder` y `WebBrowserSupport`.
- 69 clips de audio, entre ellos los 44 del tutorial (GEN 9, PEN 13, ADM 15, COOP 7).
- 458 texturas (86,3 MiB), 59 MiB de ellas sin comprimir.
- Descomprimido, el paquete de datos pesa 54,78 MiB; se descargan 41,80 MiB.

## Límites de itch.io frente a la build actual

Fuente: documentación de itch.io para juegos HTML (consultada el 2026-12-04).

| Límite | Valor de itch.io | Build actual | Resultado |
| --- | --- | --- | --- |
| Archivos | ≤ 1000 | 5 | Cumple (calculado, no ejecutado) |
| Tamaño extraído | ≤ 500 MB | 57,40 MiB | Cumple (calculado) |
| Archivo más grande | ≤ 200 MB | 41,80 MiB | Cumple (calculado) |
| Ruta | ≤ 240 caracteres | La más larga tiene 40 | Cumple (estimado) |
| `index.html` | Debe existir | En la raíz de la carpeta | Cumple; en el ZIP lo comprobará el empaquetador |

`PackageWebGL.py` aplica estos mismos límites. Requiere Python 3.11 o superior porque usa `hashlib.file_digest`.

## Cambios de archivos de esta revisión

Hechos por edición de texto, **sin abrir Unity, sin compilar y sin probar**:

| Archivo | Cambio |
| --- | --- |
| `Assets/Settings/Build Profiles/CyberDefenseCoop Web ItchIO.asset` | Añadidas 2 líneas: `Environment 2.unity` habilitada como cuarta escena. No se tocó nada más del asset (diferencia de 2 líneas respecto al original). |
| `.gitignore` | Añadida la regla `/Builds/` (con un comentario) en la sección `# Builds`. |
| `Documentation/*` | Los documentos de esta recuperación. |

Unity valida el asset del perfil al abrirlo. Si el Editor estaba abierto con el proyecto, puede haber conservado en memoria la versión anterior: cerrar y reabrir, o usar Reimport en el asset, y confirmar en la ventana Build Profiles que aparecen las cuatro escenas.

## Estado de Git (leído de `.git`, sin ejecutar Git)

- Rama actual: `feature/webgl-itchio`, en el commit `1e7aefd` (`backup: validated V7.5.6 tablet UX before WebGL experiment`), el mismo que `feature/tablet-ux-guided-v7.5.6`. La rama Web no tiene commits propios.
- Ramas locales: `feature/opencode-continuation`, `feature/visual-polish-v7.5.4`, `feature/fast-ux-v7.5.5`, `feature/tablet-ux-guided-v7.5.6`, `feature/webgl-itchio`. No hay rama local `main`; existe `origin/main` solo como referencia remota. No se tocó ninguna.
- Todo el trabajo Web (perfil, plantilla, `WebBrowserSupport`, URP Web, scripts de preparación, `PackageWebGL.py`, la build y los documentos) está sin registrar en Git. Confirmar con `git status`.
- Se añadió `/Builds/` a `.gitignore`. Antes se comprobó el índice de Git (`.git/index`, 4696 entradas): **ninguna ruta rastreada está bajo `Builds/`**, así que la regla surte efecto y no deja archivos de build ya rastreados. Esa comprobación lee el índice, no ejecuta Git; el único `.zip` rastreado es un asset de terceros (`Assets/iPoly3D/Server Room/Source Files/LowPoly Server Room.zip`) que la regla no afecta. Confirmar con `git status --short` que `Builds/` ya no aparece.
- `.gitignore` y el asset del perfil quedan como cambios sin commit. No se hizo commit, push ni merge.

## Validaciones del proyecto

| Validación | Estado | Último resultado conocido (previo al trabajo Web) |
| --- | --- | --- |
| `Tests/Mission/Run.ps1` | **PENDIENTE** | 316 comprobaciones con stubs en V7.5.6 |
| `ValidateAll8Views` | **PENDIENTE** | `8_VIEWS_OK; catalog=OK` en V7.5.4 |
| `CyberDefenseValidation.Validate()` | **PENDIENTE** | `true` en V7.5.6 |
| `ValidateMissionNetworkBudget()` | **PENDIENTE** | `true` en V7.5.6 |
| Recompilación de Unity y consola | **PENDIENTE** | Sin errores en V7.5.6 |
| `git diff --check` | **PENDIENTE** | Limpio en V7.5.3 |

Los cambios Web añaden un script condicionado a `UNITY_WEBGL && !UNITY_EDITOR` y recursos nuevos; no tocan la lógica de misión. Aun así, los resultados anteriores no se trasladan a este estado: hay que volver a ejecutarlos.

## Comandos para completar (PowerShell, desde `C:\Users\Alumno\Documents\CD5`)

Los comandos de Unity están en `V7_44_VISUAL_GAMEPLAY_QA.md`; sustituir `$p` por `'C:\Users\Alumno\Documents\CD5'` y localizar el ejecutable CLI de esta máquina (ver `V7_5_5_06_QA.md`). No limpiar la consola de Unity.

```powershell
cd C:\Users\Alumno\Documents\CD5
git branch --show-current
git status --short
git diff --check
.\Tests\Mission\Run.ps1
# Unity: recompilar, ValidateAll8Views, Validate(), ValidateMissionNetworkBudget(), consola (V7_44)
# Reconstruir el perfil "CyberDefenseCoop Web ItchIO" (ya con Environment 2) a Builds/WebGL-ItchIO
python Tools\WebGL\PackageWebGL.py package
python Tools\WebGL\PackageWebGL.py serve --port 8765
```

Después abrir `http://localhost:8765/` en Chrome o Edge (nunca `file://`) y seguir `WEBGL_04_MULTIPLAYER_QA.md`. Pegar la salida de `package` en este documento.

## Resultado de empaquetado

PENDIENTE. Completar con: ruta y SHA-256 del ZIP, tamaño comprimido y extraído, número de archivos y archivo mayor, tal como los imprime `PackageWebGL.py package`.
