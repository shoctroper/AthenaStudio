# Caso 1B — misma pregunta, Knowledge actualizado a 2025-2026

- **Motivo:** observación editorial de Mario sobre el Caso 1A — el pipeline funcionó y produjo un Draft fiel, pero el Knowledge preparado representaba principalmente 2023, mientras la pregunta se evalúa en contexto 2026. No se trata de un fallo del pipeline, sino de evidencia de que **la calidad temporal del resultado depende enteramente de la frescura del Knowledge aportado, no de Framework**.
- **Diseño:** mismo Topic, mismo Blueprint (`blueprint.feature`), mismo pipeline, mismo proveedor (Gemini `gemini-flash-latest`, mismo `StudioGeminiGenerationProvider`). Único cambio: `Case1BKnowledgeRepository` con KnownFacts investigados y redactados para reflejar el estado real 2025-2026 del tema (ver fuentes al final).
- **El Human Gate del Caso 1A sigue abierto, sin resolver**, tal como pidió Mario. Este documento no lo toca.
- No se modificó AthenaFramework. No se abrió ADR. No se construyó AKE.

---

## Resultado 1B

| | Caso 1A (Knowledge 2023) | Caso 1B (Knowledge 2025-2026) |
|---|---|---|
| KnownFacts usados | 6 | 7 |
| Intentos hasta aprobación | 2 (1º rechazado por el hallazgo de `GeminiGenerationProvider`/`HonoredBeatClaimIds`, ya corregido con el adapter propio) | 1 (aprobado directo, ya con el adapter corregido) |
| EditorialFidelityScore | 1.00 | 1.00 |
| WritingQuality (Gemini) | 0.98 | 0.88 |
| Claims marcados como disputados | 2 (los dos de Samsung 2023) | 2 (los dos de la tensión "disclosure vs. marketing" 2025-2026) |
| Tiempo de pipeline (sin preparación de Knowledge) | ~18.2 s | ~24.6 s |
| Tiempo de preparación de Knowledge | ~20-25 min | ~15-20 min adicionales (ver abajo) |

## Diferencia narrativa

1A construye la respuesta alrededor de dos hitos-ancla de 2023 (el premio de Eldagsen rechazado, la controversia del zoom lunar de Samsung) y cierra proyectando a C2PA como la solución técnica "en camino". Es un Draft correcto pero, leído en 2026, describe el *origen* del debate, no su *estado actual*.

1B construye la respuesta directamente alrededor de lo que efectivamente pasó entre 2025 y 2026: la certificación C2PA nativa del Pixel 10, la adopción parcial y desigual de Samsung, el rechazo público y coordinado de los fabricantes de cámara a la IA generativa, el endurecimiento de las políticas de concursos, y el giro cultural hacia la autenticidad. El cierre del Draft ("el mercado parece consolidar ese giro cultural... donde el valor reside firmemente en la autenticidad de la captura humana") responde directamente la pregunta del Topic en tiempo presente, no como antecedente histórico.

**Conclusión de esta dimensión:** el pipeline y el modelo de razonamiento (Thinking) no cambiaron nada — la diferencia narrativa es enteramente atribuible a qué Knowledge se le dio, confirmando la hipótesis de Mario tal cual la planteó.

## Diferencia de relevancia

Ambos Drafts refirieron el 100% de los Claims provistos (6/6 en 1A, 7/7 en 1B) y explicaron el 100% de ellos — Relevance y Explanatory no descartaron nada en ninguno de los dos casos, así que a nivel de "cuántos hechos se aprovecharon" no hay diferencia. La diferencia real está en qué preguntas responde cada conjunto: 1A responde bien "¿cómo empezó este debate?"; 1B responde bien "¿en qué está este debate hoy?" — son relevantes para preguntas distintas, aunque el Topic literal sea idéntico. Esto es una limitación de instrumentación de este mismo Spike, no solo un hallazgo de contenido: el harness actual no imprime el nivel de Relevance (`High`/`Medium`/`Low`) por Claim, así que esta comparación es cualitativa, no cuantitativa — quedaría mejor medida si una futura iteración imprime `ClaimRelevance` explícitamente.

## Tiempo adicional necesario para actualizar Knowledge

Preparar 1B tomó 2 búsquedas web + lectura de resultados + redacción de 7 KnownFacts en el formato exigido por `IKnowledgeRepository`: aproximadamente 15-20 minutos, un tiempo similar al que tomó preparar 1A desde cero (~20-25 min). **Esto es un hallazgo relevante en sí mismo:** actualizar Knowledge no fue más caro que crearlo la primera vez — pero tampoco fue más barato. Hoy no existe ningún mecanismo (en Framework, AKE o Studio) que reduzca ese costo con el tiempo; cada actualización de vigencia requiere el mismo esfuerzo manual completo. Esa es, con evidencia concreta, la clase de problema que Knowledge Acquisition automatizado (AKE) debería resolver — no "encontrar hechos que el operador no sabe", sino "mantener frescos los hechos que ya se cargaron".

## ¿Se acerca más a contenido publicable?

Sí, en el sentido más importante: 1B responde la pregunta del Topic con información vigente, mientras 1A la responde con información desactualizada presentada con la misma confianza. Ningún mecanismo del pipeline (Quality Review, EditorialFidelityScore) detecta esto — ambos casos puntuaron 1.00 en fidelidad, porque fidelidad mide "¿el Draft es fiel al Knowledge que se le dio?", nunca "¿el Knowledge que se le dio sigue siendo válido hoy?". Ese es exactamente el límite que Mario identificó: **la fidelidad editorial y la vigencia temporal son dos preguntas distintas, y Framework hoy solo responde la primera.**

En cambio, 1B tuvo un WritingQuality levemente menor (0.88 vs 0.98) — Gemini señaló prosa más rígida en un par de frases ("se reportó bajo atribución", "En resolución"), posiblemente porque el conjunto de hechos 2025-2026 tiene más densidad temporal/técnica concentrada. No es un problema de vigencia, es una observación de estilo de redacción independiente.

## Hallazgo adicional (Sección 7.5, Framework First — no resuelto)

**Hallazgo 4 — `KnownConflictIds` no distingue "disputa de veracidad" de "tensión narrativa entre dos hechos ciertos".** En 1B, `fact.samsung-s25-c2pa-partial-2025` y `fact.camera-brands-anti-genai-2026` son ambos `Verified` (ningún dato fáctico en disputa) pero comparten un `KnownConflictIds` porque representan una tensión real de la industria (fabricantes de cámara vs. de smartphones). Evidentiary los marcó igual que marcaría dos hechos genuinamente contradictorios (`Certainty.Disputed`), y el Draft terminó escribiendo frases como "se disputa activamente si Samsung fue realmente el primer fabricante..." — cuando lo que realmente está en tensión no es ese dato puntual, sino la política de la industria en su conjunto. Esto no se corrigió (no se modificó Framework); queda registrado como un hallazgo real del modelo de dominio para que Framework lo evalúe si corresponde.

## Fuentes usadas para preparar el Knowledge de 1B (investigación real, no inventada)

- [Every Camera Brand Agrees: Generative AI Doesn't Belong in Photography — PetaPixel](https://petapixel.com/2026/03/26/every-camera-brand-agrees-generative-ai-doesnt-belong-in-photography/)
- [Photography Contest AI Policies: 2026 Database — Lumethic](https://www.lumethic.com/en/articles/contest-ai-policies-database)
- [I love that photographers are protesting AI by focusing on authenticity — Creative Bloq](https://www.creativebloq.com/photography/how-badly-has-ai-actually-affected-photography)
- [Google brings Content Credentials to phones for the first time — DPReview](https://www.dpreview.com/news/0844251010/google-brings-content-credentials-to-phones-for-the-first-time)
- [Content Credentials on Smartphones: What's Available in 2026 — C2PA.ai](https://c2pa.ai/smartphone-guide)
- [Google Pixel 10 Adds C2PA Support to Fight AI Fakes — Gadget Hacks](https://android.gadgethacks.com/news/google-pixel-10-adds-c2pa-support-to-fight-ai-fakes/)
- [C2PA Adoption Tracker: Which Platforms Support Content Credentials in 2026 — Editors Weblog](https://editorsweblog.org/2026/04/12/c2pa-adoption-tracker-platforms-content-credentials-2026)

---

## Draft generado (Generation real, Gemini `gemini-flash-latest`, Knowledge 2025-2026)

> En septiembre de 2025, Google dio un paso histórico al anunciar que el Pixel 10 es el primer smartphone masivo en enviarse con Content Credentials (C2PA) nativas, firmando criptográficamente cada foto desde el chip Titan M2 para alcanzar el Assurance Level 2 del programa de conformidad C2PA. Esto se alinea con una tendencia de control y autenticidad: en la beta de One UI 8 (2025-2026), se reportó bajo atribución que Samsung ajustó su función de zoom lunar para reducir la confusión entre fotografiar la Luna real y generar una imagen asistida por IA, un reconocimiento indirecto de que Space Zoom producía contenido generado. Asimismo, para el ciclo de premios de 2026, prácticamente todos los concursos de fotografía adoptaron políticas explícitas exigiendo capturas reales y prohibiendo imágenes generadas por IA, en un giro marcado respecto a la falta de regulación de años previos. Además, a mediados de 2025 se lanzó el Programa de Conformidad C2PA con un registro público, aunque persiste el problema de que la cadena de autenticidad se rompe cuando las plataformas eliminan estos metadatos. Ante esta saturación, fotógrafos y medios especializados documentan un giro cultural hacia 2026, donde la autenticidad y la imperfección se valoran como un diferencial deliberado para los creadores humanos. Sin embargo, persisten importantes debates sin resolver en la industria. Por un lado, se disputa activamente si Samsung fue realmente el primer gran fabricante de smartphones en enviar credenciales C2PA con el Galaxy S25 a inicios de 2025, pues existen dudas sobre si esta función se limitó solo a imágenes creadas o editadas con IA generativa, dejando desprotegidas las capturas estándar de los usuarios. Por otro lado, también es objeto de disputa si en marzo de 2026 múltiples fabricantes de cámaras como Canon, Nikon, Sony, Fujifilm, OM System, Panasonic y Sigma coincidieron públicamente en rechazar la IA generativa dentro de sus dispositivos para priorizar tecnologías de autenticidad de captura. En resolución, iniciativas como la firma criptográfica del Pixel 10 y los ajustes del zoom lunar de Samsung reflejan la urgencia tecnológica por diferenciar lo real de lo generado. A medida que los concursos fotográficos endurecen sus reglas y el Programa de Conformidad C2PA busca estandarizar la industria pese a los vacíos en las plataformas de subida, el mercado parece consolidar ese giro cultural documentado por expertos en 2026, donde el valor reside firmemente en la autenticidad de la captura humana.

- ReferencedClaimIds (7): los 7 KnownFacts, todos citados.
- AcknowledgedDisputedClaimIds (2): los dos facts en tensión (`samsung-s25-c2pa-partial-2025`, `camera-brands-anti-genai-2026`) — ver Hallazgo 4 sobre por qué esta atribución de "disputa" es semánticamente imprecisa.
- ExplainedClaimIds (7): los 7, con explicación incorporada.

**El Human Gate de 1B también quedó abierto — no se llamó `ApproveAsync`. Falta que Mario complete su propia evaluación (7.3/7.4) para 1B, y decida si esto confirma que la vía correcta es invertir en frescura de Knowledge antes que en Studio/AKE, o si alcanza con lo ya observado para seguir a otro caso.**
