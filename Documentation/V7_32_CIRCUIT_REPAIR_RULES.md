# V7.5 — Reglas de Circuit Repair

1. **Tablero 5×5 (25 piezas)**: generado como árbol de expansión mediante DFS aleatorio a partir de `CircuitSeed`, garantizando piezas válidas (terminales, rectas, curvas, bifurcaciones T y cruces) y al menos 4 hojas (1 fuente `F` y 3 destinos `D`).
2. **Solvencia garantizada**: al construirse desde un árbol de expansión, las rotaciones `0` siempre conforman una solución válida cerrada. El desorden inicial (`InitialRotations`) se verifica para asegurar que ningún tablero comience ya resuelto.
3. **Rotación local de 90°**: cada clic gira la pieza seleccionada 90° en sentido horario; cuatro rotaciones restauran su orientación original. Las piezas no cambian de posición ni el tablero se regenera durante la partida.
4. **Propagación BFS**: la señal parte de la fuente y solo avanza entre celdas adyacentes cuando ambas exponen puertos opuestos compatibles (`North<->South`, `East<->West`).
5. **Condición de victoria**: todos los destinos energizados (`3/3`), las 25 piezas conectadas a la fuente (`25/25`) y cero extremos abiertos/fugas (`OpenEnds == 0`). Se acepta cualquier orientación válida que cumpla estas condiciones (no exige replicar exactamente la rotación `0`).
6. **Reinicio sin bloqueo**: `REINICIAR TABLERO` restaura las rotaciones iniciales de la misma semilla (`CircuitSeed`), sin límite punitivo ni bloqueo permanente.
