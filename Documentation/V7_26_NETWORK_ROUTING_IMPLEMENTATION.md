# V7.4 — Implementación de Network Routing

Fecha: 2026-12-04. Rama: `feature/opencode-continuation`. Alcance: V7.4 Network Routing para el Administrador durante Phishing; no se inició V7.5 (Circuit Repair).

## Entrega

- `Assets/Scripts/Incidents/NetworkRoutingRules.cs`: reglas puras 4×4 (24 permutaciones válidas), generación determinista por semilla (`BuildSolution`), validación de biyección (`IsValidPermutation`, `Evaluate`), empaquetado de destinos confirmados (`PackLockedDestinations` / `GetLockedDestination`) sin exponer los no confirmados, y etiquetas neutras (`GW-CORREO`, `AUTH-SSO`, `PROXY-WEB`, `REG-SESION` ↔ `RUTA A1`..`RUTA D4`).
- `Assets/Scripts/Roles/CooperativeIncident.NetworkRouting.cs`: estado replicado y validación por `StateAuthority`, solución oculta no replicada (`routingSolution`), 4 intentos (`MaxAttempts = 4`), fijación de aciertos, liberación de errores, reinicio tras agotar intentos conservando la misma solución, y abortado por desconexión.
- `Assets/Scripts/Incidents/UI/NetworkRoutingView.cs`: vista integrada dentro del `panel` de la tablet (`RoleTerminalUI`), líneas dinámicas no bloqueantes (`raycastTarget = false`) con `RectMask2D`, selección por clic, bloqueo visual verde `[FIJA]`, contador de intentos, botón `PROBAR CONEXIONES` (habilitado solo con 4 conexiones), `LIMPIAR NO FIJAS`, `REINICIAR INTENTOS` y eventos `OnSfxCue`.
- `CooperativeIncident.cs`, `RoleTerminalUI.cs` y `RoleTerminalUI.Design.cs`: enganche de `ResetNetworkRouting()` y `AbortNetworkRouting()`, suscripción a `NetworkRoutingView.OnSfxCue`, visibilidad en pestaña `OPERACIONES` para Administrador en Phishing (sin bloquear el avance del Pentester ni modificar `Revision`), y actualización del HUD/dashboard.
- `Tests/Mission/Run.ps1` y `Tests/Mission/MissionTests.cs`: 43 nuevas comprobaciones (`240/240` totales con stubs).

Respaldo previo: `Documentation/Backups/V7_4_NetworkRouting_20261204_021748/`. Los tres scripts nuevos tienen archivos `.meta` generados por Unity. No se tocaron los 44 MP3 del tutorial, paquetes, escenas, prefabs ni V7.5.

## Audio

`NetworkRoutingView` reutiliza `RoleTerminalUI.PlayMinigameSfx` a través de `OnSfxCue` (`select`, `hit`, `error`, `win`), ruteado a `CyberAudioChannel.SFX` en `_Mixer.mixer`. Opcionalmente, en una fase posterior de audio pueden añadirse clips dedicados para conexión de cable y bloqueo de nodo si el usuario lo desea.
