# Caso 1 — Dominio donde el operador tiene conocimiento profundo

- **Tema:** "¿La IA está cambiando realmente la fotografía o solo las herramientas del fotógrafo?"
- **Estado:** Ejecutado de punta a punta con Framework real y un proveedor LLM real (Gemini, `gemini-flash-latest`). Pipeline completo hasta `AwaitingHumanApproval` — **falta la Sección 7.3 (Evaluación humana final) y 7.4 (comparación contra baseline), que solo Mario puede completar.**
- No se llamó a `ApproveAsync`/`RejectAsync` — el Human Gate de Approval sigue abierto, tal como exige el Charter (el sistema nunca publica por sí mismo).

---

## 7.1 Input original

- **Idea inicial del operador:** "¿La IA está cambiando realmente la fotografía o solo las herramientas del fotógrafo?"
- **`EditorialRequest` generado:**
  - `Topic`: "¿La IA está cambiando realmente la fotografía o solo las herramientas del fotógrafo?"
  - `SuggestedBlueprintId`: `blueprint.feature` (el más exigente: requiere las 4 capacidades de Thinking — Evidentiary, Relevance, Explanatory, Structural)
  - `Audience`: "Creadores de contenido y fotógrafos con experiencia práctica, interesados en tecnología"
- **Información manual aportada — Intención y Contexto inicial:** "Intención: explorar si el cambio es real o solo de herramientas, para un fotógrafo/creador con criterio propio. Contexto: el operador ya conoce el tema (fotografía computacional, IA generativa) y puede evaluar exageraciones."

  **Hallazgo (Sección 7.5):** ninguno de estos dos datos tiene dónde vivir en `EditorialRequest` (ADR-0004) — el contrato real solo admite `Topic`, `SuggestedBlueprintId`, `Audience`, `Deadline`, `Angle`, `OutputMedium`. Intención y Contexto se prepararon y documentaron aparte, pero nunca llegaron al pipeline real. Esto es evidencia directa para la Sección 5 del Editorial Execution Contract ("qué no debería pedir Athena, y qué sí necesita para razonar") — Framework hoy no tiene dónde recibir la intención del operador salvo disfrazada de Topic.

- **KnownFacts proporcionados (6, preparados a mano antes de correr el caso):**

| Id | TrustTier | Volatility | Conflictos | Statement |
|---|---|---|---|---|
| `fact.computational-photography` | Verified | Stable | — | Fotografía computacional en smartphones modernos (fusión de exposiciones + ML). |
| `fact.generative-fill-2023` | Verified | Evolving | — | Adobe lanzó Generative Fill (Firefly) en Photoshop, mayo 2023. |
| `fact.sony-award-controversy-2023` | Verified | Stable | — | Boris Eldagsen ganó y rechazó el Sony World Photography Awards 2023 con una imagen 100% IA. |
| `fact.samsung-moon-controversy-2023` | Provisional | Stable | `conflict.samsung-space-zoom-es-manipulacion` | Un usuario demostró en 2023 que Space Zoom de Samsung agrega detalle lunar vía IA. |
| `fact.samsung-official-response-2023` | Provisional | Stable | `conflict.samsung-space-zoom-es-manipulacion` | Samsung respondió que solo "mejora" la imagen, sin fabricar contenido. |
| `fact.c2pa-content-credentials` | Verified | Evolving | — | Estándar C2PA/Content Credentials impulsado por Canon/Nikon/Sony/Adobe desde 2023. |

- **Tiempo invertido preparando el caso:** redactar y estructurar estos 6 KnownFacts (Statement + TrustTier + Volatility + Provenance + KnownConflictIds) tomó aproximadamente 20-25 minutos de trabajo real (investigación breve para verificar fechas/atribución + redacción en el formato que `IKnowledgeRepository` exige). Esto es, hoy, 100% trabajo manual del operador — no hay ningún Knowledge Acquisition automático (AKE no tiene código real todavía).

---

## 7.2 Pipeline execution trace

Traza real (`ExecutionTraceRecorder`), timestamps de la corrida final:

```
[03:24:41.471] PlanningResolved
[03:24:41.474] KnowledgeAssembled
[03:24:41.482] ThinkingSessionCompleted
[03:24:55.329] GenerationCompleted
[03:24:59.661] QualityReviewCompleted
[03:24:59.661] HumanGateOpened
```

- **Planning result:** Blueprint `blueprint.feature`, Angle = "Cobertura narrativa completa: evidencia, relevancia, explicación y estructura editorial." (default del Blueprint, el operador no especificó uno propio), Audience tomada del request, 4 capacidades activas.
- **KnowledgeBundle utilizado:** los 6 KnownFacts de 7.1, resueltos sin ningún Knowledge Gap (todos preparados de antemano — Caso 1 no ejercita Knowledge Mediation, eso es Spike-001).
- **Thinking output:** las 4 capacidades (Evidentiary, Relevance, Explanatory, Structural) completaron con éxito en el primer intento — sin retries, sin degradación.
- **Generation provider utilizado:** `StudioGeminiGenerationProvider` (propio de Spike-002, ver Sección 7.5) contra Gemini real, modelo `gemini-flash-latest`. **No es un template ni un passthrough trivial** — confirmado explícitamente (Sección 5 del work package).
- **Quality Review result:** `Decision: Approved`, `EditorialFidelityScore: 1.00`, `Findings: 0`. `WritingQuality` (dimensión subjetiva, real, vía Gemini): `score=0.98`, "excelente calidad de redacción... claridad impecable... tono natural, sofisticado y propio de la prosa periodística".
- **Human Gate decisions:** ninguna todavía — `HumanGateOpened` (Approval) es el último evento de la traza. **Pendiente de que Mario decida Approve/Reject.**

---

## 7.3 Evaluación humana final — PENDIENTE, la completa Mario

*(No auto-completada por el harness — son juicios de confianza/utilidad que no pueden auto-asignarse. El Draft completo está en la Sección 7.1 de más abajo — "Draft generado" — para que puedas leerlo y puntuar.)*

- **Utilidad (0-5):** ¿Esto te acerca a un contenido publicable? → _pendiente_
- **Corrección factual (0-5):** ¿Confiás en que los hechos utilizados son correctos? → _pendiente_
- **Calidad narrativa (0-5):** ¿La estructura y explicación funcionan? → _pendiente_
- **Trabajo requerido (0-5):** ¿Cuánto tendrías que corregir? (5 = casi nada) → _pendiente_

## 7.4 Comparación contra baseline — PENDIENTE, la completa Mario

- **Sin Athena:** tiempo estimado que te tomaría escribir vos mismo un guion equivalente sobre este tema + pasos manuales que harías → _pendiente_
- **Con Athena:** tiempo real invertido (ver 7.1: ~20-25 min de preparación de Knowledge + ejecución del pipeline en ~18 segundos) + pasos realmente realizados: redactar 6 KnownFacts, correr el harness, leer el resultado → _falta sumar tu tiempo de revisión/corrección, si la hay_

---

## Draft generado (Generation real, Gemini `gemini-flash-latest`)

> En abril de 2023, el fotógrafo Boris Eldagsen ganó la categoría creativa del Sony World Photography Awards con una imagen generada enteramente por IA, y luego rechazó el premio públicamente para abrir un debate sobre si ese tipo de imagen debía competir junto a fotografías reales. Este hito expone una realidad más amplia: los smartphones modernos usan fotografía computacional —fusión de múltiples exposiciones y modelos de machine learning— para producir fotos de baja luz y modo retrato, en vez de depender solo de óptica y sensor. Asimismo, en mayo de 2023 Adobe lanzó Generative Fill en Photoshop, una herramienta que usa el modelo de difusión Firefly para agregar, extender o reemplazar contenido de una imagen a partir de instrucciones de texto. Para mitigar la confusión, desde 2023 fabricantes de cámaras como Canon, Nikon y Sony, junto con Adobe, impulsaron el estándar C2PA (Content Credentials) para incrustar metadatos criptográficos que certifiquen si una imagen fue capturada ópticamente o editada/generada con inteligencia artificial.
>
> Sin embargo, existen tensiones tecnológicas aún no resueltas y sujetas a disputas activas. Por ejemplo, en marzo de 2023 un usuario alegó demostrar que la función Space Zoom de Samsung agregaba detalle a fotos de la Luna que no estaba presente en la imagen borrosa original, usando un modelo de IA entrenado con imágenes lunares; no obstante, la veracidad de esta demostración sigue en disputa y no se asienta como un hecho definitivo. En respuesta, Samsung afirmó de forma controvertida que la función 'mejora' la imagen mediante procesamiento de IA basado en detalle real captado por el sensor, rechazando que se trate de una fabricación de contenido inexistente, un argumento que también permanece bajo debate.
>
> Al final, la consolidación de la fotografía computacional y de herramientas como Generative Fill nos obliga a reevaluar la naturaleza de la imagen digital. Mientras que controversias artísticas como la de Eldagsen en el Sony World Photography Awards aceleran la discusión ética, la implementación de estándares como C2PA busca aportar claridad técnica sobre el origen real de cada captura.

- ReferencedClaimIds (6): los 6 KnownFacts, todos citados.
- AcknowledgedDisputedClaimIds (2): los dos facts de Samsung — correctamente presentados como en disputa, nunca como hecho asentado.
- ExplainedClaimIds (6): los 6, con explicación incorporada.

---

## 7.5 Notas cualitativas y fricciones (Framework First — hallazgos registrados, no resueltos en nombre de Framework)

**Hallazgo 1 — `EditorialRequest` no tiene dónde recibir Intención ni Contexto inicial.** Ver Sección 7.1. Impacto en H-P1: esto es infraestructura, no calidad editorial — pero sí es evidencia directa de que el "Input del operador" del Editorial Execution Contract (Sección 1: Intención, Contexto) no tiene representación real en Framework hoy. No se modificó Framework para resolverlo.

**Hallazgo 2 — el `GeminiGenerationProvider` real de Framework (Spike-007) rechaza sistemáticamente contra `blueprint.feature`.** Primera corrida (con el `GeminiGenerationProvider` real de Framework, sin modificar) produjo un Draft de buena calidad (`WritingQuality` 0.98) pero Quality Review lo rechazó con `BeatIntentLost` en el 100% de los Claims (`EditorialFidelityScore: 0.00`) — porque ese Adapter nunca fue actualizado, tras Spike-012 de Framework, para pedirle al LLM el campo `HonoredBeatClaimIds` que `Draft` ya soporta y que `QualityReviewEngine` exige cuando Structural está activa. El caso quedó en `Lifecycle.Retrying` **sin ningún método del orchestrator para continuar desde ahí** (`ResumeAfterKnowledgeContributionAsync` solo aplica a un HumanGate de Contribution; no existe un "ResumeAfterQualityRejection"). Nadie había corrido el `GeminiGenerationProvider` real contra `blueprint.feature` con contenido real antes de este Spike — los tests de Framework que sí usan `blueprint.feature` (Spike-016) usan siempre un provider stub/fiel (`ScenarioFaithfulGenerationProvider`), nunca el adapter real de LLM. **No se modificó `AthenaFramework.GeminiGenerationProvider`** — se construyó `StudioGeminiGenerationProvider`, un Adapter equivalente propio de Spike-002 (mismo endpoint, mismo Decision Boundary de ADR-0011) que sí pide `honoredBeatClaimIds`. Con ese Adapter, la segunda corrida fue aprobada limpiamente (`EditorialFidelityScore: 1.00`, 0 findings). Esta necesidad de un campo adicional en el Adapter real de Framework queda registrada como hallazgo para que Framework decida si lo adopta — no se resolvió en su nombre.

**Hallazgo 3 — bloqueo de cuota/billing en dos proveedores LLM reales antes de conseguir uno funcional.** La primera API key de Gemini (proyecto sin billing) devolvió `429 quota exceeded, limit: 0` en los 4 modelos probados (`gemini-2.0-flash`, `-001`, `-lite`, `gemini-2.5-pro`). Una key de DeepSeek devolvió `Insufficient Balance` (autentica, pero sin saldo prepago). La segunda key de Gemini funcionó, pero solo con modelos "vigentes" (`gemini-flash-latest`, `gemini-3-flash-preview`, `gemini-3.5-flash`) — los modelos `2.0-*` seguían con cuota 0 incluso en ese proyecto, sugiriendo que Google dejó de asignar cuota gratuita a esa familia de modelos. Esto no es una limitación de Athena ni de Spike-002 — es fricción real de operar con proveedores LLM externos, y vale la pena que quede registrada: cualquier despliegue real de Studio depende de tener billing/cuota resuelto de antemano, no es algo que se resuelva "sobre la marcha".

**Estado de H-P1 (Caso 1, parcial):** el pipeline completo — Planning, Knowledge (con conocimiento 100% preparado a mano), las 4 capacidades de Thinking, Generation real, y Quality Review real — produjo un Draft con `EditorialFidelityScore: 1.00` y `WritingQuality: 0.98`, que cita correctamente las 6 fuentes y marca las 2 disputadas como tales. Esto es evidencia real a favor de H-P1 en la dimensión mecánica (fidelidad + redacción), pero **el veredicto de H-P1 para este caso sigue abierto** hasta que Mario complete la Sección 7.3 (¿esto es útil de verdad, para un experto?) y 7.4 (¿cuánto trabajo ahorró realmente?) — esas dos preguntas son, precisamente, las que ninguna métrica automática puede responder por él.
