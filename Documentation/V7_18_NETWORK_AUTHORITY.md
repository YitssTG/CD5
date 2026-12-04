# V7.2 — Contrato de autoridad y carreras

`CooperativeIncident` continúa como único `NetworkBehaviour` autoritativo de misión en Fusion Shared. Los nuevos campos `[Networked]` son `ParallelReadyMask`, `PreliminaryIpSolvedIncident`, `PentesterVerifiedSql` y `AdminVerifiedSql`. El presupuesto tejido real debe volver a medirse en el Editor con `CyberDefenseValidation.ValidateMissionNetworkBudget()`; la compilación .NET externa no ejecuta el weaver de Fusion.

| Operación | Requisitos de autoridad | Defensa de repetición/carrera |
| --- | --- | --- |
| Preparación | `HasStateAuthority`, fase Tutorial, `TeamReady`, `IncidentNumber` y `info.Source` de rol válido. | Un voto por rol; votos tardíos o duplicados se ignoran; reset por incidente. El indicador de tutorial es preferencia de flujo, no permiso. |
| IP Tracker preliminar | `HasStateAuthority`, fase activa, equipo activo, rol Admin, estación, incidente. | `TrackerSerial` y estado Running validan una selección; un acierto cambia a Granted y sólo se puntúa una vez. No incrementa `Revision` global en modo paralelo. Sin RPC por frame. |
| Ticket y revisión | Reglas existentes de rol, fase, paso, `Revision`, código, versión desbloqueada y contenido correcto. | Una devolución modifica sólo ticket y `CurrentStep`; no borra rastreo independiente. El doble clic de revisión no puntúa dos veces. |
| Contención | `RPC_Submit`, rol Admin, estación, fase activa, `CurrentStep=4`, ticket aceptado y `IpAccessOpen` del incidente. | Resultado IP por sí solo no autoriza; informe por sí solo no autoriza. Operación y temporizador globales siguen para contención. |
| Verificación SQL | Pentester usa `RPC_Submit` existente; Admin usa `RPC_VerifySqlService` con rol, presencia, estación, incidente, versión de ticket, servicio `0`, ticket aceptado e IP acreditada. | Dos flags independientes, acreditación una vez; resolución tras ambos. Un resultado antiguo de ticket/servicio o un rol incorrecto se rechazan. |

El estado de una tarea lateral no modifica `CurrentStep` hasta alcanzar su barrera. `Revision` continúa protegiendo las operaciones seriales legadas; IP usa su serie y no invalida tickets o diagnóstico concurrentes. El flujo Phishing no usa estos flags. La desconexión interrumpe la misión y no reanuda una tarea automáticamente; replay y nuevo incidente limpian los flags y el tablero.

Riesgos para la verificación real: orden de entrega de RPC de dos clientes, Weaver y tamaño `[Networked]`, latencia de la actualización de UI, voz y salida durante operación. El harness con stubs prueba reglas de C# pero no reproduce timing de Fusion ni autoridad distribuida.
