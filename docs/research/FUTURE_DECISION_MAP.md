# Future Decision Map

- **Pregunta que responde:** ¿qué decisiones importantes siguen abiertas, y qué haría falta para poder tomarlas?
- **Regla:** **no se decide nada aquí.** Para cada decisión se registra qué la bloquea, qué evidencia existe, qué evidencia falta y qué documento debería resolverla.
- Agrupadas por sistema. IDs `D-nn`. Referencias a evidencia según `EVIDENCE_INDEX.md`.


## Research Graph

| Relación | Documentos |
|---|---|
| **Depende de** | EVIDENCE_INDEX, CONTRADICTION_ANALYSIS |
| **Amplía** | EVIDENCE_TRACEABILITY_MATRIX |
| **Contradice** | D-08 contradecía a AthenaFramework/ATHENA_V2_ROADMAP — corregido vía DISCOVERY_LOG DL-001 |
| **Reemplaza** | — |
| **Bloquea** | — |
| **Desbloquea** | DECISION_CLOSURE_PLAN, CLOSURE_MAP |

---

## 1. Producto

### D-01 — ¿Cuál es el conjunto mínimo entregable de un Package?

- **Qué la bloquea:** no existe criterio. La corrida real produjo 3 de 5 formatos y nadie sabe si eso es un Package parcial o un Package fallido.
- **Evidencia existente:** E-S2-21 (3 aprobados / 2 rechazados), E-S2-25 (40% inaccesible).
- **Evidencia que falta:** el juicio del operador sobre si un Package incompleto le sirve.
- **Documento que debería resolverla:** futura RFC de Editorial Package (P1/P2 del Product Definition §7).

### D-02 — ¿Qué es intocable en una Format Derivation?

- **Qué la bloquea:** la regla propuesta ("se puede omitir cualquier Claim, pero no usar uno disputado sin señalar su disputa") es razonamiento, no evidencia.
- **Evidencia existente:** E-S2-22 (los Claims en tensión son la causa de los rechazos), E-S2-23 (usar todos los Claims produjo una pieza inutilizable).
- **Evidencia que falta:** una corrida donde una derivación omita Claims deliberadamente y se evalúe el resultado.
- **Documento:** futura RFC de Editorial Package (P3).

### D-03 — ¿Cómo se evalúan las dimensiones D3-D7 de "publicable"?

- **Qué la bloquea:** cuatro de las siete dimensiones no tienen mecanismo ni definición operativa. Dos de ellas (D5, D6-externa) probablemente solo las pueda evaluar un humano.
- **Evidencia existente:** E-S2-23 (D4 tiene un contraejemplo que la motiva), E-S2-15 (D7 idem).
- **Evidencia que falta:** todo lo referido a D3, D5 y D6. Ver `HYPOTHESIS_STATUS.md` §3.
- **Documento:** futura RFC de Editorial Package (P6, P7).

### D-04 — ¿"Publicable" es booleano o un perfil por dimensión? ¿Son gates o señales?

- **Qué la bloquea:** depende de D-03.
- **Evidencia existente:** ninguna.
- **Evidencia que falta:** al menos un ciclo de evaluación humana completo sobre un Package real.
- **Documento:** futura RFC de Editorial Package (P7).

### D-05 — ¿TikTok y Reels son un formato o dos?

- **Qué la bloquea:** se corrieron como uno solo por conveniencia experimental y nadie lo revisó.
- **Evidencia existente:** E-S2-21 (corrieron juntos y fueron rechazados juntos).
- **Evidencia que falta:** una corrida que los separe.
- **Documento:** futura RFC de Editorial Package (P4), o un caso adicional de Spike-002.

### D-06 — ¿Cuál es el rol operativo del blog, dado que fue el formato menos confiable?

- **Qué la bloquea:** el rol conceptual está decidido (canal editorial, opción B) pero su desempeño real contradice esa elección.
- **Evidencia existente:** E-S2-21 (único formato largo rechazado, 0.71).
- **Evidencia que falta:** una explicación de por qué el formato con más espacio manejó peor la tensión narrativa (ver D-16).
- **Documento:** futura RFC de Editorial Package, o un caso dedicado.

### D-07 — ¿Se extiende la Sección 3 del Editorial Execution Contract?

- **Qué la bloquea:** nada. La propuesta está escrita y nunca se ejecutó.
- **Evidencia existente:** E-S2-19 (la Sección 3 es genérica y por eso la brecha guion/artículo no se detectó antes).
- **Evidencia que falta:** ninguna — es una decisión de documentación, no de producto.
- **Documento:** el propio `EDITORIAL_EXECUTION_CONTRACT.md`. **Es la decisión abierta más barata de todo este mapa.**

---

## 2. Framework (Athena Core)

### D-08 — ¿Existe una v2 de Core, y cuál es su alcance? — **RESPONDIDA 2026-07-19**

> **Corrección.** Esta entrada afirmaba que *"v2 no existe ni tiene fecha"*. **Era falso.** Ver `DISCOVERY_LOG.md` DL-001.

- **Respuesta:** `AthenaFramework/ATHENA_V2_ROADMAP.md` existe desde el **2026-07-16**, con cada ítem clasificado en `[Implementación]` / `[Expansión]` / `[Posible cambio de arquitectura]`.
- **Y más:** Framework **ya ejecutó** su propia fase Operationalization — Spike-013 (persistencia), Spike-014 (Publish + Approval Gate), Spike-015 (observabilidad), Spike-016 (8 escenarios editoriales). Los 9 pasos de ADR-0010 tienen instanciación real.
- **Consecuencia:** de las cinco prioridades de la Operationalization Phase de Studio, **cuatro ya están implementadas**; solo la quinta (segundo proveedor LLM) sigue abierta.
- **Lo que sí sigue pendiente en Core**, con respaldo cruzado de ambos repos: la *"Abstracción general de Resume"* (`[Expansión]` en el v2 roadmap) — la brecha que Studio registró como E-S2-04/E-S2-25.
- **Sustituida por Q-19:** ¿cuál es la fase siguiente real del ecosistema?

### D-09 — ¿Cómo se reanuda un caso rechazado en etapa de contenido?

- **Qué la bloquea:** no existe ningún método. Observado tres veces, nunca resuelto.
- **Evidencia existente:** E-S1-09, E-S2-04, E-S2-25 — el hallazgo más repetido del corpus.
- **Evidencia que falta:** ninguna para justificar el problema; toda para elegir la forma (¿reintento automático? ¿manual? ¿re-ejecución completa?).
- **Documento:** Core v2.

### D-10 — ¿`OutputMedium` debe llegar al Prompt?

- **Qué la bloquea:** se calcula y se descarta. Aunque el operador lo pidiera, no cambiaría nada.
- **Evidencia existente:** E-S2-16 (lectura de código), E-S2-15 (consecuencia observada: se produce un artículo cuando se quería un guion).
- **Evidencia que falta:** ninguna — el problema está probado. Falta decidir si se corrige y dónde.
- **Documento:** Core v2.

### D-11 — ¿`Draft` necesita campos para título, hook y CTA?

- **Qué la bloquea:** hoy no existen. El Package los produjo igual, empujándolos por fuera del modelo.
- **Evidencia existente:** E-S2-18, y E-S2-24 (los campos "extra" no pasan por ningún control de fidelidad — el CTA inventó un recurso).
- **Evidencia que falta:** si conviene modelarlos en `Draft` o mantenerlos fuera del dominio de Core.
- **Documento:** Core v2. **Conecta directamente con D-12.**

### D-12 — ¿Cómo se controla la veracidad de Publishing Metadata?

- **Qué la bloquea:** el sistema de fidelidad basado en Claims no cubre CTA, hashtags ni ideas visuales.
- **Evidencia existente:** E-S2-24 — el CTA del podcast prometió un repositorio inexistente y nada lo detectó.
- **Evidencia que falta:** ninguna para justificar el problema. **Es la fuga de confianza más concreta del corpus.**
- **Documento:** Core v2 y/o futura RFC de Editorial Package (P8).

### D-13 — ¿`KnownConflictIds` debe distinguir disputa de tensión?

- **Qué la bloquea:** el modelo conflaciona dos casos distintos.
- **Evidencia existente:** E-S2-13 (prosa imprecisa), E-S2-22 (**causa raíz de los 2 rechazos del Package**).
- **Evidencia que falta:** ninguna para justificarlo. Es la decisión de Core con mejor respaldo empírico de todo el mapa.
- **Documento:** Core v2.

### D-14 — ¿`EditorialRequest` debe aceptar Intención y Contexto?

- **Qué la bloquea:** 2 de los 4 inputs obligatorios del Editorial Execution Contract no tienen dónde vivir.
- **Evidencia existente:** E-S2-02, más el hallazgo heredado en el diseño de validación (Tono y Objetivo de publicación tampoco).
- **Evidencia que falta:** si aportarlos cambiaría el resultado — nunca se pudo probar, porque no hay dónde ponerlos.
- **Documento:** Core v2.

### D-15 — ¿Framework adopta el cambio de `StudioGeminiGenerationProvider`?

- **Qué la bloquea:** el adapter real de Framework está roto contra `blueprint.feature` y Spike-002 lo resolvió en su propio código, no en el de Framework (Framework First).
- **Evidencia existente:** E-S2-03, E-S2-31.
- **Evidencia que falta:** ninguna.
- **Documento:** un hallazgo a trasladar al repo de Framework.

### D-16 — ¿Por qué los formatos largos manejan peor los Claims en tensión?

- **Qué la bloquea:** el patrón se observó dos veces y nadie tiene explicación.
- **Evidencia existente:** E-S2-22.
- **Evidencia que falta:** una explicación. Con 1 corrida y 2 puntos de datos podría ser coincidencia.
- **Documento:** un caso adicional de Spike-002, no una RFC.

---

## 3. Studio

### D-17 — ¿Qué hipótesis de coordinación adopta Studio (A, B, C o una cuarta)?

- **Qué la bloquea:** Spike-001 está pausado. A y B produjeron resultados idénticos; C nunca se implementó.
- **Evidencia existente:** E-S1-06, E-S1-10, E-S1-11, E-S1-12.
- **Evidencia que falta:** la condición de carrera que refutaría B; el comportamiento de A en el flujo completo; cualquier dato sobre C; comportamiento bajo concurrencia para las tres.
- **Documento:** `RFC-0002`, cuando Spike-001 cierre. **Riesgo declarado (RG-22): si Studio empieza a construirse antes, esto se decide por default de implementación.**

### D-18 — ¿Studio necesita persistencia propia?

- **Qué la bloquea:** pregunta abierta #6 del PRD, sin resolver. Ahora en tensión con el invariante "Editorial Case pertenece a Athena Core".
- **Evidencia existente:** E-S1-06 y E-S1-10 (tanto un aggregate como una tabla plana sobreviven la interrupción — pero eso responde "puede", no "necesita").
- **Evidencia que falta:** qué información no puede reconstruirse consultando a Core/AKE/AthenaLab bajo demanda. Es una de las 4 preguntas que RFC-0002 exige responder y ninguna se respondió.
- **Documento:** `RFC-0002` + backlog S5.

### D-19 — ¿Quién coordina las N derivaciones de un Package?

- **Qué la bloquea:** hoy nadie. Las 5 derivaciones se corrieron a mano.
- **Evidencia existente:** E-S2-28, E-S2-20 (la consistencia no requirió coordinación, lo que hace la pregunta menos urgente de lo que parecía).
- **Evidencia que falta:** si la coordinación hace falta para algo más que presentar el resultado junto.
- **Documento:** futura RFC de Editorial Package (P5).

### D-20 — ¿Elegir qué formatos incluye un Package es orquestación o decisión editorial?

- **Qué la bloquea:** el Charter prohíbe a Studio decidir editorialmente. Elegir formatos podría cruzar esa línea.
- **Evidencia existente:** ninguna — es la primera tensión concreta del Core Principle.
- **Evidencia que falta:** toda.
- **Documento:** `PROJECT_CHARTER.md` o la futura RFC. **No está registrada en ningún documento existente; aparece aquí por primera vez como decisión, no como propuesta.**

### D-21 — ¿Qué stack usa Studio?

- **Qué la bloquea:** depende de si se despliega junto a Core (.NET) o separado. Backlog S9.
- **Evidencia existente:** ADR-0001 (librería embebida) inclina hacia .NET sin decidirlo.
- **Evidencia que falta:** la decisión de despliegue.
- **Documento:** ADR propio de Studio, aún no abierto.

### D-22 — ¿Qué pasa si el operador cierra Studio con un Human Gate abierto?

- **Qué la bloquea:** pregunta abierta #5 del PRD. Depende de si Core tolera pausas indefinidas en `AwaitingHuman`.
- **Evidencia existente:** parcial — E-S1-06 y E-S1-10 muestran que el estado sobrevive un ciclo de serialización, pero eso es del lado de Studio, no de Core.
- **Evidencia que falta:** verificación contra el código real de Core.
- **Documento:** backlog S6.

---

## 4. AKE

### D-23 — ¿AKE se enfoca en vigencia o en huecos?

- **Qué la bloquea:** su alcance original era llenar huecos de conocimiento. La evidencia apunta a que el problema caro es otro.
- **Evidencia existente:** E-S2-12 (refrescar cuesta lo mismo que crear, y nada reduce ese costo), E-S2-10 (la vigencia es invisible al sistema).
- **Evidencia que falta:** que el costo se mantenga en otros temas y con más hechos. Es 1 medición sobre 1 tema.
- **Documento:** el RFC de arquitectura de AKE, que no existe. **Fuera del control de este repo.**

### D-24 — ¿Cuál es el contrato real de invocación a AKE?

- **Qué la bloquea:** AKE excluye integración como Non-Goal explícito. RFC-0001 propone uno provisional.
- **Evidencia existente:** lectura documental de los tres repos.
- **Evidencia que falta:** que AKE decida.
- **Documento:** `RFC-0001` (propuesta) + el futuro RFC de AKE. **Bloqueado externamente, sin cambios.**

### D-25 — ¿Reviewer (AKE) y Operador (Studio) son la misma persona siempre?

- **Qué la bloquea:** heredado sin resolver del PRD de AKE. Backlog S8.
- **Evidencia existente:** ninguna.
- **Evidencia que falta:** toda.
- **Documento:** PRD de AKE o de Studio.

### D-26 — ¿Es tolerable que el operador prepare Knowledge a mano?

- **Qué la bloquea:** se confirmó que **funciona** (los 3 experimentos corrieron así); nadie preguntó si un usuario lo **aceptaría**.
- **Evidencia existente:** E-S2-06 (~20-25 min medidos), E-S2-12 (~15-20 min para refrescar).
- **Evidencia que falta:** el juicio del operador. Es parte de la evaluación humana pendiente.
- **Documento:** evaluación humana de Spike-002, o los Casos 2 y 3.

---

## 5. AthenaLab

### D-27 — ¿La automatización del archivado preserva realmente la disciplina?

- **Qué la bloquea:** ADR-0002 exige validación byte-a-byte contra casos archivados a mano antes de reemplazar el proceso manual. **Nunca se ejecutó.**
- **Evidencia existente:** ninguna. Ningún Spike tocó archivado.
- **Evidencia que falta:** la validación que el propio ADR define como obligatoria.
- **Documento:** `ADR-0002` (ya escrito, pendiente de validación) + backlog S7.

### D-28 — ¿AthenaLab mantiene su convención de nueve artefactos?

- **Qué la bloquea:** el PRD lo asume como **Provisional** — "razonable pero no confirmado con el stakeholder".
- **Evidencia existente:** lectura documental.
- **Evidencia que falta:** confirmación.
- **Documento:** `PRD §11`.

### D-29 — ¿Qué se archiva de un Package multi-formato?

- **Qué la bloquea:** los nueve artefactos asumen un caso = un output. Un Package son N outputs de un mismo razonamiento.
- **Evidencia existente:** E-S2-28 (5 corridas independientes ⇒ hoy serían 5 casos, no 1).
- **Evidencia que falta:** toda.
- **Documento:** ninguno todavía. **No está registrada en ningún documento existente — aparece aquí por primera vez.**

---

## 6. Lectura general

**29 decisiones abiertas.** Se agrupan en tres clases con costos muy distintos:

**Baratas y desbloqueadas (se pueden tomar ya):** D-07 (extender el Contract), D-15 (trasladar el hallazgo del adapter a Framework), D-13 (`KnownConflictIds` — problema probado, causa raíz de fallos reales). No esperan evidencia; esperan que alguien decida.

**Bloqueadas por evidencia humana:** D-01, D-03, D-04, D-26 y buena parte de D-02. Todas dependen del mismo dato faltante — el juicio del operador — que también bloquea la Fase 2 del roadmap del ecosistema. **Un solo acto (completar la evaluación pendiente) desbloquea cinco decisiones.**

**Bloqueadas externamente:** D-08, D-23, D-24 dependen de repos que no controla Studio. Sin cambios respecto al discovery original.

**Dos decisiones nuevas** aparecen aquí por primera vez y no están registradas en ningún documento del corpus: **D-20** (si elegir formatos viola el Core Principle del Charter) y **D-29** (qué significa archivar un Package multi-formato en un esquema diseñado para un output por caso). Ambas surgen del choque entre el concepto de Package y documentos escritos antes de que existiera.

---

## 7. Origen, estado de implementación y vigencia

*Añadido en CP-001, Bloque 2. Las secciones anteriores registran **decisiones abiertas**; ésta añade el rastro de procedencia y verifica si las decisiones **ya tomadas** siguen siendo válidas a la luz de la evidencia posterior.*

### 7.1 Decisiones ya tomadas — ¿siguen vigentes?

| Decisión | Quién la originó | Documento | Evidencia utilizada | ¿Implementada? | ¿Vigente? |
|---|---|---|---|---|---|
| **ADR-0001** — Framework como librería embebida tras `FrameworkAdapter` | ARB + stakeholder, promovido de RFC-0001 | `adr/0001-...md` | Lectura documental de Framework (`docs/api/README.md` vacío) | **Parcial** — se consume como librería en ambos Spikes; **`FrameworkAdapter` nunca se construyó** | **Sí**, con la mitad del adapter sin validar |
| **ADR-0002** — automatizar procedimiento, nunca disciplina | Stakeholder, promovido de RFC-0001 | `adr/0002-...md` | Ninguna experimental | **No** — ningún Spike tocó archivado | **Sí en principio**; su validación byte-a-byte obligatoria nunca corrió |
| **RFC-0001** — protocolo de integración | Discovery inicial | `rfc/0001-...md` | Investigación directa de los 3 repos | **Parcial** — partes Framework y AthenaLab promovidas a ADR; parte AKE bloqueada | **Sí**, pero su estado dice `Proposed` cuando ya fue promovido en dos tercios (C-14) |
| **RFC-0002** — ¿hace falta un aggregate propio? | Observación #3 del ARB | `rfc/0002-...md` | Ninguna al escribirse (por diseño) | **No** — sigue `Proposed` | **En duda:** el invariante "Editorial Case pertenece a Athena Core" pudo invalidar su Hipótesis A sin que nadie lo declarara (C-04) |
| **Editorial Orchestration es el core domain**, no "integración con Framework" | ARB, 2026-07-17 | `PRD §6`, `ARCHITECTURE §2.1` | Razonamiento del ARB | **N/A** (conceptual) | **Sí** |
| **Descartar `EditorialSession` como aggregate ya decidido** | Stakeholder, corrigiendo una revisión intermedia | `ARCHITECTURE §3` | Disciplina heredada de Framework v1 | **N/A** | **Sí** — y es el caso donde el corpus se retracta correctamente de sí mismo |
| **Descartar el estado `AwaitingKnowledgeMediation`** | Stakeholder | `rfc/0002-...md` Non-Goals | Ninguna — se juzgó prematuro | **N/A** | **Sí** |
| **Regla Framework First** | Stakeholder, 2026-07-17 | `spikes/0001/README.md` §9 | Lección de Athena v1 | **Sí** — respetada sin excepción en ambos Spikes | **Sí** |
| **Protocolo de evidencia de 3 ejes** | Stakeholder, en dos incrementos | `spikes/0001/log.md` | Recalibración de objetivo | **Parcial** — aplicado en Etapa 3; ningún Spike posterior lo heredó | **En duda** — Spike-002 no lo usó |
| **Spike-001 pausado, no cerrado** | Stakeholder, 2026-07-18 | `roadmap.md` encabezado | Prioridad de producto sobre coordinación | **Sí** | **Sí** |
| **Framework v1 congelado** | Framework (repo propio) | `PRD §11` | Lectura del repo | **Sí** — respetado | **Sí**, ahora con el matiz v1/v2 (C-05) |
| **Package = 3 capas** | Análisis de producto | `..._PRODUCT_DEFINITION §2` | E-S2-20, 21, 22, 24 | **N/A** | **Sí** |
| **Blog = canal (B); (C) descartada** | Análisis de producto | `..._PRODUCT_DEFINITION §6.2` | E-S2-21 | **N/A** | **Sí** — pero `ATHENA_EDITORIAL_PACKAGE.md` §6 sigue diciendo lo contrario sin marca (C-09) |
| **Operationalization Phase como fase siguiente** | Stakeholder, 2026-07-18 | `ATHENA_ECOSYSTEM_ROADMAP §2` | E-S2-04, E-S2-25 | **No** | **Sí** |
| **Las 5 prioridades y su orden** | Stakeholder | `ATHENA_ECOSYSTEM_ROADMAP §2.2` | Parcial (ver `EVIDENCE_TRACEABILITY_MATRIX §3`) | **No** | **Sí**, con el riesgo de orden declarado (RG-20) |
| **Los 4 invariantes de la fase** | Stakeholder | `ATHENA_ECOSYSTEM_ROADMAP §2.4` | Ninguna (son axiomas) | **No** | **Sí** |

### 7.2 Decisiones que la evidencia posterior puso en duda

Tres, y ninguna está marcada como tal en su documento de origen:

| Decisión | Qué la puso en duda | Estado |
|---|---|---|
| **RFC-0002, Hipótesis A** | El invariante "Editorial Case pertenece a Athena Core", posterior al RFC | **Sin declarar.** RFC-0002 está congelado y no puede autoajustarse. |
| **El protocolo de evidencia de 3 ejes** | Spike-002 no lo aplicó, pese a ser el Spike donde el eje de producto más importaba | **Sin declarar.** Ningún documento registra que se abandonó. |
| **`ATHENA_EDITORIAL_PACKAGE.md` §6 (blog: tres etapas no excluyentes)** | E-S2-21 y la posición del Product Definition | **Sin marcar** como superada (C-09). |

### 7.3 Verificación de citas

Cada fila de §7.1 cita documento y evidencia. **Cuatro decisiones no tienen ninguna evidencia empírica** y así se registran: ADR-0002, RFC-0002 al escribirse, el descarte de `AwaitingKnowledgeMediation`, y los 4 invariantes. Las cuatro son legítimas —tres son axiomas o precauciones, una es una decisión de principio— pero ninguna debería citarse en el futuro como si estuviera respaldada por los Spikes.
