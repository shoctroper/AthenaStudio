# Escenario experimental — Spike-001

- Estado: **Diseño — pendiente de aprobación del stakeholder. No implementado.**
- Referencia: paquete de trabajo en `README.md`, sección 3 ("Evidencia mínima que debe producir").

Este documento describe el único flujo editorial que Spike-001 ejecuta contra las tres hipótesis de [RFC-0002](../../rfc/0002-editorial-session-aggregate.md). No es código — es el diseño del caso de prueba, a revisar antes de escribir una sola línea.

## Hallazgos antes de fijar el escenario (explícitos, no ocultos)

1. **Reordenamiento respecto al pedido original.** El Knowledge Gap no puede preceder a la existencia y entrega de un `EditorialRequest` — es Framework, no Studio, quien lo detecta, y solo puede hacerlo procesando un `EditorialRequest` ya entregado (ADR-0004/ADR-0007 de AthenaFramework). El escenario ubica la entrega a Framework en el paso 3, antes del Knowledge Gap, en vez de después. Todos los elementos pedidos siguen presentes.
2. **Interrupción deliberada, no accidental.** Entre la propuesta de `CandidateFacts` (paso 7) y su revisión humana (paso 9) se inserta explícitamente un cierre/reinicio de Studio (paso 8). Sin esto, todo el ciclo podría resolverse en una sola llamada síncrona in-process (ADR-0001), lo cual haría trivialmente "exitosas" a las hipótesis livianas sin que hayan demostrado nada — sesgo que el escenario no debe tener.

Ninguno de los dos ajustes elige entre A, B o C — ambos son necesarios para que el escenario sea técnicamente posible y neutral. Si alguno de estos dos hallazgos no es lo que tenías en mente, este es el momento de corregirlo antes de aprobar.

---

## Recorrido paso a paso

Convención por paso: **Actor** · **Artefacto antes → después** · **Bounded context responsable** · **Hipótesis bajo tensión** · **Evidencia por hipótesis**.

### Paso 0 — Idea cruda
- **Actor:** Operador.
- **Artefacto:** antes: nada formal, solo la idea en la cabeza del operador. Después: texto libre (`rawIdea`) sin ninguna estructura de dominio.
- **Bounded context:** ninguno todavía — ni siquiera Editorial Orchestration tiene un objeto que referenciar.
- **Hipótesis bajo tensión:** ninguna todavía.
- **Evidencia:** este paso es el control del experimento — confirma que efectivamente no existe `EditorialRequest` ni ningún identificador de sesión antes del Intake, tal como exige el escenario.

### Paso 1 — Intake: captura y correlación
- **Actor:** Operador (envía la idea) · Studio (la recibe).
- **Artefacto:** antes: `rawIdea`. Después: `rawIdea` + un identificador de correlación (`sessionRef`) que va a acompañar cada evento posterior — evento `CaseIntakeSubmitted` (PRD, Event Storming).
- **Bounded context:** Editorial Orchestration.
- **Hipótesis bajo tensión:** las tres por igual — **chequeo de neutralidad**: asignar un `sessionRef` no es privativo de ninguna hipótesis. Hipótesis A lo usará como clave primaria del aggregate; B lo usará como clave de correlación entre eventos de contextos independientes; C lo usará como el único campo de su objeto de identidad. Que las tres necesiten lo mismo aquí es la prueba de que este paso no favorece a ninguna.
- **Evidencia:** ninguna todavía distingue A/B/C — se registra solo para dejar constancia de que el chequeo de neutralidad se hizo explícitamente, no se asumió.

### Paso 2 — Construcción del EditorialRequest borrador
- **Actor:** Studio (traduce lenguaje libre a la forma que Framework espera).
- **Artefacto:** antes: `rawIdea` + `sessionRef`. Después: `EditorialRequest` válido (`Topic` obligatorio; `Audience`/`SuggestedBlueprintId`/`Angle`/`OutputMedium`/`Deadline` opcionales), todavía no entregado a Framework.
- **Bounded context:** Editorial Orchestration.
- **Hipótesis bajo tensión:** C, específicamente.
- **Evidencia:** si el `EditorialRequest` borrador necesita sobrevivir un reinicio antes de ser entregado (por ejemplo, el operador cierra Studio a mitad de completar el formulario), Hipótesis C tiene que decidir si ese borrador vive dentro de su objeto mínimo de identidad o en otro lado — si termina viviendo ahí, es la primera señal de que "mínimo" no se sostiene (ver Falsification Strategy de C en `README.md`). Para A, es simplemente un campo del aggregate. Para B, es estado local del propio contexto Editorial Orchestration antes de emitir ningún evento — no requiere nada compartido.

### Paso 3 — Entrega del EditorialRequest a Framework
- **Actor:** Studio (`FrameworkAdapter`, ADR-0001) → Framework (`IEditorialCaseOrchestrator.RunAsync`), exactamente como lo invocaría Athena v1.
- **Artefacto:** antes: `EditorialRequest` (lado Studio). Después: `EditorialCase` creado dentro de Framework (`Lifecycle = Received`), con su propio `EditorialCase.Id` — un identificador distinto de `sessionRef`.
- **Bounded context:** cruce de frontera — Editorial Orchestration (Studio) invoca Editorial Reasoning (Framework, externo).
- **Hipótesis bajo tensión:** las tres, sobre el mismo problema: reconciliar `sessionRef` (Studio) con `EditorialCase.Id` (Framework), dos identificadores minted independientemente.
- **Evidencia:** ¿qué pasa si `RunAsync` se invoca dos veces para el mismo `sessionRef` (por ejemplo, un reintento tras un timeout)? Si nada lo impide, se crean dos `EditorialCase` distintos para la misma idea — evidencia de descarte inmediato para Hipótesis B según su Falsification Strategy ("el mismo caso se procesa dos veces"). Para A, el aggregate es el lugar natural para exigir "un solo `EditorialCase.Id` por `sessionRef`". Para C, el objeto mínimo alcanza si basta con guardar el par de Ids — pero si además hace falta lógica de invariante (bloquear el reintento), ya no es "mínimo".

### Paso 4 — Framework: Planning
- **Actor:** Framework, exclusivamente.
- **Artefacto:** antes: `EditorialCase{Lifecycle=Received}`. Después: `EditorialCase{Lifecycle=Planned}`, con Blueprint y Angle resueltos.
- **Bounded context:** Editorial Reasoning (externo) — Studio no participa, solo observa el resultado cuando `RunAsync` retorna (llamada síncrona).
- **Hipótesis bajo tensión:** ninguna todavía — control del experimento.
- **Evidencia:** confirma que Studio efectivamente no modela ni interviene en Planning — si el diseño de cualquier hipótesis tienta a "adelantar" esta lógica del lado de Studio, es una violación del Core Principle, no una propiedad de la hipótesis.

### Paso 5 — Framework: Knowledge Gap detectado
- **Actor:** Framework, exclusivamente.
- **Artefacto:** antes: `EditorialCase{Lifecycle=Planned}`. Después: `EditorialCase{KnowledgeRequestOutcome=NotAvailable, HumanGate(Contribution) abierto, KnowledgeRequest{targetKnowledgeArea, scope, attemptsSoFar=1}}`.
- **Bounded context:** Editorial Reasoning (externo).
- **Hipótesis bajo tensión:** ninguna todavía — sigue siendo Framework actuando solo.
- **Evidencia:** ninguna distintiva — el gate y el `KnowledgeRequest` ya vienen serializados en el retorno de `RunAsync`, disponibles para cualquiera de las tres hipótesis por igual.

### Paso 6 — Studio detecta el gate y despacha a AKE
- **Actor:** Studio (Knowledge Mediation).
- **Artefacto:** antes: `HumanGate(Contribution)` + `KnowledgeRequest` (recién leídos del retorno de Framework). Después: `KnowledgeGapDetected` (evento PRD) traducido a una invocación a AKE (`KnowledgeGapSubmission`, RFC-0001).
- **Bounded context:** Knowledge Mediation.
- **Hipótesis bajo tensión:** A vs. B — ¿necesita Knowledge Mediation "avisarle" a algo compartido que hay un gate abierto para este caso, o alcanza con reaccionar localmente al valor de retorno de `RunAsync` (todo dentro de la misma llamada síncrona)?
- **Evidencia:** si este despacho puede resolverse enteramente dentro de la misma cadena de llamadas que el paso 3-5 (sin persistir nada todavía), es evidencia de que, **hasta este punto**, ningún aggregate (Hipótesis A) es necesario — la necesidad real solo aparecerá si algo interrumpe la secuencia antes del paso 9 (ver paso 8). Registrar esto explícitamente evita que el Spike concluya "A es necesaria" solo por haber persistido algo que en realidad no hacía falta persistir todavía.

### Paso 7 — AKE genera múltiples CandidateFacts
- **Actor:** AKE (externo, stub en este Spike).
- **Artefacto:** antes: `KnowledgeGapSubmission`. Después: `CandidateFact[]` (al menos 3, para tener margen real de aceptar más de uno y rechazar más de uno si aparece la necesidad) — cada uno con `statement`/`provenance`/`confidence`/`epistemicState`.
- **Bounded context:** Knowledge Curation (externo) — Studio no genera ni evalúa el contenido de ningún candidato.
- **Hipótesis bajo tensión:** ninguna todavía sobre el contenido — pero abre la pregunta de dónde vive la cola de candidatos pendientes de revisión.
- **Evidencia:** confirma que Studio recibe candidatos ya formados (nunca los construye) — si cualquier implementación de A/B/C tienta a que Studio "complete" o "evalúe" un candidato, es una violación del Core Principle, no una propiedad válida de ninguna hipótesis.

### Paso 8 — Interrupción deliberada (Studio se cierra o el proceso se reinicia)
- **Actor:** Operador (se aleja) — evento de infraestructura, no de dominio.
- **Artefacto:** antes: `CandidateFact[]` pendientes de revisión, en memoria. Después: el proceso de Studio termina y se reinicia (o simplemente pasa tiempo suficiente para que "en memoria" deje de ser una respuesta válida).
- **Bounded context:** ninguno de dominio — es la condición experimental que fuerza a las tres hipótesis a mostrar qué sobrevive y qué no.
- **Hipótesis bajo tensión:** las tres, directamente — es el paso diseñado para intentar romperlas (Falsification Strategy, `README.md` sección 4).
- **Evidencia:** para A, ¿el aggregate persistido recupera exactamente el mismo estado (candidatos pendientes, cuáles ya vistos)? Para B, ¿cada contexto independiente recupera su propio estado sin coordinarse con los demás, y el conjunto sigue siendo consistente? Para C, ¿el objeto mínimo de identidad alcanza para siquiera saber "hay candidatos esperando revisión en este caso", o hace falta algo más — y si hace falta, exactamente qué (RFC-0002, pregunta 3)?

### Paso 9 — Revisión humana: acepta uno, rechaza uno
- **Actor:** Operador.
- **Artefacto:** antes: `CandidateFact[]` recuperados tras el reinicio. Después: `ReviewDecision` por candidato — al menos un `ACCEPT`, al menos un `REJECT` (evento `KnowledgeReviewDecided`, PRD).
- **Bounded context:** Knowledge Mediation.
- **Hipótesis bajo tensión:** A vs. B — ¿la decisión de cada candidato se aplica sobre un aggregate compartido con el resto del caso, o el contexto Knowledge Mediation la resuelve de forma completamente local y solo emite un evento hacia afuera?
- **Evidencia:** si aplicar la decisión sobre el candidato rechazado tiene algún efecto colateral sobre el estado del resto del caso (por ejemplo, sobre el `HumanGate` de Framework) sin pasar por un evento explícito, es evidencia de acoplamiento oculto — exactamente el tipo de hallazgo que la Falsification Strategy de B busca activamente.

### Paso 10 — Traducción a KnownFact y descarte del rechazado
- **Actor:** Studio (Knowledge Mediation).
- **Artefacto:** antes: `ReviewDecision` por candidato. Después: `KnownFact` (con `Provenance.addedBy: knowledge-request-fulfillment`) solo para el/los aceptado(s); el rechazado no genera ningún artefacto de dominio adicional, solo queda registrado en el log de auditoría.
- **Bounded context:** Knowledge Mediation.
- **Hipótesis bajo tensión:** ninguna nueva — reafirma la traducción ya descrita en RFC-0001.
- **Evidencia:** confirma que el rechazo de un candidato no requiere ningún mecanismo especial más allá de "no producir un `KnownFact`" — si alguna hipótesis necesita modelar el rechazo con más estructura que eso, es una señal de sobre-diseño a documentar.

### Paso 11 — Resolución del gate y reanudación
- **Actor:** Studio → Framework (`ResumeAfterKnowledgeContributionAsync`, confirmado en Spike-010 de AthenaFramework).
- **Artefacto:** antes: `EditorialCase{HumanGate(Contribution) abierto}` + `KnownFact` nuevo. Después: `EditorialCase{HumanGate resuelto, KnowledgeBundle enriquecido, Lifecycle continúa}`.
- **Bounded context:** cruce de frontera — Knowledge Mediation entrega a Editorial Reasoning (Framework).
- **Hipótesis bajo tensión:** A vs. B — ¿quién sabe que ya es momento de reanudar? Requiere que algo en Studio sepa "este `HumanGate` específico, de este `EditorialCase` específico, ya tiene su contribución lista".
- **Evidencia:** esta es la prueba más directa de si hace falta un aggregate: si reanudar exige consultar/actualizar más de un tipo de estado a la vez (el resultado de la revisión Y la referencia al `EditorialCase.Id` de Framework Y el `sessionRef` original) de forma atómica, es evidencia a favor de que algo los una — pero si un simple handler de eventos correlacionados por `sessionRef` alcanza sin condición de carrera, es evidencia en contra de necesitar un aggregate. Registrar el resultado real, no el esperado.

### Paso 12 — Framework continúa el pipeline
- **Actor:** Framework, exclusivamente.
- **Artefacto:** antes: `EditorialCase` reanudado. Después: `EditorialCase{Lifecycle=Reasoned→Contextualized→Prompted→Generated→Reviewed}`.
- **Bounded context:** Editorial Reasoning (externo).
- **Hipótesis bajo tensión:** ninguna — control del experimento, igual que el paso 4.
- **Evidencia:** ninguna distintiva.

### Paso 13 — Human Gate de Approval
- **Actor:** Framework (abre el gate) → Studio (lo expone al operador).
- **Artefacto:** antes: `EditorialCase{Lifecycle=Reviewed}`. Después: `HumanGate(Approval)` abierto, con `EditorialStatus` (posible `Incomplete`/`Contested`/`NonConformant`) expuesto sin resumir.
- **Bounded context:** Editorial Orchestration (expone) — el contenido pertenece a Editorial Reasoning.
- **Hipótesis bajo tensión:** las tres — ¿cómo sabe Studio qué mostrarle al operador "ahora" sin volver a consultar todo el estado desde cero?
- **Evidencia:** si responder "qué necesita mi atención ahora" es instantáneo y correcto con cada hipótesis, ninguna se debilita aquí. Si alguna requiere una consulta cara o repetida a Framework para reconstruir esto, es la evidencia de descarte inmediato que la Falsification Strategy de C anticipó explícitamente.

### Paso 14 — Aprobación y publicación
- **Actor:** Operador → Studio → Framework (`ApproveAsync`).
- **Artefacto:** antes: `HumanGate(Approval)` abierto. Después: `EditorialCase{Lifecycle=Published}`.
- **Bounded context:** cruce de frontera, Editorial Orchestration → Editorial Reasoning.
- **Hipótesis bajo tensión:** ninguna nueva — mismo patrón que el paso 11.
- **Evidencia:** confirma o refuerza lo ya observado en el paso 11 con un segundo caso real de "reanudar/resolver un gate", dando dos puntos de datos en vez de uno.

### Paso 15 — Empaquetado y entrega a AthenaLab
- **Actor:** Studio (Archival Handoff).
- **Artefacto:** antes: `EditorialCase{Lifecycle=Published}` + `KnownFact`s + `CandidateFact`s decididos + registro de aprobación. Después: los nueve artefactos de AthenaLab (`request.json`, `knowledge-bundle.json`, `knowledge-requests.json`, `execution-trace.json`, `draft.json`, `review-verdict.json`, `published.json`, `published-output.md`, `feedback.md` sin tocar) + un commit atómico (ADR-0002 de Studio).
- **Bounded context:** Archival Handoff.
- **Hipótesis bajo tensión:** A vs. B — para armar el paquete completo, ¿hace falta reunir información de Editorial Orchestration, Knowledge Mediation y Framework a la vez? Si sí, ¿de dónde sale esa reunión — de un aggregate que ya la tenía consolidada, o de consultar cada contexto por separado en el momento del archivado?
- **Evidencia:** si reunir los nueve artefactos exige "ir a buscar" datos a tres lugares distintos sin ningún error de omisión, es evidencia razonable a favor de B/C. Si aparece algún dato que "se perdió" porque ningún contexto se hizo cargo de retenerlo hasta este momento (por ejemplo, cuál candidato fue rechazado y por qué, si no se registró en ningún lado persistente), es evidencia de descarte para B — exactamente el tipo de vacío que la Falsification Strategy de B busca activamente.

### Paso 16 — Confirmación de archivado
- **Actor:** AthenaLab (confirma la escritura, aunque sea vía un stub en este Spike).
- **Artefacto:** antes: paquete entregado. Después: `CaseArchived` (evento PRD), caso cerrado del lado de Studio.
- **Bounded context:** Archival Handoff.
- **Hipótesis bajo tensión:** ninguna nueva.
- **Evidencia:** cierre del caso de prueba — punto natural para verificar, retroactivamente, si en algún momento del recorrido alguna hipótesis tuvo que "inventar" estado no anticipado (ver Falsification Strategy, regla general).

---

## Chequeo de neutralidad (resumen)

El escenario no elige entre A, B o C en ningún paso — cada punto de tensión (pasos 3, 6, 9, 11, 13, 15) está formulado como una pregunta abierta con evidencia posible en cualquier dirección, no como un paso que solo una hipótesis puede resolver. Los dos hallazgos de la sección inicial (reordenamiento y interrupción deliberada) fueron necesarios para que el escenario fuera técnicamente posible y no estuviera sesgado hacia las hipótesis livianas por pura sincronía — ninguno de los dos favorece a A, B o C por sí mismo.

Pendiente de tu aprobación antes de escribir código.
