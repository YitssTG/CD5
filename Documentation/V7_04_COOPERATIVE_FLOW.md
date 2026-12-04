# V7.04 — Flujo cooperativo propuesto (solo diseño)

## Contrato vigente y cambio mínimo

En la distribución objetivo, IP Tracker queda como minijuego principal de SQL; la compuerta IP actualmente reutilizada en `phish_contain` debe migrarse a resultados de Routing/Circuit Repair durante Fase 07, sin eliminarla antes de que el flujo nuevo esté validado.

Hoy `CooperativeIncident.CurrentStep` selecciona un `IncidentStep` para **un** `authorizedRole`. `Valid()` exige `!Operating`, rol/proximidad/Revision; `RPC_Submit`, `RPC_Ticket`, `RPC_ReviewTicket`, `RPC_Ip*` y `CooperativeIncident.Memory` avanzan ese cursor único. `RoleTerminalUI.Overview` y `IpTrackerView.ShouldShow` reflejan el bloqueo. No basta con adelantar `IpGateActive`: debe conservarse la autorización de contención y resolver el tutorial Admin.

Propuesta: conservar `CurrentStep` temporalmente como hito de campaña/compatibilidad y añadir progreso por rol con estados explícitos, un `IncidentVersion` y secuencia por operación (evitar que la `Revision` global invalide actividades paralelas). Definir resultados autorizados, inmutables por versión: `SqlEvidence`, `PreliminaryIpTrace`, `TicketVersion/ReviewStatus`, `PhishingIndicators`, `SignalNode`, `RoutingValidation`, `CircuitConnectivity`. RPC separados comprueban fuente, rol, incidente, estado propio y semilla; la autoridad Fusion acredita cada hito. Una barrera de contención consulta **ambos** resultados pertinentes y aceptación del reporte. UI muestra objetivo propio y del compañero; eventos de diario mantienen límite de capacidad y no registran cada pulsación.

## Matriz SQL Injection

Estimaciones por actividad para balance inicial, no mediciones reales. P=Pentester, A=Administrador.

| Incidente | Rol | Actividad | Requisitos | Actividad paralela | Resultado | Dependencia/siguiente barrera | Est. |
|---|---|---|---|---|---|---|---|
| SQL | P | Identificar SRV-01 | misión activa, estación | A: alerta y IP | ID autenticado | habilita Brute; no autoriza contención | 10–20 s |
| SQL | P | Brute Force | ID, rol P | A: IP Tracker | acceso de análisis | habilita SQL Diagnosis | 35–70 s |
| SQL | P | SQL Diagnosis | Brute resuelto | A: IP/conexiones | evidencias de consulta | habilita ticket | 30–60 s |
| SQL | P | Reporte | diagnóstico válido | A: revisar datos preliminares | ticket versionado | A debe desbloquear y aceptar | 25–45 s |
| SQL | A | Alerta preliminar y objetivo IP | misión activa | P: ID/Brute | contexto de servicio | habilita rastreo preliminar | 5–10 s |
| SQL | A | IP Tracker preliminar | misión activa, estación A | P: Brute/SQL | IP localizada con semilla | persiste independiente del paso; no da permiso de contención | 20–45 s |
| SQL | A | Análisis de conexiones/servicio | IP localizada; datos simulados | P: SQL/ticket | hipótesis de servicio afectado | contrastar con reporte; actividad útil, no decisión final | 20–35 s |
| SQL | A | Revisar ticket y código | versión enviada | P: preparar verificación | aceptado/devuelto | aceptación + IP + diagnóstico habilitan contención | 20–35 s |
| SQL | A | Contención | reporte aceptado, IP/servicio concordantes | P: plan de verificación | servicio aislado | habilita reparación | 3–10 s |
| SQL | A | Simón Dice/recuperación | contención | P: preparar pruebas | integridad/restauración | habilita verificación compartida | 45–90 s |
| SQL | P + A | Verificación | reparación, pruebas de seguridad y acceso legítimo | ambos aportan evidencia | incidente resuelto | nunca un solo rol | 15–30 s |

## Matriz Phishing

| Incidente | Rol | Actividad | Requisitos | Actividad paralela | Resultado | Dependencia/siguiente barrera | Est. |
|---|---|---|---|---|---|---|---|
| Phishing | P | Correo e Inspection | misión activa | A: alerta/Routing | cuatro indicadores válidos | habilita Trace e informe | 30–55 s |
| Phishing | P | Signal Trace 1–3 | Inspection válido; mapa fijo por fase | A: Routing/Circuit | nodo comprometido autorizado | informe con indicadores + nodo | 60–120 s total |
| Phishing | P | Enviar hallazgos | indicadores y nodo | A: Circuit | ticket versionado | A valida antes de contención final | 20–30 s |
| Phishing | A | Alerta de red | misión activa | P: Inspection | servicios/nodos a revisar | habilita Routing | 5–10 s |
| Phishing | A | Network Routing | alerta; semilla fija | P: Inspection/Trace | 4 rutas validadas | habilita preparación de recuperación | 40–70 s |
| Phishing | A | Circuit Repair | rutas válidas; 5x5 resoluble | P: Trace/informe | conectividad lógica restaurada en simulación | no aplica aún contención definitiva | 45–90 s |
| Phishing | A | Revisar hallazgos | ticket enviado | P: preparar prueba | aceptado/devuelto | autorización requiere reporte válido + rutas + circuito | 20–30 s |
| Phishing | A | Contención/recuperación | barrera anterior | P: prueba de verificación | sesiones revocadas, acceso restaurado | habilita verificación de ambos | 10–20 s |
| Phishing | P + A | Verificación | evidencia de contención y acceso legítimo | ambos | resuelto | validación de StateAuthority | 15–30 s |

## Diagramas de estado propuestos

```mermaid
stateDiagram-v2
  [*] --> SQLActiva
  SQLActiva --> PDiagnostico: P ID + Brute + SQL
  SQLActiva --> ARastreo: A alerta + IP
  PDiagnostico --> TicketEnviado: P reporte
  ARastreo --> APreparado: IP + servicio
  TicketEnviado --> TicketDevuelto: A devuelve
  TicketDevuelto --> TicketEnviado: P corrige, nueva versión
  TicketEnviado --> TicketAceptado: A contrasta
  TicketAceptado --> Contencion: APreparado + diagnóstico válido
  Contencion --> Recuperacion: A Simón Dice
  Recuperacion --> Verificacion: ambos confirman pruebas
  Verificacion --> [*]: autoridad valida
```

```mermaid
stateDiagram-v2
  [*] --> PhishingActivo
  PhishingActivo --> Indicadores: P Inspection
  PhishingActivo --> Rutas: A Routing
  Indicadores --> Nodo: P Trace 1/3 a 3/3
  Rutas --> Circuito: A Repair
  Nodo --> Informe: P envía hallazgos
  Informe --> Devuelto: A pide corrección
  Devuelto --> Informe: P nueva versión
  Informe --> Autorizado: A valida
  Autorizado --> Contenido: Circuito + rutas + A ejecuta
  Contenido --> Verificacion: P y A prueban
  Verificacion --> [*]: autoridad valida
```

## Secuencias y esperas

```mermaid
sequenceDiagram
  participant P as Pentester
  participant S as StateAuthority
  participant A as Administrador
  par Investigación SQL
    P->>S: ID, Brute, SQL Diagnosis
  and Rastreo SQL
    A->>S: alerta, IP Tracker, servicio
  end
  P->>S: ticket vN
  S-->>A: ticket vN y evidencia preliminar
  A->>S: aceptar o devolver vN
  alt devuelto
    S-->>P: motivo y nueva versión requerida
    P->>S: ticket vN+1
  end
  S-->>A: contención autorizada si IP + diagnóstico + aceptación
  A->>S: contener y Simón Dice
  P->>S: verificación técnica
  A->>S: verificación de servicio
  S-->>P: resultado compartido
  S-->>A: resultado compartido
```

```mermaid
sequenceDiagram
  participant P as Pentester
  participant S as StateAuthority
  participant A as Administrador
  par Phishing en paralelo
    P->>S: Inspection y Trace 1-3
  and Red y conectividad
    A->>S: Routing y Circuit Repair
  end
  P->>S: hallazgos con nodo y señales
  S-->>A: ticket versionado
  A->>S: validar o devolver
  S-->>A: permiso de contención si ambos resultados válidos
  A->>S: revocar sesiones y restaurar acceso
  P->>S: prueba de seguridad
  A->>S: prueba de acceso legítimo
  S-->>P: resolución autorizada
  S-->>A: resolución autorizada
```

## Concurrencia y casos límite

La voz sirve para comunicar hipótesis y contrastar servicio/nodo; ninguna respuesta depende de decir un código secreto por voz. Si uno termina antes, ve su evidencia, prepara prueba de verificación y puede revisar el ticket; no se le asigna tarea vacía. Si falla un minijuego, reintenta solo ese estado con penalidad limitada; el otro mantiene su avance. Ticket devuelto invalida autorización derivada de esa versión, conserva IP/rutas/circuito ya validados cuando no dependían del diagnóstico y devuelve al autor solo el informe. Desconexión interrumpe sesión como hoy; al reingresar se requiere sesión nueva, salvo futura política explícita. No hay dependencia circular: rastreo y diagnóstico parten de alerta independiente; la única unión es contención. Medir inactividad con dos clientes; si supera 30 s, ajustar duraciones o trabajo significativo, sin autocompletar.

## Arquitectura y tutorial

Modificar más adelante `CooperativeIncident` parcial, `IncidentDefinition`, `MinigameDefinition`, `MissionRecords`, UI y vistas con contratos de evento/hito; conservar Fusion Shared/Voice. Mantener 44 MP3 y `TutorialPersistence`. `ADM_05..09` usan `IpGateActive`, `IpAccessOpen` y `CurrentStep>=5`; el IP preliminar nuevo requiere puente de compatibilidad o entrenar en primer acceso preliminar con condición propia. No cambiar esos predicados antes de diseñar prueba de tutorial inicial. El fallo observado de tutorial ausente permanece abierto (persistencia o regresión).
