# Editorial Package Validation — diseño experimental (extensión de Spike-002)

- **Estado:** diseño experimental. Sin implementar. No se escribe código hasta que este documento quede aprobado.
- **No modifica:** AthenaFramework, RFC-0002, Hipótesis A/B/C, Studio Architecture, AKE.
- **No diseña:** entidades, APIs, ni arquitectura. Este documento describe qué evidencia hay que producir y cómo evaluarla — no cómo construirla en código de forma definitiva.
- **Relación con Spike-002:** reutiliza exactamente el mismo motor ya probado en los Casos 1A/1B (AthenaFramework vendorizado sin modificar, Knowledge preparado a mano, Gemini real vía `StudioGeminiGenerationProvider`) — extiende el alcance de "un formato" (artículo) a "el Package completo" (`docs/product/ATHENA_EDITORIAL_PACKAGE.md`).

## Objetivo

Determinar si Athena puede transformar una idea real del operador en un conjunto de contenidos (un Athena Editorial Package) que reduzca de verdad el trabajo necesario para publicar — no si el pipeline puede ejecutar sin errores, no si Quality Review aprueba: la pregunta es si, entregado el Package completo, el operador realmente puede publicar más rápido y con mayor confianza que hoy.

**Pregunta central, sin ambigüedad:** *"Si Athena me entrega este Package mañana, ¿realmente cambia mi capacidad de crear contenido?"*

---

## 1. Caso real completo

**Propuesta (a confirmar por Mario antes de ejecutar):** reutilizar el mismo Topic ya validado en los Casos 1A/1B — *"¿La IA está cambiando realmente la fotografía o solo las herramientas del fotógrafo?"* — con el Knowledge ya actualizado de 1B (2025-2026).

**Motivo metodológico:** este experimento tiene una sola variable nueva que quiere medir — si el Package multi-formato agrega valor real — no la frescura del Knowledge (ya validada en 1B) ni la fidelidad del motor (ya validada en 1A/1B). Reutilizar el mismo tema y el mismo Knowledge aísla esa variable en vez de mezclarla con una nueva. Si Mario prefiere un tema distinto (desarrollo de software con IA, u otro dentro de fotografía/IA/tecnología donde tenga criterio experto propio), se documenta como cambio explícito antes de ejecutar, no como ajuste silencioso.

## 2. Input del operador

Lo que el operador debe proporcionar antes de correr el experimento — documentado explícitamente por caso, igual que en 1A/1B:

- **Idea:** el tema en lenguaje natural, tal como se le ocurre al operador (ya usado: la pregunta sobre fotografía/IA).
- **Intención:** qué busca lograr con este contenido (informar, generar discusión, posicionarse como voz técnica confiable, etc.).
- **Audiencia:** para quién es — mismo campo ya usado en 1A/1B (`EditorialRequest.Audience`).
- **Contexto:** lo que el operador ya sabe o quiere asegurarse que se use, igual que en el Editorial Execution Contract, Sección 1.
- **Tono:** formal, conversacional, provocador, técnico — dato nuevo respecto a 1A/1B.
- **Objetivo de publicación:** en qué plataformas piensa publicar realmente este contenido (todas las del Package, o solo algunas) — esto decide qué derivaciones del Package tienen sentido evaluar.

**Hallazgo heredado, sigue vigente:** `EditorialRequest` (ADR-0004) solo tiene campos reales para Topic/SuggestedBlueprintId/Audience/Deadline/Angle/OutputMedium. Intención, Contexto, Tono y Objetivo de publicación no tienen dónde vivir en el contrato real de Framework hoy — se preparan y documentan aparte, como ya se hizo en 1A/1B, sin que esto se resuelva en este documento.

## 3. Output esperado — el Athena Editorial Package completo

- **Research Summary:** resumen de qué se investigó y por qué esos KnownFacts, no el contenido final.
- **Facts utilizados:** los KnownFacts reales cargados (mismo formato que 1A/1B).
- **Fuentes:** de dónde salió cada Fact (ya se produce hoy, vía `Provenance`).
- **Editorial Angle:** el mismo campo que `EditorialPlan.Angle` ya produce (real, probado).
- **Blog article:** lo que Spike-002 ya sabe producir (Casos 1A/1B).
- **YouTube long-form, Shorts, TikTok/Reels, Podcast:** las 4 derivaciones nuevas — no probadas todavía en ningún caso de Spike-002.

**Pregunta metodológica que este experimento debe responder, no asumir de antemano:** ¿cada derivación de formato requiere una corrida completa de razonamiento (Planning→Knowledge→Thinking) por separado, o alcanza con correr Thinking una sola vez y variar solo Generation/Prompt por formato? Hoy `EditorialCaseOrchestrator.RunAsync` no separa esas dos cosas — cada llamada rehace el pipeline completo. Este experimento debe registrar, como evidencia, si las 5 derivaciones (Blog + 4 nuevas) usan el mismo `ReasoningOutput`/Angle o si se recalculan de forma independiente y potencialmente inconsistente entre sí. Esa consistencia (o su ausencia) es, en sí misma, el dato que responde si "Package" es una idea sostenible o solo una colección de llamadas separadas que casualmente comparten un tema.

**Restricción explícita:** no se diseña en este documento cómo se construye cada derivación (no hay Blueprint para Shorts/TikTok/Podcast en Framework hoy — ver Sección 5). El experimento, al ejecutarse, deberá optar por algún mecanismo concreto (por ejemplo, instrucciones de formato añadidas al mismo Prompt neutral, sin tocar Framework) — esa decisión de implementación se toma recién si este diseño se aprueba, nunca antes.

## 4. Evaluación humana

Mismo criterio que Sección 7.3 de Spike-002 (juicios que no pueden auto-asignarse — los completa Mario después de revisar el Package real), ahora por Package completo y no por formato aislado:

- **¿Lo publicaría?** — sí/no por cada derivación del Package, no una respuesta única para todo.
- **¿Podría grabarlo?** — específico de los formatos hablados (YouTube, Shorts, TikTok/Reels, Podcast): ¿el guion/guía suena natural al leerse en voz alta, o necesita reescritura para sonar hablado?
- **¿Cuánto tendría que corregir?** — 0-5 por derivación (5 = casi nada), igual escala que Spike-002.
- **¿Representa mi identidad?** — pregunta nueva, no cubierta en 1A/1B: ¿el tono/ángulo se siente "propio" del operador, o genérico? Esta es la métrica de "Consistencia de identidad" de `ATHENA_EDITORIAL_PACKAGE.md`, Sección 5, puesta a prueba por primera vez.
- **¿Me ahorró tiempo?** — comparación against el tiempo real que le tomaría producir el mismo conjunto de formatos a mano, uno por uno (no solo el blog, como en 1A/1B) — esta es la métrica central que responde la Pregunta Central del experimento.

## 5. Qué puede hacer hoy cada sistema — separado explícitamente

**Ya puede AthenaFramework hoy (probado, real):**
- Planning, Knowledge (con Knowledge preparado a mano), las 4 capacidades de Thinking, Generation real, Quality Review real, Approval Gate — todo el núcleo razonado que sostendría cualquier derivación del Package.
- Producir **una** forma de Draft por corrida (`RunAsync`) — no tiene ningún concepto nativo de "Package" ni de "múltiples derivaciones del mismo razonamiento".

**Requeriría Studio (no existe en código todavía, solo documentación):**
- La coordinación de "una idea → N derivaciones consistentes entre sí" es exactamente la responsabilidad que el Charter de Studio ya reserva para sí (orquestar, nunca decidir editorialmente) — pero hoy Studio no tiene ni una línea de código, solo Charter/PRD/Architecture/RFC.
- Decidir si las derivaciones comparten un mismo `ReasoningOutput` o se recalculan por separado (Sección 3) es, en última instancia, una decisión de coordinación — el tipo de pregunta que Spike-001 (RFC-0002, Hipótesis A/B/C) ya viene explorando para Editorial Orchestration, aunque desde otro ángulo (coordinación con AKE/AthenaLab, no con múltiples formatos de salida). Vale la pena notar la conexión, sin fusionar los dos Spikes.

**Requeriría AKE:** nada distinto de lo ya sabido — este experimento sigue preparando Knowledge a mano, igual que 1A/1B. AKE no es necesario para validar si el Package agrega valor.

**Todavía es solo hipótesis (lo que este experimento existe para probar):**
- Que reutilizar el mismo núcleo razonado entre formatos ahorra tiempo real y mantiene consistencia de identidad, en vez de producir 5 piezas independientes que casualmente comparten tema.
- Que un Package completo, evaluado por un operador con criterio propio, efectivamente cambia su capacidad real de publicar — no solo su capacidad de generar texto.

## 6. Confirmación de límites de este diseño

No se diseñan entidades, APIs, ni arquitectura en este documento. No se modifica AthenaFramework, RFC-0002, las Hipótesis A/B/C, Studio Architecture, ni AKE. Este documento define únicamente qué evidencia debe producir el experimento y cómo se evalúa — la decisión de construir algo (y qué) queda para después de revisar los resultados.

---

**Próximo paso:** este diseño queda para revisión de Mario. Solo después de su aprobación (y de confirmar o ajustar el Caso 1 propuesto en la Sección 1) se decide si corresponde avanzar a una implementación mínima del experimento.
