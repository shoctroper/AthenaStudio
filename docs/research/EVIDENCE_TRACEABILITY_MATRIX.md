# Evidence Traceability Matrix

- **Pregunta que responde:** ¿cada decisión importante de Athena puede rastrearse hasta evidencia?
- **Método:** Decisión → Hallazgo → Experimento → Documento → Sección → Estado. Los IDs `E-S1-nn`/`E-S2-nn` refieren a `EVIDENCE_INDEX.md`.
- **No decide nada.** Identifica qué decisiones están respaldadas y cuáles no. Una decisión sin respaldo no es necesariamente incorrecta — es no verificada.

## Estados

`CONFIRMED` — respaldada por evidencia empírica directa.
`PARTIALLY CONFIRMED` — respaldada, pero con alcance más estrecho del que la decisión asume.
`NOT ENOUGH EVIDENCE` — tomada sin evidencia empírica; se apoya en razonamiento, mandato del stakeholder, o lectura de otros repos.
`REFUTED` — la evidencia contradice la decisión.


## Research Graph

| Relación | Documentos |
|---|---|
| **Depende de** | EVIDENCE_INDEX |
| **Amplía** | EVIDENCE_INDEX (añade la cadena decisión→evidencia) |
| **Contradice** | — |
| **Reemplaza** | — |
| **Bloquea** | — |
| **Desbloquea** | Auditoría de qué decisiones están respaldadas |

---

## 1. Decisiones de arquitectura formalmente ratificadas (ADR)

| Decisión | Hallazgo | Experimento | Documento | Sección | Estado |
|---|---|---|---|---|---|
| **ADR-0001** — Framework se consume como librería .NET embebida, detrás de `FrameworkAdapter` | E-S1-01 (el contrato real se invoca sin adaptador que lo reinterprete, sin fricción de tipos) | Spike-001, Etapa 1 | `adr/0001-framework-integration-mode.md` | Decisión | **PARTIALLY CONFIRMED** — la parte "librería embebida funciona" está confirmada; la parte "`FrameworkAdapter` acota el costo de migración a servicio" **nunca se probó**: no existe ningún adapter, ni ninguna prueba de que aislar detrás de un puerto contenga el cambio. |
| **ADR-0002** — Studio automatiza el procedimiento de archivado, nunca la disciplina | Ninguno | **Ninguno** | `adr/0002-automated-archiving-vs-manual-discipline.md` | Decisión | **NOT ENOUGH EVIDENCE** — decisión de principio, tomada por lectura documental de AthenaLab. La validación byte-a-byte que el propio ADR exige (Roadmap MVP-3) nunca se ejecutó. Ningún Spike tocó archivado. |

**Observación:** los dos únicos ADR del repo se tomaron **antes** de que existiera cualquier Spike ejecutado, y ninguno ha sido revisitado con la evidencia posterior. Esto no los invalida — ADR-0001 se declara a sí mismo revisable — pero significa que la disciplina "Spikes por encima de ADR" (heredada de Framework v1) no aplicó a estos dos.

---

## 2. Decisiones de producto

| Decisión | Hallazgo | Experimento | Documento | Sección | Estado |
|---|---|---|---|---|---|
| La unidad de valor es un **Athena Editorial Package**, no un guion ni un artículo | E-S2-15 (el output es un artículo, no un guion), E-S2-20 (5 formatos del mismo razonamiento), E-S2-21 | Spike-002, Package Validation | `ATHENA_EDITORIAL_PACKAGE_PRODUCT_DEFINITION.md` | §1 | **PARTIALLY CONFIRMED** — confirmado que el motor produce N formatos coherentes; **no confirmado** que el Package sea la unidad de *valor*, porque nadie evaluó si le sirve a un creador (E-S2-26). |
| El Package tiene **tres capas** (Editorial Core / Format Derivations / Publishing Metadata) | E-S2-20 (Core estable), E-S2-21/22 (derivaciones asimétricas y falibles), E-S2-24 (metadata sin control) | Spike-002, Package Validation | `..._PRODUCT_DEFINITION.md` | §2 | **CONFIRMED** — las tres capas se distinguen por comportamiento observado, no por conveniencia conceptual: cada una falló de forma distinta en la misma corrida. |
| **Fidelidad al Core ≠ publicable** | E-S2-23 (Shorts: fidelidad 1.00, resultado inutilizable) | Spike-002, Package Validation | `..._PRODUCT_DEFINITION.md` | §4 | **CONFIRMED** — contraejemplo único y limpio. Basta uno para refutar una implicación universal. |
| Las 7 dimensiones de "publicable" (D1-D7) | D1/D2: E-S2-01, E-S2-09. D4: E-S2-23. D7: E-S2-15. **D3, D5, D6 sin ningún hallazgo.** | Spike-002 (parcial) | `..._PRODUCT_DEFINITION.md` | §4 | **PARTIALLY CONFIRMED** — 4 de 7 dimensiones tienen al menos un hallazgo que las motiva; **D3 (audience suitability), D5 (creator effort reduction) y D6 (identity consistency) fueron derivadas por razonamiento**, no por evidencia. D5 es, además, la métrica central del producto. |
| **"One reasoning, multiple expressions"** es una afirmación sobre el resultado, no la ejecución | E-S2-20 + E-S2-28 (5 razonamientos independientes, resultado idéntico) | Spike-002, Package Validation | `..._PRODUCT_DEFINITION.md` | §5.3 | **CONFIRMED** — la evidencia es directa y contraintuitiva: se razonó 5 veces y el principio se cumplió igual. |
| **El blog es un canal editorial (B)**, no la fuente primaria de derivados (C) | E-S2-21 (Blog rechazado mientras 3 de 5 aprobaron) | Spike-002, Package Validation | `..._PRODUCT_DEFINITION.md` | §6.2 | **CONFIRMED** para descartar (C) — si las derivaciones hubieran dependido del blog, su rechazo se habría propagado. **NOT ENOUGH EVIDENCE** para afirmar que (B) funcione: el blog fue el único formato largo rechazado. |
| Athena Studio existe para eliminar la coordinación manual de 3 sistemas | Ninguno experimental | Ninguno | `PROJECT_CHARTER.md` | Why this project exists | **NOT ENOUGH EVIDENCE** — respaldada por lectura documental de los 3 repos (confirmó que no existen contratos), no por experimento. Es un mandato del stakeholder, y está etiquetado como tal (`PRD §1: Verified — mandato directo`). |

---

## 3. Decisiones de roadmap y priorización

| Decisión | Hallazgo | Experimento | Documento | Sección | Estado |
|---|---|---|---|---|---|
| **Operationalization Phase es la siguiente fase** — el problema no es generación sino persistencia | E-S2-01/E-S2-09 (genera bien), E-S2-04/E-S2-25 (no conserva nada; 40% del Package perdido) | Spike-002 | `ATHENA_ECOSYSTEM_ROADMAP.md` | §2.1 | **CONFIRMED** — las dos mitades de la premisa tienen evidencia directa e independiente. |
| **Prioridad 1: Persistent Editorial Case** | E-S2-04, E-S2-25 | Spike-002 | `ATHENA_ECOSYSTEM_ROADMAP.md` | §2.2 | **CONFIRMED** en cuanto al problema. **NOT ENOUGH EVIDENCE** en cuanto a que sea la solución correcta — nadie probó que persistir el caso resuelva el 40% perdido; podría requerir además un mecanismo de reintento. |
| **Prioridad 2: Publish (Step 9)** | E-S2-08 (ningún Approval Gate jamás resuelto) | Spike-002 | `ATHENA_ECOSYSTEM_ROADMAP.md` | §2.2 | **NOT ENOUGH EVIDENCE** — nunca se ejercitó el camino de publicación en ningún Spike. Se sabe que el gate se abre; no se sabe qué pasa al resolverlo. |
| **Prioridad 3: `IEditorialCaseRepository`** | Ninguno | Ninguno | `ATHENA_ECOSYSTEM_ROADMAP.md` | §2.2 | **NOT ENOUGH EVIDENCE** — decisión de forma, no de problema. Ningún Spike exploró persistencia real (los de Spike-001 fueron JSON in-memory). |
| **Prioridad 4: Observability** | E-S2-14 (el harness no imprime `ClaimRelevance`), E-S1-03 (la traza real sorprendió al ejecutor) | Spike-001 + Spike-002 | `ATHENA_ECOSYSTEM_ROADMAP.md` | §2.2 | **PARTIALLY CONFIRMED** — hay evidencia de que la instrumentación actual es insuficiente para analizar, pero la evidencia proviene de *limitaciones del harness del Spike*, no del sistema en producción. |
| **Prioridad 5: Segundo proveedor LLM** | Todo Spike-002 corrió sobre Gemini únicamente | Spike-002 (por omisión) | `ATHENA_ECOSYSTEM_ROADMAP.md` | §2.3 | **CONFIRMED como brecha** — es un hecho verificable que la variable nunca se aisló. No es un hallazgo positivo, es la ausencia de uno. |
| **Fases de Studio se reordenan detrás de Operationalization** | E-S2-04, E-S2-25 (todas asumen un caso que persiste) | Spike-002 | `planning/roadmap.md` | Encabezado | **PARTIALLY CONFIRMED** — el razonamiento es sólido y la evidencia real, pero es una inferencia de escritorio sobre las fases, no un experimento sobre ellas. |

---

## 4. Decisiones de invariante (declaradas, no derivadas)

Estas son restricciones del stakeholder o principios del Charter. **No se espera que tengan evidencia** — se registran para dejar explícito que son axiomas, no conclusiones.

| Invariante | Documento | Estado | Nota |
|---|---|---|---|
| Core es mediador/orquestador, no absorbe el trabajo de los Engines | `ATHENA_ECOSYSTEM_ROADMAP.md` §2.4 | **NOT ENOUGH EVIDENCE** (por diseño — es axioma) | Nunca puesto a prueba: ningún Spike construyó nada dentro de Core. |
| Ningún Engine conoce el estado completo de otro Engine | `ATHENA_ECOSYSTEM_ROADMAP.md` §2.4 | **NOT ENOUGH EVIDENCE** (axioma) | El roadmap mismo declara que la persistencia es el punto donde este invariante se rompería sin que nadie lo note. |
| Editorial Case pertenece a Athena Core | `ATHENA_ECOSYSTEM_ROADMAP.md` §2.4 | **NOT ENOUGH EVIDENCE** (axioma) | **En tensión con RFC-0002 Hipótesis A**, que propone un `EditorialSession` propio de Studio. Ver `CONTRADICTION_ANALYSIS.md` C-04. |
| Human-in-the-loop es una transición de estado | Charter + `ATHENA_ECOSYSTEM_ROADMAP.md` §2.4 | **NOT ENOUGH EVIDENCE** | Arquitectónicamente presente (`ApproveAsync`/`RejectAsync` existen). **Operacionalmente nunca ejercitado** (E-S2-08). |
| Studio orquesta, nunca decide editorialmente | `PROJECT_CHARTER.md` Core Principle | **NOT ENOUGH EVIDENCE** | Studio no tiene código; el principio nunca fue sometido a una decisión de diseño real. |
| Framework v1 permanece congelado | `PRD §11` (etiquetado Verified) | **CONFIRMED** | Verificado por lectura del propio repo de Framework. Respetado en los dos Spikes (regla Framework First). |

---

## 5. Decisiones sin respaldo suficiente — lista consolidada

Las que más importan, ordenadas por cuánto se apoya sobre ellas.

| # | Decisión | Por qué preocupa |
|---|---|---|
| **T1** | **Que el Package le ahorre trabajo al creador** (D5) | Es la afirmación central del producto entero y **no tiene un solo punto de dato** (E-S2-26, E-S2-07). Todo el roadmap posterior asume que el Package vale la pena. |
| **T2** | **Que H-P1 esté respondida** | El propio work package exige ≥2 de 3 casos en Nivel 1 (E-S2-29). Se corrió 1, sin evaluación humana. **Spike-002 no está formalmente cerrado** (E-S2-30) y sin embargo Discovery sí se cerró sobre su evidencia. |
| **T3** | **Que RFC-0002 pueda seguir en pausa sin costo** | Hipótesis C nunca se implementó, las 4 preguntas del RFC nunca se respondieron (E-S1-13). La única evidencia comparativa (A vs. B) mostró resultado **idéntico** (E-S1-12) — es decir, el experimento no discriminó. |
| **T4** | **ADR-0002 (archivado automático)** | Ratificado sin ningún experimento, y su propia validación obligatoria nunca se ejecutó. |
| **T5** | **Que `FrameworkAdapter` acote el costo de un cambio a servicio** (ADR-0001) | Es la mitad no probada de un ADR aceptado. No existe adapter. |
| **T6** | **Que las derivaciones de formato del Package sean 6 y sean esas 6** | La lista de formatos y sus elementos obligatorios proviene de investigación web sobre convenciones de plataforma (2026), no de evidencia del sistema. TikTok y Reels se corrieron como uno solo (E-S2-21) por conveniencia. |
| **T7** | **Que el determinismo del Core se sostenga fuera de este caso** | E-S2-20 es 1 tema, 7 hechos, 1 Blueprint, 1 proveedor. El documento de producto lo declara honestamente; el roadmap se apoya en ello igual. |

---

## 6. Lectura general

**Lo que está bien trazado:** todos los hallazgos mecánicos del motor editorial (fidelidad, determinismo, comportamiento del pipeline, límites de Quality Review). Ahí la cadena decisión→evidencia es corta y verificable, con código ejecutado en casi todos los casos.

**Dónde se rompe la cadena:** en cuanto la afirmación pasa de "el sistema hace X" a "X le sirve a alguien". Ninguna decisión de la columna de valor tiene respaldo, porque la única fuente posible de ese respaldo — el juicio del operador — nunca se recogió.

**Patrón estructural:** las decisiones **de arquitectura** se tomaron antes de tener evidencia (los 2 ADR), y las decisiones **de producto** se tomaron con evidencia mecánica pero sin evidencia de valor. Son dos huecos distintos, y solo el segundo está declarado abiertamente en la documentación existente (`ATHENA_EDITORIAL_PACKAGE_DISCOVERY_REVIEW.md` §0).
