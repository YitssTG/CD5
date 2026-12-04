# WebGL 02 — Optimización

Fecha: 2026-12-04. Rama: `feature/webgl-itchio`.

## Estado

Codex aplicó una optimización conservadora (sombras del player Web y revisión de texturas). No hay mediciones de rendimiento, memoria ni tiempo de carga, porque no se ha ejecutado la build en un navegador, y no se dispone del BuildReport. Sí se analizó el contenido serializado de la build (sección siguiente), que da cifras reales de peso por tipo de recurso. Esta revisión no cambió ningún ajuste: sin ver el resultado en pantalla, cualquier cambio de texturas o iluminación sería una suposición.

## Tamaño de la build actual

Medido sobre los archivos de `Builds/WebGL-ItchIO/` (listado de directorio, no con `PackageWebGL.py`):

| Archivo | Bytes | MiB | Porcentaje |
| --- | ---: | ---: | ---: |
| `Build/WebGL-ItchIO.data.unityweb` | 43.835.352 | 41,80 | 72,8 % |
| `Build/WebGL-ItchIO.wasm.unityweb` | 16.206.453 | 15,46 | 26,9 % |
| `Build/WebGL-ItchIO.framework.js.unityweb` | 96.394 | 0,09 | 0,2 % |
| `Build/WebGL-ItchIO.loader.js` | 47.866 | 0,05 | 0,1 % |
| `index.html` | 5.373 | 0,01 | 0,0 % |
| **Total (5 archivos)** | **60.191.438** | **57,40** | |

Los tres archivos `.unityweb` ya están comprimidos con Gzip, así que el ZIP final pesará aproximadamente lo mismo que el total extraído. El tamaño exacto lo informará `PackageWebGL.py package`.

## Ajustes ya aplicados (leídos en el perfil y en los scripts)

| Área | Ajuste | Fuente |
| --- | --- | --- |
| Compresión | Gzip con Decompression Fallback | Perfil Web: `webGLCompressionFormat: 1`, `webGLDecompressionFallback: 1` |
| Memoria | Inicial 256 MB, máxima 2048 MB, crecimiento geométrico (paso 0,2) | `webGLInitialMemorySize`, `webGLMaximumMemorySize`, `webGLMemoryGrowthMode: 2` |
| Hilos | Sin hilos WebAssembly ni aislamiento entre orígenes | `webGLThreadsSupport: 0` |
| Excepciones | Solo las lanzadas explícitamente | `webGLExceptionSupport: 1` |
| Símbolos | Sin símbolos de depuración | `webGLDebugSymbols: 0` |
| Caché de datos | Activada (IndexedDB) | `webGLDataCaching: 1` |
| Sombras (solo player Web) | Atlas principal y adicional de 1024, dos cascadas, distancia 40 | `WebRenderPipeline.asset`, `OptimizeWebAssets.cs` |
| Resolución | Densidad de píxeles limitada a 1,5; canvas adaptable | Plantilla `index.html` |
| Texturas | Ninguna modificada | `OptimizeWebAssets.cs` solo actúa sobre texturas de más de 2048 px; según el informe de Codex, no hizo falta |
| Audio | Sin cambios; los 44 clips del tutorial están en la build (AAC) | Análisis del bundle |

## Contenido real de la build (análisis estático)

Método: `WebGL-ItchIO.data.unityweb` descomprimido y leído con UnityPy. Los tamaños de texturas son los almacenados en la build (memoria de textura, no peso de descarga).

| Parte del paquete de datos | MiB sin comprimir | Qué contiene |
| --- | ---: | --- |
| `data.unity3d` | 28,99 | Escenas, prefabs, texturas, mallas, shaders y scripts serializados |
| `resources.resource` | 13,35 | Datos de los 69 clips de audio |
| `Il2CppData/Metadata/global-metadata.dat` | 10,80 | Metadatos IL2CPP de todos los ensamblados |
| `Resources/unity default resources` | 1,56 | Recursos por defecto de Unity |
| Total descomprimido | 54,78 | Se descargan 41,80 MiB (Gzip) |

Objetos serializados relevantes: 1410 GameObjects, 1337 MonoBehaviours, 458 Texture2D, 301 Sprites, 116 shaders, 69 AudioClips, 60 mallas, 46 materiales y 20 luces. Hay 14 compute shaders en la build; en WebGL 2 no se pueden ejecutar, así que conviene comprobar en la consola del navegador que nada los necesite.

**Audio.** 69 clips, 580 s en total, todos en AAC y con carga `DecompressOnLoad`. Los datos ocupan 13,43 MiB y, al descomprimirse, equivaldrían a unos 69,7 MiB de PCM si todos estuvieran residentes. Los 44 clips del tutorial suman 283,7 s y 6,58 MiB. Los WAV de origen de hasta 44 MB que Codex mencionó ya se convirtieron: el clip mayor (`sfx servers - computer`, 114,5 s) ocupa 2,64 MiB. El audio ya está comprimido, así que Gzip no lo reduce más. Hay un clip, `CAD-GXL2200-Condenser-vs-Audigy5rx-Sound-Test` (44 s, 1,03 MiB), cuyo nombre sugiere una muestra de prueba de un asset externo; si ninguna escena lo referencia de forma intencionada, es candidato a quitarse.

**Texturas.** 458 texturas, 86,3 MiB. La mayoría de la memoria está en texturas sin comprimir:

| Formato | Texturas | MiB |
| --- | ---: | ---: |
| RGBA32 (sin comprimir) | 270 | 59,0 |
| DXT5 | 30 | 16,4 |
| Alpha8 | 138 | 7,2 |
| Otros | 20 | 3,7 |

Hay 4 texturas de 2048 px de lado y ninguna mayor, por eso `OptimizeWebAssets.cs` (umbral: más de 2048 px) no modificó ninguna. Las mayores en RGBA32 son iconos y elementos de interfaz:

| Textura | Tamaño | MiB |
| --- | --- | ---: |
| `Check_mark_(white).svg` | 2048×1638 | 12,80 |
| `downwardarrow` | 1479×892 | 5,03 |
| `UI_Circle_Bevel_Base` | 1024×1024 | 4,00 |
| `UI_Icon_Jump`, `UI_Icon_Look`, `UI_Icon_Sprint`, `UI_Icon_Move` | 1024×1024 | 4,00 cada una |
| `network` | 829×829 | 2,62 |
| `people_icon` | 955×645 | 2,35 |
| `HQ brand id` | 2041×295 | 2,30 |

Estas diez texturas suman unos 45 MiB de memoria de textura para iconos que probablemente se muestran pequeños. Reducirlas o comprimirlas es la mejora de memoria más clara y de menor riesgo visual, pero **no se aplicó**: hay que ver en pantalla cada icono (en la tablet y en los controles del tutorial) antes de bajar su resolución o cambiar su formato. Para la descarga el efecto es menor, porque Gzip comprime bien las imágenes planas.

**Presupuesto de memoria.** Texturas (86 MiB) y audio (hasta unos 70 MiB descomprimido) suman unos 156 MiB, por encima del heap inicial de 256 MB una vez añadidos código, escenas y buffers. Se espera al menos un crecimiento de memoria al cargar la partida; el máximo de 2048 MB deja margen, pero hay que medir el pico real en el navegador.

## Compresión: Gzip, Brotli y Decompression Fallback

Datos del alojamiento (documentación de itch.io para juegos HTML):

- Los archivos terminados en `.br` se sirven como Brotli, con `Content-Encoding: br` y el tipo de contenido deducido de la extensión restante. Itch.io lo describe como el esquema habitual de las builds de Unity 2020.
- El contenido Gzip se detecta automáticamente y se sirve con `Content-Encoding: gzip`. Una extensión `.gz` se descarta para deducir el tipo.
- Si se suben sin comprimir, la CDN comprime `html`, `js`, `css`, `svg`, `wasm`, `wav`, `glb` y `pck`. `.data` no figura en esa lista.

| Opción | Ventajas | Inconvenientes | Valoración |
| --- | --- | --- | --- |
| Gzip + Decompression Fallback (actual) | Funciona en cualquier servidor estático, incluido el servidor local de `PackageWebGL.py`. | Los archivos terminan en `.unityweb`, así que itch.io no puede deducir `application/wasm`. El loader incluye un aviso de que sin ese tipo la compilación en streaming se pierde y el arranque es más lento. La descompresión en JavaScript añade tiempo y memoria. Si itch.io además marca `Content-Encoding: gzip`, la interacción con el fallback debe comprobarse. | Funcional, pero con coste de arranque probable. PENDIENTE de medir. |
| Brotli (`.br`) sin fallback | Es el camino previsto por itch.io para Unity, con tipo de contenido y codificación correctos. Suele dar archivos más pequeños que Gzip. | El servidor local `PackageWebGL.py serve` no envía `Content-Encoding: br`, así que no sirve para probarlo. Hay que probar en itch.io (borrador o restringido). Los navegadores solo aceptan Brotli por HTTPS. | Candidata principal si la medición confirma el coste del actual. No aplicada. |
| Sin compresión | La CDN comprime `wasm` y `js`. | `.data` quedaría sin comprimir y el tamaño de descarga subiría mucho. | Descartada salvo que el BuildReport muestre otra cosa. |

Criterio de decisión: construir la variante Brotli, subir ambas versiones a páginas borrador y comparar en la pestaña Red de DevTools (tamaño transferido, tipo de contenido de `.wasm`, avisos del loader) y el tiempo hasta el menú principal. Cambiar de formato exige reconstruir y no altera el contenido del juego.

## Qué falta medir

| Medida | Cómo obtenerla |
| --- | --- |
| Contribución por asset a los 43,8 MB de descarga | BuildReport de Unity (`Library/LastBuild.buildreport`). El análisis estático da el reparto por tipo, pero no atribuye cada asset a su escena. |
| Memoria real de audio | Medir con el perfilador o la memoria de la pestaña; el valor de 69,7 MiB es un máximo teórico. |
| Tiempo de carga | DevTools, pestaña Rendimiento y Red, caché vacía y con caché, hasta el menú principal. |
| Memoria | Memoria de la pestaña en el Administrador de tareas del navegador tras cargar, tras una partida de 10 minutos y tras las ocho vistas. |
| FPS y draw calls | Panel de FPS del juego (`InGame_Manager` muestra FPS y ping) y Frame Debugger en el Editor con la escena Game. |
| Post-procesado | Revisar los volúmenes de las tres escenas y los efectos activos de PPv2/URP. |

## Candidatos de optimización (no aplicados)

1. Brotli, según la tabla anterior.
2. Comprimir o reducir los diez iconos de interfaz listados arriba (unos 45 MiB de memoria de textura), tras revisar cada uno en pantalla.
3. Quitar el clip de prueba `CAD-GXL2200-...` si no se usa, y valorar `CompressedInMemory` para los clips largos (`sfx servers - computer`, `serverroom`, música) con un override de WebGL.
4. Atribuir el peso con el BuildReport y reducir solo lo que no usan los minijuegos, el tutorial ni la tablet.
5. Reducir `NetworkLogging` del prefab `Network Runner` si el QA lo justifica.
6. `Environment 2` ya se añadió al perfil Web (H1). Tras reconstruir, comparar el tamaño con la build anterior (data 41,80 MiB, wasm 15,46 MiB) para saber su coste real. Las cifras de esta página corresponden a la build anterior, con tres escenas.

No se eliminará ningún recurso usado por los minijuegos, el tutorial o la tablet.
