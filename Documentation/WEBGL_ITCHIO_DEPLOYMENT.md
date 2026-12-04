# CyberDefenseCoop — Web experimental para itch.io

Fecha: 2026-12-04. Rama: `feature/webgl-itchio`.

## Base y respaldo

Se creó el commit `1e7aefd` en `feature/tablet-ux-guided-v7.5.6` con los avances locales de V7.5.5/V7.5.6, antes de abrir la rama Web. El respaldo adicional `AgentBackups/WebGL_20261204/` contiene el estado inicial, patch binario y ZIP de los archivos modificados y nuevos. Los archivos de trabajo volátiles de Plastic se respaldaron en ese ZIP y no se incluyeron en el commit. No se publica en itch.io ni se modifica ninguna rama principal. Este repositorio no tiene una rama local llamada main; se conservaron sus ramas existentes.

## Perfil de compilación

Unity 6000.3.9f1 tiene WebGL Build Support instalado. Se usa `Assets/Settings/Build Profiles/CyberDefenseCoop Web ItchIO.asset`, con Player Settings propios y las escenas Menu, Game, Environment 1 y Environment 2, en ese orden (índices 0 a 3, iguales a los de la lista global de Windows). Environment 2 se añadió el 2026-12-04 porque el botón Switch Scene la necesita. No se eliminan escenas del proyecto ni se cambia la lista global de Windows.

- Release WebGL / IL2CPP, sin hilos WebAssembly ni requerimiento de aislamiento entre orígenes.
- Gzip con Decompression Fallback para funcionar también en servidores HTTP estáticos sin headers especiales. itch.io admite Gzip; el fallback tiene un coste adicional de inicio y memoria.
- Memoria inicial 256 MB; crecimiento geométrico hasta 2048 MB. Es un límite configurado, no una medición del consumo real.
- Canvas adaptable, referencia 1280×720 y densidad de píxeles limitada a 1,5.
- Se incluyen los símbolos actuales de Fusion y `CMPSETUP_COMPLETE`. Se excluye `ENABLE_RUNTIME_PIPELINE_DEV` del perfil Web.
- No se actualizan paquetes ni SDK.

La interfaz del navegador usa la paleta minimalista actual. Un clic inicia el juego; se ofrecen botones explícitos para micrófono y pantalla completa. TAB/F1/F2/F3 cancelan la acción predeterminada del navegador únicamente cuando el canvas tiene el foco, sin detener los eventos que recibe Unity. ESC sigue disponible para liberar el ratón. Los atajos reservados por el sistema operativo o navegador pueden tener prioridad.

## Compatibilidad de red y audio

Fusion instalado: 2.0.12, modo Shared existente. El SDK incluye transporte WebSocket para WebGL. Photon recomienda Shared para Web; no se cambia a Host, Server ni otra solución de red. Photon Realtime instalado convierte UDP/TCP a WebSocketSecure bajo `UNITY_WEBGL`. La negociación real debe comprobarse en navegador.

Photon Voice instalado incluye WebAudio, AudioWorklet, captura mediante `getUserMedia` y Opus para WebGL. La plantilla solicita permiso de micrófono solo tras pulsar su botón; detiene inmediatamente el stream de prueba y deja la captura/transmisión al Recorder existente. `WebBrowserSupport` permite reintentar el Recorder tras conceder permiso, sin modificar salas ni push-to-talk. Mantener V sigue siendo el control de voz.

Se requiere HTTPS en itch.io; localhost permite la prueba local de estas APIs. Un iframe necesita que el sitio contenedor permita micrófono y pantalla completa. La plantilla no puede concederse esos permisos. Safari no está soportado por la documentación actual de Photon Voice. Chrome/Edge de escritorio son los primeros candidatos de prueba. No se marca esta build como compatible con móviles.

Los navegadores pueden suspender pestañas en segundo plano y desconectar jugadores, aunque Run In Background esté activado. Se muestra una indicación para mantener la pestaña visible. No se altera la política de reconexión ni los temporizadores cooperativos para ocultar esa limitación.

## Optimización conservadora

Se creó `Assets/Resources/WebSupport/WebRenderPipeline.asset` como copia independiente del perfil PC. Solo en el player Web, `WebBrowserSupport` selecciona ese asset: sombras principales y adicionales de 1024, dos cascadas y distancia 40. Se conservan materiales, HDR, efectos, iluminación y escala de render. El perfil PC no se utiliza como destino de estas ediciones.

La revisión inicial de dependencias de las tres escenas contó 412 assets y 119 texturas con dimensiones consultables. No hizo falta añadir overrides de reducción de textura. Los modelos y sus importadores se conservan. Los Resources y sus dependencias se incluyen adicionalmente por Unity, incluido el catálogo de los ocho minijuegos y las 44 pistas del tutorial.

Los 44 MP3 del tutorial suman aproximadamente 5,3 MB de fuente; no se recortan ni recodifican. Se detectaron WAV ambientales de fuente grandes en Sfx (hasta 44 MB), pero su tamaño fuente no equivale al contenido incluido ni a memoria de ejecución. El BuildReport y la prueba del navegador determinan el peso real. No se modifica audio o precarga sin evidencia de un problema.

## Construir, empaquetar y servir

1. Abrir el proyecto con Unity 6000.3.9f1 y activar el perfil Web indicado. Esperar a que termine la compilación antes de construir.
2. Generar la build en `Builds/WebGL-ItchIO/`. También puede usarse Unity Pipeline: `build run --target WebGL --profile-name "CyberDefenseCoop Web ItchIO" --output-path Builds/WebGL-ItchIO --confirm true`, dirigido al proyecto CD5.
3. Ejecutar `python Tools/WebGL/PackageWebGL.py package`. Valida los límites, comprueba integridad y crea `Builds/CyberDefenseCoop_WebGL.zip`, con `index.html` en raíz, más `Builds/WebGL-ItchIO-manifest.json` con SHA-256 y tamaños.
4. Ejecutar `python Tools/WebGL/PackageWebGL.py serve --port 8765` y abrir `http://localhost:8765/`. No usar `file://`. El servidor solo escucha en loopback.
5. Para volver al trabajo Windows, seleccionar su plataforma/perfil. Los Player Settings Web están aislados en el perfil nuevo.

`AgentScripts/PrepareWebGL.cs` y `OptimizeWebAssets.cs` son scripts de preparación para `script eval` de Pipeline, no scripts de runtime. El primero utiliza APIs internas del Editor 6000.3.9f1 para serializar los Player Settings del perfil; revisar al cambiar de versión de Unity.

## Validación y resultados

La matriz final se completa con las observaciones reales de la build y del navegador. Una compilación correcta no valida el flujo cooperativo, audio audible ni micrófono entre jugadores.

Estado a 2026-12-04 (revisión posterior a Codex): la build existe pero no se ha empaquetado ni probado en navegador. Los resultados reales se registran en [WEBGL_03_BUILD_REPORT.md](WEBGL_03_BUILD_REPORT.md) y [WEBGL_04_MULTIPLAYER_QA.md](WEBGL_04_MULTIPLAYER_QA.md); la compatibilidad y las optimizaciones, en [WEBGL_01_COMPATIBILITY.md](WEBGL_01_COMPATIBILITY.md) y [WEBGL_02_OPTIMIZATION.md](WEBGL_02_OPTIMIZATION.md).

## Antes de reconstruir y subir

1. `Environment 2` ya está en el perfil Web (H1 de `WEBGL_01_COMPATIBILITY.md`), pero la build existente solo incluye Menu, Game y Environment 1. Reconstruir antes de empaquetar.
2. Al abrir Unity, comprobar en Build Profiles que el perfil muestra cuatro escenas.
3. Python 3.11 o superior para `PackageWebGL.py` (usa `hashlib.file_digest`).
4. `/Builds/` ya está en `.gitignore`; la salida de la build y el ZIP no aparecerán en `git status`.

## Permisos del iframe de itch.io

La documentación de itch.io para HTML no menciona micrófono ni el atributo `allow` del iframe. Mensajes públicos del foro de itch.io muestran un `allow` que incluye `microphone`, `fullscreen *` y `autoplay`, pero es evidencia de terceros. Comprobarlo en una página borrador con la build real antes de publicar.

## Subida manual a itch.io

Crear o editar el proyecto como HTML Game y subir únicamente `CyberDefenseCoop_WebGL.zip`; marcarlo para jugar en el navegador. Usar lanzamiento por clic y permitir pantalla completa, con tamaño inicial de referencia 1280×720. Para la primera prueba mantener la página en borrador o restringida. Revisar en el iframe real el permiso de micrófono y la conexión WSS. No activar Mobile Friendly sin pruebas.

El empaquetador aplica los límites solicitados y documentados por itch.io: 500 MB extraídos, 200 MB por archivo, 1000 archivos y rutas de hasta 240 caracteres. No se ha subido ni publicado automáticamente.

## Fuentes consultadas

- [itch.io: requisitos ZIP, HTTPS y compresión](https://itch.io/docs/creators/html5).
- [Photon: modos de Fusion y recomendación WebGL Shared](https://doc.photonengine.com/fusion/v2/fusion-choose).
- [Photon Voice: plataformas admitidas](https://doc.photonengine.com/voice/v2/getting-started/voice-intro).
- [Photon Voice: suspensión y desconexión en segundo plano](https://doc.photonengine.com/voice/v2/troubleshooting/known-issues).
- [itch.io: foro, atributo allow del iframe](https://itch.io/post/6634851).
- [Unity 6000.3: despliegue y Decompression Fallback](https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/webgl/building-distribution/deploying).
