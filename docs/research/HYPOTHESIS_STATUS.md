# Hypothesis Status

- **Alcance:** todas las hipótesis que ya existen en el corpus (Spike-001, Spike-002, Discovery, roadmaps, Charter). **No se inventa ninguna hipótesis nueva.**
- **Regla:** una hipótesis solo cambia de estado por evidencia registrada en `EVIDENCE_INDEX.md`. Razonamiento de escritorio no mueve estados.
- **Estados:** `CONFIRMED` · `PARTIALLY CONFIRMED` · `NOT ENOUGH EVIDENCE` · `REFUTED`


## Research Graph

| Relación | Documentos |
|---|---|
| **Depende de** | EVIDENCE_INDEX |
| **Amplía** | NEXT_DISCOVERY_QUESTIONS |
| **Contradice** | — |
| **Reemplaza** | — |
| **Bloquea** | La promoción de cualquier hipótesis a RFC |
| **Desbloquea** | DECISION_CLOSURE_PLAN cat. 1 y 5; RESEARCH_BACKLOG |

---

## 1. Hipótesis de coordinación (RFC-0002 / Spike-001)

| Hipótesis | Primera aparición | Evidencia posterior | Estado actual | Qué falta demostrar |
|---|---|---|---|---|
| **A — Aggregate root unificador.** Un `EditorialSession` abarca todo el ciclo (Intake, mediación, gates, archivado) como una unidad de consistencia. | `rfc/0002-...md`, "Hipótesis candidatas" | E-S1-06 (sobrevive serializar→destruir→deserializar, **favorece A**); E-S1-11 (Knowledge Mediation nunca necesitó `sessionRef`, **debilita A levemente**); E-S1-12 (resultado idéntico a B) | **NOT ENOUGH EVIDENCE** | Que sostenga el flujo **completo** (solo se corrieron los pasos 6-11 de 17); que no termine cacheando contenido editorial ajeno (criterio de descarte inmediato del §4 del work package, nunca puesto a prueba); comportamiento bajo concurrencia — el caso de prueba es secuencial, y el propio work package marca esto como resultado ambiguo por diseño. |
| **B — Bounded contexts independientes, coordinados solo por eventos.** Sin ningún objeto que represente "la sesión completa". | `rfc/0002-...md`, "Hipótesis candidatas" | E-S1-10 (sobrevive la misma interrupción, **favorece B**); E-S1-11 (**favorece B** — menos acoplamiento alcanzó igual); E-S1-12 (resultado idéntico a A) | **NOT ENOUGH EVIDENCE** | La condición de carrera reproducible que la refutaría (§4: mismo caso archivado dos veces, o un `KnowledgeReviewDecided` procesado tarde) **nunca se buscó** — el caso corre en un solo hilo. El propio work package advierte que "no se rompió" bajo esas condiciones no es evidencia de seguridad. |
| **C — Aggregate mínimo de identidad.** Solo correlaciona Ids y timestamps, sin estado enriquecido. | `rfc/0002-...md`, "Hipótesis candidatas" | **Ninguna.** Nunca implementada (E-S1-13). | **NOT ENOUGH EVIDENCE** | Todo. No existe un solo dato sobre C. |
| **Cuarta hipótesis (no anticipada).** El work package obliga a documentarla si ninguna de las tres se sostiene. | `spikes/0001-.../README.md` §5, "Regla de cierre" | Ninguna | **NOT ENOUGH EVIDENCE** | No aplicable todavía — solo se activa si A/B/C se agotan, y ninguna llegó a agotarse. |

### Observación estructural sobre A/B/C

E-S1-12 es el hallazgo más importante de Spike-001 y el menos citado en documentos posteriores: **A y B produjeron un resultado byte-idéntico** — mismo trace, mismo `Lifecycle` final. El experimento comparó dos hipótesis y no las discriminó. La única diferencia observada (E-S1-11, B necesita menos acoplamiento) es un dato de elegancia interna, no de comportamiento.

Sumado al tercer eje que el propio log incorporó (*"¿cómo cambia esto la capacidad de producir mejores guiones?"* → **"todavía es imposible saberlo"** para las dos), esto significa que Spike-001, hasta donde llegó, **no produjo evidencia de producto de ningún tipo**. Está declarado honestamente en el propio log; se registra aquí porque es fácil de perder de vista al leer solo los documentos de cierre.

---

## 2. Hipótesis de producto (Spike-002)

| Hipótesis | Primera aparición | Evidencia posterior | Estado actual | Qué falta demostrar |
|---|---|---|---|---|
| **H-P1 — Athena v1 puede transformar una intención editorial humana en un borrador significativamente útil, manteniendo fidelidad factual y reduciendo trabajo manual.** | `spikes/0002-.../README.md` §2 | **Dimensión mecánica:** E-S2-01, E-S2-09 (fidelidad 1.00 en ambos casos, WritingQuality 0.98/0.88). **Dimensión de utilidad:** ninguna (E-S2-07, E-S2-26). **Alcance:** solo 1 de 3 casos corrido (E-S2-29). | **NOT ENOUGH EVIDENCE** | Los Casos 2 y 3. La evaluación humana 7.3/7.4. El propio criterio del work package (≥2 de 3 casos en Nivel 1) es **imposible de cumplir hoy**: solo existe 1 caso, y ni ese alcanzó Nivel 1 porque Nivel 1 requiere el juicio del operador. |

**Nota crítica sobre H-P1:** el work package §2 declara explícitamente que *pipeline sin errores*, *tests en verde* y *Quality Review aprobando* **no constituyen evidencia de éxito por sí solos** — son precondición. Toda la evidencia acumulada de H-P1 hasta hoy pertenece exactamente a esas tres categorías excluidas.

---

## 3. Hipótesis de producto (Discovery / Editorial Package)

| Hipótesis | Primera aparición | Evidencia posterior | Estado actual | Qué falta demostrar |
|---|---|---|---|---|
| **El núcleo razonado se mantiene consistente entre formatos sin estado compartido.** | `editorial-package-validation-design.md` §3 (como pregunta metodológica abierta) | E-S2-20 (Angle y 7 Claims idénticos en 5 corridas independientes), E-S2-28 | **PARTIALLY CONFIRMED** | Que se sostenga con Knowledge más ambiguo, más Claims en conflicto, otros temas, otros Blueprints, otro proveedor LLM. La evidencia es **1 tema, 7 hechos, 1 Blueprint, 1 proveedor**. |
| **"One reasoning, multiple expressions" es una propiedad del resultado, no de la ejecución.** | `..._PRODUCT_DEFINITION.md` §5.3 | E-S2-20 + E-S2-28 (se razonó 5 veces y el principio se cumplió) | **CONFIRMED** | Nada, dentro del alcance observado. La afirmación es sobre lo que se observó, y se observó. |
| **La fidelidad al Core basta para que una expresión sea buena.** | Supuesto implícito, nunca escrito como hipótesis | E-S2-23 (Shorts: 1.00 e inutilizable) | **REFUTED** | — Refutada por contraejemplo. Es la única refutación limpia de todo el corpus. |
| **La compresión del formato predice el fallo de fidelidad.** | `editorial-package-validation-results.md`, "hipótesis de trabajo antes de correr el experimento" | E-S2-22 (Shorts, el más comprimido, aprobó; Blog, el menos comprimido, falló) | **REFUTED** | — Refutada por la evidencia que buscaba confirmarla. La variable real resultó ser la tensión narrativa entre Claims. |
| **El Package reduce el trabajo del creador frente a producir N formatos a mano.** | `ATHENA_EDITORIAL_PACKAGE.md` §5; `..._PRODUCT_DEFINITION.md` D5 | **Ninguna** (E-S2-26) | **NOT ENOUGH EVIDENCE** | Todo. Es la hipótesis central del producto y la que menos evidencia tiene. |
| **El Package mantiene la identidad del creador** (D6-externa). | `editorial-package-validation-design.md` §4 ("¿representa mi identidad?") | **Ninguna** (E-S2-26) | **NOT ENOUGH EVIDENCE** | Todo. Solo el creador puede juzgarlo; nunca se le preguntó. |
| **El blog funciona como canal editorial de primera clase.** | `ATHENA_EDITORIAL_PACKAGE.md` §6; `..._PRODUCT_DEFINITION.md` §6.2 | E-S2-21 (fue el único formato largo rechazado) | **NOT ENOUGH EVIDENCE** | Que el blog pueda producirse de forma confiable. La única evidencia disponible apunta en contra, no a favor. |
| **El blog como fuente primaria de los derivados (opción C).** | `ATHENA_EDITORIAL_PACKAGE.md` §6, etapa 3 | E-S2-21 (el blog falló y las otras 3 derivaciones aprobaron igual, porque son independientes) | **REFUTED** | — La independencia entre expresiones salvó el 60% del Package; hacer del blog la fuente lo habría propagado. |
| **Los formatos largos manejan peor los Claims en tensión que los cortos.** | `editorial-package-validation-results.md`, "Hallazgo nuevo" | E-S2-22 (observado dos veces: Blog rechazado, Shorts aprobado) | **PARTIALLY CONFIRMED** | Una explicación. El patrón se observó pero nadie sabe por qué. Con 1 corrida y 2 puntos de datos, podría ser coincidencia. |
| **TikTok y Reels son formatos distintos.** | `..._PRODUCT_DEFINITION.md` §3, §7 P4 | Ninguna — se corrieron como uno solo (E-S2-21) | **NOT ENOUGH EVIDENCE** | Una corrida que los separe. |

---

## 4. Hipótesis de conocimiento (AKE)

| Hipótesis | Primera aparición | Evidencia posterior | Estado actual | Qué falta demostrar |
|---|---|---|---|---|
| **La frescura del Knowledge determina la utilidad real del resultado, y el sistema no puede detectarlo.** | `case-01b-...-2026.md` (observación de Mario antes de correr 1B) | E-S2-10, E-S2-11 (1A y 1B: misma fidelidad 1.00, utilidad materialmente distinta) | **CONFIRMED** | Nada dentro de su alcance. La comparación 1A vs. 1B aisló limpiamente la variable. |
| **Lo que AKE debe resolver es mantener hechos vigentes, no solo llenar huecos.** | `case-01b-...-2026.md`, "Tiempo adicional" | E-S2-12 (refrescar ~15-20 min ≈ crear ~20-25 min; nada reduce ese costo con el tiempo) | **PARTIALLY CONFIRMED** | Que el costo se mantenga en temas distintos y con más hechos. Es 1 medición sobre 1 tema. La inferencia "por lo tanto AKE debería enfocarse ahí" es razonamiento, no medición. |
| **Studio puede operar sin AKE en su primera versión** (el operador aporta conocimiento a mano). | `PRD §11` (etiquetado **Verified**) | E-S2-06, E-S2-12 (los 3 experimentos de Spike-002 corrieron con Knowledge 100% manual) | **CONFIRMED** | Nada — confirmado por ejecución repetida. Lo que **no** está demostrado es que sea *tolerable* para un usuario real: 20-25 min de preparación manual por caso nunca fue evaluado como carga aceptable. |

---

## 5. Hipótesis del Charter (nunca sometidas a experimento)

Se listan porque el encargo pide recorrer también el Charter. Ninguna es un hueco de rigor — son mandatos, no conjeturas. Se registran para que nadie las lea como conclusiones validadas.

| Hipótesis | Primera aparición | Evidencia posterior | Estado actual | Qué falta demostrar |
|---|---|---|---|---|
| Un operador debería poder usar todo el ecosistema desde una sola aplicación. | `PROJECT_CHARTER.md`, Vision | Ninguna | **NOT ENOUGH EVIDENCE** (mandato) | Que exista Studio. |
| Studio puede orquestar sin absorber juicio editorial. | `PROJECT_CHARTER.md`, Core Principle | Ninguna | **NOT ENOUGH EVIDENCE** (mandato) | La primera decisión de diseño real que lo ponga en tensión. Ya hay una candidata: ¿elegir qué formatos incluye un Package es orquestación o decisión editorial? |
| Studio debería seguir siendo reemplazable en principio. | `PROJECT_CHARTER.md`, Success Criteria | Ninguna | **NOT ENOUGH EVIDENCE** (mandato) | Que exista Studio. |
| Hacer el Approval Gate rápido no lo debilita. | `PROJECT_CHARTER.md`, Human in the Loop | Ninguna — **ningún Approval Gate fue jamás resuelto** (E-S2-08) | **NOT ENOUGH EVIDENCE** | Un solo gate resuelto por un humano, en cualquier condición. |

---

## 6. Recuento

| Estado | Cantidad | Cuáles |
|---|---|---|
| **CONFIRMED** | 3 | "One reasoning" como propiedad del resultado; frescura del Knowledge invisible a la fidelidad; Studio puede operar sin AKE. |
| **PARTIALLY CONFIRMED** | 4 | Consistencia del Core sin estado compartido; alcance de AKE; formatos largos vs. tensión narrativa; (implícitamente) las 3 capas del Package. |
| **NOT ENOUGH EVIDENCE** | 13 | Todas las de coordinación (A/B/C + cuarta), H-P1, ahorro de trabajo, identidad, blog como canal, TikTok/Reels, y las 4 del Charter. |
| **REFUTED** | 3 | "Fidelidad ⇒ publicable"; "compresión predice el fallo"; "blog como fuente primaria (opción C)". |

**Observación:** las 3 refutaciones son los hallazgos más valiosos del corpus, y las tres fueron **inesperadas** — ninguna se buscó deliberadamente. Las dos primeras contradijeron supuestos que nadie había escrito; la tercera contradijo una opción que un documento de producto anterior daba por viable. Esto sugiere que el corpus produce mejor evidencia cuando ejecuta que cuando planifica.

**Contrapeso honesto:** ninguna de las 13 hipótesis en `NOT ENOUGH EVIDENCE` llegó a ese estado por un experimento que fallara. Llegaron por experimentos que **no se corrieron** (Hipótesis C, Casos 2 y 3) o por evaluaciones que **no se completaron** (7.3/7.4, Sección 4). Eso es un problema distinto y más fácil de resolver que la falta de evidencia genuina.

---

## 7. Costo, riesgo y clasificación operativa

*Añadido en CP-001, Bloque 3. Las secciones anteriores registran **qué sabemos**; ésta registra **qué costaría saber el resto y qué pasa si no lo sabemos**.*

**Escala de costo:** *Nulo* (solo escribir) · *Bajo* (horas, sin código nuevo) · *Medio* (un experimento acotado) · *Alto* (trabajo de otro repo o varias corridas) · *Externo* (fuera del control de este proyecto).

### 7.1 Matriz

| Hipótesis | Evidencia existente | Evidencia faltante | Costo | Riesgo de no obtenerla | Prioridad real |
|---|---|---|---|---|---|
| **El Package ahorra trabajo** | Ninguna | Evaluación humana ya recogible | **Nulo** | **Máximo** — todo el producto se apoya en esto | **1** |
| **El resultado representa la identidad** | Ninguna | Idem, mismo acto | **Nulo** | Alto — D6-externa no es automatizable | **2** |
| **Alguna pieza es publicable** | Ninguna | Resolver un Approval Gate | **Nulo** | Alto — Human in the Loop nunca se cerró | **3** |
| **Studio puede operar sin AKE** (¿tolerable?) | E-S2-06, E-S2-12 — funciona; nadie preguntó si se acepta | Juicio del operador sobre 20-25 min/caso | **Nulo** (mismo acto) | Alto — si es intolerable, AKE deja de ser Fase 4 y pasa a bloqueante | **4** |
| **A / B / C** (coordinación) | E-S1-06, E-S1-10, E-S1-11, E-S1-12 | La falsación nunca ejecutada; C sin implementar | **Medio** | Alto — se decidirá por default de implementación (RG-22) | **5** |
| **Consistencia del Core fuera de este caso** | E-S2-20 (1 tema, 7 hechos, 1 proveedor) | Otro tema, más conflictos, u otro Blueprint | **Medio** | **Máximo** — es el hallazgo de menor confianza sosteniendo la consecuencia más grande | **6** |
| **Lo observado es Athena y no Gemini** | Ninguna (variable nunca aislada) | Re-correr un caso existente con otro proveedor | **Bajo** | Alto — contamina la confianza en todo hallazgo generativo | **7** |
| **H-P1** | E-S2-01, E-S2-09 (solo dimensión mecánica) | Casos 2 y 3 + evaluación humana | **Alto** | Medio — puede cerrarse como "ambigua" con lo que hay | **8** |
| **Formatos largos manejan peor la tensión** | E-S2-22 (2 puntos, 1 corrida) | Una repetición del patrón, o una explicación | **Medio** | Medio — afecta al blog, el canal elegido | **9** |
| **El blog funciona como canal** | E-S2-21 (evidencia **en contra**) | Una corrida donde el blog no falle | **Medio** | Medio | **10** |
| **AKE debe atacar vigencia, no huecos** | E-S2-12 (confianza baja) | La medición repetida en otro tema | **Medio** | Medio — sostiene una redefinición completa de un sistema | **11** |
| **TikTok y Reels son dos formatos** | Ninguna | Una corrida que los separe | **Bajo** | Bajo | **12** |
| **Las 4 del Charter** | Ninguna | Que exista Studio | **Externo** | Bajo — son mandatos, no conjeturas | **13** |

### 7.2 Clasificación en las cinco categorías

**Listas para cerrarse — no falta evidencia, falta escribir el veredicto:**

- Las tres ya `REFUTED`: "fidelidad ⇒ publicable", "la compresión predice el fallo", "el blog como fuente primaria (C)". Están refutadas y ningún documento las declara cerradas formalmente.
- "One reasoning es propiedad del resultado, no de la ejecución" — `CONFIRMED` dentro de su alcance, sin nada pendiente.
- "La frescura del Knowledge es invisible a la fidelidad" — `CONFIRMED`, comparación controlada limpia.
- **H-P1 puede cerrarse hoy como *ambigua***, que es exactamente uno de los tres veredictos que su propio work package contempla. No hace falta correr los Casos 2 y 3 para eso.

**Necesitan evaluación humana — y nada más:**

- El Package ahorra trabajo · representa la identidad · alguna pieza es publicable · aportar Knowledge a mano es tolerable.
- **Las cuatro se responden con un solo acto.** Costo nulo, riesgo máximo. Es la concentración más extrema de valor por esfuerzo de todo el corpus.

**Necesitan un experimento:**

- Consistencia del Core fuera de este caso (P1 real, pese a figurar sexta por dependencia).
- Athena vs. Gemini — el más barato de este grupo: re-correr un caso que ya existe.
- Formatos largos vs. tensión narrativa · el blog como canal · TikTok/Reels · vigencia como alcance de AKE.

**Probablemente innecesarias:**

- **Hipótesis C.** A y B produjeron resultados idénticos (E-S1-12); no hay motivo para creer que C discrimine donde las otras dos no lo hicieron. Implementarla probablemente confirme lo que ya se sabe: que el caso de prueba no distingue modelos de coordinación. El cierre honesto de Spike-001 no requiere C.
- **Los Casos 2 y 3 de Spike-002 como vía para validar H-P1.** El Caso 1 ya demostró la dimensión mecánica y nunca fue evaluado en la dimensión que importa. Correr dos casos más produciría más evidencia mecánica y cero evidencia de valor. **El cuello de botella no es la cantidad de casos.**

**Probablemente imposibles de demostrar con el diseño actual:**

- **Las cuatro hipótesis del Charter.** No son falsables mientras Studio no exista; son mandatos, y está bien que lo sean.
- **"Hacer el Approval Gate rápido no lo debilita".** Requeriría comparar un gate rápido contra uno lento con el mismo operador, sabiendo que el operador ya conoce la hipótesis. Metodológicamente frágil por construcción.
- **La mitad externa de D6 ("¿esto suena a mí?").** No es que falte instrumentación: es un juicio que solo el creador puede emitir, y el propio Product Definition lo declara no automatizable. Se puede *recoger*, nunca *demostrar*.

### 7.3 La conclusión operativa

**Cuatro hipótesis de costo nulo y riesgo máximo se responden con un solo acto.** Seis hipótesis más caras están, en cambio, sobre-representadas en los roadmaps.

Y dos de las hipótesis que más trabajo tienen asignado por delante — la Hipótesis C y los Casos 2/3 — son las que este análisis clasifica como **probablemente innecesarias**. Cerrarlas por decisión, en vez de ejecutarlas, liberaría el corpus sin perder información.
