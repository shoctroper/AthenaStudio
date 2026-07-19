# RFC-0002: ¿Hace falta un aggregate propio para Editorial Orchestration?

- Estado: **Proposed — hipótesis a testear, no modelo adoptado**
- Fecha: 2026-07-17 · Revisado: 2026-07-17 (nota del stakeholder, ver sección "Disciplina heredada de Athena v1" abajo)
- Origen: observación #3 del Architecture Review Board sobre el discovery de Athena Studio. El ARB pidió evaluar si este concepto requiere un RFC de dominio antes del primer Spike técnico — este documento es esa evaluación.

## Disciplina heredada de Athena v1

Athena Framework demostró, en su propio ciclo de vida, que congelar el dominio con razonamiento de escritorio y sin evidencia operativa es exactamente el error a evitar — por eso su Roadmap pasa de "un ADR por decisión" a "Spikes técnicos por encima de ADR" en cuanto el dominio central queda razonablemente cerrado (`ARCHITECTURE_BASELINE.md`, sección "Cambio de ciclo de trabajo"). Este RFC adopta la misma disciplina desde el principio, no después: **nada de lo que sigue está adoptado.** Es el conjunto de hipótesis que el Spike de Fase 1 debe poner a prueba, y el propio nombre de este RFC (`0002-editorial-session-aggregate.md`) es más una etiqueta de archivo que un compromiso — el resultado del Spike puede perfectamente ser "no hace falta ningún aggregate propio".

## Problema real (reformulado, sin asumir la solución)

`docs/architecture/ARCHITECTURE.md` v0.1 modelaba el estado operativo del caso en Studio como `OperationalCase`: un espejo liviano y explícitamente no-autoritativo del `Lifecycle` de Framework. El ARB señaló que ese espejo no responde quién es dueño de una sesión editorial completa. La pregunta correcta, sin embargo, no es "¿cómo se llama el aggregate?" — es:

**¿Necesita Studio un aggregate root que abarque Intake → Framework → AKE → Archive, o la coordinación entre esos cuatro momentos puede sostenerse entre bounded contexts independientes (Editorial Orchestration, Knowledge Mediation, Archival Handoff) que se comunican por eventos, sin un objeto de dominio compartido que los una?**

Ambas respuestas son arquitectónicamente legítimas. Este RFC no elige entre ellas todavía.

## Evidencia (observación, no conclusión)

Entre `KnowledgeGapDetected` y `KnowledgeReviewDecided` (PRD, Event Storming) existe una sub-secuencia — AKE genera varios `CandidateFacts`, el operador revisa cada uno — que hoy no tiene dueño explícito en ningún documento. Eso es un hueco real. Lo que **no** está demostrado todavía es que ese hueco *requiera* un aggregate unificador para cerrarse. Podría cerrarse igual de bien, por ejemplo, tratando toda la mediación como parte de la resolución del `HumanGate(Contribution)` que Framework ya expone — sin inventar ningún estado nuevo del lado de Studio. El Spike es lo único que puede distinguir cuál de las dos es cierta.

## Non-Goals

Este RFC existe para acotar, no para decidir. Explícitamente, este documento **no decide**:

- Si `EditorialSession` existirá finalmente como concepto de dominio.
- Cuál será el Aggregate Root definitivo, si es que corresponde tener uno.
- Si existirá un único Aggregate Root o si la coordinación queda repartida entre varios bounded contexts independientes.
- Nombres de estados internos o del ciclo de vida (ningún nombre propuesto en la sección de hipótesis, incluido cualquier estado descartado como `AwaitingKnowledgeMediation`, está comprometido).
- APIs públicas de ningún adaptador (`FrameworkAdapter`, `AKEAdapter`, `AthenaLabArchiver`).
- Persistencia — ni el esquema concreto (backlog S5) ni si hace falta persistencia dedicada en absoluto.
- La estructura definitiva de entidades, sus campos o sus relaciones.
- Ninguna decisión ya cerrada en ADR-0001 o ADR-0002 — este RFC no las reabre.

El único objetivo de este RFC es **definir qué evidencia debe producir Spike-001 para comparar objetivamente las hipótesis candidatas (A, B, C) y permitir decidir después, con esa evidencia y no antes, si corresponde promover alguna a ADR.** Cualquier lectura de este documento que se use para justificar una decisión de diseño durante el Spike está mal aplicada — el Spike responde, este RFC solo pregunta.

## Hipótesis candidatas a testear en el Spike

Tres formas de resolver la coordinación, presentadas sin ganador preliminar:

**Hipótesis A — Aggregate root unificador.** Un `EditorialSession` (o nombre equivalente) que abarca todo el ciclo, con `HumanGateInboxItem` / `KnowledgeReviewItem` / `ArchivalRecord` como entidades hijas dentro de un único aggregate.

**Hipótesis B — Bounded contexts independientes sin aggregate compartido.** Editorial Orchestration, Knowledge Mediation y Archival Handoff coordinan exclusivamente vía eventos de dominio (los ya listados en PRD, sección 5), cada uno con sus propios objetos de dominio, sin ningún tipo que "represente la sesión completa". La identidad que los une es, en el peor caso, solo un Id compartido — no un aggregate.

**Hipótesis C — Aggregate mínimo de identidad, sin estado enriquecido.** Un objeto liviano que solo correlaciona `editorialCaseId` con el resto de artefactos por Id y timestamps, sin modelar subestados propios (ni `AwaitingKnowledgeMediation` ni equivalentes) — la coordinación fina queda en los bounded contexts, el aggregate solo da trazabilidad de que "esto es un mismo caso end-to-end".

Estas tres son puntos de partida para el Spike, no una lista exhaustiva — el Spike puede revelar una cuarta que ninguna de las tres anticipa.

## Preguntas que el Spike debe responder (no que este RFC responde)

- ¿La coordinación entre Intake, Framework, AKE y Archive genera fricción real si se implementa sin un aggregate compartido (Hipótesis B), o resulta perfectamente manejable?
- ¿Existe información que de verdad no pueda reconstruirse consultando a Framework/AKE/AthenaLab bajo demanda — y por lo tanto exige algún tipo de estado propio persistente — o toda la "sesión" puede derivarse on-demand?
- ¿Los `HumanGate` que Framework ya expone (`Clarification`/`Contribution`/`Escalation`/`Approval`) alcanzan para representar la espera durante la mediación de conocimiento, o aparece una necesidad demostrable de un estado adicional propio de Studio?
- Si aparece esa necesidad: ¿se resuelve mejor como un campo de estado dentro de un aggregate (Hipótesis A), o como un simple evento de dominio adicional entre contextos independientes (variante de Hipótesis B)?

## Riesgos

Sobre-diseñar antes de tener evidencia repetiría exactamente el error que este RFC existe para evitar — mitigado por el criterio de promoción de abajo, que es explícito y verificable, no una intención declarada. Riesgo inverso: subestimar la coordinación necesaria y descubrir a mitad del Spike que Hipótesis B genera fricción real — aceptable, es información que el Spike existe para producir, no un fracaso del RFC.

## Impacto

Mientras este RFC siga en estado Proposed, `docs/architecture/ARCHITECTURE.md` y `docs/prd/PRD.md` deben referenciar `EditorialSession` (y cualquier estado como `AwaitingKnowledgeMediation`) explícitamente como hipótesis en evaluación, nunca como modelo adoptado. Ningún adaptador externo (`FrameworkAdapter`, `AKEAdapter`, `AthenaLabArchiver`) se implementa contra un data model comprometido hasta que el Spike concluya.

## Criterio de promoción a ADR

Este RFC se promueve a ADR **exclusivamente** cuando el Spike de Fase 1 (código real, in-memory, ejercitando el flujo Intake → Framework → AKE → Archive sin adaptadores externos) produzca evidencia empírica que muestre cuál hipótesis (A, B, C, o una no anticipada aquí) sostiene el flujo sin fricción. Razonamiento de escritorio — por sólido que parezca, incluyendo el de este mismo documento — no es criterio suficiente. Esta es la misma disciplina que ya demostró funcionar en Athena Framework v1.

## Estado y siguiente paso

**Proposed**, listo como guía de exploración para el Spike de Fase 1. Siguiente paso: ejecutar el Spike y volver a este RFC con evidencia, no con más análisis.
