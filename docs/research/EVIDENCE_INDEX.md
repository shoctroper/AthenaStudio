# Evidence Index — Spike-001 + Spike-002

- **Propósito:** tabla única de todos los hallazgos importantes producidos por Spike-001 y Spike-002. **Consolidación, no interpretación.**
- **Regla:** cada fila registra lo que el documento origen dice, no lo que se concluye de ello. Cuando este índice agrega algo (una etiqueta de estado), lo hace explícito y acotado.
- **No modifica:** ningún documento existente. Fuentes de evidencia únicamente.

## Convención de nomenclatura

- `E-S1-nn` — hallazgo de Spike-001 (Editorial Orchestration Aggregate).
- `E-S2-nn` — hallazgo de Spike-002 (Real Editorial Production Trial, incluidas sus extensiones: Casos 1A/1B, pausa guion/artículo, Editorial Package Validation).

## Convención de nivel de evidencia

| Nivel | Significado |
|---|---|
| **Código ejecutado** | Observado corriendo código real, con traza o assert. |
| **Lectura de código** | Confirmado leyendo el código fuente real, sin ejecutarlo. |
| **Medición** | Medido con reloj o contador real. |
| **Lectura documental** | Confirmado leyendo documentación de otro repo. |
| **Observación cualitativa** | Juicio del ejecutor sobre un artefacto producido; no auto-verificable. |

## Convención de estado

`CONFIRMED` · `PARTIALLY CONFIRMED` · `NOT ENOUGH EVIDENCE` · `REFUTED`


## Research Graph

| Relación | Documentos |
|---|---|
| **Depende de** | Spike-001 y Spike-002 (fuentes primarias) |
| **Amplía** | — |
| **Contradice** | — |
| **Reemplaza** | — |
| **Bloquea** | Toda conclusión derivada: si un hallazgo cae, cae lo que lo cita |
| **Desbloquea** | EVIDENCE_TRACEABILITY_MATRIX, HYPOTHESIS_STATUS, EPISTEMIC_REVIEW, RISK_REGISTER |

---

## 1. Spike-001 — Editorial Orchestration Aggregate

| ID | Documento origen | Sección | Descripción | Nivel de evidencia | Estado | Relacionado con | Hipótesis afectadas | RFC afectadas | Roadmap afectado |
|---|---|---|---|---|---|---|---|---|---|
| **E-S1-01** | `spikes/0001-.../log.md` | Etapa 1 | `EditorialRequest` se construye en Studio (Topic = idea cruda) y se entrega a `EditorialCaseOrchestrator.RunAsync` real sin adaptador que reinterprete el contrato; compiló y corrió sin fricción de tipos. | Código ejecutado | CONFIRMED | E-S2-04 | Neutral A/B/C | RFC-0001 (Framework como librería) | Studio Fase 1 |
| **E-S1-02** | `spikes/0001-.../log.md` | Etapa 1 | Con `IKnowledgeRepository` vacío, el caso llega a `Lifecycle.AwaitingKnowledge` con `ActiveHumanGate.Kind == Contribution`, `ReasoningOutput == null`, `Draft == null`. Mismo assert que el Escenario 2 propio de Framework. | Código ejecutado | CONFIRMED | — | Neutral A/B/C | — | — |
| **E-S1-03** | `spikes/0001-.../log.md` | Etapa 1 | La traza real contiene **dos** entradas `RecoveryDecided`, no una: `PlanningResolved → RecoveryDecided → KnowledgeRequestResolved → RecoveryDecided → HumanGateOpened`. | Código ejecutado | CONFIRMED | E-S1-05 | Neutral A/B/C | — | — |
| **E-S1-04** | `spikes/0001-.../log.md` | Etapa 1, Etapa 2 obs. 2 | `sessionRef` (Studio) y `EditorialCase.Id` (Framework) son identificadores independientes sin relación automática. Cualquier hipótesis debe reconciliarlos explícitamente; ninguna lo obtiene gratis. | Código ejecutado | CONFIRMED | E-S1-11 | Neutral A/B/C (confirmado en chequeo de neutralidad) | RFC-0002 | — |
| **E-S1-05** | `spikes/0001-.../log.md` | Etapa 1, fricción | `RecoveryEngine` decide `RequestMoreKnowledge` tras el primer `Unavailable`, lo que dispara `IKnowledgeEngine.RequestAsync` → `GetSupplementaryFactsAsync` **antes** de abrir el `HumanGate(Contribution)`. No documentado en el lugar donde se lo esperaría (`AssembleAsync`); apareció al ejecutar, no al leer. | Código ejecutado | CONFIRMED | E-S1-07 | Neutral A/B/C | — | — |
| **E-S1-06** | `spikes/0001-.../log.md` | Etapa 2 obs. 1 | `EditorialSessionAggregateA` sobrevive un ciclo serializar → destruir instancia → deserializar: `SessionRef`, `EditorialCaseId` y los 3 `PendingCandidates` llegan intactos. Tipo: Persistencia. | Código ejecutado | CONFIRMED | E-S1-10 | **Favorece A** | RFC-0002 | — |
| **E-S1-07** | `spikes/0001-.../log.md` | Etapa 2 obs. 3 | `ResumeAfterKnowledgeContributionAsync` persiste el aporte humano vía `SaveKnownFactAsync` — confirma ADR-0007 de Framework con código real. No documentado donde se esperaría; apareció como excepción no manejada. | Código ejecutado | CONFIRMED | E-S1-05 | Neutral A/B/C | — | — |
| **E-S1-08** | `spikes/0001-.../log.md` | Etapa 2 obs. 4 | El resume no se detiene en "gate resuelto": corre todo el resto del pipeline (`HumanGateResolved → KnowledgeAssembled → ThinkingSessionCompleted → GenerationCompleted → QualityReviewCompleted → RecoveryDecided`) en la misma llamada síncrona. Nota UX/Operación registrada aparte: un resume puede terminar abriendo otro gate antes de devolver el control. | Código ejecutado | CONFIRMED | E-S2-09 | Neutral A/B/C | — | Studio Fase 2 (UX) |
| **E-S1-09** | `spikes/0001-.../log.md` | Etapa 2 obs. 5 | Con un adaptador de Generation trivial, el caso **no** llega a `AwaitingHumanApproval`: Quality Review real detecta que el Draft no referencia Claims y Recovery reabre un gate de Contribution (`Lifecycle.Retrying`). Invalida el supuesto implícito "un accept alcanza para terminar". | Código ejecutado | CONFIRMED | E-S2-10, E-S2-19 | Neutral A/B/C | — | — |
| **E-S1-10** | `spikes/0001-.../log.md` | Etapa 3 obs. 1 | `KnowledgeMediationStore` (tabla plana, sin aggregate, correlacionada solo por `EditorialCaseId`) sobrevive el mismo ciclo de interrupción que la Hipótesis A. Tipo: Persistencia. | Código ejecutado | CONFIRMED | E-S1-06 | **Favorece B** | RFC-0002 | — |
| **E-S1-11** | `spikes/0001-.../log.md` | Etapa 3 obs. 2 | Knowledge Mediation nunca necesitó `sessionRef` en este tramo — correlacionó todo por `EditorialCaseId`. El log marca explícitamente que **no se generaliza**: el Intake sí necesita `sessionRef` antes de que exista `EditorialCase.Id`. | Código ejecutado | PARTIALLY CONFIRMED (acotado a este tramo del flujo) | E-S1-04 | **Debilita A (leve) / Favorece B** | RFC-0002 | — |
| **E-S1-12** | `spikes/0001-.../log.md` | Etapa 3 obs. 3 | El resultado de Framework fue **idéntico** entre Hipótesis A y B: mismo trace completo, mismo `Lifecycle` final. Ninguna hipótesis produjo un resultado editorial distinto. Eje producto: *todavía es imposible saberlo*. | Código ejecutado | CONFIRMED | E-S1-06, E-S1-10 | Neutral A/B | RFC-0002 | Ecosistema Fase 2 |
| **E-S1-13** | `spikes/0001-.../README.md` | Cierre | **Hipótesis C nunca se implementó.** La sección "Cierre del Spike" sigue en `(pendiente)`. Ninguna de las 4 preguntas de RFC-0002 fue respondida formalmente. | Lectura documental | NOT ENOUGH EVIDENCE | E-S1-12 | C sin evidencia alguna | **RFC-0002 sigue Proposed** | Studio Fase 1 (pausada) |

---

## 2. Spike-002 — Real Editorial Production Trial

### 2.1 Caso 1A (Knowledge 2023)

| ID | Documento origen | Sección | Descripción | Nivel de evidencia | Estado | Relacionado con | Hipótesis afectadas | RFC afectadas | Roadmap afectado |
|---|---|---|---|---|---|---|---|---|---|
| **E-S2-01** | `case-01-dominio-experto.md` | 7.2 | Pipeline completo real (Planning → Knowledge → 4 capacidades de Thinking → Generation Gemini real → Quality Review real) llega a `AwaitingHumanApproval`: `EditorialFidelityScore 1.00`, 0 findings, `WritingQuality 0.98`, 6/6 Claims citados, 2/2 disputados marcados. | Código ejecutado | CONFIRMED | E-S2-11 | H-P1 (dimensión mecánica) | — | Operationalization (premisa) |
| **E-S2-02** | `case-01-dominio-experto.md` | 7.1, 7.5 Hallazgo 1 | `EditorialRequest` (ADR-0004 de Framework) solo admite `Topic`, `SuggestedBlueprintId`, `Audience`, `Deadline`, `Angle`, `OutputMedium`. **Intención y Contexto inicial no tienen dónde vivir** — 2 de los 4 inputs obligatorios del Editorial Execution Contract nunca llegan al pipeline. | Lectura de código | CONFIRMED | E-S2-14, E-S2-15 | — | Editorial Execution Contract §1 | Athena Core v2 |
| **E-S2-03** | `case-01-dominio-experto.md` | 7.5 Hallazgo 2 | El `GeminiGenerationProvider` real de Framework (Spike-007) **rechaza sistemáticamente** contra `blueprint.feature`: `BeatIntentLost` en 100% de los Claims, `EditorialFidelityScore 0.00`. Causa: nunca fue actualizado tras Spike-012 para pedir `HonoredBeatClaimIds`. Nadie lo había corrido contra `blueprint.feature` con contenido real antes. | Código ejecutado | CONFIRMED | E-S2-04 | — | — | Athena Core v2 |
| **E-S2-04** | `case-01-dominio-experto.md` | 7.5 Hallazgo 2 | El caso rechazado quedó en `Lifecycle.Retrying` **sin ningún método del orchestrator para continuar** — `ResumeAfterKnowledgeContributionAsync` solo aplica a gates de Contribution; no existe un "ResumeAfterQualityRejection". | Lectura de código | CONFIRMED | E-S1-09, E-S2-19 | — | — | **Operationalization, prioridad 1-2** |
| **E-S2-05** | `case-01-dominio-experto.md` | 7.5 Hallazgo 3 | Tres fallos de credencial LLM encadenados antes de lograr una corrida: Gemini sin billing (`429, limit: 0` en 4 modelos), DeepSeek `Insufficient Balance`, y la familia `gemini-2.0-*` sin cuota gratuita incluso en el proyecto funcional. | Código ejecutado | CONFIRMED | — | — | — | Operationalization, prioridad 5 |
| **E-S2-06** | `case-01-dominio-experto.md` | 7.1 | Preparar los 6 KnownFacts a mano (Statement + TrustTier + Volatility + Provenance + KnownConflictIds) tomó **~20-25 minutos** de trabajo real. 100% manual — AKE no tiene código. | Medición | CONFIRMED | E-S2-12 | — | — | AKE |
| **E-S2-07** | `case-01-dominio-experto.md` | 7.3, 7.4 | **Evaluación humana no completada.** Utilidad / Corrección factual / Calidad narrativa / Trabajo requerido y la comparación contra baseline siguen en `_pendiente_`. | Lectura documental | NOT ENOUGH EVIDENCE | E-S2-24 | **H-P1 sin veredicto** | — | Ecosistema Fase 2 (bloqueada) |
| **E-S2-08** | `case-01-dominio-experto.md` | Encabezado | No se llamó `ApproveAsync`/`RejectAsync` **en ningún caso de Spike-002**. El Approval Gate sigue abierto. ⚠ **Alcance corregido 2026-07-19 (DL-001):** cierto para Spike-002, **falso a nivel ecosistema** — Spike-016 de Framework resuelve Approval Gates en tests con `ApproveAsync` de Spike-014. Lo que sigue abierto, y Framework lo declara, es *"una interfaz real de Human in the Loop"*. | Lectura documental | PARTIALLY CONFIRMED (acotado a Spike-002) | E-S2-24, DL-001 | — | Charter (Human in the Loop) | — |

### 2.2 Caso 1B (Knowledge 2025-2026)

| ID | Documento origen | Sección | Descripción | Nivel de evidencia | Estado | Relacionado con | Hipótesis afectadas | RFC afectadas | Roadmap afectado |
|---|---|---|---|---|---|---|---|---|---|
| **E-S2-09** | `case-01b-...-2026.md` | Resultado 1B | Mismo Topic/Blueprint/pipeline/proveedor, solo cambia el Knowledge (7 facts 2025-26): aprobado al primer intento, `EditorialFidelityScore 1.00`, `WritingQuality 0.88`, 7/7 Claims citados y explicados. | Código ejecutado | CONFIRMED | E-S2-01 | H-P1 (dimensión mecánica) | — | — |
| **E-S2-10** | `case-01b-...-2026.md` | ¿Se acerca más a publicable? | **La fidelidad mide "¿el Draft es fiel al Knowledge dado?", nunca "¿ese Knowledge sigue vigente?"** — 1A (2023) y 1B (2025-26) puntuaron ambos 1.00 con utilidad real materialmente distinta. Ningún mecanismo del pipeline detecta la diferencia. | Código ejecutado + Observación cualitativa | CONFIRMED | E-S2-01, E-S2-09 | — | Editorial Execution Contract §3 | AKE |
| **E-S2-11** | `case-01b-...-2026.md` | Diferencia narrativa | La diferencia narrativa (1A describe el *origen* del debate; 1B su *estado actual*) es **enteramente atribuible al Knowledge** — pipeline y Thinking no cambiaron nada. | Observación cualitativa | CONFIRMED | E-S2-10 | — | — | — |
| **E-S2-12** | `case-01b-...-2026.md` | Tiempo adicional | Actualizar Knowledge tomó **~15-20 min**, comparable a crearlo desde cero (~20-25 min). **No fue más caro, pero tampoco más barato.** Nada en Framework/AKE/Studio reduce ese costo con el tiempo. | Medición | CONFIRMED | E-S2-06 | — | — | **AKE (redefine su alcance)** |
| **E-S2-13** | `case-01b-...-2026.md` | Hallazgo 4 | `KnownConflictIds` **no distingue "disputa de veracidad" de "tensión narrativa entre dos hechos ciertos"**. Evidentiary marca ambos como `Certainty.Disputed`, produciendo frases imprecisas ("se disputa activamente si Samsung fue realmente el primero..."). | Código ejecutado + Lectura de código | CONFIRMED | E-S2-21, E-S2-22 | — | — | Athena Core v2 |
| **E-S2-14** | `case-01b-...-2026.md` | Diferencia de relevancia | **Limitación de instrumentación del propio Spike:** el harness no imprime `ClaimRelevance` (`High`/`Medium`/`Low`) por Claim, así que la comparación de relevancia entre 1A y 1B es cualitativa, no cuantitativa. | Lectura documental | CONFIRMED (como limitación) | — | — | — | Operationalization, prioridad 4 |

### 2.3 Pausa de producto — guion vs. artículo

| ID | Documento origen | Sección | Descripción | Nivel de evidencia | Estado | Relacionado con | Hipótesis afectadas | RFC afectadas | Roadmap afectado |
|---|---|---|---|---|---|---|---|---|---|
| **E-S2-15** | `product-pause-...md` | 1 | El output es un **artículo informativo, no un guion**: prosa corrida, sin título, sin hook aislado, sin marcas de ritmo/escena, sin CTA, registro escrito y no hablado. No es un defecto de ejecución — es lo que `blueprint.feature` (`DefaultOutputMedium: "feature"`) está diseñado para producir. | Observación cualitativa + Lectura de código | CONFIRMED | E-S2-16, E-S2-17 | **Reencuadra H-P1** | Editorial Execution Contract §3 | Producto |
| **E-S2-16** | `product-pause-...md` | 2, 4 | `OutputMedium` se calcula en Planning (`EditorialPlan.OutputMedium`) pero **se descarta silenciosamente antes de Generation**: `StubContextBuilder` nunca lo copia a `ContextPackage`, y `PromptBuilder.Build` ni siquiera lo recibe como parámetro. Aunque el operador lo pidiera, el resultado sería idéntico. | Lectura de código | CONFIRMED | E-S2-15 | — | — | Athena Core v2 |
| **E-S2-17** | `product-pause-...md` | 2, 4 | Los 3 Blueprints (`default`/`opinion`/`feature`) apuntan los tres a medios **escritos** (`article`/`op-ed`/`feature`). Ninguno modela un guion audiovisual. | Lectura de código | CONFIRMED | E-S2-15 | — | — | Athena Core v2 |
| **E-S2-18** | `product-pause-...md` | 2, 4 | `Draft` (`RawText` + 4 listas de trazabilidad de Claims) **no tiene ningún campo** para título, hook aislado, ni marcas de producción. Structural sí calcula un beat `Hook`, pero Prompt Builder lo usa solo como instrucción de orden, nunca como línea aislable. | Lectura de código | CONFIRMED | E-S2-15, E-S2-23 | — | — | Athena Core v2 |
| **E-S2-19** | `product-pause-...md` | 3 | La Sección 3 del Editorial Execution Contract ("Output esperado") es **genérica y nunca enumeró qué distingue un guion de un artículo** — por eso la brecha no se detectó antes: el Contract nunca definió un criterio contra el cual 1B pudiera fallar. Se propuso extenderla; **no se ejecutó**. | Lectura documental | CONFIRMED | E-S2-15 | — | **Editorial Execution Contract §3 — propuesta pendiente** | Producto |

### 2.4 Editorial Package Validation (5 derivaciones)

| ID | Documento origen | Sección | Descripción | Nivel de evidencia | Estado | Relacionado con | Hipótesis afectadas | RFC afectadas | Roadmap afectado |
|---|---|---|---|---|---|---|---|---|---|
| **E-S2-20** | `editorial-package-validation-results.md` | Consistencia del núcleo | **Angle y el conjunto completo de 7 Claims fueron idénticos en las 5 corridas independientes** de `RunAsync`, sin ningún mecanismo de estado compartido. Confirma que Planning y Thinking son deterministas mientras Knowledge y Blueprint no cambien. | Código ejecutado | CONFIRMED (1 tema, 7 hechos, 1 proveedor) | E-S1-12 | **"One reasoning, multiple expressions"** | RFC-0002 (tangencialmente) | Ecosistema Fase 2 |
| **E-S2-21** | `editorial-package-validation-results.md` | Resumen por formato | 3 de 5 derivaciones aprobaron al primer intento (YouTube long-form, Shorts, Podcast — 1.00 cada una). **2 fueron rechazadas: Blog (0.71, `BeatIntentLost` ×2) y TikTok/Reels (0.71, `ExplanationRemoved` ×2).** | Código ejecutado | CONFIRMED | E-S2-22 | Package | — | Producto |
| **E-S2-22** | `editorial-package-validation-results.md` | Hallazgo nuevo | **La compresión no predice el fallo; la tensión narrativa sí.** Shorts (el más comprimido) aprobó 1.00; Blog (el menos comprimido) fue rechazado. Ambos rechazos trazan a los **mismos 2 Claims** — los únicos que comparten `KnownConflictIds`. | Código ejecutado | CONFIRMED (1 corrida) | E-S2-13, E-S2-21 | Package | — | Producto |
| **E-S2-23** | `editorial-package-validation-results.md` | Shorts, nota de calidad | **Shorts obtuvo fidelidad 1.00 y aun así es defectuoso:** comprimió los 7 Claims en 55s donde la instrucción permitía usar 1-2; "se lee denso y acelerado". **Quality Review no penaliza esto — mide fidelidad, no ritmo ni naturalidad del habla.** | Observación cualitativa | CONFIRMED | E-S2-25 | **Refuta "fidelidad ⇒ publicable"** | Editorial Execution Contract §3 | Producto |
| **E-S2-24** | `editorial-package-validation-results.md` | Podcast, hallazgo adicional | El CTA del podcast inventó *"nuestro repositorio en GitHub"* — recurso no respaldado por ningún KnownFact ni solicitado. **Quality Review no lo detecta: los campos CTA/hashtags/ideas visuales quedan fuera del sistema de fidelidad basado en Claims.** | Código ejecutado | CONFIRMED | E-S2-23 | Package (Publishing Metadata) | — | Athena Core v2 |
| **E-S2-25** | `editorial-package-validation-results.md` | Resumen por formato | Blog y TikTok/Reels quedaron en `Lifecycle.Retrying` **sin camino de reanudación** — 2 de 5 derivaciones inaccesibles (40% del Package). Mismo hallazgo que E-S2-04, ahora con impacto de producto medible. No se reintentó ninguna. | Código ejecutado | CONFIRMED | E-S2-04, E-S1-09 | — | — | **Operationalization, prioridad 1-2** |
| **E-S2-26** | `editorial-package-validation-results.md` | Evaluación humana | **Sección 4 (¿lo publicaría? ¿podría grabarlo? corrección 0-5? ¿representa identidad? ¿ahorró tiempo?) en blanco para las 5 derivaciones.** | Lectura documental | NOT ENOUGH EVIDENCE | E-S2-07 | **Package sin validar** | — | Ecosistema Fase 2 (bloqueada) |
| **E-S2-27** | `editorial-package-validation-results.md` | Autocorrección | Registro honesto: durante el experimento se reportó Blog como listo leyendo solo la cola del archivo de salida; el rechazo apareció al releer el archivo completo. Corregido antes del write-up, sin ocultar ni reformular el resultado. | Lectura documental | CONFIRMED | — | — | — | — |
| **E-S2-28** | `editorial-package-validation-results.md` | Mecanismo de ejecución | Cada derivación corrió `RunAsync` **completa e independiente**, variando solo el `IGenerationProvider` (`StudioPackageGenerationProvider`, parametrizado por formato). Sin construir ningún mecanismo de "razonar una vez, generar N veces" — por instrucción explícita. | Código ejecutado | CONFIRMED | E-S2-20 | "One reasoning" (sobre el resultado, no la ejecución) | — | — |

### 2.5 Estado formal de Spike-002

| ID | Documento origen | Sección | Descripción | Nivel de evidencia | Estado | Relacionado con | Hipótesis afectadas | RFC afectadas | Roadmap afectado |
|---|---|---|---|---|---|---|---|---|---|
| **E-S2-29** | `spikes/0002-.../README.md` | 3, 10 | **Solo se ejecutó el Caso 1 (en dos variantes, 1A/1B).** Los Casos 2 (tema técnico) y 3 (bajo conocimiento previo) nunca se corrieron. H-P1 exige ≥2 de 3 casos en Nivel 1 para validarse. | Lectura documental | NOT ENOUGH EVIDENCE | E-S2-07, E-S2-26 | **H-P1 formalmente sin veredicto** | — | Ecosistema Fase 2 |
| **E-S2-30** | `spikes/0002-.../README.md` | Cierre | La sección "Cierre del Spike" sigue en `(pendiente)`. No existe el veredicto explícito sobre H-P1, ni la lista de fricciones separada por origen, ni la recomendación final que el propio work package exige. | Lectura documental | NOT ENOUGH EVIDENCE | E-S2-29 | H-P1 | — | Todo el roadmap |
| **E-S2-31** | `case-01-dominio-experto.md`, `VENDORING.md` | 7.5 Hallazgo 2 | **Matiz sobre "Framework v1 produce contenido end-to-end":** requirió construir `StudioGeminiGenerationProvider`, un Adapter propio de Spike-002, porque el adapter real de Framework falla contra `blueprint.feature` (E-S2-03). Framework **tal como existe hoy, sin adiciones**, no completó el flujo. | Código ejecutado | PARTIALLY CONFIRMED | E-S2-03, E-S2-01 | H-P1 (precondición) | — | Operationalization (premisa) |

---

## 3. Recuento

| | Spike-001 | Spike-002 | Total |
|---|---|---|---|
| CONFIRMED | 11 | 24 | 35 |
| PARTIALLY CONFIRMED | 1 | 2 | 3 |
| NOT ENOUGH EVIDENCE | 1 | 5 | 6 |
| REFUTED | 0 | 0 | 0 |

**Nota sobre REFUTED = 0:** ninguna hipótesis formal fue refutada por evidencia. Lo más cercano es E-S2-23 (fidelidad 1.00 con resultado inutilizable), que refuta un **supuesto implícito** — "fidelidad ⇒ publicable" — que nunca estuvo escrito como hipótesis formal en ningún documento. Se registra aquí como observación, no como refutación formal.

**Nota sobre la concentración de `NOT ENOUGH EVIDENCE`:** 5 de los 6 corresponden a evaluación humana no completada o Spikes sin cerrar formalmente (E-S1-13, E-S2-07, E-S2-26, E-S2-29, E-S2-30). No son huecos de instrumentación: son huecos de decisión humana pendiente.

---

---

## 4. Confianza y consecuencias por hallazgo

*Añadido en CP-001, Bloque 4. Las columnas de arriba registran **qué** se observó; ésta registra **cuánto se puede apoyar sobre ello** y **qué se cae si el hallazgo resulta falso**.*

**Escala de confianza:**

| Nivel | Criterio |
|---|---|
| **Alta** | Código ejecutado o medición, observado más de una vez o con un assert que lo fija. Generalizable dentro de su alcance declarado. |
| **Media** | Código ejecutado o lectura de código, observado una sola vez. Cierto en lo observado; el alcance más amplio es inferencia. |
| **Baja** | Observación cualitativa, o una sola corrida sobre una sola configuración (1 tema / 1 proveedor / 1 Blueprint). |

### 4.1 Spike-001

| ID | Confianza | Por qué esa confianza | Consecuencia si fuera falso |
|---|---|---|---|
| E-S1-01 | **Alta** | Compila y corre; el contrato es verificable estáticamente. | ADR-0001 pierde su única confirmación empírica. |
| E-S1-02 | **Alta** | Mismo assert que el Escenario 2 propio de Framework — validación cruzada. | Se cae el modelo de Knowledge Gap sobre el que se apoya todo Spike-001. |
| E-S1-03 | **Alta** | Traza capturada, reproducida en las 3 etapas. | Menor: cambia la comprensión de Recovery, nada más. |
| E-S1-04 | **Alta** | Confirmado en Etapa 1 y reconfirmado en Etapa 2. | Las 3 hipótesis se simplifican: la reconciliación de Ids dejaría de ser un costo común. |
| E-S1-05 | **Media** | Una sola corrida, pero el fallo fue una excepción no manejada — inequívoco. | Menor. |
| E-S1-06 | **Media** | Un ciclo de serialización, una vez. | **Hipótesis A pierde su único punto de evidencia a favor.** |
| E-S1-07 | **Alta** | Excepción no manejada + confirma ADR-0007 de Framework de forma independiente. | Contradiría un ADR de Framework ya aceptado. |
| E-S1-08 | **Alta** | Traza completa capturada. | Cambia el diseño de UX de Human Gate (Fase 2). |
| E-S1-09 | **Alta** | Observado en Spike-001 y reproducido dos veces en Spike-002. | **Se caería la premisa de la Operationalization Phase.** |
| E-S1-10 | **Media** | Un ciclo, una vez, en un tramo del flujo. | Hipótesis B pierde su evidencia a favor. |
| E-S1-11 | **Baja** | Acotado explícitamente a los pasos 6-11; el propio log prohíbe generalizarlo. | Desaparece la única diferencia observada entre A y B. |
| E-S1-12 | **Alta** | Comparación byte a byte de dos trazas completas. | **Si A y B sí difirieran, Spike-001 tendría un resultado utilizable y RFC-0002 sería resoluble.** |
| E-S1-13 | **Alta** | Verificable leyendo el archivo. | — |

### 4.2 Spike-002

| ID | Confianza | Por qué esa confianza | Consecuencia si fuera falso |
|---|---|---|---|
| E-S2-01 | **Media** | Una corrida, un tema, un proveedor. | Se cae la mitad "Athena ya genera" de la premisa del roadmap. |
| E-S2-02 | **Alta** | Lectura del contrato real; verificable sin ejecutar. | El Editorial Execution Contract §1 sería implementable hoy. |
| E-S2-03 | **Alta** | Fallo del 100% de los Claims, reproducido antes de construir el adapter propio. | Framework no tendría un adapter roto; C-11 desaparecería. |
| E-S2-04 | **Alta** | Lectura de código + observado 3 veces en total. | **Toda la Operationalization Phase perdería su justificación.** |
| E-S2-05 | **Alta** | Tres fallos distintos, documentados con códigos de error. | Menor: desaparece un riesgo operativo. |
| E-S2-06 | **Media** | Medición real, un solo caso, un solo operador. | La carga de Knowledge dejaría de ser el cuello de botella. |
| E-S2-07 | **Alta** | Verificable leyendo el archivo. | — |
| E-S2-08 | **Alta** | Verificable leyendo el archivo. | — |
| E-S2-09 | **Media** | Una corrida. | Se debilitaría la comparación 1A/1B. |
| E-S2-10 | **Alta** | Comparación controlada: única variable cambiada, mismo score en ambos. | **AKE perdería su hallazgo más accionable.** |
| E-S2-11 | **Media** | Juicio cualitativo sobre dos Drafts. | Idem E-S2-10. |
| E-S2-12 | **Baja** | Dos mediciones, un tema, un operador, sin cronómetro estricto. | **Cambiaría el alcance propuesto para AKE (D-23).** |
| E-S2-13 | **Alta** | Lectura de código + prosa defectuosa observada + causa raíz confirmada en E-S2-22. | D-13 perdería su respaldo — hoy es la decisión de Core mejor sostenida. |
| E-S2-14 | **Alta** | Verificable leyendo el harness. | — |
| E-S2-15 | **Alta** | Seis características ausentes, enumeradas + confirmado por diseño del Blueprint. | Se cae el motivo por el que se abrió la fase de Product Discovery. |
| E-S2-16 | **Alta** | Lectura de código; verificable sin ejecutar. | Menor por sí solo; sostiene E-S2-15. |
| E-S2-17 | **Alta** | Lectura de código. | Idem. |
| E-S2-18 | **Alta** | Lectura de código. | Se caería parte de la capa Publishing Metadata como concepto. |
| E-S2-19 | **Alta** | Verificable leyendo el Contract. | C-07 desaparecería. |
| E-S2-20 | **Baja** | Cinco corridas, **pero 1 tema, 7 hechos, 1 Blueprint, 1 proveedor.** El propio documento lo declara. | **Se cae "one reasoning, multiple expressions" y con él la viabilidad del Package.** El hallazgo más importante del corpus es también uno de los menos generalizables. |
| E-S2-21 | **Media** | Una corrida de 5 formatos, resultados inequívocos. | Se caería la evidencia que descarta el blog como fuente primaria. |
| E-S2-22 | **Baja** | Dos puntos de datos en una sola corrida. Podría ser coincidencia. | D-13 y D-16 perderían su motivación; la causa de los rechazos sería otra. |
| E-S2-23 | **Media** | Juicio cualitativo, pero **basta un contraejemplo para refutar una implicación universal.** | **Volvería a valer "fidelidad ⇒ publicable" y las dimensiones D3-D7 perderían su motivo de existir.** |
| E-S2-24 | **Alta** | El recurso inventado es verificable; su ausencia en los KnownFacts también. | P8 dejaría de ser la pregunta más urgente del Product Definition. |
| E-S2-25 | **Alta** | Dos derivaciones, estado final capturado. | Idem E-S2-04. |
| E-S2-26 | **Alta** | Verificable leyendo el archivo. | — |
| E-S2-27 | **Alta** | Registrado por quien cometió el error. | — |
| E-S2-28 | **Alta** | Decisión de diseño del experimento, documentada antes de ejecutar. | E-S2-20 perdería su valor: si hubiera habido estado compartido, la consistencia sería trivial. |
| E-S2-29 | **Alta** | Verificable leyendo el work package. | — |
| E-S2-30 | **Alta** | Verificable leyendo el archivo. | — |
| E-S2-31 | **Media** | Inferencia sobre E-S2-03 y E-S2-01. | C-11 desaparecería. |

### 4.3 Los hallazgos de los que más cuelga el proyecto

Cruzando confianza con consecuencias, cuatro hallazgos concentran el riesgo:

| ID | Confianza | Qué se cae con él | Lectura |
|---|---|---|---|
| **E-S2-20** | **Baja** | El Package entero como concepto viable | **La asimetría más incómoda del corpus:** el hallazgo que habilita el producto es el menos generalizable. Cinco corridas suenan a mucho; una configuración es poco. |
| **E-S2-04 / E-S2-25** | **Alta** | La premisa de la Operationalization Phase | Bien sostenido: observado 3 veces, en 2 Spikes, por 2 vías distintas. La fase siguiente descansa sobre terreno firme. |
| **E-S2-23** | **Media** | Las dimensiones D3-D7 de "publicable" | Confianza media basta: un contraejemplo refuta una implicación universal aunque sea cualitativo. |
| **E-S2-12** | **Baja** | El alcance propuesto para AKE | Dos mediciones informales sostienen una redefinición completa del propósito de un sistema. |

---

## Separación explícita

Este documento consolida. No interpreta, no decide, no propone. Las lecturas derivadas de este índice viven en `EVIDENCE_TRACEABILITY_MATRIX.md`, `HYPOTHESIS_STATUS.md`, `CONTRADICTION_ANALYSIS.md` y `EPISTEMIC_REVIEW.md`.
