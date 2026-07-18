# RFC-0001: Protocolo de Integración Studio ↔ Framework / AKE / AthenaLab

- Estado: **Proposed**
- Fecha: 2026-07-17

## Problema

Athena Studio necesita coordinar tres sistemas que, confirmado por lectura directa de sus propios repositorios, no exponen ningún contrato de integración definido:

- Athena Framework se invoca hoy exclusivamente in-process (`IEditorialCaseOrchestrator.RunAsync`); su propia documentación (`docs/api/README.md`) declara que la decisión librería-vs-servicio está abierta.
- AKE excluye explícitamente "APIs, protocolos, mecanismos de integración" como Non-Goal de su RFC-002 vigente — lo difiere a un RFC de arquitectura futuro que todavía no existe.
- AthenaLab no tiene ningún mecanismo automatizado; el archivado de un caso es hoy un procedimiento manual disciplinado sobre git.

Sin resolver esto, Studio no puede avanzar de Architecture a implementación — no hay nada que un adaptador pueda implementar todavía.

## Evidencia

Investigación directa de los tres repos (2026-07-17), no una suposición de este RFC:
- `AthenaFramework/docs/api/README.md`: "Vacío. No hay contrato de API todavía."
- `AthenaFramework/ATHENA_OPERATOR_WORKFLOW.md`: "no existe todavía ninguna capa de interfaz sobre el pipeline."
- `AthenaKnowledge/docs/rfc/0002-*.md`: excluye mecanismos de integración como Non-Goal explícito.
- `AthenaLab/README.md`: "acá no se diseña, no se implementa... se usa, y se registra cómo se usó" — archivado manual, un commit por caso, `feedback.md` append-only.

## Non-Goals

Este RFC no decide el stack de Studio, no decide si Framework se convierte en servicio, no decide el modelo de dominio interno de AKE, y no reabre ninguna decisión ya cerrada en `ARCHITECTURE_BASELINE.md` de Framework. Propone únicamente el *protocolo de frontera* que Studio necesita para operar hoy, con la menor superficie de acoplamiento posible hacia decisiones que otros equipos todavía no tomaron.

## Alternativas consideradas

1. **Esperar a que Framework y AKE definan sus propios contratos de integración antes de empezar Studio.** Rechazada: bloquearía Studio indefinidamente contra decisiones fuera de su control, y Studio es precisamente el consumidor mejor posicionado para *informar* esas decisiones con un caso de uso real, no solo esperarlas.
2. **Studio impone un contrato rígido y pide a Framework/AKE que se adapten.** Rechazada: invierte la relación de dependencia real — Framework está congelado en v1 y AKE tiene su propio proceso de RFC en curso; Studio es el sistema nuevo, no los otros dos.
3. **Acoplamiento fuerte y directo (Studio referencia tipos internos de Framework/AKE sin capa de adaptación).** Rechazada: viola el Core Principle del Charter de Studio (orquestar sin absorber juicio de dominio) y haría cualquier cambio futuro de Framework o AKE un cambio breaking inmediato en Studio.

## Propuesta

**Framework**: Studio consume Framework como librería .NET in-process en la primera versión (ver ADR-0001), detrás de un `FrameworkAdapter` propio que expone únicamente lo que Studio necesita (crear `EditorialRequest`, leer `Lifecycle`/`EditorialStatus`/`HumanGate`, resolver un gate). Si Framework decide después exponer un servicio, solo el adaptador cambia.

**AKE**: Studio propone — no impone — un contrato mínimo de frontera, anclado en los conceptos que AKE ya aceptó en su propio RFC-002 (`HandoffRequested` / `HandoffResult = HandoffSucceeded | HandoffFailed(reason)`):
- Studio → AKE: `KnowledgeGapSubmission { targetKnowledgeArea, scope, attemptsSoFar }` (mismo shape que `KnowledgeRequest` de Framework, sin traducción innecesaria).
- AKE → Studio: `CandidateFact[]` con `{ statement, provenance, confidence, epistemicState }`.
- Studio → AKE: `ReviewDecision` (uno de los 8 valores ya definidos por AKE).
- Este contrato se marca explícitamente Provisional y sujeto a renegociación completa cuando AKE cierre su propio RFC de arquitectura — Studio no construye nada que asuma que este contrato es final.

**AthenaLab**: Studio automatiza el *procedimiento*, no la *disciplina*. El `AthenaLabArchiver` reproduce exactamente los pasos manuales de hoy (copiar estructura de `_templates/case/`, poblar los nueve artefactos desde los datos ya producidos por Framework/AKE, un commit atómico por caso, `feedback.md` como excepción append-only) sin introducir ningún paso que un operador no pudiera auditar leyendo el commit resultante. Ver ADR-0002 para el detalle de por qué esto no es lo mismo que "reemplazar" la disciplina de AthenaLab.

## Riesgos

- El contrato propuesto para AKE puede quedar obsoleto por completo cuando AKE cierre su RFC de arquitectura — mitigado por aislarlo detrás de `AKEAdapter` y no comprometer el modelo de datos interno de Studio a esa forma.
- Embeber Framework como librería acopla el ciclo de despliegue de Studio al de Framework en el corto plazo — mitigado por ADR-0001, que marca esto como decisión temporal y explícitamente revisable.
- Automatizar AthenaLab antes de validar con casos reales puede introducir un bug que rompa la trazabilidad histórica del repo — mitigado por probar el archiver contra casos ya archivados a mano antes de reemplazar el proceso manual (ver Roadmap, MVP-3).

## Impacto

Desbloquea Architecture (ya escrita asumiendo este protocolo) y habilita empezar MVP-0 sin esperar resoluciones externas. No impone ningún cambio a Framework, AKE o AthenaLab — todo el costo de adaptación vive dentro de los tres adaptadores de Studio.

## Estado y siguiente paso

Proposed. Siguiente paso: validar la sección de AKE informalmente con quien lleve el RFC de arquitectura de AKE cuando exista, y comenzar MVP-0 (solo Framework + AthenaLab) sin esperar esa validación, dado que no depende de ella.
