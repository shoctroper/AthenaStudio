# Arquitectura — Athena Studio

Versión 0.1 — Estado: **Provisional**, primera pasada de discovery. No congela nada (a diferencia de `ARCHITECTURE_BASELINE.md` de AthenaFramework, que sí cierra un dominio). Esta arquitectura depende de dos preguntas que Studio no controla unilateralmente — ver [ADR-0001](../../planning/adr/0001-framework-integration-mode.md) y las preguntas abiertas #1-#3 del [PRD](../prd/PRD.md).

---

## 1. C4 — Nivel 1: Contexto del sistema

```
                         ┌─────────────┐
                         │  Operador   │
                         └──────┬──────┘
                                │ única interacción humana
                                ▼
                  ┌─────────────────────────┐
                  │      Athena Studio       │
                  │  (orquestador editorial) │
                  └───┬───────────┬────────┬─┘
                      │           │        │
        in-process /  │  invocación│        │ entrega de
        (Unknown) svc │  (Unknown) │        │ paquete de caso
                      ▼           ▼        ▼
             ┌────────────┐ ┌──────────┐ ┌───────────┐
             │   Athena   │ │   AKE    │ │ AthenaLab │
             │ Framework  │ │ (AKP)    │ │           │
             │  (v1,      │ │ (dominio │ │ (git,     │
             │  congelado)│ │ cerrado, │ │  manual   │
             │            │ │  sin API)│ │  hoy)     │
             └────────────┘ └──────────┘ └───────────┘
```

El operador nunca cruza las flechas de la derecha. Solo Studio lo hace. Las tres flechas salientes de Studio están marcadas `Unknown` o `manual hoy` porque, confirmado por investigación directa de los tres repos, **ninguna de las tres integraciones existe todavía como contrato definido**. Esa es la primera conclusión arquitectónica de este documento, no un detalle de implementación: la arquitectura de Studio empieza teniendo que *proponer* tres contratos que sus sistemas vecinos no proponen ellos mismos.

---

## 2. C4 — Nivel 2: Contenedores de Studio

```
┌───────────────────────────────────────────────────────────────┐
│                         Athena Studio                          │
│                                                                  │
│  ┌────────────┐   ┌────────────────────┐   ┌─────────────────┐│
│  │  Studio UI │──▶│  Orchestration Core │──▶│  Operational     ││
│  │ (operador) │   │  (Case Orchestration,│   │  Store           ││
│  └────────────┘   │   Knowledge         │   │  (registro propio││
│                    │   Mediation,        │   │   de Studio,     ││
│                    │   Archival Handoff) │   │   NO fuente de   ││
│                    └─────────┬───────────┘   │   verdad de      ││
│                              │                │   dominio)       ││
│              ┌───────────────┼───────────────┐└─────────────────┘│
│              ▼               ▼               ▼                  │
│     ┌────────────────┐┌─────────────┐┌──────────────────┐      │
│     │ FrameworkAdapter││ AKEAdapter  ││ AthenaLabArchiver │      │
│     │ (puerto propio, ││ (puerto,    ││ (puerto,          │      │
│     │  aísla in-proc  ││  contrato   ││  empaqueta 9      │      │
│     │  vs servicio)   ││  propuesto  ││  artefactos +      │      │
│     │                 ││  en RFC-0001││  respeta commit    │      │
│     │                 ││             ││  atómico)          │      │
│     └────────────────┘└─────────────┘└──────────────────┘      │
└───────────────────────────────────────────────────────────────┘
```

Los tres adaptadores existen por la misma razón que Framework usa Ports & Adapters para el proveedor de LLM (ADR-0011 de Framework): aislar a Studio de decisiones externas que todavía pueden cambiar. Ningún componente de `Orchestration Core` conoce si Framework es una librería o un servicio, si AKE expone HTTP o una cola, o si AthenaLab sigue siendo un repo git plano o gana una API algún día — eso vive exclusivamente dentro del adaptador correspondiente.

### 2.1 Orchestration Core — Editorial Orchestration como core domain (ver PRD sección 6)

**Corrección tras revisión del ARB (2026-07-17):** el core domain de Studio es **Editorial Orchestration**, no "integración con Framework". Framework, AKE y AthenaLab son participantes del workflow que Editorial Orchestration coordina, no su centro — ninguna fase del Roadmap debe organizarse alrededor de uno solo de los tres.

- **Editorial Orchestration** (core domain): dueño de coordinar el ciclo completo de una sesión editorial, desde el intake hasta el archivo confirmado. **Si esa coordinación requiere un aggregate propio (`EditorialSession`) o puede sostenerse entre bounded contexts independientes sin objeto compartido es, explícitamente, una hipótesis todavía sin resolver** — ver [RFC-0002](../../planning/rfc/0002-editorial-session-aggregate.md), Proposed, pendiente de evidencia del Spike de Fase 1. Este documento no compromete ninguna de las dos formas todavía.
- **Knowledge Mediation** (subdominio de soporte): cola de `CandidateFacts` pendientes de revisión humana, traduce `ReviewDecision` de AKE al `KnownFact` que Framework espera. Dónde vive su estado (dentro de un aggregate compartido o en su propio contexto, coordinando por eventos) depende del resultado del Spike de RFC-0002.
- **Archival Handoff** (subdominio de soporte): arma el paquete de nueve artefactos y garantiza el commit atómico.

### 2.2 Operational Store

Studio necesita un registro propio para dos cosas que ningún otro sistema le da: (a) saber qué casos tiene abiertos sin tener que reconstruirlo preguntando a Framework en cada carga de pantalla, y (b) su propio log de trazabilidad (qué invocó, cuándo, con qué resultado) independiente de los traces internos de Framework/AKE/AthenaLab, exigido por el Charter ("Máxima trazabilidad").

**Explícitamente no es la fuente de verdad de ningún dominio.** Si el Operational Store y Framework alguna vez discrepan sobre el estado real de un caso, Framework gana siempre — el Operational Store es una vista operativa, no un sistema de registro paralelo.

---

## 3. Data model (propio de Studio — no reemplaza los modelos de dominio existentes)

**Corrección tras revisión del ARB y del stakeholder (2026-07-17):** la v0.1 de este documento modelaba `OperationalCase` como un espejo liviano sin aggregate propio; una revisión posterior introdujo `EditorialSession` como aggregate root ya "decidido". Esa versión se descarta explícitamente: comprometer un aggregate y sus estados sin evidencia operativa repite el error que Athena Framework v1 ya aprendió a evitar (Spikes antes que ADR). Lo que sigue son las entidades candidatas bajo **Hipótesis A** de [RFC-0002](../../planning/rfc/0002-editorial-session-aggregate.md) — una de al menos tres formas de resolver la coordinación que el Spike de Fase 1 debe comparar, no un data model adoptado.

| Entidad (hipotética, Hipótesis A de RFC-0002) | Campos clave (ilustrativos) | Propósito |
|---|---|---|
| `EditorialSession` (aggregate root, *si el Spike confirma que hace falta uno*) | `id`, `editorialCaseId?` (FK lógica a Framework) | Candidato a dueño del ciclo operativo completo — su necesidad, no solo su forma, está sin confirmar |
| Cola de Human Gates pendientes | por definir | Candidato a "qué necesita atención del operador ahora" — podría vivir dentro del aggregate (Hipótesis A) o como su propio contexto sin aggregate compartido (Hipótesis B) |
| Cola de revisión de `CandidateFacts` | por definir | Candidato a representar la mediación de conocimiento — **sin nombre de estado comprometido**; RFC-0002 descarta explícitamente introducir algo como "AwaitingKnowledgeMediation" hasta que el Spike demuestre que los `HumanGate` ya existentes de Framework no alcanzan |
| Registro de entrega a AthenaLab | por definir | Candidato a trazabilidad de que Studio entregó el paquete de archivo — su necesidad de persistencia propia sí parece razonablemente clara (PRD, pregunta abierta #6), su forma concreta no |
| Log de auditoría | por definir | Candidato a registro de toda acción que Studio ejecutó en nombre del operador (Charter, "Máxima trazabilidad") |

**Estado: Proposed, sin comprometer.** Ningún adaptador (`FrameworkAdapter`, `AKEAdapter`, `AthenaLabArchiver`) se implementa contra este data model hasta que el Spike de RFC-0002 produzca evidencia de cuál hipótesis (A, B, C u otra) sostiene el flujo Intake→Framework→AKE→Archive sin fricción. Esta tabla es material de partida para ese Spike, no una especificación a implementar.

---

## 4. Decisión de patrón

Monolito modular, igual criterio que AthenaFramework (ADR-0012): un solo desplegable, módulos internos con límites claros (`Case Orchestration`, `Knowledge Mediation`, `Archival Handoff`), sin microservicios propios. Razón: Studio ya absorbe la complejidad de coordinar tres sistemas externos — introducir microservicios internos añadiría una segunda capa de coordinación distribuida sin beneficio claro en esta fase. Revisable si el volumen operativo lo justifica (no es una decisión congelada, es la opción por defecto sin evidencia en contra).

---

## 5. Lo que esta arquitectura deja explícitamente sin resolver

- Stack concreto (.NET / Next.js / otro) — pendiente de ADR propio de Studio, no incluido en esta primera pasada porque depende de si Studio se despliega junto a Framework (.NET) o separado.
- Esquema de persistencia concreto del Operational Store.
- Mecanismo real de invocación a AKE — depende de que AKE cierre su propio RFC de arquitectura (fuera del control de Studio).
- Mecanismo real de automatización del archivado en AthenaLab — ver ADR-0002.

Estos huecos son intencionales: replican la misma disciplina de AthenaFramework de congelar dominio antes que implementación (`ARCHITECTURE_BASELINE.md`). Esta arquitectura describe forma y responsabilidades; el Roadmap define cuándo cada hueco se cierra.
