# Spike-001: Editorial Orchestration Aggregate

- Estado: **Aprobado — diseño experimental y escenario cerrados (2026-07-17). Implementación en curso.**
- Fecha de diseño: 2026-07-17
- Valida hipótesis abiertas por: [RFC-0002](../../rfc/0002-editorial-session-aggregate.md)
- Escenario de prueba: [`scenario.md`](scenario.md)

Este documento es el paquete de trabajo del Spike. Se completa (nunca se reemplaza) a medida que el Spike avanza, siguiendo la misma convención que AthenaFramework usa en `planning/spikes/*/README.md`. La bitácora de evidencia por etapa vive en [`log.md`](log.md).

---

## 1. Objetivo del Spike

Determinar, con código real y desechable — no con más análisis de escritorio — qué fricciones aparecen al construir Editorial Orchestration (core domain de Studio) sobre AthenaFramework exactamente como existe hoy, y si esas fricciones exigen un Aggregate Root propio, o si bounded contexts independientes coordinados solo por eventos alcanzan sin él.

**El objetivo no es demostrar que alguna hipótesis (A, B o C) funciona.** Es descubrir, con evidencia, qué fricciones reales aparecen al construir sobre la arquitectura existente sin modificarla — ver regla **Framework First**, sección 9. Una hipótesis que "funciona" solo porque el Spike le permitió tocar o extender Framework no cuenta como evidencia válida.

Este Spike no busca producir un diseño terminado. Busca producir evidencia suficiente para que RFC-0002 pueda promoverse a ADR, mantenerse como RFC abierto, o descartarse — la decisión la toma el stakeholder después, con el informe de cierre en mano, nunca durante la ejecución.

## 2. Hipótesis que intenta validar o refutar

Las tres hipótesis ya definidas en RFC-0002, sin ganador preliminar:

- **Hipótesis A** — Aggregate root unificador que abarca todo el ciclo (Intake, mediación de conocimiento, Human Gates, archivado) como una sola unidad de consistencia.
- **Hipótesis B** — Bounded contexts independientes (Editorial Orchestration, Knowledge Mediation, Archival Handoff) que coordinan exclusivamente por eventos de dominio, sin ningún objeto que represente "la sesión completa".
- **Hipótesis C** — Aggregate mínimo de identidad: solo correlaciona Ids y timestamps entre los tres sistemas externos, sin estado enriquecido ni subestados propios.

El Spike puede, y debe, documentar honestamente si ninguna de las tres se sostiene y hace falta una cuarta — instrucción explícita del stakeholder, no un resultado a evitar.

## 3. Evidencia mínima que debe producir

- Código real ejecutando el escenario completo descrito en [`scenario.md`](scenario.md) (17 pasos, Intake → Framework (stub) → Knowledge Gap → AKE (stub) → interrupción deliberada → revisión humana → reanudación → Framework (stub) → Archive (stub)) al menos una vez, con al menos dos de las tres hipótesis implementadas sobre el mismo caso de prueba (para poder comparar, no solo narrar).
- El caso de prueba debe incluir obligatoriamente un ciclo de Knowledge Gap con al menos dos `CandidateFacts` (uno aceptado, uno rechazado) — es la sub-secuencia que originó la pregunta en primer lugar (RFC-0002, sección Evidencia).
- Un registro explícito de fricción por hipótesis: cuánto código de sincronización o traducción hizo falta, si algún contexto necesitó "adivinar" estado de otro, y si esa lógica quedó duplicada en más de un lugar.
- Un registro explícito de qué información no pudo derivarse consultando a Framework/AKE/AthenaLab bajo demanda y por lo tanto exigió estado propio persistente durante el experimento (aunque sea en memoria) — responde directamente la pregunta abierta #6 del PRD.
- Un veredicto explícito: ¿alcanzaron los `HumanGate` que Framework ya expone (`Clarification`/`Contribution`/`Escalation`/`Approval`) para representar la espera de mediación de conocimiento, o hizo falta algo más? Si hizo falta algo más, documentar exactamente qué, no un nombre genérico.

## 4. Falsification Strategy

Lección heredada explícitamente de Athena v1: el Spike no está diseñado para demostrar que A, B o C es correcta. Está diseñado para intentar romper cada una activamente. Ninguna hipótesis gana credibilidad por default ni por lo razonable que suene en RFC-0002 — la gana únicamente si sobrevive un intento serio de refutarla con el mismo caso de prueba. Si ninguna sobrevive, eso no es un fracaso del Spike: es exactamente el resultado que justifica abrir una cuarta hipótesis.

Durante la ejecución, quien implemente el Spike debe buscar activamente la evidencia listada abajo — no limitarse a construir cada hipótesis y observar pasivamente si "funciona".

### Hipótesis A — Aggregate root unificador

- **Observación más fuerte que la debilitaría:** que coordinar el flujo completo obligue al aggregate a conocer o duplicar detalle interno de Framework o AKE (por ejemplo, contenido de `Draft`/`Verdict`, o lógica de negocio de `CandidateFact`) más allá de una referencia por Id — señal de que el aggregate dejó de ser orquestación y empezó a modelar dominio ajeno, violando el Core Principle del Charter.
- **Evidencia que obligaría a descartarla de inmediato:** el aggregate termina cacheando contenido editorial o de conocimiento como fuente propia (no solo referencia), rompiendo el invariante ya declarado en Architecture de que Framework siempre gana en caso de discrepancia; o el aggregate necesita coordinación transaccional/lock entre procesos que Studio no controla (por ejemplo, si la generación asíncrona de `CandidateFacts` de AKE fuerza al aggregate a bloquear estado compartido entre invocaciones concurrentes).
- **Evidencia que solo reduciría la confianza sin descartarla:** boilerplate de mapeo mayor al esperado, o una transición de estado adicional no anticipada en el ciclo de vida — molesto, no descalificante.
- **Resultado ambiguo que exigiría más experimentación:** el caso de prueba (punto 3) es secuencial y de un solo caso a la vez — no alcanza para saber si el aggregate sostiene concurrencia real (varios casos o reintentos de AKE en simultáneo). Un resultado "funciona" bajo esas condiciones no confirma la hipótesis bajo carga realista.

### Hipótesis B — Bounded contexts independientes sin aggregate compartido

- **Observación más fuerte que la debilitaría:** que, sin ningún objeto compartido, dos contextos terminen con una visión inconsistente del mismo caso — por ejemplo, Knowledge Mediation todavía procesando una revisión mientras Archival Handoff ya considera el caso archivable.
- **Evidencia que obligaría a descartarla de inmediato:** una condición de carrera reproducible — el mismo caso se archiva dos veces, o un `KnowledgeReviewDecided` se procesa después de que el caso ya avanzó a archivado, sin que nada en el diseño lo haya impedido.
- **Evidencia que solo reduciría la confianza sin descartarla:** el código de coordinación entre contextos (manejo de eventos correlacionados por Id) resulta más elaborado de lo esperado pero permanece centralizado en un solo lugar (por ejemplo, un proceso/saga) — es una señal a vigilar, no una refutación por sí sola; documentar si ese proceso empieza a parecerse, en la práctica, a un aggregate no declarado.
- **Resultado ambiguo que exigiría más experimentación:** el caso de prueba corre en un solo hilo/secuencia — una condición de carrera real puede no manifestarse aunque exista la vulnerabilidad de diseño. "No se rompió" en esas condiciones no es evidencia suficiente de que Hipótesis B sea segura bajo eventos concurrentes o fuera de orden.

### Hipótesis C — Aggregate mínimo de identidad

- **Observación más fuerte que la debilitaría:** que responder incluso la pregunta operativa más básica del PRD (por ejemplo, "qué necesita atención del operador ahora") exija reconstruir estado que el objeto mínimo no guarda, forzándolo a crecer en la práctica — evidencia de que "mínimo" no se sostiene como tal.
- **Evidencia que obligaría a descartarla de inmediato:** el objeto de solo-identidad resulta insuficiente para esa misma pregunta sin una consulta síncrona completa a Framework/AKE en cada pantalla, de un costo claramente impráctico para una interacción que debería ser instantánea.
- **Evidencia que solo reduciría la confianza sin descartarla:** fricción de performance menor por consultar sistemas externos con más frecuencia de la ideal, sin llegar a ser impracticable — anotar como costo, no como descarte.
- **Resultado ambiguo que exigiría más experimentación:** el caso de prueba usa stubs con respuesta instantánea — no permite medir si la latencia real de Framework/AKE haría impracticable la consulta bajo demanda que Hipótesis C asume posible.

### Regla transversal: Framework First

Para las tres hipótesis, necesitar modificar AthenaFramework — nueva API, nuevo estado, un adaptador especial, o un contrato distinto al que existe hoy — para que la hipótesis funcione es, por sí sola, **evidencia de descarte inmediato**, sin importar qué tan prometedora se vea en el resto de sus criterios. Ver sección 9 para el detalle de esta regla.

### Regla general

Una hipótesis solo empieza a ganar credibilidad si, habiendo buscado activamente la evidencia de arriba, no aparece. Un resultado "ambiguo" en cualquiera de las tres no se cuenta como éxito ni como fracaso — se documenta como tal en el cierre y puede requerir un Spike-002 acotado a esa ambigüedad específica, en vez de forzar una conclusión con evidencia insuficiente.

## 5. Criterios objetivos de éxito y de fracaso

**Éxito de una hipótesis** (cualquiera de las tres): sostiene el caso de prueba completo (punto 3) *después* de haber buscado activamente su propia evidencia de refutación (sección 4) y no haberla encontrado — sin que aparezca lógica de sincronización duplicada en más de un lugar, sin que algún contexto necesite conocer el estado interno de otro por fuera de los eventos ya definidos en el PRD, y sin dejar sin responder ninguna de las cuatro preguntas de RFC-0002.

**Fracaso de una hipótesis**: se encuentra la evidencia de descarte inmediato definida para ella en la sección 4, aparece código de sincronización ad-hoc no previsto, la traducción entre AKE y Framework queda duplicada en más de un lugar, alguna pregunta de trazabilidad exigida por el Charter ("Máxima trazabilidad") queda sin respuesta posible, o hace falta inventar estado que ninguna de las tres hipótesis anticipó sin que quede claro a cuál pertenece.

**Regla de cierre**: si ninguna hipótesis sobrevive su propio intento de refutación, el Spike no fuerza ninguna. El resultado correcto en ese caso es documentar el hallazgo y proponer una cuarta hipótesis en el informe de cierre, no elegir "la menos mala" de las tres.

## 6. Artefactos que pueden modificarse durante el Spike, y cuáles quedan congelados

**Pueden modificarse:**
- El código del propio Spike, en `planning/spikes/0001-editorial-orchestration-aggregate/src/` (descartable por diseño).
- Este mismo `README.md`, únicamente en su sección de cierre (ver punto 7), una vez terminada la ejecución.

**Quedan congelados — no se tocan durante la ejecución del Spike:**
- `PROJECT_CHARTER.md`
- `docs/prd/PRD.md`
- `docs/architecture/ARCHITECTURE.md` (incluida la tabla de entidades hipotéticas de la sección 3 — no se ajusta hasta que el Spike cierre con veredicto)
- `planning/rfc/0001-integration-protocol.md`
- `planning/rfc/0002-editorial-session-aggregate.md` (se actualiza recién al cerrar, con el veredicto — nunca durante)
- `planning/adr/0001-framework-integration-mode.md` y `0002-automated-archiving-vs-manual-discipline.md`
- `planning/roadmap.md` y `planning/backlog.md`
- Cualquier archivo de AthenaFramework, AthenaKnowledge o AthenaLab — el Spike corre enteramente dentro de AthenaStudio, contra stubs propios, nunca contra esos repos.

## 7. Decisiones explícitamente prohibidas durante el Spike

- No se decide el esquema de persistencia definitivo de Studio (backlog S5) — el Spike puede persistir en memoria o en un archivo descartable, eso no compromete nada.
- No se implementa ningún adaptador real contra sistemas externos (`FrameworkAdapter`/`AKEAdapter`/`AthenaLabArchiver`) — Framework, AKE y AthenaLab se representan con stubs deliberadamente simples, igual que Framework hizo con sus propios Engines en Spike-001 de AthenaFramework.
- No se diseña ninguna UI ni interacción real del operador — las decisiones humanas del caso de prueba se resuelven programáticamente, como argumento de test.
- No se elige el stack definitivo de Studio (backlog S9) — el lenguaje/herramienta usado en el Spike es desechable y no compromete la Architecture.
- No se promueve RFC-0002 a ADR dentro del propio Spike. La promoción es una decisión posterior del stakeholder, tomada con el informe de cierre en mano — el Spike produce evidencia, no la decisión.
- No se cierra ninguna otra pregunta abierta de PRD o backlog que no sea la que este Spike ataca directamente (S13).

## 8. Qué debe existir al finalizar, para decidir sobre RFC-0002

- Este mismo `README.md`, completado con: qué se encontró por hipótesis, si confirma o refuta cada una, y una recomendación explícita — siguiendo el mismo formato que usa `planning/spikes/README.md` de AthenaFramework en cada entrada de su "Estado actual".
- El resultado explícito de la Falsification Strategy (sección 4) por hipótesis: si se buscó activamente su evidencia de refutación, si apareció o no, y si el resultado fue "sobrevivió", "descartada" o "ambiguo" — no alcanza con reportar que una hipótesis "funcionó".
- El registro de fricción comparado entre al menos dos hipótesis, ejecutado sobre el mismo caso de prueba (punto 3).
- Respuesta explícita a las cuatro preguntas de RFC-0002, sección "Preguntas que el Spike debe responder".
- Una recomendación inequívoca, una de las tres: **promover RFC-0002 a ADR** (indicando qué hipótesis y con qué evidencia), **mantenerlo como RFC abierto** (si la evidencia es insuficiente para decidir), o **descartarlo y abrir una cuarta hipótesis** (si ninguna de las tres se sostuvo).

## 9. Regla adicional: Framework First

Incorporada por el stakeholder el 2026-07-17, tras aprobar el escenario experimental, como condición final antes de implementar.

Spike-001 consume AthenaFramework **exactamente como existe hoy**. Concretamente:

- No se modifica ningún archivo de AthenaFramework, bajo ningún motivo, durante el Spike.
- No se agregan APIs, endpoints, ni puntos de extensión nuevos a Framework.
- No se introducen estados, campos o transiciones nuevas en `EditorialCase`, `Lifecycle`, `EditorialStatus`, `HumanGate`, `KnowledgeRequest` ni ningún otro tipo de dominio de Framework.
- No se crean adaptadores especiales que reinterpreten o "faciliten" el contrato real de Framework para que una hipótesis en particular funcione mejor.
- No se cambia ningún contrato existente (firma de `RunAsync`, forma de `EditorialRequest`, etc.) para favorecer a A, B o C.

Framework se referencia y se invoca tal cual — el mismo código que ya vive en `planning/spikes/*` de AthenaFramework (la versión más completa disponible al momento de este Spike). Si, durante la implementación, aparece la necesidad de modificar Framework para que alguna hipótesis funcione, **esa necesidad es en sí misma la evidencia del experimento** — se registra en la bitácora (`log.md`) exactamente qué se necesitó y por qué, y el Spike se detiene ahí para esa hipótesis, sin resolverlo. No se abre una rama modificada de Framework "solo para probar" — eso invalidaría el resultado, no lo confirmaría.

Esta regla no es una restricción técnica menor: redefine el propósito del Spike (ver sección 1). No se trata de demostrar que Studio puede construirse — se trata de descubrir, honestamente, qué le exige a Studio construirse sobre lo que Framework es hoy, sin más.

---

## Cierre del Spike (a completar tras la ejecución — no editar antes)

*(pendiente)*
