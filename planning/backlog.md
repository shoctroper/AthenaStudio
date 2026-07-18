# Backlog — Athena Studio

## Propósito

Lista de tareas concretas pendientes, sin compromiso de orden ni fecha. El orden vive en `roadmap.md`; el backlog captura los huecos (`S1`, `S2`...) antes de que se conviertan en RFC/ADR o en trabajo planificado. Numeración `S` propia de Studio, independiente de los `G` de AthenaFramework y de cualquier numeración futura de AKE.

## Responsabilidades

- Capturar huecos de diseño y tareas de implementación antes de comprometerlas a una fase del roadmap.

## No incluye

- Decisiones ya tomadas (→ `adr/`).
- Propuestas formales en discusión (→ `rfc/`).

## Estado actual

### Resueltos en esta pasada de discovery
- [x] S1 — Modo de integración con Framework (librería vs. servicio) → ADR-0001.
- [x] S2 — Tensión entre "archivado automático" del Charter y disciplina manual de AthenaLab → ADR-0002.
- [x] S3 — Protocolo mínimo de invocación a AKE, dado que AKE no lo define → RFC-0001.
- [x] S12 — Observación #3 del ARB (¿hace falta un aggregate propio de sesión editorial?) → [RFC-0002](rfc/0002-editorial-session-aggregate.md), Proposed — explícitamente como hipótesis a testear, no como modelo adoptado (corrección del stakeholder, 2026-07-17).

### Huecos abiertos, sin RFC/ADR propio todavía

- [ ] S4 — Diseño de UX del Human Gate: cómo se presentan `Clarification`, `Contribution`, `Escalation` y `Approval` sin ocultar Editorial Status ni Confidence. Bloquea Fase 2 del roadmap.
- [ ] S5 — Esquema concreto de persistencia de la coordinación de Editorial Orchestration (PRD, pregunta abierta #6). Depende del resultado de S13 — no tiene sentido diseñar el esquema antes de saber si hay un aggregate que persistir.
- [ ] S13 — Ejecutar el Spike de dominio de RFC-0002 (in-memory, sin adaptadores externos) comparando Hipótesis A (aggregate unificador), B (bounded contexts independientes por eventos) y C (aggregate mínimo de identidad). **Bloquea el inicio de `FrameworkAdapter`** — es el prerequisito de entrada a Fase 1. RFC-0002 se promueve a ADR únicamente con la evidencia que produzca este Spike, nunca antes.
- [ ] S6 — Qué pasa si el operador cierra Studio con un Human Gate abierto (PRD, pregunta abierta #5) — depende de investigar si Framework tolera pausas indefinidas en `AwaitingHuman`.
- [ ] S7 — Validación byte a byte del `AthenaLabArchiver` contra casos históricos archivados a mano, antes de habilitar Fase 3 en producción.
- [ ] S8 — Definir si Reviewer (AKE) y Operador (Studio) pueden separarse en roles distintos en el futuro, o si Studio asume permanentemente que son la misma persona (heredado sin resolver del PRD de AKE).
- [ ] S9 — Selección de stack concreto para Studio (Architecture, sección 5) — depende de si Studio se despliega junto a Framework (.NET) o separado.
- [ ] S10 — Contrato de reintentos/timeouts cuando `AKEAdapter` o `AthenaLabArchiver` fallan — Never Fail Silently exige que el operador lo vea, pero el mecanismo concreto no está diseñado.

### Diferido — bloqueado externamente

- [ ] S11 — Implementación final de `AKEAdapter` contra el contrato real de AKE. No se puede cerrar hasta que AKE publique su propio RFC de arquitectura; el contrato de RFC-0001 es una propuesta, no un hecho consumado.
