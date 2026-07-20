# AthenaStudio — Índice y mapa de navegación

> ## Estado del proyecto: **PAUSED** desde 2026-07-19
>
> Studio deja de producir Discovery hasta que AthenaOS complete la definición del ecosistema. **Pausado no es abandonado.**
>
> **Motivo:** la evidencia demostró que el siguiente riesgo no es técnico sino de **ownership y límites entre proyectos**. AthenaFramework ya implementó gran parte de la Operationalization (Spikes 013/014/015), y cuatro de las cinco prioridades que Studio había planificado como fase siguiente ya estaban construidas. Ver `research/DISCOVERY_LOG.md` DL-001.
>
> **Qué significa en la práctica:** no se abren RFC ni ADR, no se diseñan capacidades, no se proponen arquitecturas, no se abren Spikes. Studio consolida lo que tiene y queda listo para construir.
>
> **Qué desbloquea la reanudación:** que AthenaOS responda quién posee los cuatro vacíos del ecosistema (`research/ATHENA_OS_DISCOVERY.md` §4).

**Última actualización:** 2026-07-19 · **Documentos:** 27 en el repo + 21 en `docs/research/`

---

## 1. Por dónde empezar, según qué necesites

| Si querés… | Leé, en este orden |
|---|---|
| **Entender qué es Studio en 10 minutos** | `PROJECT_CHARTER.md` → `docs/prd/PRD.md` §1-3 |
| **Saber qué se sabe realmente y con qué respaldo** | `docs/research/RESEARCH_SUMMARY.md` (3 páginas) |
| **Saber qué decidir y qué no** | `docs/research/DECISION_CLOSURE_PLAN.md` |
| **Empezar a construir** | `docs/BUILD_READINESS.md` → `docs/architecture/ARCHITECTURE.md` → `planning/adr/` |
| **Entender el producto** | `docs/product/ATHENA_EDITORIAL_PACKAGE_PRODUCT_DEFINITION.md` (canónico) |
| **Retomar un Spike** | `planning/spikes/README.md` → el work package → su `log.md` |
| **Auditar el corpus** | `docs/research/EVIDENCE_INDEX.md` → `CONTRADICTION_ANALYSIS.md` → `EPISTEMIC_REVIEW.md` |
| **Saber qué investigar después** | `docs/research/RESEARCH_BACKLOG.md` |

**Trampa conocida:** buscar "qué es el Editorial Package" lleva por nombre a `ATHENA_EDITORIAL_PACKAGE.md`, que **está superado en dos puntos**. El canónico es `..._PRODUCT_DEFINITION.md`.

---

## 2. Fundacionales

| Documento | Qué responde | Estado |
|---|---|---|
| [`PROJECT_CHARTER.md`](../PROJECT_CHARTER.md) | Qué es Studio, qué nunca hará | **Vigente** · protegido |
| [`docs/prd/PRD.md`](prd/PRD.md) | Qué debe hacer, con etiquetas Verified/Provisional/Unknown | **Vigente**, con §12 desactualizado |
| [`docs/architecture/ARCHITECTURE.md`](architecture/ARCHITECTURE.md) | Forma y responsabilidades (v0.1, Provisional) | **Vigente** |

**Autoridad:** Charter → PRD → Architecture → RFC → ADR. Ningún documento de `research/` tiene autoridad sobre estos; son análisis, no decisiones.

---

## 3. Producto

| Documento | Qué responde | Estado |
|---|---|---|
| [`EDITORIAL_EXECUTION_CONTRACT.md`](product/EDITORIAL_EXECUTION_CONTRACT.md) | Qué aporta el operador, qué recibe | **Vigente con advertencia** — §3 "Output publicable" produce falsos positivos (C-07) |
| [`ATHENA_EDITORIAL_PACKAGE.md`](product/ATHENA_EDITORIAL_PACKAGE.md) | Concepto original del Package | **Superado en 2 puntos** (C-09) — histórico |
| [`ATHENA_EDITORIAL_PACKAGE_PRODUCT_DEFINITION.md`](product/ATHENA_EDITORIAL_PACKAGE_PRODUCT_DEFINITION.md) | 3 capas, 7 dimensiones, 18 preguntas | **CANÓNICO** |
| [`ATHENA_EDITORIAL_PACKAGE_DISCOVERY_REVIEW.md`](product/ATHENA_EDITORIAL_PACKAGE_DISCOVERY_REVIEW.md) | Cierre de Discovery: 19 confirmados, 9 hipótesis, reparto | **Vigente**, con C14 matizado por C-11 |

---

## 4. Planificación

| Documento | Estado |
|---|---|
| [`planning/roadmap.md`](../planning/roadmap.md) | **Subordinado** al roadmap de ecosistema |
| [`planning/ATHENA_ECOSYSTEM_ROADMAP.md`](../planning/ATHENA_ECOSYSTEM_ROADMAP.md) | **Premisa refutada** — 4 de 5 prioridades ya implementadas en Framework (DL-001). Nota de corrección al inicio |
| [`planning/backlog.md`](../planning/backlog.md) | **Actualizado** 2026-07-19 |
| [`planning/rfc/0001-integration-protocol.md`](../planning/rfc/0001-integration-protocol.md) | `Proposed`, promovido en 2/3 partes. Estado desactualizado (C-14) |
| [`planning/rfc/0002-editorial-session-aggregate.md`](../planning/rfc/0002-editorial-session-aggregate.md) | `Proposed`, **congelado**. No puede responder al invariante posterior (C-04) |
| [`planning/adr/0001-framework-integration-mode.md`](../planning/adr/0001-framework-integration-mode.md) | `Accepted`. Confirmado a medias — `FrameworkAdapter` nunca existió |
| [`planning/adr/0002-automated-archiving-vs-manual-discipline.md`](../planning/adr/0002-automated-archiving-vs-manual-discipline.md) | `Accepted` **sin ninguna evidencia**; su validación obligatoria nunca corrió |

---

## 5. Spikes

Ver [`planning/spikes/README.md`](../planning/spikes/README.md) para el detalle por etapa.

| Spike | Estado | Deuda |
|---|---|---|
| **001 — Editorial Orchestration Aggregate** | **Pausado, sin veredicto** | Hipótesis C nunca implementada · Falsification Strategy nunca ejecutada · cierre `(pendiente)` |
| **002 — Real Editorial Production Trial** | **Abierto, sin veredicto** | Casos 2 y 3 nunca corridos · evaluación humana en blanco · cierre `(pendiente)` |

**Ambos pueden cerrarse hoy** con la evidencia existente. Ver `research/DECISION_CLOSURE_PLAN.md` Categoría 1.

---

## 6. Research (21 documentos)

Análisis, no decisiones. Cada uno declara su Research Graph.

**Evidencia:** `EVIDENCE_INDEX.md` (44 hallazgos, con confianza y consecuencias) · `EVIDENCE_TRACEABILITY_MATRIX.md` · `HYPOTHESIS_STATUS.md` (con costo, riesgo y clasificación operativa)

**Auditoría:** `CONTRADICTION_ANALYSIS.md` (C-01…16) · `EPISTEMIC_REVIEW.md` (metodológicas, temporales, epistemológicas + alineación conclusión/evidencia) · `METHODOLOGY_AUDIT.md` · `DOCUMENTATION_AUDIT.md` · `DUPLICATED_KNOWLEDGE.md`

**Mapas:** `ATHENA_KNOWLEDGE_GRAPH.md` (dominio) · `CORPUS_DEPENDENCY_GRAPH.md` (documentos) · `FUTURE_DECISION_MAP.md` (D-01…29)

**Planificación de investigación:** `DISCOVERY_LOG.md` (permanente) · `RESEARCH_BACKLOG.md` (RB-01…24) · `NEXT_DISCOVERY_QUESTIONS.md` (Q-01…18) · `CLOSURE_MAP.md` · `DECISION_CLOSURE_PLAN.md` · `RISK_REGISTER.md` (RG-01…26)

**Ecosistema:** `ATHENA_OS_DISCOVERY.md`

**Estado de Studio:** `BUILD_READINESS.md` · `PENDING_ECOSYSTEM_REVIEW.md`

---

## 7. Mapa de dependencias — versión corta

```
PROJECT_CHARTER ──▶ PRD ──▶ ARCHITECTURE ──▶ RFC-0001 ──▶ ADR-0001/0002
                     │            │
                     │            └──▶ RFC-0002 ──▶ Spike-001 (pausado)
                     │
EDITORIAL_EXECUTION_CONTRACT ──▶ Spike-002 (abierto)
                                     │
                                     ▼
                         PACKAGE ──▶ PRODUCT_DEFINITION ──▶ DISCOVERY_REVIEW
                                                                  │
                                                                  ▼
                                                    ECOSYSTEM_ROADMAP (premisa refutada)
                                                                  │
                                              docs/research/ (21) ◀┘
```

**Punto único de fallo:** `EDITORIAL_EXECUTION_CONTRACT.md` — grado entrante 6, referencia de evaluación de ambos Spikes, con §3 demostradamente insuficiente. Mitigado con una advertencia; no resuelto.

**Subgrafo desconectado:** los cuatro documentos de Spike-001 no tienen dependencias entrantes desde fuera del propio Spike. Su hallazgo central (A ≡ B) no llegó a ningún documento posterior salvo `research/`.

Detalle completo: `research/CORPUS_DEPENDENCY_GRAPH.md`.

---

## 8. Deuda documental abierta

| # | Deuda | Dónde | Estado |
|---|---|---|---|
| 1 | §3 del Contract define "publicable" de forma insuficiente | `product/EDITORIAL_EXECUTION_CONTRACT.md` | **Mitigada** con advertencia; extensión pendiente |
| 2 | Package concept superado en 2 puntos | `product/ATHENA_EDITORIAL_PACKAGE.md` | **Mitigada** con nota de superseding |
| 3 | Backlog describía un estado inexistente | `planning/backlog.md` | **Resuelta** |
| 4 | Índice de Spikes no conocía Spike-002 | `planning/spikes/README.md` | **Resuelta** |
| 5 | Premisa del roadmap de ecosistema refutada | `planning/ATHENA_ECOSYSTEM_ROADMAP.md` | **Mitigada** con nota; replanteo pendiente (decisión del stakeholder) |
| 6 | RFC-0002 no puede responder al invariante posterior | `planning/rfc/0002-...md` | **Abierta** — congelado, requiere decisión |
| 7 | RFC-0001 dice `Proposed` con 2/3 promovido | `planning/rfc/0001-...md` | **Abierta** — cosmética |
| 8 | PRD §12 "Métricas: Unknown" desactualizado | `docs/prd/PRD.md` | **Abierta** — protegido |
| 9 | Sin mapeo entre 5 métricas y 7 dimensiones | `product/` | **Abierta** |
| 10 | Alcance real de Quality Review repartido en 5 documentos | transversal | **Abierta** — RB-07 |
| 11 | Los 4 Spike closures en `(pendiente)` | ambos work packages | **Abierta** — ejecutable hoy |

Propuestas de consolidación: `research/DOCUMENTATION_AUDIT.md` §8.

---

## 9. Convenciones del repo

- **Autoridad:** Charter → PRD → Architecture → RFC → ADR. `research/` no tiene autoridad.
- **Nunca sobrescribir en silencio.** Una corrección es una entrada nueva que referencia a la anterior. Heredado del dominio de Framework (`Provenance`).
- **Un RFC solo se promueve a ADR con evidencia empírica.** Razonamiento de escritorio no alcanza.
- **Framework First** en todo Spike — ver `planning/spikes/README.md`.
- **Etiquetas epistémicas:** Verified / Provisional / Unknown en documentos fundacionales; CONFIRMED / PARTIALLY CONFIRMED / NOT ENOUGH EVIDENCE / REFUTED en `research/`.
- **Ideas nuevas durante PAUSED** no se desarrollan: se registran en `PENDING_ECOSYSTEM_REVIEW.md`.
