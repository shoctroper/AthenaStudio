# Roadmap — Athena Studio

> **Subordinado a [`ATHENA_ECOSYSTEM_ROADMAP.md`](ATHENA_ECOSYSTEM_ROADMAP.md) desde 2026-07-18.**
>
> Tras el cierre de Product Discovery (`docs/product/ATHENA_EDITORIAL_PACKAGE_DISCOVERY_REVIEW.md`), el orden de las grandes piezas lo dicta el roadmap de ecosistema, no este archivo. Las fases de abajo **siguen siendo válidas en contenido** — ninguna se descarta, ninguna se reinterpreta — pero **todas quedan detrás de la Operationalization Phase**, porque todas asumen un Editorial Case que persiste después de la corrida, y hoy ninguno persiste (Hallazgo C15: 2 de 5 derivaciones quedaron inaccesibles en la corrida real).
>
> Cambios de estado, en concreto:
>
> - **Fase 1 (Editorial Orchestration) está pausada**, no cerrada ni descartada. Spike-001, RFC-0002 y las Hipótesis A/B/C permanecen intactos y sin reinterpretar. La evidencia de Spike-002 sobre consistencia sin estado compartido **no responde** la pregunta de RFC-0002 — la roza y nada más.
> - **Fases 2 y 3** se reordenan detrás de la Operationalization Phase.
> - **Fase 4 (AKE)** sigue bloqueada externamente, sin cambios; Spike-002 le agregó alcance (mantener hechos vigentes, no solo llenar huecos) pero no la desbloqueó.
> - **Fase 5** sin cambios — sigue siendo el objetivo del Charter.
>
> Nada de este archivo fue editado más allá de este bloque. AthenaFramework v1, RFC-0002 y los ADR-0001/0002 siguen congelados; no se abrió ningún ADR.

## Propósito

Visión de mediano/largo plazo: en qué orden se construyen las grandes piezas de Studio (no tareas individuales — eso es `backlog.md`).

## Responsabilidades

- Ordenar los grandes hitos (integración con Framework, Human Gate UX, integración con AKE, archivado automático).
- Explicar el *porqué* del orden elegido, no solo el qué — en particular, qué hitos están bloqueados por decisiones externas a Studio.

## No incluye

- Tareas técnicas puntuales (→ `backlog.md`).
- Decisiones ya tomadas con alternativas y consecuencias (→ `adr/`).
- Propuestas en discusión (→ `rfc/`).

## Estado actual

Con Charter, PRD, Architecture, RFC-0001 y ADR-0001/0002 cerrados en esta primera pasada de discovery, se define el orden de los próximos hitos antes de escribir código. Tras revisión del Architecture Review Board (2026-07-17), Fase 1 se reencuadra: el core domain de Studio es **Editorial Orchestration**, no "integración con Framework" — Framework es un participante del workflow, no su centro. Ver corrección aplicada en PRD sección 6 y Architecture secciones 2.1/3.

### Fase 0 — Discovery — cerrada (esta sesión)
Charter, PRD (con event storming, bounded contexts, matriz de riesgo y estimación), Architecture, RFC-0001 (protocolo de integración) y ADR-0001/0002. Investigación directa de los tres repos existentes confirmó que ninguna de las tres integraciones (Framework, AKE, AthenaLab) tiene un contrato definido hoy — esto reencuadró el discovery completo alrededor de esa brecha en vez de asumirla resuelta. Revisión del ARB añadió [RFC-0002](rfc/0002-editorial-session-aggregate.md): la pregunta abierta de si Editorial Orchestration necesita un aggregate propio o puede coordinarse entre bounded contexts independientes — explícitamente sin resolver, por instrucción del stakeholder, hasta tener evidencia del Spike.

### Fase 1 — Editorial Orchestration: primer ciclo completo
Objetivo: un ciclo completo de sesión editorial, de intake a Publish/Abort, corriendo dentro de Studio, sin AKE todavía (el operador aporta conocimiento manualmente, como hace hoy sin Studio). Framework participa como uno de los sistemas orquestados, no como el objetivo de la fase.

**Prerequisito, por instrucción del ARB y del stakeholder**: el primer Spike técnico de esta fase no es `FrameworkAdapter` — es un Spike de dominio, in-memory y sin adaptadores externos, que compare las hipótesis de RFC-0002 (aggregate unificador vs. bounded contexts independientes coordinados por eventos vs. aggregate mínimo de identidad) y determine, con código real, cuál sostiene el flujo Intake→Framework→AKE→Archive sin fricción. No se introduce ningún estado específico (como el descartado "AwaitingKnowledgeMediation") salvo que el propio Spike demuestre la necesidad. RFC-0002 se promueve a ADR únicamente con esa evidencia — razonamiento de escritorio no es criterio suficiente. Solo después arranca el `FrameworkAdapter` real (bajo ADR-0001) y el Spike de persistencia (PRD, pregunta abierta #6).

### Fase 2 — Human Gate UX completo
Los cuatro tipos de gate (`Clarification`, `Contribution`, `Escalation`, `Approval`) visibles y resolubles desde Studio, exponiendo Editorial Status y Confidence sin resumirlos. Depende de Fase 1. No depende de AKE ni de AthenaLab.

### Fase 3 — Archivado automático en AthenaLab (validado)
Implementa `AthenaLabArchiver` según ADR-0002, validado byte a byte contra casos ya archivados a mano antes de reemplazar el proceso manual. Depende de Fase 1 (necesita casos reales completos para archivar) pero no de Fase 2 ni de AKE.

### Fase 4 — Integración con AKE
Implementa `AKEAdapter` según el contrato propuesto en RFC-0001. **Bloqueada externamente**: depende de que AKE cierre su propio RFC de arquitectura, fuera del control de Studio. Puede empezar en paralelo como prototipo desechable, pero no como implementación final, hasta que esa dependencia se resuelva.

### Fase 5 — Experiencia unificada (objetivo del Charter)
Con Fases 1-4 cerradas, el flujo completo descrito en el Charter (idea → EditorialRequest → Planning → Knowledge Gap → AKE → aprobación → Draft → Review → Human Gate → Publish → archivo automático) queda operable end-to-end desde una sola aplicación.

## Dependencias externas explícitas

A diferencia del roadmap de Framework, el de Studio tiene dos hitos que no dependen solo de su propio equipo:
- Fase 1 depende de que Framework no reabra su decisión librería-vs-servicio a mitad de camino (mitigado por ADR-0001, pero no eliminado).
- Fase 4 depende enteramente de un RFC de arquitectura de AKE que hoy no existe.

Este roadmap se revisa cuando cualquiera de esas dos dependencias se resuelva del lado ajeno, no solo cuando Studio termine su propio trabajo.
