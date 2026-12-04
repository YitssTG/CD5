# V7.5.2 — Network Routing

Antigravity integró el atlas ServerRouting en NetworkRoutingView: cuatro fuentes y cuatro destinos con módulos, iconos y puertos; cables cian que crecen, pulsos móviles, selección animada, retícula, cuatro indicadores de intento, estado de acierto/error, candados verdes para conexiones confirmadas y efecto de victoria. Los estados de selección se aplican al intento del jugador; los destinos no codifican la pareja correcta por color.

NetworkRoutingRules mantiene biyección 4×4. CooperativeIncident.NetworkRouting.cs conserva cuatro intentos, solución oculta en StateAuthority, fijación de aciertos y liberación de errores. El harness incluye pruebas de permutaciones, seriales, autoridad, reinicio y persistencia de la solución. Codex verificó el código y los recursos; no hizo cambios de reglas o de vista porque no halló un hueco comprobable sin el Editor.

Pendiente: construcción de la vista en Unity, captura en tablet física, prueba de los cuatro intentos y del bloqueo con dos clientes. Un build C# externo y 299 tests con stubs no demuestran la representación visual ni la replicación en vivo.