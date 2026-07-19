# Pausa de producto — ¿guion o artículo? (después del Caso 1B)

- **Tipo:** pausa de análisis de producto, no arquitectónica. No modifica AthenaFramework, RFC-0002, Studio Architecture, ni abre ningún ADR.
- **Motivo:** el Caso 1B confirmó que el Knowledge fresco mejora la relevancia temporal del resultado — pero al leer el Draft con ojo de producto, la pregunta que realmente importa no es "¿es fiel?" (ya lo es, `EditorialFidelityScore: 1.00` en 1A y 1B), sino: **¿esto es lo que Athena existe para producir?** Athena no existe para construir un Knowledge Repository — existe para ayudar a generar mejores guiones con IA. Este documento responde eso, sin diseñar todavía cómo resolverlo.

---

## 1. ¿El output actual representa un guion publicable o solamente un artículo informativo?

Es un **artículo informativo**, no un guion. Evidencia concreta, leyendo el Draft real de 1B (y de 1A, es el mismo patrón):

- Es prosa corrida en párrafos largos, sin ningún quiebre estructural visible.
- No tiene título ni titular — empieza directo con "En septiembre de 2025, Google dio un paso histórico...".
- No hay una línea de apertura diferenciada del resto del texto (un "hook" real, pensado para retener a alguien en los primeros 3-5 segundos de un video, es distinto de la primera oración de un artículo).
- No hay ninguna marca de ritmo, corte de escena, o indicación de qué se dice mientras qué se muestra — algo indispensable para que un editor de video (humano) pueda producir algo con esto.
- No hay CTA (llamado a la acción) en ningún punto.
- El registro es periodístico/editorial escrito ("En resolución...", "se disputa activamente si..."), no hablado — nadie diría esas frases en un guion narrado.

Esto no es un defecto de ejecución: es exactamente lo que `blueprint.feature` está diseñado para producir. `DefaultOutputMedium: "feature"` en `InMemoryBlueprintCatalog` (Framework, `Athena.Infrastructure/Catalogs/InMemoryBlueprintCatalog.cs`) literalmente significa "artículo de revista", no "guion". El pipeline hizo bien su trabajo — el trabajo que le pedimos no era el que necesitábamos.

## 2. ¿Qué artefactos editoriales faltan para acercarlo al objetivo original (generar guiones)?

- **Título / titular.**
- **Hook inicial** como unidad propia, distinta del cuerpo — Structural (Thinking) ya calcula un beat `Hook` (existe en `NarrativeStructure.Beats`), pero Prompt Builder solo lo usa como una instrucción de énfasis/orden ("Ábrelo con esto"), nunca lo separa como una línea de gancho aislable, corta y pensada para audio/video.
- **Estructura de guion legible para producción** — marcas de escena/corte, indicaciones de ritmo o de qué se muestra en pantalla mientras se narra. Hoy no existe ningún lugar en `Draft` (`RawText`, `ReferencedClaimIds`, `AcknowledgedDisputedClaimIds`, `ExplainedClaimIds`, `HonoredBeatClaimIds`) para este tipo de anotación.
- **CTA.**
- **Adaptación real a un formato de salida** (duración objetivo, medio: short/video largo/podcast). El campo `OutputMedium` existe en `EditorialRequest` y en `EditorialPlan`, pero — hallazgo confirmado leyendo el código, no una suposición — **nunca llega al Prompt**: `ContextPackage` (lo único que `PromptBuilder.Build` recibe) transporta `Claims`/`ClaimRelevances`/`ExplanationUnits`/`NarrativeStructure`, nunca `OutputMedium`. Aunque el operador hubiera pedido explícitamente `OutputMedium: "guion de video corto"`, el resultado habría sido idéntico.

## 3. ¿El Editorial Execution Contract debería extender su sección de Output esperado?

Sí, hay evidencia concreta para eso. La Sección 3 actual del Contract dice "Output mínimo" / "Output publicable" / "Evidencia acompañante" en términos genéricos ("el texto del borrador", "un guion listo para revisar") sin enumerar qué distingue a un guion de un artículo. Eso es, en parte, por qué esta brecha no se detectó hasta ahora: el Contract nunca definió un criterio contra el cual este Caso 1B pudiera fallar en esta dimensión.

**Propuesta (no ejecutada todavía, queda para decisión de Mario):** extender la Sección 3 del Contract para que "Output publicable", cuando el objetivo es un guion, incluya explícitamente los artefactos de la pregunta 2 (título, hook aislado, marcas de estructura/ritmo, CTA, formato/duración objetivo) — no como una solución de diseño, sino como el criterio de aceptación que un futuro caso debería cumplir para considerarse Nivel 2.

## 4. Separación de problemas

**Problemas de Framework** (confirmados leyendo el código real, no modificados):
- `OutputMedium` se calcula en Planning (`EditorialPlan.OutputMedium`) pero se pierde antes de llegar a Generation — `StubContextBuilder` nunca lo copia a `ContextPackage`, y `PromptBuilder.Build` ni siquiera lo recibe como parámetro.
- Los 3 Blueprints existentes (`blueprint.default`, `blueprint.opinion`, `blueprint.feature`) apuntan los tres a medios escritos (`article`/`op-ed`/`feature`) — ninguno modela un guion audiovisual.
- `Draft` no tiene ningún campo para título, hook aislado, ni marcas de estructura de producción — su forma actual (texto + 4 listas de trazabilidad de Claims) asume que el resultado final es prosa continua.

**Problemas de Knowledge:** ninguno detectado en este caso. Los KnownFacts de 1B eran relevantes, verificables y suficientes — esta dimensión funcionó como se esperaba.

**Problemas del contrato editorial (Editorial Execution Contract):** la Sección 3 ("Output esperado") es genérica y no distingue guion de artículo — ver pregunta 3.

**Problemas del prompt/contexto del operador:** el `EditorialRequest` de los Casos 1A/1B nunca especificó `OutputMedium` (se dejó el default del Blueprint), y no existe ningún campo real para pedir duración/formato de un guion — aunque el operador hubiera intentado pedirlo, el gap de Framework de la pregunta 4a lo habría descartado de todas formas. Es decir: acá hay dos problemas apilados, no uno solo — el operador no lo pidió, y aunque lo hubiera pedido, no habría cambiado nada.

## 5. Confirmación de límites de esta pausa

No se modificó AthenaFramework. No se modificó RFC-0002 ni las Hipótesis A/B/C. No se modificó Studio Architecture. No se abrió ningún ADR. Este documento es enteramente análisis y evidencia.

## 6. Propuesta de ajuste al experimento (no una solución de diseño)

Para que futuros casos de Spike-002 puedan detectar esta brecha desde el principio, en vez de descubrirla leyendo el resultado después:

- Agregar, a la sección "Case Completion Evidence" de cada caso futuro, una pregunta explícita: **"¿el output es un guion o un artículo?"** — con evidencia concreta (¿tiene título? ¿tiene hook aislado? ¿tiene CTA? ¿está adaptado a un formato/duración?), respondida antes de calificar Utilidad/Calidad narrativa en 7.3.
- En cada caso futuro, especificar explícitamente `OutputMedium` en el `EditorialRequest` (aunque hoy no llegue al Prompt) — para documentar, caso a caso, si ese gap de Framework sigue vigente o si algo cambia.
- No avanzar a Caso 2/3 todavía asumiendo que "Nivel 2 (publicable)" significa lo mismo que "aprobado por Quality Review" — redefinir, para el operador, qué es realmente un resultado publicable en términos de guion antes de seguir generando más artículos bien escritos que no son lo que Athena existe para producir.

La pregunta central sigue siendo la misma que abrió esta pausa: **¿esto reduce el trabajo del creador y aumenta la calidad del contenido — del contenido que realmente se quiere producir (un guion), no de un sustituto (un artículo)?** Con la evidencia de 1A/1B, la respuesta parcial es: el motor de razonamiento y fidelidad funciona bien, pero el objetivo final (guion) todavía no está definido con la precisión suficiente en ningún lugar del sistema — ni en Framework, ni en el Contract, ni en el Request — para que el pipeline pueda apuntar a él.
