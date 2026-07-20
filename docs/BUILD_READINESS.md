# AthenaStudio — Build Readiness

- **Propósito:** qué está listo para construirse, qué está bloqueado, y por quién. **No diseña nada.** No propone arquitectura, componentes ni tecnologías.
- **Estado del proyecto:** **PAUSED** desde 2026-07-19. Este documento existe para que, cuando AthenaOS defina el ecosistema, la construcción pueda empezar sin volver a recorrer el corpus.
- **Regla aplicada:** todo lo de abajo cita evidencia existente. Donde no la hay: **BLOQUEADO** o **UNKNOWN**, nunca una suposición.

## Research Graph

| Relación | Documentos |
|---|---|
| **Depende de** | `PROJECT_CHARTER.md`, `PRD.md`, `ARCHITECTURE.md`, ambos ADR, ambos RFC, `research/DECISION_CLOSURE_PLAN.md`, `research/DISCOVERY_LOG.md` |
| **Amplía** | `research/DECISION_CLOSURE_PLAN.md` (que ordena decisiones; éste ordena precondiciones de construcción) |
| **Contradice** | Nada |
| **Reemplaza** | Nada |
| **Bloquea** | El inicio de la implementación de Studio |
| **Desbloquea** | Saber exactamente qué falta antes de escribir la primera línea |

**Historial:** creado 2026-07-19, al entrar Studio en PAUSED.

---

## 1. Lo que está resuelto y no debe rediscutirse

Con evidencia. Reabrir cualquiera de estos es costo puro.

| # | Resuelto | Evidencia |
|---|---|---|
| 1 | **Studio orquesta, nunca decide editorialmente.** Invariante del Charter | `PROJECT_CHARTER.md`, Core Principle |
| 2 | **Framework se consume como librería .NET embebida**, sin fricción de tipos | `ADR-0001` + E-S1-01 (compiló y corrió en ambos Spikes contra el contrato real, sin adaptador que lo reinterprete) |
| 3 | **Studio puede operar sin AKE** en su primera versión | `PRD §11` + los 3 experimentos de Spike-002 corrieron con Knowledge 100% manual |
| 4 | **El core domain es Editorial Orchestration**, no "integración con Framework" | Corrección del ARB, `PRD §6` y `ARCHITECTURE §2.1` |
| 5 | **El Operational Store nunca es fuente de verdad de dominio.** Si discrepa con Framework, Framework gana | `ARCHITECTURE §2.2` |
| 6 | **Framework First** en todo Spike | `planning/spikes/README.md`, aplicado sin excepción |
| 7 | **La fidelidad al Core no basta para definir contenido publicable** | E-S2-23 — contraejemplo limpio |
| 8 | **Un rechazo en etapa de contenido no tiene salida hoy** | E-S1-09, E-S2-04, E-S2-25 — observado 3 veces, 2 Spikes. Confirmado independientemente por Framework (*"Abstracción general de Resume"*, `[Expansión]` en su v2 roadmap) |

---

## 2. Lo que está listo para construirse hoy

**Nada, y la razón no es técnica.**

`ADR-0001` autoriza el `FrameworkAdapter` y `ARCHITECTURE §2` define su responsabilidad. Pero el propio roadmap y `RFC-0002` establecen que **el primer trabajo de Fase 1 no es el adapter sino el Spike de dominio**, y ese Spike está pausado sin veredicto. Construir el adapter antes de saber qué modelo de coordinación lo consume acumularía puntos de acoplamiento contra una decisión abierta.

**La única excepción defendible:** el `FrameworkAdapter` es el componente cuya forma **menos** depende de A/B/C — su contrato hacia Framework (`RunAsync`, leer `Lifecycle`/`EditorialStatus`/`HumanGate`, resolver un gate) es el mismo bajo las tres hipótesis. Que eso lo haga construible antes de cerrar RFC-0002 es **UNKNOWN**: nadie lo verificó, y afirmarlo sería exactamente el razonamiento de escritorio que el proyecto evita.

---

## 3. Lo que bloquea el inicio de la construcción

Cinco bloqueos. Tres son internos.

| # | Bloqueo | Tipo | Quién lo levanta | Costo |
|---|---|---|---|---|
| **B1** | **RFC-0002 sin veredicto.** A y B produjeron resultado byte-idéntico; C nunca se implementó. Si se construye antes, el modelo de coordinación se elige por default de implementación | **Interno** | Escribir el cierre de Spike-001 con la evidencia que ya existe | 1-2 h |
| **B2** | **Ownership del ecosistema sin definir.** Cuatro de las cinco prioridades que Studio planificó ya estaban implementadas en Framework. Sin saber quién posee qué, cualquier alcance de Studio puede duplicar trabajo ajeno | **Externo** | **AthenaOS** | Desconocido |
| **B3** | **El valor del producto sin un solo dato.** Ninguna evaluación humana completada, ningún Approval Gate resuelto. Construir Studio para operar un Package cuyo valor no está verificado es el riesgo que el propio stakeholder pidió vigilar | **Interno** | 2-3 h de una persona | 2-3 h |
| **B4** | **`EditorialSession` en tensión con un invariante posterior.** *"Editorial Case pertenece a Athena Core"* llegó después de RFC-0002 y puede haber invalidado su Hipótesis A. RFC-0002 está congelado y no puede autoajustarse | **Interno** | Decisión del stakeholder | 1 h |
| **B5** | **Stack sin decidir** (backlog S9). Depende de si Studio se despliega junto a Framework (.NET) o separado | **Interno**, pero depende de B2 | ADR propio, aún no abierto | — |

**B1, B3 y B4 suman ~5 horas y no dependen de nadie externo.** B2 es el único bloqueo genuinamente externo, y es el motivo del estado PAUSED.

---

## 4. Precondiciones por componente

Los tres adaptadores y el core, con su estado real.

| Componente | Autorizado por | Precondición pendiente | Estado |
|---|---|---|---|
| **`FrameworkAdapter`** | `ADR-0001` | B1 (modelo de coordinación) | **Bloqueado**, con la salvedad de §2 |
| **Orchestration Core** | `ARCHITECTURE §2.1` | B1 · B4 | **Bloqueado** |
| **Operational Store** | `ARCHITECTURE §2.2` | B1 · B4 · pregunta abierta #6 del PRD (¿Studio necesita persistencia propia?) — **nunca respondida**, y ahora en tensión con el invariante de Core | **Bloqueado** |
| **`AKEAdapter`** | `RFC-0001` (propuesta) | Que AKE cierre su RFC de arquitectura | **Bloqueado externamente**, sin cambios desde el discovery original |
| **`AthenaLabArchiver`** | `ADR-0002` | La validación byte-a-byte que el propio ADR exige y **nunca se ejecutó** · más: qué significa archivar un Package multi-formato (los 9 artefactos asumen un caso = un output) | **Bloqueado** |
| **Studio UI / Human Gate UX** | `roadmap` Fase 2 | Todo lo anterior · backlog S4 | **Bloqueado** |

---

## 5. Lo que un implementador necesita saber antes de escribir código

Cinco advertencias, todas con evidencia, ninguna obvia desde los documentos fundacionales.

1. **El adapter real de Generation de Framework está roto contra `blueprint.feature`.** Falla en el 100% de los Claims (`BeatIntentLost`, fidelidad 0.00) porque nunca se actualizó para pedir `HonoredBeatClaimIds`. Spike-002 lo resolvió construyendo el suyo. **Framework no lo sabe** — no figura en ninguno de sus documentos (E-S2-03, E-S2-31).

2. **Un `resume` no es una operación corta.** `ResumeAfterKnowledgeContributionAsync` corre todo el resto del pipeline en la misma llamada síncrona, y puede terminar abriendo otro Human Gate antes de devolver el control (E-S1-08). Cualquier UX que asuma "resolver un gate → ver progreso" está mal calibrada.

3. **`Lifecycle.Retrying` no tiene salida.** No existe un `ResumeAfterQualityRejection`. En la corrida real del Package, 2 de 5 derivaciones quedaron inaccesibles — 40% perdido (E-S2-04, E-S2-25).

4. **`EditorialRequest` no acepta Intención ni Contexto** — 2 de los 4 inputs obligatorios del Editorial Execution Contract no tienen dónde vivir (E-S2-02). Tampoco Tono ni Objetivo de publicación.

5. **La disponibilidad del proveedor LLM es una precondición operativa, no un detalle.** Tres fallos de credencial encadenados antes de lograr una corrida (E-S2-05). Un despliegue real necesita billing y cuota resueltos de antemano.

---

## 6. Deuda que debe cerrarse antes de construir, no durante

| # | Deuda | Por qué antes | Costo |
|---|---|---|---|
| 1 | Cierre de Spike-001 con veredicto | Es B1. Sin esto, la coordinación se decide por inercia | 1-2 h |
| 2 | Cierre de Spike-002 con veredicto | Discovery se cerró sobre un Spike abierto (C-02) | 1 h |
| 3 | Evaluación humana del Package | Es B3. Es la única fuente posible del dato que falta | 2-3 h |
| 4 | Resolver un Approval Gate real | Human in the Loop nunca tuvo un humano dentro | 5 min |
| 5 | Extensión de `EDITORIAL_EXECUTION_CONTRACT.md` §3 | Hoy mitigada con advertencia. Sin extenderla, toda evaluación futura da falso positivo | 1 h |
| 6 | Trasladar E-S2-03 a Framework | Otro implementador tropezará con el mismo adapter roto | 30 min |
| 7 | Consolidar el alcance real de Quality Review | Repartido en 5 documentos. Nadie puede saber qué garantiza el sistema | 2 h |

**Total: ~8 horas.** Ninguna requiere construir nada.

---

## 7. Veredicto

**AthenaStudio no está listo para construirse, y el motivo principal no le pertenece.**

De los cinco bloqueos, **B2 (ownership del ecosistema) es externo y es el que justifica el estado PAUSED**. Los otros cuatro suman ~5 horas de trabajo interno.

La documentación fundacional (Charter, PRD, Architecture, 2 ADR, 2 RFC) es **suficiente en forma** — describe responsabilidades, límites y decisiones con trazabilidad. Lo que falta no es documentación: son **tres veredictos y una evaluación humana**.

**El orden defendible cuando AthenaOS termine:**

```
AthenaOS define ownership (B2)
        ▼
Cerrar Spike-001 y Spike-002 (B1) · Evaluación humana (B3) · Resolver B4
        ▼
Decidir stack (B5) · Cerrar la deuda de §6
        ▼
FrameworkAdapter → Orchestration Core → Operational Store
```

**Advertencia final:** este documento describe el estado al 2026-07-19. Si AthenaOS redefine responsabilidades, **§4 completa puede quedar obsoleta** — los componentes de Studio están definidos contra un reparto de ownership que está justamente en revisión.

> **Actualización el mismo día — el riesgo de ownership dejó de ser hipotético.** Durante la verificación de integridad de esta sesión apareció, en `AthenaKnowledge/docs/integration/athena-creator/EXECUTION_CONTRACT.md` (Draft, 2026-07-18), un producto nuevo llamado **Athena Creator** que convierte una idea en un guion envolviendo a Framework — alcance muy próximo al de Studio. Declara además **Feature Freeze de AthenaKnowledge**, lo que afecta a `AKEAdapter` en §4.
>
> **Esto refuerza B2, no lo resuelve.** Registrado sin desarrollar en `PENDING_ECOSYSTEM_REVIEW.md` PER-11, con las dos tensiones que el propio contrato declara sin verificar (omitir Planning+Thinking; ausencia de un paso explícito de Human Approval). **No es una objeción de Studio** — es una colisión de ownership que solo AthenaOS puede dirimir.

---

**Documentos que afecta:** `planning/roadmap.md` (sus fases asumen que Studio construye), `docs/INDEX.md`.
**Documentos que quedan pendientes:** los cierres de ambos Spikes, `RFC-0002`, y la definición de ownership de AthenaOS.
