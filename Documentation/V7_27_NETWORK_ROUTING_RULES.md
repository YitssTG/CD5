# V7.4 — Reglas de Network Routing

1. **Tablero 4×4**: cuatro nodos de origen (`GW-CORREO`, `AUTH-SSO`, `PROXY-WEB`, `REG-SESION`) y cuatro nodos de destino (`RUTA A1`..`RUTA D4`).
2. **Correspondencia oculta y fija**: `StateAuthority` genera una permutación aleatoria/determinista de `[0, 1, 2, 3]` mediante Fisher–Yates al iniciar el incidente Phishing. La solución nunca cambia durante los intentos ni tras reiniciar intentos agotados.
3. **Sin pistas por color ni etiquetas**: los colores iniciales y las etiquetas de nodos son neutros e independientes de la solución.
4. **Biyección estricta**: cada destino admite una sola conexión. Si el jugador intenta conectar un origen a un destino ya ocupado por otro origen no fijado, la UI rechaza la asignación con un aviso claro y no permite duplicados. `NetworkRoutingRules.IsValidPermutation` rechaza cualquier envío con destinos repetidos o fuera de `0..3`.
5. **Comprobación con 4 conexiones**: el botón `PROBAR CONEXIONES` permanece deshabilitado hasta completar las 4 rutas.
6. **4 intentos por serie**: cada comprobación consume 1 intento. Las conexiones correctas quedan bloqueadas (`RoutingLockedMask`, verde `[FIJA]`) y no pueden editarse; las incorrectas se liberan.
7. **Reinicio sin bloqueo permanente**: si los 4 intentos se agotan sin completar las 4 rutas, el estado pasa a `Exhausted` (penalidad limitada de 5 pts) y el botón `REINICIAR INTENTOS` restablece los 4 intentos conservando exactamente la misma solución oculta.
8. **Sin auto-resolución**: incluso si queda un último par sin fijar, el jugador debe conectarlo y pulsar `PROBAR CONEXIONES`.
