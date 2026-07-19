# Bitácora de evidencia — Spike-001

Registro incremental, por etapa. Cada entrada documenta únicamente: qué se hizo, qué evidencia se observó, qué fricciones aparecieron, y el estado de las hipótesis A/B/C hasta ese punto. **No contiene conclusiones arquitectónicas, no promueve RFC-0002, no abre ADRs** — eso ocurre solo en el cierre final del Spike (`README.md`, sección "Cierre del Spike"), una vez agotadas todas las etapas.

## Protocolo de clasificación de evidencia (a partir del paso 6 del escenario)

Incorporado 2026-07-17, por instrucción del stakeholder, tras Etapa 1. **No se aplica retroactivamente** a la entrada de Etapa 1 (pasos 0-5), que fue scaffolding neutral compartido por las tres hipótesis. A partir de la Etapa 2 (paso 6 en adelante), cada observación individual registrada se etiqueta con dos ejes independientes, sin que la etiqueta implique todavía una conclusión:

1. **Tipo de evidencia**: Integración · Dominio · Persistencia · UX/Operación · Rendimiento · Otro (justificado).
2. **Impacto sobre las hipótesis**: uno o más de — Favorece A/B/C · Debilita A/B/C · Neutral · Ambigua. Una misma observación puede llevar más de una etiqueta de impacto si afecta a más de una hipótesis de forma distinta (por ejemplo, "Debilita B" y "Neutral para A/C" a la vez).

La clasificación es descriptiva, no acumulativa — ninguna hipótesis se descarta ni se promueve por una sola observación clasificada. Sirve para poder recorrer el log completo al cierre del Spike y reconstruir, entrada por entrada, por qué cada modelo terminó fortalecido, debilitado o indiferente.

## Recalibración de objetivo (a partir de la Etapa 3)

Incorporada 2026-07-17, por instrucción del stakeholder. Recordatorio explícito: el objetivo original no es construir el mejor Knowledge Engine, el sistema de Aggregates más elegante, ni el repositorio de conocimiento ideal — es generar mejores guiones con IA, con menos trabajo manual, mayor calidad y mayor confianza en el resultado. AKE, Studio, Framework y AthenaLab son herramientas al servicio de eso, no el fin en sí. **No cambia las hipótesis A/B/C ni el diseño del experimento** — solo agrega una tercera pregunta obligatoria a cada observación importante, junto a Tipo de evidencia e Impacto:

3. **¿Cómo cambia esto la capacidad del sistema para producir mejores guiones?** Una de — *acerca el objetivo* · *no cambia el objetivo (es infraestructura)* · *aleja el objetivo* · *todavía es imposible saberlo*. No se pide todavía una respuesta cuantitativa, solo honestidad sobre si el hallazgo importa para el producto final o es, por ahora, plomería.

No se aplica retroactivamente a las Etapas 1-2 (mismo criterio ya usado para el protocolo de dos ejes).

---

## Etapa 1 — Scaffolding neutral (pasos 0-5 del escenario)

- Fecha: 2026-07-17
- Código: `src/EditorialOrchestrationHarness.cs`, `src/FrameworkPorts/EmptyKnowledgeRepository.cs`, `src/FrameworkPorts/NeverCalledProviders.cs`, `src/Etapa1_ScaffoldingNeutral.cs`
- Ejecutado contra una copia vendorizada, verificada byte-idéntica (`diff -rq`, sin diferencias) de `AthenaFramework/planning/spikes/0016-editorial-scenario-suite/src` — ver `src/VENDORING.md`. `dotnet build`/`dotnet test` del vendor confirmaron 0 errores y sus 8 tests de escenario propios (incluido el Escenario 2, el análogo directo de esta etapa) en verde, sin ningún archivo modificado.
- Resultado: **1/1 test pasa.**

### Evidencia observada

- `EditorialRequest` se construye del lado de Studio (Topic = idea cruda) y se entrega a `EditorialCaseOrchestrator.RunAsync` real sin ningún adaptador que reinterprete el contrato — compiló y corrió sin fricción de tipos.
- Confirmado con el mismo assert que usa el propio Escenario 2 de Framework: con un `IKnowledgeRepository` genuinamente vacío, el caso llega a `Lifecycle.AwaitingKnowledge` con `ActiveHumanGate.Kind == Contribution`, `ReasoningOutput == null`, `Draft == null`.
- Traza real capturada por `ExecutionTraceRecorder`: `PlanningResolved → RecoveryDecided → KnowledgeRequestResolved → RecoveryDecided → HumanGateOpened`. Dos entradas `RecoveryDecided`, no una — el pipeline real pasa dos veces por Recovery antes de abrir el gate.
- `sessionRef` (Studio) y `EditorialCase.Id` (Framework) son, confirmado en código real, dos identificadores independientes sin ninguna relación automática entre sí — cualquier hipótesis (A/B/C) tiene que reconciliarlos explícitamente, ninguna lo obtiene gratis.

### Fricción encontrada (y corregida sin tocar Framework)

El primer intento de `EmptyKnowledgeRepository` asumía, siguiendo el comentario de `StubKnowledgeEngine.AssembleAsync`, que un repositorio vacío nunca invocaría `GetSupplementaryFactsAsync`/`ResolveAsync`/`GetKnownFactAsync` — implementados para lanzar si se llamaban. Al ejecutar el escenario real, `GetSupplementaryFactsAsync` sí se invocó: `RecoveryEngine` decide `RequestMoreKnowledge` tras el primer `Unavailable`, lo que dispara `IKnowledgeEngine.RequestAsync` (no solo `AssembleAsync`) antes de abrir el `HumanGate(Contribution)` final. Ningún comentario de Framework documentaba este segundo llamado de forma explícita en el lugar donde se lo esperaría (`AssembleAsync`) — apareció al ejecutar código real, no al leerlo. Corregido devolviendo vacío también en `GetSupplementaryFactsAsync`, sin modificar ningún archivo de Framework (Framework First respetado; evidencia registrada, no resuelta "escondiéndola").

No apareció, en esta etapa, ninguna necesidad de modificar Framework, agregar una API, o cambiar un contrato — la regla Framework First no se puso a prueba de forma crítica todavía porque esta etapa es neutral entre A/B/C (no involucra ningún aggregate propio de Studio).

### Estado de las hipótesis A/B/C hasta este punto

Ninguna hipótesis fue puesta a prueba todavía en esta etapa — es scaffolding compartido por las tres (chequeo de neutralidad del paso 1 del escenario, confirmado: el `sessionRef` no favoreció a ninguna). Las hipótesis empiezan a divergir recién en el paso 6 (Studio detecta el gate y despacha a AKE), etapa siguiente del Spike.

Sin conclusiones arquitectónicas todavía — pendiente de completar el resto del escenario (pasos 6-16).

---

## Etapa 2 — Hipótesis A (pasos 6-11 del escenario)

- Fecha: 2026-07-17
- Código: `src/AkeStub/AkeStubClient.cs`, `src/HypothesisA/EditorialSessionAggregateA.cs`, `src/FrameworkPorts/SimplePassthroughProviders.cs`, `src/Etapa2_HipotesisA.cs` (y `EmptyKnowledgeRepository.cs` corregido por segunda vez, ver observación 3).
- Resultado: **1/1 test pasa** (el de Etapa 1 sigue en verde, 2/2 en total).
- Regla Framework First respetada: cero archivos de Framework modificados; AKE no tiene código real que respetar (confirmado en discovery), su stub es invención explícita de Studio, no sujeta a esa regla.

### Observación 1 — El aggregate A sobrevive un ciclo serializar → destruir → deserializar

`EditorialSessionAggregateA` se serializó a JSON, la instancia en memoria se destruyó explícitamente (`= null`), y una nueva instancia se reconstruyó solo a partir del JSON — `SessionRef`, `EditorialCaseId` y los 3 `PendingCandidates` llegaron intactos.

- **Tipo de evidencia:** Persistencia.
- **Impacto:** Favorece A. (No prueba nada sobre B/C — ninguna de las dos se implementó todavía con este mismo caso; ver Etapa 3.)

### Observación 2 — Dos identificadores independientes, sin reconciliación automática

`sessionRef` (Studio) y `EditorialCase.Id` (Framework) siguen siendo dos valores minted por separado — el aggregate tuvo que cargar ambos explícitamente, nada los une gratis.

- **Tipo de evidencia:** Integración.
- **Impacto:** Neutral. (Ya anticipado en el chequeo de neutralidad de Etapa 1 — reconfirmado, no es nuevo.)

### Observación 3 — `ResumeAfterKnowledgeContributionAsync` persiste el aporte humano vía `SaveKnownFactAsync`

No documentado explícitamente en el lugar donde se lo esperaría; apareció como excepción no manejada en la primera corrida (`EmptyKnowledgeRepository.SaveKnownFactAsync` lanzaba). Corregido implementando un almacenamiento real (diccionario en memoria) en vez de lanzar — confirma ADR-0007 ("el aporte humano se persiste como un KnownFact") con código real.

- **Tipo de evidencia:** Integración (con relevancia de Dominio — confirma un ADR ya aceptado, no lo contradice).
- **Impacto:** Neutral. (El contrato de `IKnowledgeRepository` es el mismo para las tres hipótesis; ninguna se ve favorecida o debilitada por tener que implementarlo correctamente.)

### Observación 4 — El resume real no se detiene en "gate resuelto": corre el resto del pipeline en la misma llamada

Confirmado por el trace real: `HumanGateResolved → KnowledgeAssembled → ThinkingSessionCompleted → GenerationCompleted → QualityReviewCompleted → RecoveryDecided`, todo dentro de la misma invocación síncrona a `ResumeAfterKnowledgeContributionAsync`.

- **Tipo de evidencia:** Integración.
- **Impacto:** Neutral. (Afecta por igual a las tres hipótesis — ninguna asumía que "resume" fuera una operación corta; es una característica de Framework, no de la coordinación de Studio.) Nota aparte, no clasificada como evidencia de hipótesis: esto sí tiene una implicancia de **UX/Operación** a vigilar — una llamada de resume puede, en un solo tramo síncrono, terminar abriendo otro Human Gate antes de devolver el control al operador.

### Observación 5 — Con un adaptador de Generation trivial, el caso no llega limpio a Approval: Recovery decide Retry y reabre Contribution

Resultado real observado: `Lifecycle.Retrying` con `ActiveHumanGate.Kind == Contribution` de nuevo, no `AwaitingHumanApproval` como se esperaba ingenuamente al diseñar el test. Causa razonable (no confirmada a fondo): Quality Review real detecta que el Draft trivial no referencia ningún Claim, y esa infidelidad dispara otro ciclo de Recovery — independiente de que el `IEvaluationProvider` inyectado haya devuelto "Approved".

- **Tipo de evidencia:** Dominio.
- **Impacto:** Neutral. (No hay razón todavía para creer que esto afecte de forma distinta a A, B o C — cualquier hipótesis tendría que sostener un segundo ciclo de gate igual de bien o igual de mal. Se registra porque invalida un supuesto implícito del diseño del test — "un accept alcanza para terminar" — no porque discrimine entre modelos.)

### Estado de las hipótesis A/B/C hasta este punto

Hipótesis A: un punto de evidencia real a favor (sobrevive la interrupción), sin evidencia todavía en contra. Hipótesis B y C: sin implementar todavía con este mismo caso — no hay base para compararlas hasta la Etapa 3.

Sin conclusiones arquitectónicas — ninguna hipótesis se promueve ni se descarta con una sola etapa de evidencia.

---

## Etapa 3 — Hipótesis B (mismos pasos 6-11, para comparar contra Etapa 2)

- Fecha: 2026-07-17
- Código: `src/HypothesisB/KnowledgeMediationStore.cs`, `src/Etapa3_HipotesisB.cs`.
- Resultado: **1/1 test pasa** (3/3 en total, incluyendo Etapas 1 y 2).
- A partir de esta etapa, cada observación suma un tercer eje (ver "Recalibración de objetivo" arriba): **¿cómo cambia esto la capacidad del sistema para producir mejores guiones?**

### Observación 1 — `KnowledgeMediationStore` (sin aggregate) sobrevive el mismo ciclo de interrupción que Hipótesis A

Mismo experimento del paso 8 (serializar → destruir la instancia → deserializar), esta vez sobre una tabla plana sin ningún objeto "sesión" que la contenga. Los 3 registros llegaron intactos, correlacionados únicamente por `EditorialCaseId`.

- **Tipo de evidencia:** Persistencia.
- **Impacto:** Favorece B.
- **Objetivo de producto:** No cambia el objetivo (es infraestructura) — esto es sobre dónde vive el estado, no sobre la calidad del guion resultante.

### Observación 2 — Knowledge Mediation nunca necesitó `sessionRef` en ningún momento de este tramo

A diferencia de Hipótesis A (donde el aggregate cargaba `SessionRef` y `EditorialCaseId` juntos), este test correlacionó todo exclusivamente por `EditorialCaseId` — `sessionRef` se generó en el Intake pero Knowledge Mediation ni lo leyó ni lo necesitó.

- **Tipo de evidencia:** Integración.
- **Impacto:** Debilita A (levemente — sugiere que cargar `sessionRef` en el aggregate compartido es peso que esta porción del flujo no necesita) y Favorece B (menos acoplamiento alcanzó igual). Ambigua sobre si esto se sostiene en otras partes del flujo (por ejemplo, el propio Intake sí necesita `sessionRef` antes de que exista `EditorialCase.Id` — ver paso 2 del escenario) — no se generaliza todavía.
- **Objetivo de producto:** No cambia el objetivo (es infraestructura).

### Observación 3 — Resultado de Framework idéntico entre Hipótesis A y B (mismo trace, mismo Lifecycle final)

Ambas etapas terminaron en `Lifecycle.Retrying` con `ActiveHumanGate.Kind == Contribution`, con el mismo trace exacto (`PlanningResolved → RecoveryDecided → KnowledgeRequestResolved → RecoveryDecided → HumanGateOpened → HumanGateResolved → KnowledgeAssembled → ThinkingSessionCompleted → GenerationCompleted → QualityReviewCompleted → RecoveryDecided`). Ninguna hipótesis produjo un resultado editorial distinto — porque ninguna de las dos toca el contenido, solo la coordinación.

- **Tipo de evidencia:** Integración.
- **Impacto:** Neutral (sin diferencia observable en el resultado de Framework entre A y B, con este caso de prueba).
- **Objetivo de producto:** Todavía es imposible saberlo. Este es el punto central de la recalibración: nada de lo observado en las Etapas 2 y 3 dice todavía algo sobre si el guion final es mejor, si el trabajo manual del operador se redujo, o si la confianza en el resultado aumentó — ambas hipótesis, hasta acá, son exclusivamente plomería de coordinación. Ese es exactamente el riesgo que el stakeholder pidió vigilar: no terminar con una arquitectura elegante sin haber demostrado que mejora el flujo editorial completo.

### Estado de las hipótesis A/B/C hasta este punto

Ambas A y B sobreviven el mismo experimento de interrupción sin fricción encontrada todavía. B lo logra con menos acoplamiento (sin `sessionRef`) en esta porción específica del flujo — un dato a favor de B, no una conclusión. Ninguna evidencia hasta ahora distingue a A o B por su efecto en la calidad del guion, el esfuerzo manual o la confianza del operador — sigue siendo, en su totalidad, evidencia de infraestructura. Hipótesis C sigue sin implementarse.

Sin conclusiones arquitectónicas ni de producto — ninguna hipótesis se promueve ni se descarta.
