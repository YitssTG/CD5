# V7.10 — QA visual de tablet en V7.1

Fecha: 2026-12-04. **Resultado visual: pendiente.** Unity CLI/Pipeline no es accesible de forma estable desde la cuenta del sandbox; no hubo Game View, Play Mode ni capturas nuevas. No se declara legibilidad aprobada en ninguna resolución o rol.

## Ajuste acotado realizado

La corrección V7 aumentó el footer de 14 a 27. Como la tablet real usa Canvas WorldSpace de 1440×900 dentro de un ancho físico de .26 m (`MissionPresentation.asset`), 27 unidades seguían siendo pequeñas en la cámara. V7.1 abrevia la misma información funcional y usa JetBrains Mono 38, blanco, sin autoajuste, una línea, anclas x=.04–.96/y=.005–.068. Respaldo previo en `AgentBackups/V7_1-Tablet-20261204/`. Solo cambió `RoleTerminalUI.Design.cs`; no se alteraron Canvas, prefab, cámara, escenas, minijuegos ni guía.

## Verificación estática, no captura

| Elemento | Área de tablet 1440×900 | Separación calculada |
|---|---|---|
| Footer | x=.04–.96 (1324.8 unidades), y=.005–.068 (56.7 unidades) | Botón secundario comienza y=.07: 1.8 unidades libres |
| Barra de progreso | x=.04–.61, y=.08–.11 | Footer: 10.8 unidades libres; botón secundario separado por x=.04 |
| Mensaje de error normal | x=.04–.57, y=.12–.165 | Barra: 9 unidades; identificador comienza y=.17: 4.5 unidades |

Medición aproximada del texto con el archivo real `JetBrainsMono-Regular.ttf` mediante `System.Drawing` a 38 px: **1069.4×54.9** frente a 1324.8×56.7 unidades disponibles. Esto comprueba margen geométrico bajo GDI, **no** el atlas/espaciado real de TextMeshPro ni el tamaño proyectado en la cámara. Al cambiar la resolución de Game View, el layout interno WorldSpace sigue en 1440×900; cambia su densidad en píxeles, por lo que cada resolución exige inspección visual.

`ApplyDesign` oculta el footer durante Brute/SQL/Simón, Phishing Inspection e IP Tracker para que no tape sus controles. Las cinco vistas tienen feedback propio; `LocalError` se muestra explícitamente en sus textos, según inspección de código. No se comprobó si el texto de error resulta legible en la cámara real. En operaciones, tickets, historial y tutorial de ambos roles el mismo footer se mantiene visible por código.

## Matriz de inspección pendiente

| Resolución | Pentester: operaciones/tickets/historial/tutorial | Administrador: mismas pestañas | Brute/SQL/Phishing/IP/Simón | Captura |
|---|---|---|---|---|
| 1280×720 | Pendiente | Pendiente | Pendiente | Ninguna |
| 1366×768 | Pendiente | Pendiente | Pendiente | Ninguna |
| 1920×1080 | Pendiente | Pendiente | Pendiente | Ninguna |

Comprobar texto completo sin elipsis, contraste con fondo real, clics de botones, barra durante operación, error largo y dos líneas, foco/cursor F1 y vista física desde la cámara del jugador. El riesgo residual mayor es la proyección de toda la tablet a 720p, que no puede certificarse con geometría.

## Capturas cuando el CLI sea accesible

Tras entrar a Play Mode **en una sesión iniciada por el operador**, seleccionar manualmente cada resolución en Game View, abrir la tablet en el rol correspondiente y usar, por ejemplo:

```powershell
$projectPath = 'D:\UNITY\TesisCybersecurity\CB5'
$unityCli = 'C:\Users\carra\AppData\Local\Unity\bin\unity.exe'
& $unityCli command capture game_view --project-path $projectPath -- --source screen --output-path Screenshots/V7_1_P_1280x720_ops.png
```

Repetir con nombres `P/A`, resolución y pestaña/minijuego. `--source screen` captura lo que ve Game View; verificar que la sesión no esté bloqueada y que los frames avancen. No generar un build ni usar MPPM para esta comprobación.
