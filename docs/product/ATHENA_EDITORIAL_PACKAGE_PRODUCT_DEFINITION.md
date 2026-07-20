# Athena Editorial Package — Product Definition (Discovery)

- **Estado:** Product Discovery. No es una RFC, no es un ADR, no es un diseño de arquitectura.
- **Naturaleza:** define **qué producto debe entregar Athena** antes de decidir qué construir para lograrlo.
- **No modifica:** AthenaFramework (congelado v1), RFC-0002, Hipótesis A/B/C de Spike-001, AKE, ni Studio Architecture. Ninguna decisión de este documento habilita un cambio de código.
- **Origen:** Spike-002 (Casos 1, 1B y la corrida de validación de 5 derivaciones con Gemini real). El objetivo inicial —"generar guiones para redes sociales"— quedó desplazado por evidencia, no por preferencia.
- **Relación con documentos previos:** complementa y profundiza `ATHENA_EDITORIAL_PACKAGE.md` (concepto) y `EDITORIAL_EXECUTION_CONTRACT.md` (contrato de ejecución mínimo). Donde este documento contradice al concepto previo, lo hace con evidencia de la corrida real citada explícitamente.

---

## 0. Qué cambió y por qué esto es Discovery y no Diseño

El objetivo original era: *dada una idea, producir un guion para redes sociales.* La evidencia de Spike-002 rompió tres supuestos de ese objetivo:

1. **El resultado natural del motor no es un guion.** Con el mismo Knowledge y el mismo razonamiento, cambiando solo el Adapter de Generation, salieron 5 formatos distintos (blog, YouTube long-form, Shorts, TikTok/Reels, podcast). El guion no era la salida del sistema; era *una* salida entre varias.
2. **El razonamiento es estable entre formatos.** Las 5 derivaciones corrieron de forma completamente independiente (`RunAsync` de punta a punta, sin ningún mecanismo de estado compartido) y produjeron **Angle idéntico y los mismos 7 Claims en las 5**. La consistencia no hubo que construirla — apareció.
3. **La compresión no era el riesgo principal.** La hipótesis previa era que los formatos cortos romperían la fidelidad. Lo observado fue lo contrario: **Shorts (55s) aprobó con fidelidad 1.00 y Blog (el formato menos comprimido) fue rechazado (0.71)**. La variable predictiva no fue la duración, fue el manejo de los 2 Claims en tensión narrativa.

Estos tres hechos cambian *qué producto es esto*, no *cómo se implementa*. Por eso corresponde una fase de Product Discovery antes de tocar Framework, RFC-0002, AKE o Studio.

**Límite de este documento:** no propone entidades, contratos, mecanismos, orden de ejecución, ni "cómo se comparte el razonamiento entre formatos". Cuando aparece la tentación, se registra como pregunta abierta en la Sección 7.

---

## 1. Qué es un Athena Editorial Package

> Un **Athena Editorial Package** es la unidad de entrega de Athena: **un cuerpo de razonamiento editorial verificado, junto con todas las expresiones de ese razonamiento que el creador necesita para publicar, y la metadata que cada plataforma exige para aceptarlas.**

Tres afirmaciones que hacen falta para que esa definición signifique algo:

**(a) La unidad de valor no es la pieza, es el paquete.** Un creador que publica en 4 plataformas no tiene 4 trabajos independientes; tiene un trabajo intelectual (decidir qué contar y verificar que sea cierto) y 4 trabajos de traducción. Athena, según lo observado, es fuerte exactamente en el primero y ya ejecuta el segundo. Vender "un guion" oculta el 80% del valor.

**(b) El Package está definido por lo que le queda por hacer al creador, no por lo que produce el sistema.** Un artefacto que obliga a inventar el título, buscar hashtags o recortar a mano el guion largo a corto no es un Package — es materia prima. Esta es la diferencia entre "generó contenido" y "entregó producto".

**(c) El Package es una unidad de coherencia, no solo un contenedor.** Su promesa distintiva es que las 5 expresiones **dicen lo mismo**: mismos hechos, mismo ángulo, mismas incertidumbres declaradas. La corrida real es la primera evidencia de que esta promesa es sostenible (Angle y Claims idénticos ×5).

### Lo que un Package NO es

| No es | Por qué importa la distinción |
|---|---|
| Un multiposteo / repurposing | El repurposing parte de una pieza terminada y la reescribe. Un Package parte del razonamiento; ninguna expresión es la "original" de la que las otras derivan. |
| Un batch de N generaciones | Cinco salidas sin coherencia verificable entre sí no son un Package. La coherencia es la propiedad definitoria. |
| Un guion + accesorios | La metadata de publicación no es decoración. En video/social, es lo que hace la diferencia entre publicable y no publicable. |
| Una campaña | Un Package no tiene calendario, ni objetivos de negocio, ni segmentación. Es una unidad editorial, no de marketing. |

---

## 2. Editorial Core / Format Derivation / Publishing Metadata

La distinción central de este documento. Las tres capas se diferencian por **quién puede decidirlas, cuánto duran y qué pasa si cambian.**

### 2.1 Editorial Core

**Qué es:** lo que el contenido afirma y por qué. Los hechos usados, su procedencia y confianza, el ángulo, qué es relevante, qué está en tensión, cómo se explica lo difícil, en qué orden se sostiene la narrativa.

**Propiedades:**

- **Es único por Package.** Si cambia, cambia el Package entero.
- **Es independiente de formato y plataforma.** No sabe qué es un Short.
- **Es lo verificable.** Es la única capa sobre la que hoy existe un juicio de fidelidad real (Quality Review mide contra los Claims).
- **Es lo caro.** Concentra el trabajo intelectual: la verificación de hechos, las decisiones humanas, la declaración de incertidumbre.

**Evidencia:** idéntico en las 5 corridas independientes de Spike-002 (mismo Angle, mismos 7 Claims), sin ningún mecanismo que lo forzara.

### 2.2 Format Derivation

**Qué es:** la expresión del Core en un medio concreto. Es una decisión **editorial**, no cosmética: qué Claims entran y cuáles no, cuánto se explica, qué registro se usa (leído vs. hablado), qué se sacrifica y qué es intocable.

**Propiedades:**

- **Son N por Package**, y el conjunto lo elige el creador según dónde publica.
- **Son legítimamente asimétricas.** Un Short honesto que usa 1 Claim de 7 no es una versión degradada del blog; es una pieza distinta y correcta.
- **Aquí vive el riesgo editorial real.** Es la capa donde la fidelidad puede romperse — y donde efectivamente se rompió (Blog: `BeatIntentLost`; TikTok/Reels: `ExplanationRemoved`).
- **La calidad aquí no se reduce a fidelidad.** Ver Sección 4: el Short aprobó con fidelidad 1.00 y aun así "se lee denso y acelerado" por comprimir 7 Claims donde correspondían 1-2. El sistema no tuvo forma de notarlo.

**Frontera con el Core (regla de producto):** una Derivation puede **omitir**, **comprimir** y **reexpresar**. No puede **agregar** afirmaciones, ni **resolver en silencio** una incertidumbre que el Core dejó abierta. Omitir un Claim disputado es una decisión de formato válida; presentarlo como no disputado no lo es.

### 2.3 Publishing Metadata

**Qué es:** todo lo que la plataforma exige o premia y que no es el contenido: título, descripción, tags/hashtags, CTA, timestamps, ideas visuales, duración objetivo, categoría, imagen de portada, meta-descripción SEO, show notes.

**Propiedades:**

- **Es la capa que decide si el resultado es publicable**, y es la que faltaba entera en el artículo original de Spike-002.
- **Es específica de plataforma y perecedera.** Las convenciones cambian solas; el Core no.
- **Hoy no tiene ningún control de veracidad.** Hallazgo real de la corrida: el CTA del podcast prometió *"nuestro repositorio en GitHub"* — un recurso inexistente, no respaldado por ningún KnownFact. **Quality Review no lo detectó porque estos campos quedan fuera del sistema de fidelidad basado en Claims.**

**Esta es la consecuencia más incómoda de la Sección 2, y es un hallazgo de producto, no de arquitectura:** la capa que más directamente toca al público (título, CTA, descripción) es la única sin garantías. Un Package cuyo cuerpo es impecable y cuyo CTA inventa una promesa no es un producto confiable — es un producto con una fuga.

### 2.4 Resumen comparativo

| | Editorial Core | Format Derivation | Publishing Metadata |
|---|---|---|---|
| Cardinalidad | 1 por Package | N (por formato elegido) | N (por formato/plataforma) |
| Pregunta que responde | ¿Qué es cierto y qué vale contar? | ¿Cómo se cuenta esto aquí? | ¿Qué exige la plataforma para aceptarlo? |
| Decide | Athena + humano (validación de hechos) | Athena, dentro de límites editoriales | Athena, con convención de plataforma |
| Vida útil | Larga (hasta que cambien los hechos) | Media | Corta (convenciones cambian) |
| Si cambia | Cambia todo el Package | Cambia una expresión | Cambia solo la publicación |
| Verificable hoy | Sí (Claims + Quality Review) | Parcialmente (fidelidad sí, ritmo no) | **No** |
| Riesgo dominante | Hecho falso | Pérdida de fidelidad / registro forzado | **Invención no detectada** |

---

## 3. Qué necesita cada formato

Elementos mínimos para que la pieza sea publicable sin trabajo manual adicional. Marcados con ✅ los que la corrida real de Spike-002 ya produjo, ⚠️ los que produjo con defecto observado, y ❌ los ausentes.

### Blog

| Elemento | Capa | Estado en la corrida |
|---|---|---|
| Título | Metadata | ✅ |
| Dek / subtítulo | Metadata | ✅ |
| Cuerpo con subtítulos | Derivation | ✅ |
| Fuentes citadas inline | Core (expuesto) | ⚠️ presentes en el razonamiento, no citadas en el texto |
| Tags de categoría | Metadata | ✅ |
| Meta-descripción SEO | Metadata | ❌ |
| Imagen de portada sugerida | Metadata | ❌ |

*Observación:* fue el **único formato largo rechazado** (0.71, `BeatIntentLost` ×2). Reconoció los Claims disputados en el texto pero no los reportó como honrados. El formato con más espacio disponible fue el que peor rindió.

### YouTube Long Form

| Elemento | Capa | Estado |
|---|---|---|
| Título optimizado para CTR | Metadata | ✅ |
| Hook aislado (primeros 5-15s) | Derivation | ✅ separado del cuerpo, a diferencia del artículo original |
| Guion narrado completo | Derivation | ✅ |
| Capítulos con timestamps | Derivation + Metadata | ✅ (3-6) |
| Descripción con resumen y fuentes | Metadata | ✅ |
| Tags / hashtags | Metadata | ✅ |
| Ideas visuales por segmento | Metadata | ✅ |
| CTA | Metadata | ✅ sin control de veracidad |

*Observación:* aprobado con fidelidad 1.00, 7 Claims usados, 7 beats honrados. **Es el formato más completo observado** y el que más se parece al objetivo original — pero llegó como una expresión del Package, no como su meta.

### YouTube Shorts

| Elemento | Capa | Estado |
|---|---|---|
| Hook en 1-3 segundos | Derivation | ✅ |
| Guion comprimido a 1-2 ángulos | Derivation | ⚠️ **comprimió los 7 Claims; debía recortar** |
| Duración objetivo 50-58s | Metadata | ✅ (55s) |
| CTA breve | Metadata | ✅ |
| 1-2 hashtags | Metadata | ✅ |

*Observación crítica:* **fidelidad 1.00 y aun así defectuoso.** Denso y acelerado. Este es el caso que prueba que "fidelidad al Core" no alcanza como definición de publicable (Sección 4).

### TikTok

| Elemento | Capa | Estado |
|---|---|---|
| Hook inmediato (1-2s) | Derivation | ✅ |
| Guion hablado corto (15-60s) | Derivation | ⚠️ 28s con 7 Claims |
| Explicación conservada de Claims usados | Core→Derivation | ❌ `ExplanationRemoved` ×2 → **rechazado (0.71)** |
| Hashtags (2-4, nicho + amplios) | Metadata | ✅ |
| Sonido/trend sugerido | Fuera de alcance | — decisión de producción, no editorial |

### Instagram Reels

| Elemento | Capa | Estado |
|---|---|---|
| Hook en 3 segundos | Derivation | ✅ (corrió junto con TikTok) |
| Guion muy corto (7-15s para alcance a no-seguidores) | Derivation | ❌ no diferenciado de TikTok |
| CTA visual (texto en pantalla, no solo hablado) | Metadata | ❌ |
| Hashtags | Metadata | ✅ |

*Observación de producto:* la corrida trató **TikTok/Reels como un solo formato**, y no lo son. Reels exige CTA visual y una ventana de alcance más corta. **Que hayan corrido juntos es una decisión de conveniencia del experimento que el producto no debería heredar sin evidencia propia.**

### Podcast

| Elemento | Capa | Estado |
|---|---|---|
| Show notes (hook textual, 100-200 palabras) | Metadata | ✅ |
| Guía de conversación (no palabra por palabra) | Derivation | ✅ |
| Capítulos con timestamps (5-8) | Derivation + Metadata | ✅ (7) |
| Fuentes y citas en show notes | Core (expuesto) | ✅ |
| CTA único por episodio | Metadata | ❌ **inventó un recurso inexistente** |
| Transcripción completa | Derivation | ❌ (mayor apalancamiento SEO del formato) |

### Lectura transversal

- **El hook cambia de naturaleza según el formato:** hablado y retentivo en video, textual y decisorio en podcast (es lo único que se lee antes de decidir escuchar), estructural en blog. No es un campo, es un rol.
- **Las fuentes son transversales pero se exponen distinto:** inline en blog, en descripción en YouTube, en show notes en podcast, casi ausentes en Shorts/TikTok/Reels (a lo sumo un enlace en bio). El Core que las sostiene es siempre el mismo.
- **Los campos ausentes (❌) se concentran en Publishing Metadata**, no en el contenido. La brecha hacia "publicable" es mayormente de metadata, no de calidad narrativa.

---

## 4. Qué significa "publicable"

**Hallazgo central de esta fase:** *fidelidad ≠ publicable.* La corrida entregó el contraejemplo limpio — el Short obtuvo `EditorialFidelityScore 1.00` y no era una pieza que un creador publicaría tal cual. Medir solo corrección factual y fidelidad a los Claims deja fuera todo lo que decide si el contenido sirve.

Se proponen **seis dimensiones** de "publicable". Las dos primeras ya existen; las cuatro siguientes no tienen hoy ningún mecanismo de evaluación.

### D1 — Factual correctness *(existe)*

¿Los hechos usados son ciertos, con procedencia y confianza declaradas? Vive en el Core. Cubierta por `KnownFact`/`TrustTier`/`Provenance` + validación humana.

### D2 — Claim fidelity *(existe)*

¿La expresión respeta lo que el razonamiento decidió: no inventó, no omitió en silencio, no resolvió una incertidumbre a favor de una versión más prolija? Cubierta por Quality Review. **Cobertura parcial confirmada: no alcanza los campos de Publishing Metadata** (el CTA del podcast pasó sin ser evaluado).

### D3 — Audience suitability *(no existe)*

¿La pieza está dirigida a quien dice estar dirigida? Nivel de detalle, vocabulario, supuestos de conocimiento previo, registro apropiado al medio (leído vs. hablado vs. escuchado).

*Por qué no es D2:* una pieza puede ser 100% fiel al Core y estar escrita para la audiencia equivocada. La fidelidad se mide contra el razonamiento; la adecuación se mide contra el destinatario.

*Señal observable:* densidad de Claims por minuto/palabra frente a la esperada por audiencia; términos usados sin explicar que la audiencia declarada no conoce.

### D4 — Retention potential *(no existe)*

¿La pieza sostiene la atención en el medio para el que fue escrita? Fuerza del hook en su ventana real, ritmo, ausencia de sobrecarga informativa, longitud dentro de la ventana de rendimiento (no del límite técnico).

*Por qué es propia:* es exactamente la dimensión que reprobó el Short con fidelidad 1.00. **Es la primera dimensión que la evidencia obligó a agregar.**

*Advertencia de producto:* medir retención potencial no es predecir métricas de plataforma. Athena no puede prometer views. Puede detectar defectos estructurales conocidos (7 Claims en 28 segundos), no rendimiento.

### D5 — Creator effort reduction *(no existe)*

¿Cuánto trabajo le queda al creador entre recibir el Package y publicarlo? Es la métrica más honesta del producto porque no admite autoevaluación complaciente: se mide en pasos manuales restantes.

*Señales observables:* campos ausentes que el creador debe escribir (título, CTA, meta-descripción); ediciones necesarias antes de publicar (escala 0-5, ya prevista en la evaluación humana pendiente de Spike-002); tiempo total del Package frente al tiempo de producir los N formatos a mano; **piezas que quedan inutilizables** — en la corrida, 2 de 5 derivaciones quedaron en `Lifecycle.Retrying` sin camino de reintento, lo que es 40% del Package sin entregar.

### D6 — Identity consistency *(no existe)*

Dos preguntas distintas bajo el mismo nombre:

- **Interna (coherencia del Package):** ¿las N derivaciones dicen lo mismo? Mismo Angle, mismos hechos centrales, mismas incertidumbres declaradas. **Primera evidencia positiva:** Angle y Claims idénticos en las 5 corridas independientes. Sigue sin probarse con Knowledge más ambiguo o más Claims en conflicto.
- **Externa (voz del creador):** ¿esto suena a quien lo firma? El creador es fotógrafo y desarrollador; la corrida usó ese contexto y produjo primera persona coherente. Esta mitad **solo puede evaluarla el creador** — no es automatizable y no debería fingirse que lo es.

### D7 — Platform readiness *(no existe)*

¿La pieza cumple lo que la plataforma exige y respeta lo que premia? Campos obligatorios presentes, duración dentro de la ventana de rendimiento, formato de hashtags, timestamps válidos.

*Distinción clave observada en todos los formatos cortos:* **límite técnico ≠ ventana de rendimiento.** TikTok permite 60 minutos y rinde en 15-60 segundos. Reels permite 20 minutos y pierde alcance a no-seguidores pasados los 3. Un Package que cumple el límite y no la ventana es técnicamente válido y comercialmente inútil. **Platform readiness debe medirse contra la ventana, no contra el límite.**

### 4.1 Cómo se relacionan

Ninguna dimensión sustituye a otra y no todas pesan igual — pero **D1 y D2 son condiciones necesarias, no suficientes.** Una pieza que falla D1 o D2 no debe publicarse nunca. Una pieza que las cumple y falla D3-D7 es publicable en el sentido trivial (no miente) e inútil en el sentido real (nadie la consume, o el creador la reescribe entera).

**Reformulación del criterio de producto:**

> *Publicable* = el creador puede publicarlo tal como está, en la plataforma para la que fue hecho, sin corregir hechos, sin reescribir por audiencia o ritmo, sin completar metadata faltante, y reconociéndose en el resultado.

### 4.2 Qué queda deliberadamente sin resolver

- Cómo se evalúan D3-D7 (¿modelo? ¿heurísticas? ¿el creador?) — **fuera de alcance**, es diseño.
- Si son gates bloqueantes o señales informativas.
- Si "publicable" es booleano o un perfil por dimensión.

---

## 5. "One reasoning, multiple expressions"

### 5.1 El principio

> **Athena razona una vez sobre un tema y expresa ese razonamiento tantas veces como formatos necesite el creador, sin que las expresiones se contradigan entre sí.**

El razonamiento es el activo. Las expresiones son consecuencias.

### 5.2 Por qué es un principio de producto y no una optimización

La lectura ingenua es "ahorrar cómputo". No es eso. Es una **promesa de coherencia hacia la audiencia**: si el creador publica sobre el mismo tema en 5 lugares, la audiencia que lo sigue en 2 o 3 debe encontrar la misma postura, los mismos hechos y las mismas dudas declaradas. Un sistema que genera 5 piezas independientes puede producir 5 posturas ligeramente distintas sobre el mismo tema — y eso erosiona la credibilidad del creador, que es precisamente lo que Athena existe para proteger.

Corolario: **el principio se mide en la audiencia, no en la ejecución.** Es una propiedad observable del Package (D6 interna), no una propiedad del mecanismo que lo produce.

### 5.3 Qué afirma y qué no

| Afirma | No afirma |
|---|---|
| Un solo cuerpo de razonamiento por Package | Que ese razonamiento se calcule una sola vez |
| Las expresiones no se contradicen | Que las expresiones sean simétricas o equivalentes |
| Ninguna expresión es la fuente de otra | Que exista una pieza "canónica" y otras derivadas de ella |
| Las incertidumbres sobreviven a la traducción | Que toda expresión tenga que mencionarlas todas |
| Omitir es legítimo | Que agregar sea legítimo |

**Sobre la segunda fila, con evidencia:** la corrida de Spike-002 razonó **cinco veces, de forma completamente independiente**, y aun así cumplió el principio (Angle y Claims idénticos). Esto prueba que *"one reasoning"* es una afirmación sobre el **resultado**, no sobre la **ejecución**. Confundirlas llevaría directamente a diseñar un mecanismo de estado compartido que la evidencia todavía no justifica.

### 5.4 Las tres tensiones del principio

**Tensión 1 — Fidelidad vs. adecuación.** Cuanto más se respeta el Core completo, peor rinde el formato corto. El Short comprimió los 7 Claims: máxima fidelidad, mala pieza. *Qué implica para producto:* la fidelidad no puede definirse como "usar todo el Core". Debe definirse como "no contradecir el Core". La diferencia es la que separa un Package usable de uno correcto e inútil.

**Tensión 2 — Los Claims en tensión son el punto de quiebre.** Los 2 rechazos (Blog, TikTok/Reels) tuvieron la misma causa: los únicos 2 Claims que comparten `KnownConflictIds`. **La compresión no predijo el fallo; la tensión narrativa sí.** *Qué implica para producto:* un Package sobre un tema sin controversia es un producto más fácil que uno sobre un tema con matices — y los temas con matices son justamente donde el razonamiento verificado vale más. El caso difícil es el caso valioso.

**Tensión 3 — Un Core parcial no es un Core roto.** Si una expresión puede omitir Claims legítimamente, hace falta un criterio de producto sobre **qué es intocable**. Hipótesis abierta, no decidida: *una expresión puede omitir cualquier Claim, pero no puede usar un Claim disputado sin señalar su disputa.* Esto queda como pregunta abierta (Sección 7), no como regla.

### 5.5 Estado del principio

- **Confirmado (una corrida, un tema, 7 hechos):** el núcleo razonado se mantiene consistente entre formatos sin estado compartido.
- **No probado:** que se sostenga con Knowledge más ambiguo, más Claims en conflicto, u otros temas.
- **Refutado:** que la fidelidad al Core baste para que la expresión sea buena.

Nada aquí propone cómo se materializa. **Deliberadamente sin responder:** si el Package es una entidad, si las expresiones se producen juntas o por separado, si el Core se persiste, si Studio coordina o Framework expone. Todo eso es una futura RFC.

---

## 6. Qué debería ser el Blog

Tres opciones planteadas: **(A)** documentación técnica del proceso Athena, **(B)** canal editorial público, **(C)** fuente primaria de conocimiento para derivados.

### 6.1 Análisis por opción

**(A) Documentación técnica del proceso.**

*A favor:* es lo más barato — no requiere construir nada; los artefactos ya existen (`case-01`, `1b`, resultados de validación). Es la opción más alineada con *"Evidence before automation"* del Charter: publicar cómo se llegó a una conclusión es coherente con un sistema cuyo argumento de venta es la verificabilidad.

*En contra:* **no es un formato del Package.** Documentar el proceso es escribir *sobre* Athena; el Package es lo que Athena produce *para* el creador. Confundirlos metería una audiencia (técnica, interesada en el sistema) que no es la audiencia del producto (creadores y su público). Además, **no valida nada del producto**: se puede escribir esta documentación con Package o sin él.

**(B) Canal editorial público.**

*A favor:* es el uso que la evidencia respalda — el blog corrió como una de las 5 derivaciones, con las mismas reglas que las demás. Es el único formato del Package que se publica sin producción adicional: no hay que grabar, editar ni montar. Para un creador, un Package que incluye blog entrega valor inmediato mientras el video sigue en cola.

*En contra:* es el formato que **peor rindió** en la corrida — único formato largo rechazado (0.71). Hacer del blog el canal principal apoyándose en su facilidad de publicación ignora que hoy es el menos confiable de los cinco.

**(C) Fuente primaria de conocimiento para derivados.**

*A favor:* intuitivamente atractivo — el texto largo "contiene" todo y los formatos cortos parecen recortes suyos.

*En contra, con evidencia directa:* **esta opción contradice el principio de la Sección 5 y la evidencia lo respalda.** Si el blog fuera la fuente de los derivados, los 4 formatos restantes habrían heredado su rechazo — el blog fue rechazado y **los otros tres formatos largos/medios aprobaron con fidelidad 1.00 en la misma corrida**. Las expresiones fueron pares, no dependientes, y esa independencia salvó el 60% del Package. Además, hacer del blog la fuente introduce una traducción intermedia (Core → blog → derivados) donde cada salto puede perder fidelidad, en lugar de un solo salto desde el Core.

**El candidato a fuente primaria ya existe y no es el blog: es el Editorial Core.** El blog es una expresión del Core como cualquier otra — la más completa, no la fuente.

### 6.2 Posición de este documento

**El blog es (B): un canal editorial público, un formato del Package con los mismos derechos y obligaciones que los demás.**

- **(C) queda descartada** — no por preferencia, sino porque la evidencia muestra que la independencia entre expresiones es una propiedad valiosa que (C) destruiría.
- **(A) no compite con (B): es otra cosa.** Documentar el proceso Athena es una actividad legítima y valiosa del proyecto, pero **no es un formato del Package y no debería llamarse "el blog del producto"**. Si ambas cosas se publican en el mismo lugar, deberían ser secciones distintas con audiencias distintas.
- **La tercera etapa que planteaba el documento previo** (el blog como sede de la evidencia acompañante de cada Package) **sigue viva pero se reclasifica:** eso no es "el blog", es **la exposición pública del Editorial Core**, que podría vivir en el blog o en otro lado. Es una decisión de arquitectura de información, no de producto, y queda abierta.

### 6.3 Consecuencia inmediata

Si el blog es un formato de primera clase, **su rechazo en la corrida es un problema de producto abierto, no una anécdota del experimento.** El formato con más espacio disponible fue el que peor manejó los Claims en tensión, y eso es contraintuitivo: merece un caso propio antes de asumir que el blog "ya funciona".

---

## 7. Preguntas abiertas para una futura RFC

Ninguna se responde aquí. Agrupadas por lo que bloquean.

### Bloquean la definición del producto

| # | Pregunta | Por qué importa |
|---|---|---|
| P1 | ¿Qué conjunto mínimo de formatos hace que un Package sea un Package? ¿Un Package con un solo formato es válido? | Define la unidad de entrega. |
| P2 | ¿Un Package con 3 de 5 formatos aprobados es entregable, o es un Package fallido? | La corrida entregó exactamente ese caso (2 rechazos) y no hubo criterio para decidirlo. |
| P3 | ¿Qué es intocable en una Derivation? Hipótesis abierta: *se puede omitir cualquier Claim, pero no usar uno disputado sin señalar su disputa.* | Es la frontera Core/Derivation. Sin esto, "fiel" no está definido. |
| P4 | ¿TikTok y Reels son un formato o dos? La corrida los trató como uno por conveniencia. | Reels exige CTA visual y otra ventana de alcance. |
| P5 | ¿El Package tiene identidad propia y persistente, o es una vista sobre N ejecuciones? | Determina si "el Package" existe como cosa o como convención. |

### Bloquean la definición de "publicable"

| # | Pregunta | Por qué importa |
|---|---|---|
| P6 | ¿Cómo se evalúan D3-D7 (audience suitability, retention, effort, identity, platform readiness)? ¿Modelo, heurística, o el creador? | Cuatro de las siete dimensiones no tienen mecanismo. |
| P7 | ¿Son gates bloqueantes o señales informativas? ¿"Publicable" es booleano o un perfil por dimensión? | Cambia por completo qué recibe el creador. |
| P8 | **¿Cómo se controla la veracidad de Publishing Metadata?** El CTA del podcast prometió un repositorio inexistente sin que nada lo detectara. | Es la fuga de confianza más concreta encontrada. Es la pregunta más urgente de esta lista. |
| P9 | ¿Existe un techo de densidad informativa por formato (Claims por segundo/palabra)? | El Short aprobó con 1.00 siendo ilegible. Sin esto, D4 no es medible. |
| P10 | ¿Quién decide qué Claims entran en un formato comprimido: el creador o el sistema? | Es una decisión editorial con consecuencias de credibilidad. |

### Bloquean la validación del principio

| # | Pregunta | Por qué importa |
|---|---|---|
| P11 | ¿La consistencia del Core se sostiene con Knowledge ambiguo, más Claims en conflicto, u otros temas? | Confirmado con 1 tema y 7 hechos. Es la única evidencia que existe. |
| P12 | ¿Por qué los formatos largos manejan peor los Claims en tensión que los cortos? | Contraintuitivo, observado dos veces, sin explicación. |
| P13 | ¿`KnownConflictIds` debería distinguir "hecho en disputa" de "dos hechos ciertos en tensión"? | Recurrente en 1B y en la validación. Es un hallazgo de dominio, con implicancia de producto. |
| P14 | ¿Qué pasa con un Package cuando un KnownFact del Core cambia después de publicar? ¿Se invalidan las expresiones ya publicadas? | Ningún documento del ecosistema aborda el ciclo de vida post-publicación. |

### Bloquean la experiencia del creador

| # | Pregunta | Por qué importa |
|---|---|---|
| P15 | ¿Qué le pasa al creador cuando una derivación es rechazada? Hoy queda en `Retrying` sin camino de salida. | 40% del Package quedó inaccesible en la corrida real. |
| P16 | ¿El creador elige los formatos antes de razonar, o después de ver el Core? | Cambia la forma entera de la experiencia. |
| P17 | ¿Cómo se evalúa la mitad no automatizable de D6 (¿esto suena a mí?)? | La evaluación humana de Spike-002 sigue pendiente y es la única fuente posible. |
| P18 | ¿Un Package se aprueba entero o formato por formato? | El Human Gate actual no contempla aprobación parcial. |

---

## 8. Separación explícita

- **Producto (este documento):** qué debe entregar Athena — el Package, sus tres capas, sus formatos, sus siete dimensiones de "publicable", el principio de una razón y muchas expresiones, y el rol del blog. Nada de esto está construido ni decidido en código.
- **Arquitectura:** cómo se materializa un Package (entidad propia, vista sobre N ejecuciones, persistencia del Core, coordinación de las derivaciones, mecanismo de reintento) — **deliberadamente sin responder**. Cada vez que apareció la pregunta, quedó registrada en la Sección 7.
- **Framework:** congelado v1, sin modificar. Los hallazgos de Spike-002 (`OutputMedium` no llega al Prompt, `Draft` sin campos de título/hook/CTA, Publishing Metadata fuera del sistema de fidelidad, `Retrying` sin salida) siguen siendo hallazgos registrados, no resueltos. Este documento los dimensiona; no pide que se arreglen.
- **RFC-0002 / Hipótesis A/B/C:** sin cambios ni reinterpretación. La evidencia de que el Core se mantiene consistente sin estado compartido **no resuelve** la pregunta de Editorial Orchestration — la toca tangencialmente y nada más.
- **Studio:** su rol sigue siendo el de su Charter — orquestar, nunca decidir editorialmente. Si un Package requiere coordinación, sería trabajo de Studio; eso es hipótesis para una RFC, no decisión de este documento.
- **AKE:** sin cambios. La pregunta de qué conocimiento hace falta para sostener N formatos del mismo tema queda abierta para cuando AKE exista.

**Regla de promoción:** ninguna afirmación de este documento puede convertirse en ADR sin evidencia empírica adicional. Lo confirmado por una sola corrida (consistencia del Core) se etiqueta como confirmado por una sola corrida, no como propiedad del sistema.

---

**Objetivo cumplido:** este documento define qué producto debe entregar Athena —un Editorial Package de tres capas, medido por siete dimensiones de "publicable", construido sobre un razonamiento único con expresiones independientes— antes de diseñar la arquitectura que lo produzca. La decisión de construir algo queda para después, y explícitamente fuera de este documento.
