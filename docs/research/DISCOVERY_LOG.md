# Discovery Log

- **Archivo permanente.** Ninguna investigación puede desaparecer de aquí. Si una línea queda suspendida, el motivo queda registrado.
- **Regla de expansión:** solo se investiga lo que puede modificar arquitectura, producto o metodología. Lo demás se archiva.
- **Estados:** `Confirmada` · `Parcialmente confirmada` · `Refutada` · `Sin evidencia` · `Archivada` · `Suspendida`

## Research Graph — este documento

| Relación | Documentos |
|---|---|
| **Depende de** | Todo el corpus |
| **Amplía** | `EVIDENCE_INDEX.md`, `HYPOTHESIS_STATUS.md` |
| **Contradice** | `ATHENA_ECOSYSTEM_ROADMAP.md` §1-2, `FUTURE_DECISION_MAP.md` D-08 |
| **Reemplaza** | Nada |
| **Bloquea** | La ejecución de las prioridades 1-4 de la Operationalization Phase |
| **Desbloquea** | D-08, D-09, D-12, D-13, y el replanteo de la fase siguiente |

---

## DL-001 — ¿Existe una v2 de AthenaFramework?

| Campo | Contenido |
|---|---|
| **Fecha** | 2026-07-19 |
| **Documento origen** | `FUTURE_DECISION_MAP.md` D-08 · `ATHENA_ECOSYSTEM_ROADMAP.md` §2.2, §5 |
| **Pregunta abierta** | Las prioridades 1-3 y 5 de la Operationalization Phase pertenecen a Athena Core. ¿Existe una v2 de Core que las contenga? |
| **Motivo** | Puede modificar **arquitectura y producto**: si Core ya resolvió esas capacidades, la fase siguiente del ecosistema no es una fase nueva sino una duplicación. |
| **Hipótesis** | *"Framework v2 no existe ni tiene fecha"* — así estaba registrado en D-08 y en `ATHENA_ECOSYSTEM_ROADMAP.md` §5. |
| **Investigación realizada** | Lectura directa del repo AthenaFramework, montado y accesible durante toda la sesión, **nunca consultado** en las tres sesiones anteriores. |
| **Fuentes consultadas** | `AthenaFramework/ATHENA_V2_ROADMAP.md` (2026-07-16) · `AthenaFramework/CURRENT_STATE.md` · `AthenaFramework/planning/backlog.md` · `AthenaFramework/planning/spikes/` (16 directorios) |

### Resultado

**REFUTADA.** La hipótesis era falsa en los dos sentidos posibles.

**1. El roadmap v2 existe desde el 2026-07-16** — dos días antes de que se escribiera la Operationalization Phase. Clasifica cada ítem en `[Implementación]` (ADR ya aceptado, falta código), `[Expansión]` (un modelo crece sin cambiar de forma) o `[Posible cambio de arquitectura]` (requiere RFC/ADR nuevo).

**2. Cuatro de las cinco prioridades de la Operationalization Phase ya están implementadas en Framework**, no pendientes:

| Prioridad del ecosystem roadmap | Estado real en Framework |
|---|---|
| **1. Persistent Editorial Case** | **Implementado** — Spike-013 (`0013-persistent-editorial-workflow/`) |
| **2. Publish (Step 9)** | **Implementado** — Spike-014 (`0014-publish-pipeline/`), con Approval Gate real y `ApproveAsync` |
| **3. `IEditorialCaseRepository`** | **Implementado** — Spike-013; ADR-0012 ya exigía PostgreSQL/EF Core. Pendiente solo confirmarlo contra un servidor real (falta entorno Docker, no código) |
| **4. Observability** | **Implementado** — Spike-015 (`0015-execution-trace-observability/`) |
| **5. Segundo proveedor LLM** | **Pendiente** — es la única de las cinco que sigue abierta. Figura en el v2 roadmap como `[Implementación]` |

**3. Framework ya llamó "Operationalization" a su propia fase.** `CURRENT_STATE.md`: *"Fase 'Operationalization' iniciada en Spike-013 (persistencia real), continuada en Spike-014 (Publish) y Spike-015 (Execution Trace & Observability). Los 9 pasos de ADR-0010 tienen instanciación real y trazabilidad de punta a punta."*

**4. Spike-002 corrió sobre ese código.** Vendorizó `0016-editorial-scenario-suite/src`, que incluye `ApproveAsync` e `IEditorialCaseRepository`. Verificado por grep.

**5. Spike-016 ya resolvió Approval Gates.** *"todo escenario que llega a `AwaitingHumanApproval` se detiene ahí — el test, actuando en el rol del humano, resuelve el Approval Gate con el mismo mecanismo de `ApproveAsync` de Spike-014."*

### Qué sobrevive de los hallazgos previos

**Sobrevive intacto — y coincide con brechas que Framework ya tiene registradas:**

- **E-S2-04 / E-S2-25** (`Lifecycle.Retrying` sin reanudación) es real y **no** lo cubre Spike-014. El v2 roadmap lo tiene como *"Abstracción general de Resume — hoy solo existe `ResumeAfterKnowledgeContributionAsync`, ad-hoc para un `HumanGateKind` de los 4"*, clasificado `[Expansión]`. **Studio y Framework encontraron la misma brecha por separado.**
- **E-S2-13** (`KnownConflictIds` conflaciona disputa con tensión) corresponde a **G18** del backlog de Framework, clasificado `[Posible cambio de arquitectura]` — sin ADR que lo cubra.
- **E-S2-02** (`EditorialRequest` sin Intención/Contexto) se relaciona con **G15** (validación de `EditorialRequest`), aunque no es el mismo ítem.
- **E-S2-03 / E-S2-31** (adapter real roto contra `blueprint.feature`) **no figura en ningún documento de Framework**. Es un hallazgo genuinamente nuevo para ellos.
- **E-S2-10** (la fidelidad no mide vigencia) coincide con el hallazgo 3 de Spike-016: *"`TemporalValidity` no filtra nada todavía — un `KnownFact` `Deprecated` con `ValidUntil` vencido sigue llegando íntegro a Evidentiary"*. **Confirmación cruzada independiente.**
- Todos los hallazgos de producto (Package, 3 capas, 7 dimensiones, fidelidad ≠ publicable) **no se ven afectados** — Framework no tiene ningún documento de producto equivalente.

**Queda corregido:**

- **E-S2-08** decía "ningún `ApproveAsync` fue llamado jamás". Cierto para Spike-002; **falso a nivel ecosistema** — Spike-016 los resuelve en tests. Lo que sigue abierto, y Framework lo declara, es *"una interfaz real de Human in the Loop; hoy la decisión humana sigue siendo un argumento programático"*.
- La premisa de la Operationalization Phase — *"Athena ya genera; lo que no hace es conservar"* — **es falsa a nivel ecosistema**. Framework conserva desde Spike-013.

### Estado

**REFUTADA.**

### Documentos afectados

| Documento | Efecto | Acción |
|---|---|---|
| `ATHENA_ECOSYSTEM_ROADMAP.md` | **Premisa refutada; 4 de 5 prioridades ya implementadas** | Nota de corrección añadida. No se reescribe: fue aprobado por el stakeholder y la decisión de replantearlo es suya |
| `FUTURE_DECISION_MAP.md` D-08 | Afirmación factualmente incorrecta | Corregido en sitio |
| `EVIDENCE_INDEX.md` E-S2-08 | Necesita matiz de alcance | Corregido en sitio |
| `RESEARCH_SUMMARY.md`, `CLOSURE_MAP.md`, `DECISION_CLOSURE_PLAN.md` | Citan D-08 y la premisa | Corregidos por referencia a esta entrada |
| `AthenaFramework/*` | **No se modifica** — fuera del alcance de esta sesión y protegido por Framework First. Los hallazgos E-S2-03 y E-S2-13 deben trasladarse allí (`RB-04`) | Documentado, no ejecutado |

### Decisiones impactadas

- **D-08** — respondida: v2 existe, con alcance definido y clasificación por tipo de esfuerzo.
- **D-09** (reanudación tras rechazo) — sigue abierta, ahora con respaldo cruzado en dos repos.
- **D-12, D-13** — alimentan G17/G18, gaps ya registrados en Framework.
- **Las cinco prioridades de la Operationalization Phase** — cuatro requieren replanteo; solo la quinta sobrevive intacta.

### Preguntas abiertas generadas

| # | Pregunta | Clasificación | Impacto × Riesgo × Dependencias |
|---|---|---|---|
| **Q-19** | Si Framework ya implementó persistencia, Publish y observabilidad, **¿cuál es la fase siguiente real del ecosistema?** | **Crítica** | Alto × Alto × Alta — invalida la planificación vigente |
| **Q-20** | ¿Por qué tres sesiones de discovery no consultaron un repo montado y accesible? | **Crítica** (metodológica) | Alto × Alto × Media |
| **Q-21** | ¿El `ATHENA_V2_ROADMAP.md` está desactualizado respecto de `CURRENT_STATE.md`? Dice que Structural es *"stub puro en los 10 Spikes de v1"*; CURRENT_STATE dice que las 4 capacidades tienen instanciación real desde Spike-011 | **Importante** | Medio × Medio × Baja |
| **Q-22** | ¿Qué otros hallazgos de Studio ya están resueltos o registrados en Framework, AKE o AthenaLab? | **Crítica** | Alto × Alto × Alta |

---

## DL-002 — ¿Existe AthenaOS?

| Campo | Contenido |
|---|---|
| **Fecha** | 2026-07-19 |
| **Documento origen** | Directiva de Investigación Continua v2, "Integración obligatoria" |
| **Pregunta abierta** | La directiva enumera AthenaOS entre los sistemas a revisar. No aparece en ningún documento del corpus ni en la memoria del proyecto. |
| **Motivo** | Puede modificar **arquitectura**: un quinto sistema cambiaría el mapa de integración completo. |
| **Hipótesis** | AthenaOS es un sistema nuevo, o un nombre alternativo de algo existente. |
| **Investigación realizada** | Listado de repos montados · búsqueda de "AthenaOS" y "Athena OS" en todo AthenaStudio. |
| **Fuentes consultadas** | Montajes de la sesión · `grep -ril` sobre el corpus completo. |
| **Resultado** | **No existe como repo montado.** Cero menciones en los 26 documentos de AthenaStudio. Lo más cercano es la expresión *"Editorial Operating System"* usada en el Long Term Vision del Charter de Framework, y el ítem *"Circuito completo del Editorial Operating System"* en el v2 roadmap — que describe el pipeline de 9 pasos con retroalimentación, no un repositorio. |
| **Estado** | **Sin evidencia** |
| **Documentos afectados** | Ninguno |
| **Decisiones impactadas** | Ninguna hasta aclarar si AthenaOS es un repo futuro, un renombre, o el "Editorial Operating System" conceptual |

### Preguntas abiertas generadas

| # | Pregunta | Clasificación | Prioridad |
|---|---|---|---|
| **Q-23** | ¿Qué es AthenaOS? | **Importante** | Bajo × Medio × Baja — no bloquea nada hoy, pero la directiva lo trata como sistema existente |

---

## DL-003 — ¿Qué debe ser AthenaOS?

| Campo | Contenido |
|---|---|
| **Fecha** | 2026-07-19 |
| **Documento origen** | Misión "AthenaOS Discovery" · `DISCOVERY_LOG.md` DL-002 (que solo estableció que el nombre no existía) |
| **Pregunta abierta** | ¿Cuál es la identidad real de AthenaOS, según evidencia documental del ecosistema completo? |
| **Motivo** | Puede modificar **arquitectura y producto**: un quinto sistema redefiniría el mapa de responsabilidades entero |
| **Hipótesis de partida** | Ninguna. La misión prohíbe explícitamente heredar responsabilidades sin evidencia |
| **Investigación realizada** | Lectura de los cuatro repos: AthenaFramework (~4.500 líneas), AthenaKnowledge (~4.000), AthenaLab (~1.400), AthenaStudio (~2.850 + research). **Primera lectura de AthenaKnowledge y AthenaLab en todo el proyecto.** |
| **Fuentes consultadas** | Los 4 Charters · `FOUNDATIONS.md` · `ATHENA_V2_ROADMAP.md` · `ATHENA_LAB.md` · `CURRENT_STATE.md` · `VISION_AND_NON_GOALS.md` (AKP) · `RFC-001` (AKP) · `AthenaLab/README.md`, `identity/README.md`, `EDITORIAL_INTAKE_WORKFLOW.md` · `grep -ril` sobre el ecosistema |

### Resultado

**PARCIALMENTE CONFIRMADA** — los vacíos existen; la necesidad de un sistema nuevo, no.

1. **El concepto existe desde el origen, dentro de Framework.** *"Athena should evolve into a complete **Editorial Operating System**"* — `AthenaFramework/PROJECT_CHARTER.md`, *Long Term Vision*, con su ciclo de 9 pasos. La segunda y última mención está en `ATHENA_V2_ROADMAP.md`, *Future Research*. **Describe en qué debe convertirse Framework, no un sistema aparte.**
2. **Cuatro vacíos reales y documentados:** cierre del feedback post-publicación → Knowledge; mantenimiento de vigencia de un `KnownFact` ya aceptado; evolución de la identidad/voz editorial en el tiempo; visión multi-caso. Los cuatro confirmados por la documentación de los sistemas que declaran no poseerlos.
3. **Tres de los cuatro ya están reclamados por Framework v2** (*Future Research* + G17/G18 en backlog). El único sin dueño candidato es la visión multi-caso — y es el de menor evidencia (una observación indirecta, G-05).
4. **Centro gravitacional: el conocimiento.** Evidencia explícita — *"The knowledge base should become the project's greatest asset"* (Charter de Framework) — con triple confirmación independiente (AKP existe por eso; E-S2-12 y E-S2-11 lo corroboran; el modelo distingue `KnownFact` persistente de `Claim` efímero).
5. **Hallazgo conceptual nuevo:** existe un patrón transversal implementado **cuatro veces de forma independiente** —`KnownFact`, `CandidateFact`, entradas de `identity/`, y las afirmaciones documentales de los cuatro repos— que puede enunciarse como *"una afirmación nunca se guarda sin su estado epistémico y su procedencia, y nunca se sobrescribe"*. **No tiene nombre ni dueño en ningún glosario del ecosistema**, a diferencia de *Never Fail Silently* y *Decision Boundary*, que sí están registrados formalmente.
6. **`AthenaLab/identity/` se autodenomina "la capa durable del segundo cerebro"** y no tiene ninguna referencia cruzada con `AthenaFramework/knowledge/voice|profiles/`. Dos capas de identidad, dos repos, cero relación declarada.
7. **9 duplicidades catalogadas** (D1-D9): 4 aceptables (herencia declarada), 2 históricas, 2 accidentales, 1 contradicción real (D7, las dos capas de identidad). **Ninguna requiere un sistema nuevo para resolverse.**

### Estado

**PARCIALMENTE CONFIRMADA.** Aplicando la regla del propio encargo —*"si elimináramos AthenaOS, ¿qué dejaría de existir?"*— la respuesta honesta es: **hoy nada, porque no existe y el ecosistema opera.** Lo que faltaría es alguien que **posea** los cuatro vacíos; tres ya tienen dueño candidato.

**Veredicto: la existencia de AthenaOS como sistema separado no está justificada por la evidencia disponible, y tampoco está refutada. UNKNOWN.**

### Documentos afectados

| Documento | Efecto | Acción |
|---|---|---|
| `ATHENA_OS_DISCOVERY.md` | Documento nuevo | Creado |
| `AthenaFramework/*` | **No se modifica.** Q-24 solo puede responderla Framework: si los 4 vacíos son alcance de su v2 | Documentado, no ejecutado |
| `AthenaKnowledge/*` | **No se modifica.** Q-25 (vigencia de `KnownFact` ya aceptado) pertenece a su alcance | Documentado, no ejecutado |
| `AthenaLab/*` | **No se modifica.** Q-26 (relación `identity/` ↔ `knowledge/voice/`) le concierne | Documentado, no ejecutado |
| `RESEARCH_BACKLOG.md` | 8 preguntas nuevas | RB-21…RB-24 añadidos |

### Decisiones impactadas

- **La creación de un quinto repositorio** — bloqueada por Q-29 (qué significa "AthenaOS" para el stakeholder; no está en ningún documento).
- **D-23** (alcance de AKE) — reforzada: Q-25 identifica que nadie cubre el envejecimiento del Knowledge.
- **RB-03** (barrer los otros repos) — **ejecutada como parte de esta línea.** AthenaKnowledge y AthenaLab quedaron leídos.

### Preguntas abiertas generadas

Ocho, registradas en `ATHENA_OS_DISCOVERY.md` §12: **Q-24** (¿los 4 vacíos son alcance de Framework v2?), **Q-25** (¿quién mantiene la vigencia del Knowledge?), **Q-26** (¿deben relacionarse las dos capas de identidad?), **Q-27** (¿es la memoria un activo?), **Q-28** (el patrón sin nombre), **Q-29** (**¿qué significa AthenaOS para el stakeholder? — bloquea a todas las demás**), **Q-30** (¿hace falta visión multi-caso?), **Q-31** (¿hace falta un plano de control?).

### Saturación

**Condición 3 — evidencia insuficiente.** No por falta de lectura: se leyó el ecosistema completo. **La información que falta no está en ningún documento** — es la intención del stakeholder al nombrar AthenaOS (Q-29). Ninguna investigación documental adicional puede producirla.

---

## Registro retroactivo — líneas de investigación previas

Reconstruidas del corpus. No son investigaciones de esta sesión; se registran para que ninguna desaparezca.

| ID | Fecha | Documento origen | Pregunta | Resultado | Estado |
|---|---|---|---|---|---|
| **DL-R01** | 2026-07-17 | RFC-0002 | ¿Necesita Studio un aggregate propio para Editorial Orchestration? | A y B sobreviven la interrupción; resultado de Framework **byte-idéntico** entre ambas. C nunca implementada | **Sin evidencia** — el caso de prueba no discrimina (`E-S1-12`) |
| **DL-R02** | 2026-07-17 | Editorial Execution Contract | ¿Qué debe aportar el operador y qué recibe a cambio? | Contrato documentado; 2 de 4 inputs obligatorios no tienen dónde vivir en `EditorialRequest` | **Parcialmente confirmada** (`E-S2-02`) |
| **DL-R03** | 2026-07-18 | Spike-002 H-P1 | ¿Framework v1 produce un guion útil con Knowledge manual? | Produce un **artículo**, no un guion, por diseño de `blueprint.feature`. Fidelidad 1.00 | **Parcialmente confirmada** — dimensión mecánica sí, utilidad nunca evaluada |
| **DL-R04** | 2026-07-18 | Caso 1B | ¿Importa la frescura del Knowledge? | Sí, y es invisible al sistema: 2023 y 2026 puntúan 1.00 con utilidad muy distinta | **Confirmada** (`E-S2-10`) |
| **DL-R05** | 2026-07-18 | Pausa guion/artículo | ¿Por qué el output no es un guion? | `OutputMedium` se calcula y se descarta antes del Prompt; ningún Blueprint apunta a formato hablado | **Confirmada** (`E-S2-16, E-S2-17`) |
| **DL-R06** | 2026-07-18 | Package Validation | ¿Las 5 derivaciones comparten razonamiento o divergen? | Angle y 7 Claims **idénticos** en 5 corridas independientes, sin estado compartido | **Confirmada** con alcance estrecho (`E-S2-20`) |
| **DL-R07** | 2026-07-18 | Package Validation | ¿La compresión del formato predice el fallo de fidelidad? | No. El más comprimido aprobó; el menos comprimido falló. La variable real es la tensión narrativa | **Refutada** (`E-S2-22`) |
| **DL-R08** | 2026-07-18 | Package Validation | ¿La fidelidad al Core basta para que algo sea publicable? | No. Short: fidelidad 1.00 e inutilizable | **Refutada** (`E-S2-23`) |
| **DL-R09** | 2026-07-19 | Deep Analysis WP-01 | ¿Qué sabemos realmente y con qué respaldo? | 44 hallazgos indexados, 15 contradicciones, 5 principios `PARTIALLY CONFIRMED` por falta de cierre | **Confirmada** |
| **DL-R10** | 2026-07-19 | CP-001 | ¿Hay conclusiones desalineadas de su evidencia? | 5 sobre-extendidas, 5 sub-extendidas. Las sub-extendidas son más valiosas | **Confirmada** |

### Investigaciones suspendidas, con motivo

| ID | Investigación | Motivo de suspensión |
|---|---|---|
| **DL-S01** | Hipótesis C (aggregate mínimo de identidad) | Suspendida por bajo valor esperado: A y B no discriminaron con el mismo caso de prueba (`E-S1-12`). Ver `HYPOTHESIS_STATUS §7.2` |
| **DL-S02** | Casos 2 y 3 de Spike-002 | Suspendida por bajo valor esperado: producirían más evidencia mecánica y cero evidencia de valor, que es la que falta |
| **DL-S03** | Falsification Strategy de Spike-001 | Suspendida junto con Spike-001. **Nunca ejecutada** pese a estar diseñada (`M-01`) |
| **DL-S04** | Validación byte-a-byte de ADR-0002 | Suspendida — pertenece a Fase 3 de Studio, no bloquea Discovery |

---

## Auditoría de consistencia posterior a DL-001

Ejecutada según la directiva. Solo se registran hallazgos nuevos respecto de `CONTRADICTION_ANALYSIS.md`.

| Chequeo | Hallazgo nuevo |
|---|---|
| Contradicciones | **C-16 (nueva, Real + Abierta):** la premisa del ecosystem roadmap contradice `CURRENT_STATE.md` de Framework |
| Duplicidad | **El nombre "Operationalization Phase" está usado por dos sistemas para dos alcances distintos.** Framework la inició en Spike-013; Studio la propuso como fase futura |
| Conceptos redefinidos | Ninguno nuevo |
| RFC obsoletas | Ninguna nueva. RFC-0002 sigue sin poder responder al invariante posterior (`T-02`) |
| **ADR potenciales** | **Dos, ambos en Framework, no en Studio:** G17 (gobernanza de Knowledge) y G18 (`KnowledgeConflict`), ambos `[Posible cambio de arquitectura]` sin ADR. E-S2-13 de Studio aporta evidencia empírica a G18 |
| Documentos muertos | Ninguno nuevo |
| Hipótesis sin evidencia | Ninguna nueva |
| **Evidencia sin documento** | **Sí:** E-S2-03 (adapter real roto contra `blueprint.feature`) no figura en ningún documento de Framework, pese a ser un hallazgo sobre su código |
| **Decisiones sin justificación** | **Sí:** el orden de las 5 prioridades de la Operationalization Phase se justificó sin haber consultado el estado real de Framework |

---

## Nota metodológica sobre esta entrada

DL-001 se produjo por seguir la regla de **Integración obligatoria** de la directiva. Sin ella, el error habría persistido: cuatro prioridades de trabajo apuntando a capacidades ya construidas, en un repo montado y accesible durante las tres sesiones anteriores.

La causa raíz no es falta de rigor en el análisis — el análisis del corpus de Studio fue correcto. **Es que el alcance de la investigación se definió como "el corpus de Studio" y nunca se cuestionó ese límite.** La regla de la directiva que más valor produjo hoy es la única que obliga a mirar fuera.

Esto queda como **Q-20**, la pregunta metodológica más importante abierta.
