# PRD — Athena Studio

- Versión: 0.1
- Fecha: 2026-07-17
- Estado del documento: **Provisional** — requisitos de producto y orquestación, sin decisiones de arquitectura ni tecnología (esas viven en `docs/architecture/ARCHITECTURE.md` y en `planning/rfc/`).

## Cómo leer este PRD

Describe **qué** debe hacer Studio y **qué debe dejar de hacer manualmente el operador**, no **cómo** se construye. Toda afirmación se etiqueta Verified / Provisional / Unknown, siguiendo la misma disciplina epistémica que Athena Knowledge Platform. Este PRD se apoya en investigación directa de los tres repositorios existentes (AthenaFramework, AthenaKnowledge, AthenaLab), no en supuestos — cada Unknown listado abajo es un Unknown real, confirmado leyendo esos repos, no una omisión de este documento.

---

## 1. Producto

Athena Studio es el entorno operativo desde el cual un creador ejecuta un caso editorial completo usando Athena Framework, Athena Knowledge Platform y AthenaLab, sin interactuar directamente con ninguno de los tres. Studio no genera contenido, no evalúa conocimiento y no decide qué se archiva — orquesta las llamadas, presenta las decisiones humanas pendientes, y registra lo que ya ocurrió.
**Estado: Verified** (mandato directo del stakeholder, ver [Charter](../../PROJECT_CHARTER.md)).

---

## 2. Actores

### Operador
Único usuario humano de Studio. Escribe la idea inicial, resuelve los Human Gates que Framework abre (Clarification, Contribution, Escalation, Approval), y decide sobre cada `CandidateFact` que AKE propone. Es, muy probablemente, la misma persona que hoy actúa como Reviewer de AKE y como quien archiva casos a mano en AthenaLab.
**Unknown, heredado de AKE PRD**: si en el futuro Reviewer (AKE) y Operador (Studio) se separan en roles distintos. Hasta que eso ocurra, Studio asume que son la misma persona y no impone separación de roles en la UI.

### Athena Framework (orquestado, no usuario)
Motor de ejecución del caso editorial. Studio lo invoca, nunca al revés. Framework no tiene noción de que Studio existe.
**Estado: Verified.**

### Athena Knowledge Platform / AKE (orquestado, no usuario)
Sistema de generación de `CandidateFacts`. Studio lo invoca únicamente cuando Framework reporta un `KnowledgeRequest` sin resolver (`KnowledgeRequestOutcome.NotAvailable`).
**Estado: Verified** para el disparador; **Unknown** el mecanismo de invocación, porque AKE no ha decidido cómo se le llama desde afuera (confirmado: es Non-Goal explícito de su RFC-002 vigente).

### AthenaLab (orquestado, no usuario)
Destino final de todo caso publicado o abortado. Studio le entrega el paquete de archivo; AthenaLab no expone ninguna API — hoy es una convención de archivos + git ejecutada a mano.
**Estado: Verified** el rol; **Unknown** el mecanismo de entrega automatizada, porque no existe ninguno hoy (ver [RFC-0001](../../planning/rfc/0001-integration-protocol.md) y [ADR-0002](../../planning/adr/0002-automated-archiving-vs-manual-discipline.md)).

---

## 3. Problema que resuelve

Hoy, ejecutar un caso editorial completo requiere que un humano opere tres sistemas desacoplados en secuencia, sosteniendo la coordinación entre ellos únicamente en su cabeza: invocar Framework como proceso .NET in-process, no tener ninguna forma de invocar AKE (no existe interfaz), y archivar el resultado a mano en AthenaLab copiando plantillas. Studio reemplaza esa coordinación manual por una experiencia operativa única, sin absorber ningún juicio editorial, de conocimiento o de archivo que hoy pertenece a los otros tres sistemas.
**Estado: Verified** (confirmado por investigación directa de los tres repos, no es una suposición).

---

## 4. Alcance funcional

### 4.1 Creación de caso (Case Intake)
El operador escribe una idea en lenguaje libre. Studio la transforma en un `EditorialRequest` válido para Framework (`Topic` obligatorio; `Audience`, `SuggestedBlueprintId`, `Angle`, `OutputMedium`, `Deadline` opcionales) y dispara `IEditorialCaseOrchestrator.RunAsync`.
**Estado: Verified** el contrato de `EditorialRequest` (confirmado leyendo AthenaFramework); **Provisional** la UX de intake (formulario guiado vs texto libre parseado).

### 4.2 Visualización de Planning
Studio muestra el resultado del paso de Planning (Blueprint elegido, Angle resuelto) sin exponer detalles internos de Framework que no son responsabilidad del operador decidir.
**Estado: Provisional.**

### 4.3 Manejo de Knowledge Gap
Cuando Framework emite `KnowledgeRequestOutcome.NotAvailable`, Studio debe: (a) detectar la señal, (b) invocar AKE con el `KnowledgeRequest` (`targetKnowledgeArea`, `scope`), (c) esperar `CandidateFacts`, (d) presentarlos al operador para revisión rápida.
**Estado: Verified** el disparador (`NotAvailable` → `HumanGate(Contribution)`, ADR-0007 de Framework); **Unknown** el contrato real de invocación a AKE — no existe todavía en ningún repo (bloqueante, ver RFC-0001).

### 4.4 Revisión de Candidate KnownFacts
El operador ve cada `CandidateFact` propuesto por AKE (Statement, Provenance, Confidence, estado epistémico) y emite una decisión. Studio traduce esa decisión a los valores que AKE espera (`ACCEPT`, `ACCEPT_WITH_MODIFICATION`, `REJECT`, `REQUEST_MORE_EVIDENCE`, `MERGE`, `SPLIT`, `MARK_CONFLICT`, `DEFER`) y, si corresponde, alimenta el resultado de vuelta al `HumanGate(Contribution)` de Framework como `KnownFact` con `Provenance.addedBy: knowledge-request-fulfillment`.
**Estado: Verified** el contrato de decisión (confirmado en AKE); **Unknown** el mecanismo de transporte entre AKE y Framework — ninguno de los dos repos lo define, es terreno que Studio debe proponer.

### 4.5 Draft, Review, Human Gate, Publish
Studio refleja el `EditorialCase.Lifecycle` (Progression / Recovery / Terminal), el `EditorialStatus` (conjunto no exhaustivo: `Incomplete`, `Contested`, `NonConformant`) y el `HumanGate` activo (`kind: Clarification | Contribution | Escalation | Approval`) exactamente como Framework los produce — sin resumir ni ocultar el conjunto de condiciones. El Approval Gate nunca se omite ni se pre-resuelve; Studio solo lo hace visible y rápido de resolver.
**Estado: Verified** (modelo confirmado en ADR-0006 de Framework, es un invariante, no una opción de producto).

### 4.6 Archivado automático en AthenaLab
Al llegar a `Lifecycle.Published` (o `Aborted`), Studio empaqueta los mismos nueve artefactos que un operador arma hoy a mano (`request.json`, `knowledge-bundle.json`, `knowledge-requests.json`, `execution-trace.json`, `draft.json`, `review-verdict.json`, `published.json`, `published-output.md`, `feedback.md` como excepción append-only) y los entrega a AthenaLab preservando la disciplina existente: un caso = un commit atómico, nunca sobreescritura silenciosa.
**Estado: Provisional** — el *qué* se archiva es Verified (son los artefactos ya definidos por Framework/AthenaLab); el *cómo* se automatiza sin romper la disciplina git de AthenaLab es la pregunta central de [ADR-0002](../../planning/adr/0002-automated-archiving-vs-manual-discipline.md).

---

## 5. Event Storming (mínimo)

| Evento | Disparador | Payload (forma) | Efectos downstream |
|---|---|---|---|
| `CaseIntakeSubmitted` | Operador envía una idea | `{ rawIdea, suggestedAudience?, deadline? }` | Crea `EditorialRequest`, invoca Framework |
| `EditorialRequestCreated` | Studio valida el intake | `EditorialRequest` (Topic, Audience?, Blueprint?, Angle?, Medium?, Deadline?) | Dispara `RunAsync` |
| `PlanningCompleted` | Framework resuelve Planning | `EditorialPlan` (Blueprint, Angle) | Studio actualiza vista de caso |
| `KnowledgeGapDetected` | Framework emite `NotAvailable` | `KnowledgeRequest { targetKnowledgeArea, scope, attemptsSoFar }` | Studio invoca AKE |
| `CandidateFactsProposed` | AKE termina generación | `CandidateFact[]` con Provenance/Confidence | Studio abre cola de revisión al operador |
| `KnowledgeReviewDecided` | Operador decide sobre un candidato | `ReviewDecision` (uno de 8 valores) | Si `ACCEPT*`, Studio construye `KnownFact` y resuelve el `HumanGate(Contribution)` de Framework |
| `HumanGateOpened` | Framework abre cualquier gate | `{ kind, reason, openedAt }` | Studio notifica al operador, bloquea avance del caso |
| `HumanGateResolved` | Operador resuelve un gate | `{ kind, resolution, resolvedBy, resolvedAt }` | Framework reanuda el pipeline |
| `CasePublished` / `CaseAborted` | Framework llega a estado Terminal | `Lifecycle` final + `Reason?` | Studio dispara empaquetado y entrega a AthenaLab |
| `CaseArchived` | AthenaLab confirma la escritura | `{ caseFolder, commitRef }` | Studio marca el caso como cerrado en su propio registro operativo |

**Estado: Provisional** — los eventos que involucran a Framework y AthenaLab reflejan tipos/transiciones ya confirmadas en esos repos; los que involucran a AKE (`KnowledgeGapDetected` → `CandidateFactsProposed` → `KnowledgeReviewDecided`) son la propuesta de Studio sobre un contrato que AKE todavía no definió.

---

## 6. Bounded Contexts

**Corrección tras revisión del ARB (2026-07-17):** el dominio central de Studio no es "integración con Framework" — es **Editorial Orchestration**. Framework, AKE y AthenaLab son tres participantes externos de ese dominio, no su centro. La versión anterior de esta sección nombraba el contexto propio de Studio como "Case Orchestration"; se renombra para dejar explícito cuál es el core domain y evitar que el Roadmap o la Architecture se organicen alrededor de un solo participante.

- **Editorial Orchestration** (core domain, propio de Studio): dueño de coordinar el ciclo completo de una sesión editorial desde la perspectiva del operador. Cómo se materializa esa coordinación — un aggregate propio, o bounded contexts independientes sin objeto compartido — es todavía una hipótesis abierta, no una decisión (ver [RFC-0002](../../planning/rfc/0002-editorial-session-aggregate.md), Proposed, pendiente de evidencia del Spike de Fase 1). En ningún caso duplica el `EditorialCase` de Framework — lo referencia por Id.
- **Knowledge Mediation** (subdominio de soporte, dentro de Editorial Orchestration): dueño de la cola de revisión de `CandidateFacts` y de la traducción entre el vocabulario de AKE y el de Framework. No decide Confidence ni Trust Tier — solo transporta la decisión humana.
- **Archival Handoff** (subdominio de soporte, dentro de Editorial Orchestration): dueño del empaquetado de artefactos hacia AthenaLab y de garantizar que la disciplina de commit atómico se respete.
- **Editorial Reasoning** (Framework, subdominio genérico externo): fuera de los límites de Studio; Studio lo consume, nunca lo modela.
- **Knowledge Curation** (AKE, subdominio genérico externo): fuera de los límites de Studio; Studio nunca genera ni evalúa un `CandidateFact` por su cuenta.
- **Evidence Archive** (AthenaLab, subdominio genérico externo): fuera de los límites de Studio; Studio nunca decide qué constituye evidencia archivable, solo entrega lo que Framework y AKE ya produjeron.

---

## 7. Requisitos no funcionales

- **Human in the Loop obligatorio**: ningún camino de Studio puede resolver un Human Gate, aceptar un `CandidateFact`, o archivar un caso sin una decisión humana explícita. **Verified.**
- **Trazabilidad completa**: toda acción que Studio ejecuta en nombre del operador (invocación a AKE, entrega a AthenaLab) debe quedar registrada en el propio registro operativo de Studio, independiente de los traces internos de cada sistema. **Verified.**
- **Nunca ocultar incertidumbre**: Editorial Status y Confidence se muestran tal como se producen, nunca resumidos a un solo indicador binario. **Verified.**
- **Never Fail Silently**: si Studio no puede invocar Framework, AKE o AthenaLab, el operador debe verlo explícitamente, nunca un caso que se queda "colgado" sin explicación. **Verified.**
- **Studio no persiste conocimiento ni contenido editorial propio**: Studio puede cachear vistas operativas, pero la fuente de verdad de cada dominio permanece en su sistema de origen. **Provisional** — razonable dado el Core Principle del Charter, pero no validado contra un Spike todavía.

---

## 8. Fuera de alcance

Studio nunca genera contenido editorial, nunca evalúa o genera un `CandidateFact`, nunca asigna Trust Tier o Confidence, nunca decide qué es evidencia archivable, y nunca resuelve un Human Gate de forma automática o por defecto. Cualquier feature que requiera uno de estos comportamientos no es una feature de Studio — es una feature de Framework o de AKE mal ubicada.

---

## 9. Preguntas abiertas (Unknowns explícitos de este PRD)

1. **¿Cómo se invoca Framework desde Studio: librería embebida o servicio?** Framework no ha decidido esto (`docs/api/README.md` de AthenaFramework: "vacío, no hay contrato de API todavía"). Bloquea la arquitectura de despliegue de Studio. Ver [ADR-0001](../../planning/adr/0001-framework-integration-mode.md).
2. **¿Cuál es el contrato real de invocación a AKE?** No existe en ningún repo — es Non-Goal explícito de RFC-002 de AKE. Studio debe proponerlo (ver RFC-0001) sabiendo que puede requerir renegociación cuando AKE cierre su propio RFC de arquitectura.
3. **¿Cómo se automatiza el archivado en AthenaLab sin romper su disciplina git manual?** Ver ADR-0002.
4. **¿Reviewer de AKE y Operador de Studio son la misma persona, siempre?** Heredado sin resolver del PRD de AKE. Hasta que se resuelva, Studio no separa roles.
5. **¿Qué pasa si el operador cierra Studio con un Human Gate abierto?** Unknown — depende de si Framework tolera pausas indefinidas en `AwaitingHuman`. No confirmado contra el código real de Framework.
6. **¿Studio necesita persistencia propia, o puede ser completamente stateless y reconstruir todo desde Framework/AKE/AthenaLab en cada apertura?** Afecta directamente el data model de Architecture. Sin resolver.

---

## 10. Criterios de aceptación del MVP

**Provisional.** Un MVP aceptable cubre un caso end-to-end donde: el operador crea un caso, Framework lo procesa hasta un Human Gate de Approval (sin necesidad de Knowledge Gap todavía — AKE puede quedar fuera del primer MVP dado que su contrato de integración no existe), el operador aprueba o rechaza desde Studio, y el caso se archiva en AthenaLab preservando la convención de commit atómico existente. Integración con AKE queda deliberadamente fuera del primer MVP — depende de una pregunta abierta que Studio no controla unilateralmente (ver Roadmap).

---

## 11. Supuestos y dependencias

- Se asume que Athena Framework permanece congelado en v1 (dominio) durante el desarrollo de Studio — **Verified**, declarado explícitamente en el propio repo de Framework.
- Se asume que AthenaLab mantiene su convención de nueve artefactos por caso sin cambios estructurales durante el desarrollo de Studio — **Provisional**, razonable pero no confirmado con el stakeholder.
- Se asume que la primera versión de Studio puede operar sin AKE (fallback: el operador aporta conocimiento manualmente, como hace hoy) — **Verified**, es la única forma de no bloquear Studio contra un RFC de AKE que todavía no existe.

---

## 12. Métricas de éxito

**Unknown.** No se define una métrica aquí — ver Charter, sección "Success Criteria", que es cualitativa por diseño en esta fase.

---

## 13. Matriz de riesgo

| ID | Área | Riesgo | Probabilidad | Impacto | Mitigación |
|---|---|---|---|---|---|
| R1 | Integración | Framework decide "servicio" después de que Studio ya embebió la librería in-process | Media | Alto | ADR-0001 marca la decisión como explícitamente revisable; Studio aísla el acceso a Framework detrás de un puerto propio para no propagar el acoplamiento |
| R2 | Integración | AKE cierra su RFC de arquitectura con un contrato distinto al propuesto en RFC-0001 | Alta | Medio | RFC-0001 se declara explícitamente Provisional y sujeto a renegociación; Studio no compromete su modelo de datos interno al contrato hipotético de AKE |
| R3 | Dato / Trazabilidad | Automatizar el archivado en AthenaLab rompe la disciplina de "un commit atómico por caso" | Media | Alto | ADR-0002 preserva explícitamente la disciplina existente; cualquier automatización se valida contra un caso real archivado a mano antes de reemplazar el proceso manual |
| R4 | Regulatorio / Filosófico | Presión de UX para "simplificar" el Approval Gate termina ocultando Editorial Status o Confidence | Baja | Alto | Invariante del Charter, no negociable por producto; cualquier diseño de UI que lo viole se rechaza en revisión, no se debate como trade-off |
| R5 | Técnico | Studio necesita persistencia propia pero esto no está confirmado (pregunta abierta #6) | Media | Medio | El primer Spike de Architecture debe resolver esto antes de comprometer un stack de persistencia |

---

## 14. Estimación

**T-shirt sizing, rango optimista/pesimista** (no se compromete fecha — decisión del stakeholder, no de este documento):

| Hito | Tamaño | Rango |
|---|---|---|
| Discovery completo (Charter, PRD, Architecture, RFC, ADR, Roadmap, Backlog) | S | Ya en curso — esta sesión |
| MVP-0: Studio ↔ Framework únicamente (sin AKE), archivado manual asistido | L | Optimista: semanas. Pesimista: bloqueado por ADR-0001 si Framework reabre su decisión de librería/servicio |
| MVP-1: Human Gate UX completo (4 tipos) | M | Depende de MVP-0 cerrado |
| MVP-2: Integración con AKE | XL | Bloqueado externamente — depende de que AKE cierre su propio RFC de arquitectura, fuera del control de Studio |
| MVP-3: Archivado 100% automático en AthenaLab | M | Depende de validar ADR-0002 contra casos reales |

Estimación **Provisional** — ningún tamaño aquí es un compromiso, es un orden de magnitud relativo entre hitos.
