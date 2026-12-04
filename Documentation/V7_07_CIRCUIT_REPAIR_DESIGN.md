# V7.07 — Circuit Repair (diseño, sin implementación)

**Rol/incidente:** Administrador / Phishing. Restaurar conectividad lógica simulada después de validar rutas. Tablero inicial configurable 5x5, origen y 2–3 destinos obligatorios.

## Mecánica y controles

Clic o selección con teclado + confirmar rota una pieza 90°; rectas, curvas, uniones T, cruces y terminales. El circuito no cambia solo. Cada borde usa máscara N/E/S/O; una conexión existe únicamente si ambos lados adyacentes apuntan uno al otro. El flujo desde origen ilumina piezas alcanzables; un borde abierto a pared o pieza incompatible no transmite. La victoria requiere todos los destinos alcanzados, las 25 piezas conectadas al origen y ningún extremo abierto/incompatible en el componente activo. Un ciclo cerrado se permite si cumple estas condiciones; no exigir la orientación original exacta.

## Estados, fallos, tiempo

`Ready -> Editing -> LocalPreview -> AuthorityChecking -> Validated`; una comprobación inválida regresa a `Editing`. Rotar mal no consume intento; reintentos ilimitados, sin límite duro inicial. Tiempo objetivo tentativo 45–90 s; medir número de rotaciones, pruebas y tiempo. Puede haber botón **Comprobar circuito** para acreditación autoritativa; el flujo local es solo feedback. Reiniciar devuelve la misma semilla y desorden inicial; cambio de incidente invalida el tablero. No regenerar durante la resolución.

## Generación y solvencia garantizada

1. Generar árbol de expansión de la rejilla 5x5 mediante DFS aleatorio con semilla de autoridad; cada celda tiene 1–4 bordes, por lo que corresponde a terminal, recta, curva, T o cruz. Rechazar semillas con menos de tres hojas para asegurar origen y destinos terminales distintos.
2. Elegir origen y 2–3 destinos entre hojas; guardar máscaras de solución. Todos los 25 nodos quedan conectados, sin fugas ni aristas externas.
3. Rotar cada máscara entre 0..3 con PRNG determinista; descartar desorden ya resuelto. Registrar semilla/versión/checksum y, en prueba de editor, reconstruir solución inversa y validar BFS de flujo y bordes recíprocos.
4. Ajustar dificultad por número de piezas T/cruz, giros necesarios y distancia origen-destino, no por cambiar piezas en vivo. Un árbol DFS puede producir caminos largos: filtrar por longitud para evitar sesiones demasiado extensas.

## Autoridad e integración

Cliente conserva rotaciones e interpola giro de 90°; al probar envía 25 rotaciones empaquetadas en 50 bits o arreglo pequeño, más incidente/semilla/versión. StateAuthority reconstruye máscaras desde el tablero fijo, verifica rango, bordes recíprocos, ausencia de fugas y BFS a todos los nodos/destinos; solo entonces publica `CircuitConnectivity`. Ningún RPC por pieza/frame. Rechazar tableros externos, revisión obsoleta y rol indebido. Resultado persiste ante devolución de ticket si la semilla/red no cambió; no autoriza contención por sí solo. Desconexión sigue política actual de interrupción.

## UI, audio y pruebas

Integrar en tablet actual con 5x5 centrado, iconos de origen/destinos y forma además de color; flujo cian/verde, piezas sin enlace atenuadas, progreso `conectados 0–25 / destinos 0–3`, botón Comprobar, feedback de extremo abierto. Animación breve de giro y SFX existentes para rotación/prueba/éxito. Instrucción visual breve; no narraciones definitivas. Probar miles de semillas para solvencia, máscaras rotadas, bordes de tablero, T/cruces/ciclos, destino desconectado, tablero falsificado, reintento, pausa, cambio de rol, ticket devuelto, latencia, dimensiones y presupuesto de red.
