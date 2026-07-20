# Athena Knowledge Graph (mapa textual)

- **Objetivo:** mostrar las relaciones que ya existen entre los conceptos del ecosistema. **No se proponen relaciones nuevas.**
- **Formato:** textual, sin diagramas. Cada relación está respaldada por un documento del corpus.
- **Cómo leerlo:** `→` significa "alimenta / produce / desemboca en". `⊂` significa "pertenece a". `↔` significa "tensión o dependencia mutua declarada". `✗` marca una relación que **no existe hoy** aunque se la espere.


## Research Graph

| Relación | Documentos |
|---|---|
| **Depende de** | Todo el corpus |
| **Amplía** | — |
| **Contradice** | — |
| **Reemplaza** | — |
| **Bloquea** | — |
| **Desbloquea** | Lectura rápida de relaciones de dominio |

---

## 1. Cadena principal — de la idea al archivo

```
Idea del operador (texto libre)
  │
  │  [Charter, Vision · EDITORIAL_EXECUTION_CONTRACT §2]
  ▼
Intake  ⊂ Studio (Editorial Orchestration)
  │      ✗ no existe en código
  ▼
EditorialRequest  ⊂ Athena Core  [ADR-0004 de Framework]
  │      campos reales: Topic, SuggestedBlueprintId, Audience, Deadline, Angle, OutputMedium
  │      ✗ NO tiene: Intención, Contexto, Tono, Objetivo de publicación   [E-S2-02]
  ▼
Planning  ⊂ Athena Core
  │      produce → EditorialPlan { Blueprint, Angle, OutputMedium }
  │      ✗ OutputMedium se calcula aquí y se pierde antes de Generation   [E-S2-16]
  ▼
Knowledge  ⊂ Athena Core
  │      consume → KnownFact[] desde IKnowledgeRepository
  │      si falta → KnowledgeRequest → Recovery → HumanGate(Contribution)   [E-S1-02, E-S1-05]
  ▼
Thinking  ⊂ Athena Core   — 4 capacidades
  │      Evidentiary → Claims { Certainty }
  │      Relevance   → ClaimRelevance { High | Medium | Low }   ✗ no instrumentado en el harness [E-S2-14]
  │      Explanatory → ExplanationUnits
  │      Structural  → NarrativeStructure { Beats, incluido Hook }
  │      = el Editorial Core del Package   [PRODUCT_DEFINITION §2.1]
  ▼
ContextPackage → PromptBuilder   ⊂ Athena Core
  │      transporta Claims, ClaimRelevances, ExplanationUnits, NarrativeStructure
  │      ✗ NO transporta OutputMedium   [E-S2-16]
  │      ✗ el beat Hook se usa como orden, nunca como línea aislable   [E-S2-18]
  ▼
Generation  ⊂ proveedor LLM externo, vía IGenerationProvider
  │      produce → Draft { RawText, ReferencedClaimIds, AcknowledgedDisputedClaimIds,
  │                        ExplainedClaimIds, HonoredBeatClaimIds }
  │      ✗ Draft NO tiene campos para título, hook aislado, CTA, marcas de producción   [E-S2-18]
  ▼
Quality Review  ⊂ Athena Core
  │      produce → EditorialFidelityScore + Findings
  │      cubre: el cuerpo narrativo contra los Claims
  │      ✗ NO cubre: ritmo, naturalidad hablada   [E-S2-23]
  │      ✗ NO cubre: CTA, hashtags, ideas visuales   [E-S2-24]
  │      ✗ NO cubre: vigencia del Knowledge   [E-S2-10]
  │
  ├─ aprobado → HumanGate(Approval) → Lifecycle.AwaitingHumanApproval
  │                                      ✗ nunca resuelto en ningún caso   [E-S2-08]
  │
  └─ rechazado → Recovery → Lifecycle.Retrying
                              ✗ SIN camino de reanudación   [E-S1-09, E-S2-04, E-S2-25]
                              ✗ 2 de 5 derivaciones del Package murieron aquí
  ▼
Publish (Step 9)   ⊂ Athena Core
  │      ✗ nunca ejercitado — es la prioridad 2 de la Operationalization Phase
  ▼
Archival Handoff  ⊂ Studio
  │      empaqueta → 9 artefactos   [PRD §4.6, ADR-0002]
  │      ✗ no existe en código
  ▼
AthenaLab   — commit atómico, feedback.md append-only
       ✗ hoy 100% manual
```

---

## 2. El Package sobre la cadena principal

```
Editorial Core   (1 por Package)
  │   = Claims + relevancia + explicaciones + estructura + ángulo + tensiones
  │   producido por → Planning + Knowledge + Thinking
  │   verificable por → Quality Review
  │   evidencia: idéntico en 5 corridas independientes   [E-S2-20]
  │
  ├──▶ Format Derivation: Blog              → rechazada 0.71  [E-S2-21]
  ├──▶ Format Derivation: YouTube long-form → aprobada 1.00
  ├──▶ Format Derivation: Shorts            → aprobada 1.00, inutilizable  [E-S2-23]
  ├──▶ Format Derivation: TikTok/Reels      → rechazada 0.71  [E-S2-21]
  └──▶ Format Derivation: Podcast           → aprobada 1.00
             │
             └──▶ Publishing Metadata  (título, descripción, tags, CTA,
                                        timestamps, duración, ideas visuales)
                     ✗ fuera del sistema de fidelidad   [E-S2-24]
                     ✗ el CTA del podcast inventó un recurso inexistente
```

**Relación clave observada:** ninguna derivación deriva de otra. Las cinco parten del Core. Esa independencia es lo que salvó 3 de 5 cuando 2 fallaron — y lo que refuta el blog como fuente primaria. `[PRODUCT_DEFINITION §6.1]`

---

## 3. Cadena del conocimiento

```
Operador
  │  redacta a mano (~20-25 min por caso)   [E-S2-06]
  ▼
KnownFact { Statement, TrustTier, Provenance, TemporalValidity, KnownConflictIds }
  │
  ├─ TrustTier ──────────▶ alimenta Evidentiary → Certainty del Claim
  ├─ Provenance ─────────▶ alimenta la Evidencia acompañante   [CONTRACT §3]
  ├─ TemporalValidity ───▶ ✗ no llega a ningún veredicto de vigencia   [E-S2-10]
  └─ KnownConflictIds ───▶ Evidentiary marca Certainty.Disputed
                            ✗ conflaciona "disputa de veracidad" con
                              "dos hechos ciertos en tensión"   [E-S2-13]
                            ▼
                     causa raíz de los 2 rechazos del Package   [E-S2-22]
  ▼
IKnowledgeRepository
  │  ✗ no existe implementación productiva en ningún repo
  │  ✗ el conocimiento no persiste entre casos
  ▼
AKE   ✗ sin código real, solo diseño de dominio
      alcance original: llenar huecos
      alcance que la evidencia sugiere: mantener vigencia   [E-S2-12]
```

---

## 4. Sistemas y propiedad

```
Athena Core (Framework v1, congelado)
  ⊂ EditorialCase, Lifecycle, EditorialStatus, HumanGate
  ⊂ EditorialRequest, EditorialPlan, KnowledgeRequest
  ⊂ Claims, ExplanationUnits, NarrativeStructure, Draft
  ⊂ KnownFact, TrustTier, Provenance, TemporalValidity
  ⊂ Quality Review, Recovery
  ↔ proveedor LLM externo (vía IGenerationProvider / IEvaluationProvider)
  → invocado in-process por Studio   [ADR-0001]

Athena Studio (sin código)
  ⊂ Editorial Orchestration   (core domain)   [PRD §6]
  ⊂ Knowledge Mediation       (soporte)
  ⊂ Archival Handoff          (soporte)
  ⊂ Operational Store         — NO es fuente de verdad de ningún dominio   [ARCHITECTURE §2.2]
  ⊂ FrameworkAdapter · AKEAdapter · AthenaLabArchiver   ✗ ninguno existe
  → orquesta Core, AKE, AthenaLab
  ✗ nunca decide editorialmente   [Charter, Core Principle]

AKE / Athena Knowledge Platform (sin código)
  ⊂ CandidateFact, ReviewDecision (8 valores)
  ✗ sin contrato de integración — Non-Goal explícito de su propio RFC

AthenaLab
  ⊂ los 9 artefactos por caso, commit atómico, feedback.md append-only
  ✗ sin automatización
```

---

## 5. Documentos y su cadena de autoridad

```
PROJECT_CHARTER.md          — mandato, no derivable de evidencia
  ▼
PRD.md                      — qué debe hacer Studio (Verified/Provisional/Unknown por afirmación)
  ▼
ARCHITECTURE.md             — forma y responsabilidades (v0.1, Provisional)
  ▼
RFC-0001 ──promueve──▶ ADR-0001 (Framework como librería)
         └─promueve──▶ ADR-0002 (archivado automático)
         └─ parte AKE: bloqueada externamente

RFC-0002 (Proposed)  ──abre──▶ Hipótesis A · B · C
  ▼
Spike-001  ── Etapa 1 (neutral) · Etapa 2 (A) · Etapa 3 (B) · ✗ Etapa 4 (C, nunca)
  │           resultado: A ≡ B en comportamiento observable   [E-S1-12]
  │           ✗ cierre pendiente → RFC-0002 sigue Proposed
  ▼
(pausado)

EDITORIAL_EXECUTION_CONTRACT.md  — define "bueno" antes de medirlo
  ▼
Spike-002  ── Caso 1A · Caso 1B · pausa guion/artículo · Package Validation
  │           ✗ Casos 2 y 3 nunca corridos
  │           ✗ evaluación humana nunca completada
  │           ✗ cierre pendiente → H-P1 sin veredicto
  ▼
ATHENA_EDITORIAL_PACKAGE.md              (concepto)
  ▼
..._PRODUCT_DEFINITION.md                (definición: 3 capas, 7 dimensiones, 18 preguntas)
  ▼
..._DISCOVERY_REVIEW.md                  (cierre: 19 confirmados, 9 hipótesis, reparto)
  ▼
ATHENA_ECOSYSTEM_ROADMAP.md              (Operationalization Phase)
  ▼
planning/roadmap.md                      (subordinado)
```

---

## 6. Relaciones de tensión declaradas

```
Charter "AthenaLab archiva automáticamente"
   ↔ AthenaLab "archivado 100% manual"
   └─ resuelta por ADR-0002 (automatizar procedimiento, no disciplina)

"Editorial Case pertenece a Athena Core"  (invariante, ecosystem roadmap)
   ↔ EditorialSession propio de Studio    (RFC-0002, Hipótesis A)
   └─ ABIERTA — RFC-0002 congelado, no puede ajustarse   [C-04]

Fidelidad al Core
   ↔ Adecuación al formato
   └─ el Short comprimió los 7 Claims: máxima fidelidad, pieza inutilizable   [E-S2-23]

Persistencia del Editorial Case
   ↔ "ningún Engine conoce el estado completo de otro"
   └─ riesgo declarado por anticipado: el caso persistido es el atractor
      donde ese invariante se rompe en silencio   [RG-05]

"Studio orquesta, nunca decide editorialmente"
   ↔ "Studio coordina N derivaciones del Package"
   └─ ¿elegir qué formatos incluye un Package es orquestación o juicio editorial?
      ABIERTA, no registrada en ningún documento previo   [D-20]

Contract §3 "publicable" = aprobado + sin gates pendientes
   ↔ Product Definition: D1/D2 necesarias pero no suficientes
   └─ ABIERTA — la extensión propuesta del Contract nunca se ejecutó   [C-07]
```

---

## 7. Las ausencias, juntas

Las relaciones que un lector esperaría encontrar y **no existen** en el sistema actual:

```
OutputMedium          ✗→ Prompt
Intención/Contexto    ✗→ EditorialRequest
Hook (beat)           ✗→ línea aislada del Draft
Publishing Metadata   ✗→ sistema de fidelidad
TemporalValidity      ✗→ veredicto de vigencia
Lifecycle.Retrying    ✗→ camino de reanudación
Editorial Case        ✗→ persistencia
Approval Gate         ✗→ ninguna resolución humana jamás
Knowledge de un caso  ✗→ reutilización en otro caso
Las 5 derivaciones    ✗→ un coordinador que las presente como un Package
```

Nueve de las diez son ausencias en Athena Core o en el modelo; la última es la única que pertenece a Studio. Esto no es una propuesta — es la lista de lo que el corpus ya documentó como faltante.
