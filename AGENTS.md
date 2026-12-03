# CyberDefenseCoop — instrucciones para agentes

Estas reglas se aplican a todo el proyecto.

1. Utilizar Unity CLI y Unity Pipeline como herramientas principales para interactuar con el Editor de Unity. Consultar los skills `unity-cli` y `unity-pipeline` cuando corresponda y dirigir los comandos explícitamente a este proyecto mediante `--project-path`.
2. Priorizar un consumo eficiente de tokens: realizar consultas concretas, limitar la salida a la información relevante y evitar lecturas repetidas.
3. No analizar todo el proyecto si no es necesario. Inspeccionar primero los archivos y sistemas directamente relacionados con la tarea y ampliar el análisis solo cuando haya una razón concreta.
4. Trabajar con la tecnología del proyecto: Unity 6, C#, Universal Render Pipeline (URP) y Photon Fusion en modo Shared.
5. No reemplazar Photon Fusion por Unity Netcode ni migrar a otra solución de red.
6. Respetar los sistemas multijugador existentes, sus flujos de conexión, autoridad, sincronización y gestión de sesiones.
7. No modificar escenas, prefabs o scripts ajenos a la tarea solicitada. Mantener los cambios dentro del alcance autorizado.
8. No borrar archivos ni alterar sus GUID. Conservar los archivos `.meta` existentes y las referencias entre assets.
9. Después de realizar cambios que Unity deba importar o compilar, esperar a que termine el procesamiento y consultar los errores de compilación y la consola mediante Unity CLI/Pipeline. No borrar la consola. Si no se puede verificar, indicarlo explícitamente. Los cambios exclusivamente documentales no requieren recompilar Unity.
10. Al finalizar, resumir brevemente los archivos modificados y las pruebas o verificaciones realizadas, indicando cualquier fallo o verificación pendiente.
11. No instalar ni configurar MCP. Utilizar la conexión directa de Unity CLI con Unity Pipeline.
12. No actualizar paquetes sin autorización explícita del usuario. Evitar actualizaciones indirectas innecesarias y revisar los cambios en `Packages/manifest.json` y `Packages/packages-lock.json` cuando una tarea autorizada afecte a paquetes.
