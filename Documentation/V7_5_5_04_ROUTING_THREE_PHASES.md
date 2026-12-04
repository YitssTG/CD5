## Actualización de segunda iteración

La segunda iteración mantiene exactamente las tres fases existentes y los mismos archivos de reglas y autoridad. Los cambios afectan su presentación. [Informe vigente](V7_5_5_07_MINIMAL_TECH_ITERATION_2.md).

# V7.5.5 — Routing de tres fases

| Fase | Orígenes | Destinos | Distractores | Intentos |
| --- | --- | --- | --- | --- |
| 1 | 3 | 5 | 2 | 4 |
| 2 | 4 | 6 | 2 | 4 |
| 3 | 5 | 7 | 2 | 4 |

NetworkRoutingRules.PhaseCount pasa a 3 y los arreglos de progresión se limitan a esas fases. Se conservan las capacidades máximas de empaquetado de 7 orígenes y 9 destinos para mantener el formato de red y la compatibilidad de los métodos existentes. La presentación activa usa SourceCount y DestinationCount por fase.

StateAuthority acredita Routing únicamente al resolver la tercera fase. CircuitAvailable sigue dependiendo de RoutingValidated. Los intentos, solución oculta, aciertos fijados, reinicio, autoridad y validación de rol y proximidad mantienen su flujo existente.

Los indicadores, HUD, eventos y vista previa utilizan el total vigente. Las pruebas verifican las tres dimensiones, exactamente dos distractores, progresión sin acreditación temprana y desbloqueo de Circuit Repair en la fase final. Los documentos de versiones anteriores describen sus entregas históricas.
