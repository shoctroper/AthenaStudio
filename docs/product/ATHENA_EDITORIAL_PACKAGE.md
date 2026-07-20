# Athena Editorial Package — concepto de producto

> ## ⚠ SUPERADO EN DOS PUNTOS — nota de estado, 2026-07-19
>
> Documento **histórico y válido como registro** de cómo se llegó al concepto. **No es la definición canónica.** Dos de sus posiciones fueron superadas por evidencia posterior y se corrigen en [`ATHENA_EDITORIAL_PACKAGE_PRODUCT_DEFINITION.md`](ATHENA_EDITORIAL_PACKAGE_PRODUCT_DEFINITION.md).
>
> **1. La definición del Package tiene dos capas; son tres.** §1 define *"(a) un núcleo editorial verificado y (b) derivaciones de formato"*. Falta **Publishing Metadata** — precisamente la capa donde la evidencia encontró la única fuga de confianza del sistema: el CTA del podcast inventó un repositorio inexistente sin que nada lo detectara. Definición canónica: `..._PRODUCT_DEFINITION.md` §2.
>
> **2. La opción (C) del blog fue descartada por evidencia.** §6 presenta las tres opciones como *"etapas no excluyentes de un mismo camino"*. La corrida real de 5 derivaciones refutó la opción C (blog como fuente primaria de los derivados): el blog fue el **único formato largo rechazado**, y si las otras derivaciones hubieran dependido de él, su rechazo se habría propagado en vez de aprobar 3 de 5. La independencia entre expresiones salvó el 60% del Package. Ver `..._PRODUCT_DEFINITION.md` §6.2.
>
> **Qué sigue vigente:** el razonamiento que motivó el concepto, el análisis de por qué el output inicial era más útil (§4), y las cinco métricas de éxito de §5 — que **no fueron reemplazadas sino ampliadas** a siete dimensiones, sin que nadie escribiera el mapeo entre ambos conjuntos (deuda registrada: `docs/research/DUPLICATED_KNOWLEDGE.md` §1.3).
>
> **Documentos que afecta:** ninguno — es una hoja del grafo documental.
> **Documentos que quedan pendientes:** el mapeo entre las 5 métricas de este documento y las 7 dimensiones del Product Definition.
> **Referencias:** `docs/research/CONTRADICTION_ANALYSIS.md` C-09 · `EPISTEMIC_REVIEW.md` T-03 · `EVIDENCE_INDEX.md` E-S2-21, E-S2-24.

- **Naturaleza:** documento de producto, no de arquitectura. No modifica AthenaFramework, no abre ADR, no rediseña Studio Architecture, no define AKE. Redefine el objetivo — qué debe producir Athena — antes de decidir qué hay que construir para lograrlo.
- **Motivo:** el Caso 1B de Spike-002 mostró algo más grande que "el resultado es un artículo, no un guion": mostró que Athena, tal como está probado hoy, se comporta como un motor que transforma conocimiento verificado en contenido — y ese conocimiento puede volcarse en más de un formato sin perder su fidelidad. Eso abre una pregunta de objetivo, no solo de formato: ¿la meta original (guiones para YouTube/TikTok/Reels/podcast) sigue siendo la única meta, o el blog editorial es un segundo destino legítimo del mismo motor?

---

## 1. ¿Cuál debería ser la unidad principal de salida de Athena?

Ninguna de las dos opciones que planteaste por separado. La respuesta es la tercera: **un paquete editorial con múltiples formatos, derivados de un mismo núcleo verificado — no un guion suelto ni un artículo suelto.**

Por qué no alcanza con elegir una sola forma:

- Un guion aislado (sin descripción, sin fuentes, sin hashtags) no es publicable por sí solo en ninguna plataforma real — cada plataforma exige metadata que el "guion" tradicional nunca incluyó.
- Un artículo aislado (lo que produjo Spike-002) es publicable en un blog, pero no en video/audio — carece de todo lo que un formato hablado necesita (ver Sección 2).
- Ambos, sin embargo, comparten exactamente lo mismo hasta un punto: el mismo Topic, los mismos KnownFacts, el mismo razonamiento (Evidentiary/Relevance/Explanatory/Structural). Spike-002 ya demostró esto en la práctica — Planning/Knowledge/Thinking no cambiaron nada entre 1A y 1B; lo único que cambió el resultado fue el Knowledge y, si hubiéramos apuntado a otro formato, el Prompt Builder específico de ese formato.

**Definición de trabajo:** un *Athena Editorial Package* es el conjunto de: (a) un núcleo editorial verificado y compartido (Claims, relevancia, explicaciones, estructura narrativa — lo que Framework ya produce hoy en Thinking), y (b) una o más *derivaciones de formato*, cada una con sus propios elementos obligatorios (Sección 2), generadas a partir del mismo núcleo sin volver a razonar desde cero. La unidad de valor para el creador no es "un guion" — es "un Package que cubre los formatos que ese creador realmente publica".

---

## 2 y 3. Salidas posibles y elementos que necesita cada una

| Formato | Elementos obligatorios | Notas 2026 (duración/formato real) |
|---|---|---|
| **Blog / artículo** | título, subtítulo/dek, cuerpo (con subtítulos), fuentes citadas inline, imagen de portada sugerida, meta-descripción (SEO), tags de categoría | Es lo que Spike-002 ya produce hoy casi completo — le falta título, dek, y metadata SEO explícita. |
| **YouTube long-form** | título (optimizado para CTR), hook (primeros 5-15 segundos, aislado del cuerpo), estructura por capítulos con timestamps, guion completo narrado, descripción (con resumen + fuentes + enlaces), tags/hashtags, ideas visuales (qué mostrar en pantalla por segmento), CTA (suscripción/comentario/siguiente video) | Formato más parecido al "output inicial" que describiste — ver Sección 4. |
| **YouTube Shorts** | hook en los primeros 1-3 segundos (crítico: sin hook fuerte, no hay retención), guion muy comprimido (un solo Claim/ángulo, no un tema completo), duración objetivo 50-58 segundos (tope real 3 minutos, pero el rendimiento cae después de ~60s), CTA breve, 1-2 hashtags | La ventana ideal (50-58s) es más corta que el límite técnico (3 min) — el Package debe apuntar a la ventana de rendimiento, no al límite. |
| **TikTok** | hook inmediato (primeros 1-2 segundos), guion hablado corto, duración objetivo 15-60 segundos (aunque la plataforma permite hasta 10 minutos grabado en la app y 60 minutos subido, el "sweet spot" real sigue siendo 15-60s), sonido/trend sugerido (fuera de alcance de lo que Athena puede decidir — es una decisión de producción, no editorial), hashtags (2-4, mezcla de nicho + amplios) | Mismo patrón que Shorts: la plataforma permite más de lo que conviene usar. |
| **Instagram Reels** | hook (primeros 3 segundos), guion corto, duración objetivo 7-15 segundos para alcance a no-seguidores (Instagram penaliza el descubrimiento de Reels de más de 3 minutos fuera del propio círculo de seguidores, aunque el límite técnico llegue a 20 minutos), CTA visual (no solo hablado — texto en pantalla), hashtags | La brecha entre "lo que la plataforma permite" y "lo que efectivamente circula" es la más marcada de todas — el Package debería advertir esto, no solo respetar el límite técnico. |
| **Podcast** | hook/resumen inicial (100-200 palabras, es lo único que un oyente casual lee antes de decidir escuchar), guion o guía de conversación (no siempre palabra por palabra), capítulos con timestamps (5-8 momentos clave), show notes con fuentes y citas, transcripción completa (el activo de SEO de mayor apalancamiento, según práctica 2026), un único CTA por episodio | El hook de podcast es textual (show notes), no hablado — distinto rol que el hook de video. |

**Elemento transversal a todos los formatos, no exclusivo de uno:** las fuentes/evidencia acompañante (Sección 3 del Editorial Execution Contract) — cada formato las expone distinto (inline en blog, en descripción en YouTube, en show notes en podcast, casi ausentes en Shorts/TikTok/Reels salvo un enlace en bio), pero el núcleo verificado que las sostiene es siempre el mismo.

---

## 4. Elementos que hacían útil el output inicial, y por qué superaban al artículo de Spike-002

Tu lista original — título, hook, introducción, cuerpo, cierre, CTA, hashtags, duración, categoría — es, en esencia, el formato **YouTube long-form** de la Sección 2, aplicado de forma genérica. Comparado con el artículo que produjo Spike-002:

- **Título:** el artículo no tiene ninguno — empieza directo con la primera oración. Un creador no puede publicar ni programar contenido sin título; es el primer elemento que falta en cualquier flujo real de publicación.
- **Hook:** Structural (Thinking, real, ya probado en Spike-002) SÍ calcula un beat `Hook` — pero Prompt Builder lo usa solo como instrucción de orden ("ábrelo con esto"), nunca lo separa como una línea propia, corta, pensada para retener en los primeros segundos. El artículo tiene una "primera oración", no un hook.
- **Introducción / cuerpo / cierre:** el artículo sí tiene estas tres partes implícitamente (por eso Structural funciona) — la diferencia es que en un guion hablado estas partes deben sonar diferentes (dirigidas a un oyente/espectador, no a un lector), algo que ningún Prompt actual pide.
- **CTA:** ausente en el artículo — no forma parte de ningún Blueprint ni de ningún campo de `Draft` hoy.
- **Hashtags:** ausentes — son metadata de distribución, no contenido editorial en sí, y hoy no existe ningún lugar del pipeline que los produzca.
- **Duración / categoría:** ausentes — son metadata de formato, directamente relacionadas con el hallazgo de Spike-002 de que `OutputMedium` se calcula pero nunca llega al Prompt.

**Por qué ese formato era más útil:** no porque el guion sea intrínsecamente "mejor" que el artículo, sino porque **venía acompañado de la metadata de publicación que una plataforma real exige** — algo que el artículo de Spike-002 no necesita tanto (un blog tolera mejor un texto sin CTA ni hashtags) pero que YouTube/TikTok/Reels no toleran. La utilidad no estaba en el contenido en sí — estaba en que el paquete completo (contenido + metadata) dejaba al creador un paso más cerca de publicar sin trabajo manual adicional. Esa es, con evidencia de Spike-002 y de esta comparación, la métrica que de verdad importa (ver Sección 5).

---

## 5. Cómo medir éxito desde producto

Ninguna de estas métricas depende de arquitectura — son observables independientemente de cómo se construya el Package:

- **Tiempo ahorrado al creador:** tiempo total desde la idea hasta tener el Package listo para revisar, comparado contra el tiempo que le tomaría al creador producir el mismo conjunto de formatos a mano (redactar guion + descripción + hashtags + show notes, etc., por separado, para cada plataforma). Spike-002 ya mostró cómo medir esto para un solo formato (Sección 7.4 del Caso 1); la métrica real de Package es esa misma comparación, pero contra el conjunto completo de formatos, no contra uno solo.
- **Calidad editorial:** la misma dimensión que Quality Review ya mide hoy (fidelidad a los Claims, ausencia de invención) — pero evaluada por formato, porque comprimir un tema a 15 segundos de TikTok sin perder fidelidad es un desafío editorial distinto de escribir un artículo de 800 palabras con el mismo tema.
- **Facilidad de publicación:** cuántos pasos manuales le quedan al creador entre "tengo el Package" y "está publicado" — ¿tiene que escribir el CTA él mismo? ¿tiene que investigar hashtags? ¿tiene que cortar el guion largo en un guion corto a mano? Cada paso manual restante es una brecha del Package, no una falla del creador.
- **Consistencia de identidad:** si el mismo Topic, corrido a través de 3-4 formatos distintos, mantiene el mismo Angle, el mismo tono y los mismos hechos centrales — o si cada derivación "dice algo distinto" del mismo tema. Esto es medible comparando los ReferencedClaimIds y el Angle usado en cada derivación del mismo Package.
- **Reutilización entre plataformas:** cuánto del núcleo verificado (Claims, relevancia, estructura) se reutiliza sin recalcularse entre formatos, versus cuánto hay que re-razonar desde cero por cada uno. Spike-002 ya sugiere que Planning/Knowledge/Thinking no deberían cambiar entre derivaciones del mismo Package — solo el paso de Generation/Prompt debería variar por formato.

---

## 6. Cómo debería evolucionar el blog

Las tres opciones que planteaste no son excluyentes — son, en la práctica, tres etapas de un mismo camino:

1. **Documentación pública de investigaciones (hoy, sin construir nada nuevo):** el artículo que Spike-002 ya produce es, tal cual, un buen formato para publicar *evidencia* del propio proceso editorial de Athena — no contenido de consumo masivo, sino transparencia sobre cómo se llegó a una conclusión. Es el uso más barato y más alineado con "Evidence before automation" (Charter de Studio).
2. **Canal de publicación propio (mediano plazo):** el blog se vuelve un formato más del Package (Sección 2), con el mismo nivel de cuidado editorial que YouTube o TikTok — no un subproducto, sino un destino elegido con la misma intención que cualquier otro.
3. **Parte del pipeline editorial (largo plazo):** el blog deja de ser un formato de salida y se convierte en el lugar donde vive la "evidencia acompañante" de cada Package (fuentes, hechos usados, nivel de confianza) — el artículo como *complemento* de un video/podcast, no como alternativa a él. Esto conecta directamente con la Sección 3 del Editorial Execution Contract ("Evidencia acompañante").

Cuál de las tres priorizar es una decisión de producto que todavía no hace falta tomar — cada una es compatible con la definición de Athena Editorial Package de la Sección 1, y ninguna requiere decidirse antes de seguir con más casos de Spike-002.

---

## Separación explícita

- **Producto (este documento):** qué debería producir Athena — el Package, sus formatos, sus métricas de éxito. Nada de esto está construido ni decidido en código.
- **Arquitectura:** cómo se materializaría un Package (¿una entidad propia? ¿múltiples invocaciones independientes del mismo núcleo?) es una pregunta abierta, deliberadamente no respondida aquí — no se diseña en este documento.
- **AthenaFramework:** sigue congelado v1, sin modificar. Los hallazgos de Spike-002 (`OutputMedium` no llega al Prompt, ningún Blueprint apunta a un formato hablado, `Draft` no tiene campos para título/hook/CTA) siguen siendo hallazgos registrados, no resueltos — este documento no le pide a Framework que cambie, solo dimensiona qué tan lejos está su Draft actual de un Package completo.
- **Studio:** su rol seguiría siendo el mismo que ya define su propio Charter — orquestar, nunca decidir editorialmente. Si algún día existe un "Package", coordinarlo sería trabajo de Studio, no de Framework — pero eso es una hipótesis para una futura RFC, no una decisión de este documento.
- **AKE:** sin cambios — este documento no le pide nada nuevo a Knowledge Acquisition. La pregunta de qué conocimiento hace falta para sostener múltiples formatos del mismo tema queda abierta para cuando AKE exista.

**Objetivo cumplido:** este documento define qué debería producir Athena (un Package multi-formato, no un guion ni un artículo aislados) antes de decidir qué construir para lograrlo. La decisión de construir algo — en Framework, Studio, o donde sea — queda para después, y explícitamente fuera de este documento.
