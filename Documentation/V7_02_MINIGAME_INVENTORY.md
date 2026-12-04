# V7.02 — Inventario real de minijuegos

Criterio: mecánica jugable principal con reglas/estado/vista propios o interacción de diagnóstico específica. Reportes, códigos, tickets, contención y verificación son acciones complementarias.

| Incidente | Rol | Minijuego | Evidencia en código | Puerta actual |
|---|---|---|---|---|
| SQL Injection | Pentester | Brute Force vertical | `SQLInjection.asset` `scan kind=5`; `BruteForceRules`, `BruteForceView`, `CooperativeIncident.BruteForce` | `ServerIdentified` y `CurrentStep=0` |
| SQL Injection | Pentester | SQL Diagnosis | paso `evidence kind=2`; `SqlDiagnosisView`, `MinigameSelection`, `IncidentEngine` | `CurrentStep=1`, tras Brute |
| SQL Injection | Administrador | IP Tracker | `IpTrackerSettings`, `IpTrackerRules`, `IpTrackerView`, `CooperativeIncidentIpTracker` | solo en paso `contain` 4; reporte aceptado |
| SQL Injection | Administrador | Simón Dice 5x5 | paso `repair kind=4`; `PhishingMemoryRules/View`, `CooperativeIncident.Memory` | paso 5, tras contención |
| Phishing | Pentester | Phishing Inspection | `BuildPhishing` paso 0, `PhishingInspectionView` | paso inicial |
| Phishing | Administrador | IP Tracker (reutilizado) | `IpIsGated` detecta `phish_contain`; `IpTrackerView` | paso 2, tras reporte automático |

Hay cinco minijuegos **distintos**, pero IP Tracker aparece en ambos incidentes. `PhishingMemory*` es el nombre histórico del módulo Simón Dice; su uso real en misión es la reparación SQL, no Phishing. `MinigameKind` no enumera IP Tracker; vive como puerta administrativa adyacente al paso. `ServerRepair` existe como tipo genérico de selección, sin vista nueva principal en este flujo. La inspección Phishing usa `RequestAnalysis`, pero tiene vista dedicada. Las opciones simples no cuentan.

## Diagnóstico de espera

SQL: mientras Pentester completa identificación, Brute, diagnóstico y ticket, Admin solo puede consultar/esperar. IP Tracker aparece después de que Admin desbloquea y acepta el reporte, por lo que no reduce esa espera. Tras aceptación, Pentester espera IP, contención y Simón Dice, salvo consultar historial/voz. Phishing: Admin espera Inspection y paso de reporte; Pentester espera IP y contención; no hay actividades paralelas de impacto. El código de `Overview` expresa literalmente que el compañero trabaja y ofrece leer/chat. `Valid()` y `CurrentStep` únicos impiden simultaneidad aun si hubiera UI.

Los segundos reales de inactividad no se midieron en dos clientes. Los temporizadores configurados son Brute 35 s/intento, IP 35 s/intento y bloqueo 10 s, operaciones SQL 5/3/5/4 s, además de tiempos humanos de diagnóstico, ticket, Simon y tutorial. Por ello el umbral 20–30 s aún es objetivo, no resultado.
