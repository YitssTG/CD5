# V7.1.1 — Corrección del audio de botones

Archivo: `Assets/ThesisUI/Scripts/CyberButtonFeedback.cs`.

Antes, `OnPointerClick` reutilizaba una referencia estática a un `AudioSource` alojado en Canvas dinámicos. La expresión `GetComponent<AudioSource>() ?? AddComponent<AudioSource>()` no es segura con componentes destruidos de Unity: puede devolver un wrapper que no existe en el motor y lanzar al escribir `playOnAwake`. La referencia estática también podía quedar vinculada a una interfaz ya destruida.

Ahora cada Canvas activo contiene como máximo un hijo `Cyber UI click audio`, creado al primer clic. El código busca ese hijo, obtiene su `AudioSource` mediante comprobación de nulidad de Unity y crea el componente solamente cuando falta. Configura `playOnAwake=false`, audio 2D y `CyberAudioSettings.GetGroup(SFX)` antes de reproducir el clip actual de `MissionPresentationConfig`. Conserva volumen de un clic (`0.20`) y antirrebote de 60 ms. Una referencia destruida se vuelve a adquirir en el siguiente clic. La fuente dedicada no comparte ajustes con Photon Voice ni con la narración del tutorial.

Verificación ejecutada: `dotnet build Assembly-CSharp.csproj --no-restore` terminó con 0 errores, 34 advertencias. No es compilación del Editor. `Tests/Mission/Run.ps1` pasó 139 comprobaciones con stubs; no cubre UI ni AudioSource. `git diff --check` no mostró errores de espacio. La validación real requiere salir de la sesión Play Mode cuando el usuario decida, recompilar, entrar de nuevo y repetir clics en Frontend, tablet de ambos roles, cambios de pestaña, minijuegos y mensajes de error; comprobar una fuente por Canvas, sonido audible sujeto al volumen SFX y cero excepciones nuevas. No se ejecutó esta interacción desde Codex.

Riesgo residual: crear un hijo en un Canvas con un LayoutGroup raíz inusual podría alterar su layout; el objeto de audio usa Transform ordinario sin RectTransform. Inspeccionar en Editor la jerarquía de los dos Canvas afectados. No se tocaron los MP3 ni las configuraciones de Voice.
