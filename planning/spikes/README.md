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

## Regla transversal: Framework First

Enunciada por el stakeholder el 2026-07-17 y aplicada sin excepción en ambos Spikes. **Se registra aquí, en el documento de convención, en vez de repetirse completa en cada work package** (hoy vive duplicada en cuatro lugares — ver `docs/research/DUPLICATED_KNOWLEDGE.md` §2.3).

Un Spike de Studio consume AthenaFramework **exactamente como existe hoy**: no se modifica ningún archivo suyo, no se agregan APIs ni estados, no se crean adaptadores que reinterpreten su contrato para favorecer una hipótesis. Si una hipótesis necesitara un cambio en Framework para funcionar, **esa necesidad es en sí misma la evidencia** — se registra y el Spike se detiene ahí para esa hipótesis, sin resolverlo.

Construir código propio de Studio (adapters, stubs, harness) no viola la regla; modificar Framework, sí.

## Estado actual

> **AthenaStudio está en PAUSED desde 2026-07-19.** No se abren Spikes nuevos hasta que AthenaOS complete la definición del ecosistema.

**Historial de esta sección:**

| Fecha | Cambio |
|---|---|
| 2026-07-17 | Versión inicial — solo Spike-001, "en diseño" |
| 2026-07-19 | Corrección de la deuda T-05: el índice describía un estado que dejó de existir y **no mencionaba Spike-002 en absoluto** |

### Spike-001 — Editorial Orchestration Aggregate · **PAUSADO, sin veredicto**

Compara las tres hipótesis de [RFC-0002](../rfc/0002-editorial-session-aggregate.md) contra el flujo Intake→Framework→AKE→Archive. Ver `0001-editorial-orchestration-aggregate/README.md` y su bitácora `log.md`.

| Etapa | Alcance | Estado |
|---|---|---|
| 1 | Scaffolding neutral (pasos 0-5) | Ejecutada |
| 2 | Hipótesis A — aggregate unificador (pasos 6-11) | Ejecutada |
| 3 | Hipótesis B — bounded contexts por eventos | Ejecutada |
| 4 | Hipótesis C — aggregate mínimo de identidad | **Nunca implementada** |

**Resultado más relevante, y el menos citado del corpus:** Hipótesis A y B produjeron un resultado **byte-idéntico** — mismo trace completo, mismo `Lifecycle` final. El experimento diseñado para elegir entre modelos de coordinación **no los discriminó**. Es un resultado sobre el instrumento, no sobre las hipótesis.

**La Falsification Strategy de su §4 nunca se ejecutó.** No se buscó la condición de carrera que refutaría B, ni se llevó a A al punto donde tendría que cachear contenido ajeno.

La sección "Cierre del Spike" sigue en `(pendiente)`. **RFC-0002 sigue `Proposed`.**

### Spike-002 — Real Editorial Production Trial · **ABIERTO, sin veredicto**

Valida la hipótesis de producto H-P1 (¿Athena v1 produce un borrador editorial útil?) contra Framework real y un proveedor LLM real. Ver `0002-real-editorial-production-trial/README.md`.

| Tramo | Estado |
|---|---|
| Caso 1A — dominio experto, Knowledge 2023 | Ejecutado. Fidelidad 1.00 |
| Caso 1B — mismo tema, Knowledge 2025-2026 | Ejecutado. Fidelidad 1.00 |
| Pausa de producto — ¿guion o artículo? | Documentada |
| Editorial Package Validation — 5 derivaciones | Ejecutada. 3 aprobadas, 2 rechazadas |
| Caso 2 — tema técnico | **Nunca ejecutado** |
| Caso 3 — bajo conocimiento previo | **Nunca ejecutado** |

**H-P1 exige ≥2 de 3 casos en Nivel 1 para validarse.** Se corrió 1, y sin la evaluación humana que Nivel 1 requiere. La sección "Cierre del Spike" sigue en `(pendiente)`.

### Deuda común a ambos Spikes

Ninguno produjo el veredicto, la lista de fricciones ni la recomendación que sus propios work packages exigen. **Ambos pueden cerrarse hoy con la evidencia que ya existe** — Spike-002 como *ambiguo*, Spike-001 como *el caso de prueba no discrimina*. Ver `docs/research/DECISION_CLOSURE_PLAN.md` §Categoría 1.

**Documentos que afecta esta actualización:** `planning/backlog.md` (S13, actualizado en la misma pasada).
**Documentos que quedan pendientes:** las secciones "Cierre del Spike" de ambos work packages, y `planning/rfc/0002-editorial-session-aggregate.md`.
