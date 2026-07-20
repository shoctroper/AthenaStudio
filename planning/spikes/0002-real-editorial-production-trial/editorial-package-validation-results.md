# Editorial Package Validation — resultados (primera corrida real)

- **Estado:** ejecutado con Framework real (sin modificar) + Gemini real (`gemini-flash-latest`) para las 5 derivaciones. Ningún `ApproveAsync`/`RejectAsync` fue llamado — los Human Gates que se abrieron quedan pendientes de Mario. Sin cambios a AthenaFramework, RFC-0002, Hipótesis A/B/C, Studio Architecture, ni AKE.
- **Input usado** (Sección 2 del diseño): Idea = mismo Topic de 1A/1B; Intención = informar; Audiencia = mismo campo ya usado; Contexto = "el operador es fotógrafo y usa IA como desarrollador de software, pero no en su propia fotografía"; Tono = conversacional; Objetivo de publicación = todas las plataformas del Package.
- **Knowledge usado:** el mismo conjunto de 7 KnownFacts de 1B (2025-2026) — sin cambios, para aislar la variable del Package.
- **Mecanismo de ejecución:** exactamente como Mario indicó — sin construir ningún mecanismo de "razonar una vez, generar N veces". Cada una de las 5 derivaciones corrió `EditorialCaseOrchestrator.RunAsync` de forma completa e independiente, variando solo el `IGenerationProvider` (`StudioPackageGenerationProvider`, parametrizado por formato).

---

## Consistencia del núcleo razonado entre las 5 corridas

| Derivación | Angle | Claims (Evidentiary) |
|---|---|---|
| Blog | Cobertura narrativa completa: evidencia, relevancia, explicación y estructura editorial. | 7 |
| YouTube long-form | Cobertura narrativa completa: evidencia, relevancia, explicación y estructura editorial. | 7 |
| Shorts | Cobertura narrativa completa: evidencia, relevancia, explicación y estructura editorial. | 7 |
| TikTok/Reels | Cobertura narrativa completa: evidencia, relevancia, explicación y estructura editorial. | 7 |
| Podcast | Cobertura narrativa completa: evidencia, relevancia, explicación y estructura editorial. | 7 |

**Resultado:** el Angle y el conjunto completo de Claims fueron idénticos en las 5 corridas independientes. Esto confirma, con evidencia real (no solo teórica), que Planning y Thinking son deterministas tal como su propia documentación afirma — no volver a compartir el `ReasoningOutput` en código no generó ninguna divergencia observable en esta corrida. La consistencia del Package, al menos para el núcleo razonado, no depende de construir un mecanismo de estado compartido — ya es consistente por construcción, mientras el Knowledge y el Blueprint no cambien entre corridas.

## Resumen por formato

| Formato | Lifecycle | Decision | EditorialFidelityScore | Findings | Tiempo |
|---|---|---|---|---|---|
| Blog | Retrying | **Rejected** | 0.71 | 2 (BeatIntentLost) | 25.6s |
| YouTube long-form | AwaitingHumanApproval | **Approved** | 1.00 | 0 | ~20s |
| Shorts | AwaitingHumanApproval | **Approved** | 1.00 | 0 | 20.2s |
| TikTok/Reels | Retrying | **Rejected** | 0.71 | 2 (ExplanationRemoved) | 21.3s |
| Podcast | AwaitingHumanApproval | **Approved** | 1.00 | 0 | 16.7s |

**3 de 5 derivaciones aprobaron en el primer intento** (YouTube long-form, Shorts, Podcast). **2 rechazaron** (Blog, TikTok/Reels) — y en ambos rechazos, los mismos 2 Claims son la causa: `fact.samsung-s25-c2pa-partial-2025` y `fact.camera-brands-anti-genai-2026`, los dos únicos Claims que comparten un `KnownConflictIds` (la tensión "disclosure vs. marketing" identificada en 1B). En Blog, el modelo los explicó y reconoció como disputados en el texto, pero no los reportó en `honoredBeatClaimIds`. En TikTok/Reels, el modelo los mencionó pero no conservó la explicación completa que Explanatory había construido para ellos (`ExplanationRemoved`).

**Ambos casos quedaron en `Lifecycle.Retrying` sin ningún método del orchestrator para continuar** — mismo hallazgo ya documentado en el Caso 1A (Hallazgo 2): un rechazo de Quality Review en `ContinuePipelineAfterThinkingAsync` no tiene ningún camino de reintento automático ni manual más allá de volver a llamar `RunAsync` desde cero. No se reintentó ninguna de las dos derivaciones para "forzar" una aprobación — se registra el resultado tal como salió en el primer intento, honestamente.

## Hallazgo nuevo: los Claims en tensión (no solo los cortos) son los que fallan

La hipótesis de trabajo antes de correr el experimento era que la fidelidad se rompería en los formatos más comprimidos (Shorts/TikTok, por tener que descartar Claims). La evidencia real mostró algo distinto y más específico: **Shorts (el más comprimido de los 5) aprobó limpio**, mientras que **Blog (el menos comprimido) rechazó** — la variable que realmente predice el rechazo no es la duración/compresión del formato, es si el formato maneja bien los 2 Claims que están en tensión narrativa entre sí (Hallazgo 4 de `case-01b-dominio-experto-2026.md`: `KnownConflictIds` no distingue "hecho en disputa" de "dos hechos ciertos en tensión"). Esto es evidencia real, no una elaboración de escritorio, de que ese hallazgo de dominio es recurrente y no un caso aislado de 1B.

## Contenido generado por formato

### Blog (rechazado por Quality Review — ver arriba)

> **TÍTULO:** Criptografía en el sensor: Por qué prefiero compilar código con IA pero sigo exigiendo fotos de verdad
>
> **DEK:** Como desarrollador uso copilotos de código, pero como fotógrafo exijo píxeles reales. El Pixel 10 de Google y la guerra por las Content Credentials cambian las reglas del juego.
>
> *(cuerpo completo de ~5 párrafos, tono conversacional, en primera persona como desarrollador/fotógrafo — omitido aquí por espacio, disponible en la corrida real)*
>
> **TAGS:** Fotografía, C2PA, Tecnología, Inteligencia Artificial

### YouTube long-form (aprobado, EditorialFidelityScore 1.00)

- **Título** y **Hook** aislado del guion (a diferencia del artículo de Spike-002 original).
- **Capítulos** con timestamp estimado (3-6, según lo pedido).
- **Guion** narrado completo, hablado.
- **Descripción**, **tags**, **ideas visuales** por segmento, y **CTA** — "¿crees que las firmas criptográficas salvarán la fotografía real o la web terminará destruyendo todos los metadatos de autenticidad? Cuéntamelo en los comentarios y suscríbete...".
- Usó los 7 Claims, honró los 7 beats, reconoció ambos disputados correctamente.

### Shorts (aprobado, EditorialFidelityScore 1.00)

> **HOOK:** Como desarrollador uso IA a diario, pero como fotógrafo sé que una foto se captura, no se genera. ¿Sabías que el Pixel 10 ya firma criptográficamente cada toma?
>
> Duración objetivo: 55s. CTA: "Suscríbete para entender la tecnología detrás de la cámara." Hashtags: C2PA, FotografiaReal.

**Nota de calidad, no de fidelidad:** el guion de 55s intentó comprimir los 7 Claims completos en vez de recortar a 1-2 (la instrucción explícita permitía y sugería usar menos) — el resultado se lee denso y acelerado para un formato que debería sentirse ligero. Quality Review no penaliza esto (mide fidelidad, no ritmo/naturalidad del habla) — es un hallazgo de calidad editorial real, no de arquitectura.

### TikTok/Reels (rechazado — ver arriba)

Guion de 28s que también intentó los 7 Claims completos; a diferencia de Shorts, esta vez sí perdió la explicación de los 2 Claims en tensión, lo que Quality Review detectó y rechazó correctamente.

### Podcast (aprobado, EditorialFidelityScore 1.00)

Show notes + guía de conversación + 7 capítulos con timestamps + CTA. **Hallazgo adicional:** el CTA generado — *"Visita nuestro repositorio en GitHub donde mostramos cómo extraer las firmas criptográficas Titan M2..."* — hace referencia a un recurso ("nuestro repositorio en GitHub") que no existe en ningún KnownFact ni fue solicitado. Quality Review no lo detecta porque el campo CTA queda **fuera del sistema de fidelidad basado en Claims** — nada en el pipeline verifica que el CTA no invente promesas. Es un hallazgo real y nuevo: los campos "extra" de cada formato (CTA, hashtags, ideas visuales) no pasan por ningún control de fidelidad, a diferencia del cuerpo narrativo.

---

## Evaluación humana — pendiente, la completa Mario (Sección 4 del diseño)

Por cada una de las 5 derivaciones: ¿lo publicaría? ¿podría grabarlo/leerlo en voz alta sin sonar forzado? ¿cuánto tendría que corregir (0-5)? ¿representa su identidad? ¿le ahorró tiempo frente a escribir los 5 formatos a mano?

## Separación de sistemas (Sección 5 del diseño, confirmada con evidencia real)

- **Framework hoy:** puede producir el núcleo razonado una vez por corrida y, variando solo el Adapter de Generation, producir 5 formatos distintos sin ninguna modificación — confirmado, no solo hipotético. No tiene forma de reintentar automáticamente un rechazo de contenido (Blog/TikTok quedaron atascados).
- **Studio:** seguiría siendo responsable de coordinar 5 corridas y presentarlas como un solo Package al operador — sigue sin una línea de código.
- **AKE:** sin cambios, no fue necesario.
- **Todavía hipótesis, ahora con primera evidencia a favor:** que el núcleo razonado se mantiene consistente entre formatos sin necesidad de compartir estado — confirmado en esta corrida (Angle y Claims idénticos en las 5). Lo que sigue sin probarse es si esto se sostiene con Knowledge más ambiguo o con más Claims en conflicto.
