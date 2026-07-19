# Spikes — Athena Studio

## Propósito

Mismo mecanismo que adoptó AthenaFramework a partir de su ADR-0012: la forma principal de validar una hipótesis de diseño es código real y desechable, no una nueva vuelta de razonamiento sobre los documentos ya escritos. Studio adopta esta disciplina desde su primer RFC, no después de una fase de "un ADR por decisión" — ver [RFC-0002](../rfc/0002-editorial-session-aggregate.md) y su sección "Disciplina heredada de Athena v1".

Un Spike es un experimento acotado en el tiempo que valida — o refuta — una hipótesis concreta dejada explícitamente abierta por un RFC. No es una implementación completa de Studio.

## Regla central

Un Spike **no genera un ADR automáticamente**. Un RFC se promueve a ADR únicamente cuando el Spike produce evidencia empírica suficiente para elegir entre las hipótesis que dejó abiertas — nunca por el razonamiento que motivó al Spike en primer lugar, por sólido que parezca.

Si ninguna hipótesis candidata resulta sostenida por la evidencia, el resultado correcto es documentarlo y abrir una hipótesis nueva — nunca forzar una de las existentes para poder cerrar el RFC.

## Qué NO es un Spike

- No es una implementación completa de un contexto de Studio — eso es trabajo de desarrollo normal, una vez que el Spike ya validó el enfoque.
- No reemplaza un RFC — si la pregunta es de diseño ("¿qué necesita coordinar Editorial Orchestration?"), es un RFC. Si la pregunta es "¿este enfoque concreto sostiene el flujo sin fricción, con código real?", es un Spike.
- No decide stack, persistencia definitiva, ni contratos públicos — salvo que ese sea, explícitamente, el objeto de la hipótesis bajo prueba.

## Formato

`NNNN-titulo-en-kebab-case/` — carpeta con un `README.md`. Antes de escribir código, el `README.md` es el **paquete de trabajo del Spike**: objetivo, hipótesis, evidencia mínima a producir, criterios de éxito/fracaso, artefactos congelados, decisiones prohibidas, y qué debe existir al cierre. Una vez ejecutado, el mismo `README.md` se actualiza con el veredicto (qué se encontró, si confirma o refuta, recomendación) — nunca se reemplaza, se completa.

## Estado actual

**Spike-001 — Editorial Orchestration Aggregate**: en diseño, pendiente de revisión del stakeholder antes de ejecutarse. Ver `0001-editorial-orchestration-aggregate/README.md`. Compara las tres hipótesis de RFC-0002 (aggregate unificador / bounded contexts independientes / aggregate mínimo de identidad) contra el flujo Intake→Framework→AKE→Archive.
