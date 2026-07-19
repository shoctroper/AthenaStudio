# Spike-002 — Real Editorial Production Trial

- **Estado:** Aprobado — paquete de trabajo. Sin implementar todavía.
- **Fecha de diseño:** 2026-07-18.
- **Relación con Spike-001:** ninguna dependencia técnica. Spike-001 (en curso, Etapas 1-3 completas) valida cómo debería coordinarse Editorial Orchestration dentro de Studio (RFC-0002, Hipótesis A/B/C). Spike-002 no depende de esa respuesta y no la modifica — corre en paralelo, sobre el motor editorial de AthenaFramework directamente, sin pasar por Studio.
- **Relación con `docs/product/EDITORIAL_EXECUTION_CONTRACT.md`:** este Spike es la primera validación empírica de ese contrato. El contrato define qué sería "bueno"; Spike-002 comprueba si Athena v1, hoy, puede acercarse a eso.
- **Motivo de la pausa de prioridad:** hasta ahora se validó arquitectura, contratos y comportamiento interno (Spike-001). Todavía no se validó el objetivo principal del proyecto — crear mejores guiones con IA. Esta etapa responde esa pregunta antes de seguir profundizando en Studio/AKE.

---

## 1. Objetivo del Spike

Probar si Athena Framework v1, tal como existe hoy, puede transformar una idea humana en un guion editorial útil — sin automatización completa, sin resolver Knowledge Acquisition, sin diseñar Studio.

Pregunta que este Spike debe responder:

> Si le doy una idea a Athena y le proveo manualmente el conocimiento necesario, ¿el resultado vale la pena?

Este Spike no evalúa arquitectura de coordinación (eso es Spike-001). Evalúa producto: el guion en sí, y el esfuerzo humano que costó conseguirlo.

---

## 2. Hipótesis a validar

Una única hipótesis de producto, deliberadamente separada de las Hipótesis A/B/C de RFC-0002 (que son sobre coordinación, no sobre calidad editorial):

> **H-P1:** Athena v1 puede transformar una intención editorial humana en un borrador de guion significativamente útil para un creador, manteniendo fidelidad factual y reduciendo el trabajo manual necesario respecto al proceso sin Athena.

El éxito de este Spike **es editorial, no técnico**. Explícitamente, ninguno de los siguientes constituye evidencia de éxito por sí solo — ya fueron demostrados en AthenaFramework y no son el objetivo de Spike-002:

- que el pipeline haya terminado sin errores;
- que los tests unitarios/de integración pasen;
- que `QualityReviewEngine` haya aprobado el Draft.

Esas tres cosas son precondición para poder evaluar el resultado, no el resultado en sí. Ver Sección 6 y Sección 10 para qué sí cuenta como éxito.

---

## 3. Casos de prueba candidatos

Tres casos, elegidos no por tipo de contenido sino por **dificultad relativa al conocimiento del propio operador** — la variable que más afecta si el operador puede realmente juzgar y corregir el resultado:

1. **Caso 1 — Dominio donde el operador tiene conocimiento profundo. CONFIRMADO, primer caso a ejecutar.**
   Tema: *"¿La IA está cambiando realmente la fotografía o solo las herramientas del fotógrafo?"*
   Motivo de ser el primer caso: el operador tiene conocimiento suficiente para evaluar sin depender de confiar ciegamente en Athena, permite detectar exageraciones, y conecta con objetivos reales de contenido del operador.
   Objetivo: validar si Athena puede trabajar en un tema donde el operador puede detectar errores, exageraciones o simplificaciones excesivas — el caso más exigente en términos de escrutinio humano.
   Debe medir específicamente: confianza del operador en el resultado; errores concretos detectados; diferencia percibida entre un borrador escrito a mano por el operador y el producido por Athena.

2. **Caso 2 — Tema técnico donde el operador tiene experiencia.**
   Ejemplo: *"¿Cómo está cambiando la IA el trabajo del desarrollador de software?"*
   Objetivo: evaluar precisión técnica, capacidad de explicar conceptos complejos sin perder exactitud, y si el resultado separa marketing/hype de realidad verificable — no solo si "suena bien".

3. **Caso 3 — Tema donde el operador tiene poco conocimiento previo.**
   Ejemplo: un tema actual de ciencia, economía, política pública o tecnología, elegido al momento de ejecutar el caso.
   Objetivo: evaluar si Athena puede producir algo útil sin depender de que el operador sea experto en el tema — el caso que más se parece al uso real que Studio eventualmente debería habilitar (alguien con una idea, no necesariamente con dominio profundo del tema).

Cada caso se ejecuta de forma independiente. No es necesario que los tres se completen antes de sacar una primera conclusión parcial — pero H-P1 solo se considera validada con evidencia de al menos dos de los tres alcanzando Nivel 1 (Sección 10).

---

## 4. Input manual inicial (a documentar por caso)

Para cada uno de los 3 casos, antes de ejecutar nada, se documenta explícitamente:

- **Tema.**
- **Intención** (informar / educar / argumentar).
- **Audiencia.**
- **Contexto inicial** conocido por el operador (informal, no investigado).
- **KnownFacts necesarios** — la lista real de hechos que hubo que preparar a mano para que Framework tuviera algo con qué razonar (Statement, Provenance, TrustTier, TemporalValidity de cada uno).

Este paso mide explícitamente cuánto conocimiento hay que preparar manualmente hoy — es en sí mismo un resultado del Spike (compara directamente contra la sección 5 del Editorial Execution Contract, "qué no debería pedir Athena al operador").

---

## 5. Ejecución

Usar Athena Framework real, de punta a punta, exactamente como Studio lo consumiría — sin capas de coordinación propias de Studio ni de Spike-001:

- **Planning** — real.
- **Knowledge** — real (`StubKnowledgeEngine` + un `IKnowledgeRepository` cargado a mano con los KnownFacts de la sección 4; el repositorio en sí puede ser una implementación simple in-memory, ya que Framework no provee una implementación productiva propia).
- **Thinking** — real.
- **Generation** — real, contra un proveedor LLM real (Gemini, per Spike-007 de Framework, u otro proveedor real disponible). **Confirmado explícitamente antes de comenzar: no se usa `TemplateGenerationProvider` ni ningún passthrough trivial** — el resultado no sería representativo y H-P1 es, precisamente, una pregunta sobre calidad editorial real. Si por restricciones de API/credenciales no es posible obtener un resultado de un proveedor real, esto se registra explícitamente como **limitación experimental del caso** (no se oculta, no se reemplaza en silencio, y el caso afectado no cuenta como evidencia válida para H-P1 hasta poder correrse con un proveedor real).
- **Quality Review** — real, contra un proveedor de evaluación real si es posible; si no, se documenta la limitación de la misma forma que Generation.
- **Human Approval** — real: el propio operador (Mario) revisa y decide, no una aprobación automática.

**Regla:** no usar mocks salvo donde sea absolutamente imposible no usarlos (por ejemplo, el `IKnowledgeRepository` productivo no existe todavía en ningún repo — usar una implementación in-memory simple es la única opción, y debe documentarse como tal). Cualquier mock usado por necesidad debe quedar explícito en el registro de evidencia del caso, con el motivo.

---

## 6. Evaluación del resultado

No se evalúa arquitectura, coordinación, ni el diseño interno de Framework. Se evalúa el producto:

- **Calidad del guion** — ¿es utilizable como punto de partida real, o requiere reescritura completa?
- **Fidelidad a los hechos** — ¿el guion refleja exactamente los KnownFacts provistos, sin agregar ni omitir?
- **Claridad narrativa** — ¿se entiende, tiene estructura, cumple la intención declarada?
- **Diferencia frente a escribirlo manualmente** — ¿ahorró trabajo real, o el esfuerzo de preparar el input fue comparable a escribir el guion directamente?
- **Tiempo total del operador** — métrica fundamental, medida (con reloj real, no estimada), desglosada en:
  - tiempo preparando Knowledge (redactar/curar los KnownFacts);
  - tiempo revisando candidatos (aceptar/rechazar, si aplica en este caso);
  - tiempo corrigiendo el draft;
  - tiempo total hasta tener un resultado publicable (Nivel 2, Sección 10) o hasta abandonar el intento.
  Esta métrica existe porque el objetivo original del proyecto no es solo calidad — es también "sacar ideas de la cabeza y convertirlas en contenido sin que el proceso sea demasiado pesado".
- **Fricciones encontradas** — cualquier paso manual, confuso, o que rompió la expectativa del operador.

---

## 7. Case Completion Evidence (obligatorio por caso)

Un caso **no termina cuando Athena genera un draft.** Termina cuando existe evidencia suficiente para responder: *"¿Este flujo reduce mi trabajo y produce un resultado que considero útil?"* Cada caso debe producir, en un archivo de evidencia dedicado (`case-01-dominio-experto.md`, `case-02-tema-tecnico.md`, `case-03-bajo-conocimiento-previo.md`), las siguientes 4 piezas obligatorias — mismo estándar para los 3 casos:

### 7.1 Input original

- Idea inicial del operador (texto literal, tal como se formuló).
- `EditorialRequest` generado a partir de esa idea.
- Información manual aportada (Tema/Intención/Audiencia/Contexto, Sección 4).
- `KnownFacts` proporcionados (lista completa, con Provenance/TrustTier/TemporalValidity).
- Tiempo invertido preparando el caso (medido).

Objetivo: medir cuánto conocimiento previo necesita Athena.

### 7.2 Pipeline execution trace

- Planning result.
- KnowledgeBundle utilizado.
- Thinking output.
- Generation provider utilizado (cuál exactamente, y confirmación explícita de que es real, no template/passthrough).
- Quality Review result.
- Human Gate decisions.

Objetivo: poder diferenciar problema de conocimiento / problema de razonamiento / problema de generación / problema editorial — en vez de un veredicto único "no funcionó".

### 7.3 Evaluación humana final

Después de revisar el resultado, el operador puntúa 0-5 (5 = excelente / casi sin intervención):

- **Utilidad** — "¿Esto me acerca a un contenido publicable?"
- **Corrección factual** — "¿Confío en que los hechos utilizados son correctos?"
- **Calidad narrativa** — "¿La estructura y explicación funcionan?"
- **Trabajo requerido** — "¿Cuánto tuve que corregir?"

Esta evaluación la completa el operador (Mario), no el harness ni quien ejecuta el Spike — son juicios de confianza y utilidad que no pueden auto-asignarse.

### 7.4 Comparación contra baseline

- **Sin Athena:** tiempo estimado para producir el mismo guion + pasos manuales necesarios.
- **Con Athena:** tiempo real invertido + pasos realmente realizados.

No se busca precisión científica todavía — solo una referencia comparativa honesta.

### 7.5 Notas cualitativas complementarias

Además de 7.1-7.4, cada caso responde:

- ¿Athena produjo algo que el operador realmente usaría?
- ¿Qué tuvo que corregir el operador, y por qué?
- ¿Qué parte del proceso fue manual (no solo la carga de KnownFacts — también revisión, ajuste de intención, reintentos)?
- ¿Qué faltó para que el resultado fuera realmente útil sin intervención adicional?

Y registra explícitamente los **fallos humanos** — no solo qué hizo Athena mal, sino qué tuvo que hacer el operador para que funcionara. Este dato es el que decide, con evidencia, si AKE/Studio son realmente necesarios (y para qué exactamente). Ejemplos de lo que se busca capturar:

- tuve que darle demasiada información inicial (¿cuánta, comparado con lo que el Editorial Execution Contract dice que el operador debería aportar?);
- tuve que corregir el enfoque/intención a mitad de camino;
- tuve que preparar demasiado Knowledge a mano;
- tuve que reescribir partes importantes del draft, no solo pulir detalles.

Estas respuestas son descriptivas, no una conclusión de arquitectura — no reabren RFC-0002 ni las Hipótesis A/B/C, y no proponen cambios a Framework. Si un caso revela una limitación real de Framework, se registra como hallazgo, no se corrige dentro del Spike (mismo principio de Framework First que rigió Spike-001: la necesidad de cambio es evidencia, no algo a resolver en el momento).

---

## 8. Artefactos que pueden modificarse, y cuáles quedan congelados

**Congelado — no se toca bajo ninguna circunstancia durante este Spike:**

- Todo archivo dentro de `AthenaFramework` (código o documentación).
- `planning/rfc/0002-editorial-session-aggregate.md`.
- Las Hipótesis A/B/C y cualquier archivo de Spike-001 (`planning/spikes/0001-editorial-orchestration-aggregate/`).
- Todo lo relacionado con AKE (repo `AthenaKnowledge`).
- Toda la documentación de Studio: `PROJECT_CHARTER.md`, `docs/prd/PRD.md`, `docs/architecture/ARCHITECTURE.md`, `planning/roadmap.md`, `planning/backlog.md`, y `docs/product/EDITORIAL_EXECUTION_CONTRACT.md` (se usa como referencia de evaluación, no se edita).

**Modificable durante el Spike:**

- El propio código y contenido de `planning/spikes/0002-real-editorial-production-trial/` (harness de ejecución, KnownFacts preparados a mano para cada caso, archivos de evidencia por caso, este README en su sección de cierre).

---

## 9. Explícitamente prohibido durante el Spike

- Modificar AthenaFramework para mejorar el resultado de un caso.
- Modificar RFC-0002 o promover cualquier Hipótesis A/B/C a ADR.
- Diseñar o modificar Studio (arquitectura, contratos, roadmap, backlog).
- Empezar a construir Knowledge Acquisition real (AKE) a partir de lo observado.
- Reemplazar un proveedor real de Generation/Quality Review por uno trivial para "hacer pasar" un caso — si no hay credencial disponible, se documenta como limitación, no se maquilla el resultado.
- Sacar conclusiones de arquitectura de coordinación de Studio a partir de este Spike — este Spike no dice nada sobre A/B/C, solo sobre si el motor editorial en sí produce valor.

---

## 10. Criterios objetivos de éxito y de fracaso

El éxito **no se mide en binario** (éxito/fallo). Se mide en tres niveles, cada uno estrictamente más exigente que el anterior. Un caso solo alcanza un nivel si cumple también los criterios del nivel anterior.

- **Nivel 0 — Pipeline funcional.** Athena ejecutó correctamente de punta a punta (Planning → Knowledge → Thinking → Generation real → Quality Review → Human Approval), sin errores, con un proveedor de Generation real (no template). Esto ya está demostrado en AthenaFramework — es precondición para evaluar, **no es en sí mismo evidencia de que H-P1 sea cierta.**
- **Nivel 1 — Resultado aceptable.** El operador considera que el guion producido tiene valor real con correcciones menores (no reescritura completa). Los hechos usados son fieles a los KnownFacts provistos. El tiempo total del operador (Sección 6) es descriptible y no equivale a escribir el guion desde cero.
- **Nivel 2 — Resultado publicable.** El operador podría publicar el resultado después de una revisión normal (la misma revisión que le haría a un borrador propio, no una reescritura disfrazada de revisión).

**El objetivo real de Spike-002 es alcanzar Nivel 1, o acercarse a Nivel 2, en al menos 2 de los 3 casos.** No se espera Nivel 2 en los tres casos — Caso 1 y Caso 2, al exigir escrutinio experto del operador, son deliberadamente más difíciles de llevar a Nivel 2.

**H-P1 se considera validada** si al menos 2 de los 3 casos alcanzan Nivel 1, con fidelidad factual verificada y con una reducción de trabajo manual perceptible frente a escribir el guion sin Athena (Sección 6, "diferencia frente a escribirlo manualmente").

**H-P1 se considera refutada** (no simplemente "necesita ajustes") si:

- los 3 casos se quedan en Nivel 0 — el operador no consideraría usar ningún resultado sin reescritura completa;
- el tiempo total del operador (Sección 6) termina siendo comparable o mayor al de escribir el guion directamente, en los 3 casos;
- el sistema produce contenido no fiel a los KnownFacts provistos (inventa, omite, o resuelve disputas en silencio) en más de un caso.

**Resultado ambiguo** (ni validada ni refutada — requiere más casos, no una conclusión):

- 1 de 3 casos alcanza Nivel 1 y los otros dos quedan en Nivel 0 sin ser claramente inútiles;
- el resultado depende fuertemente de la calidad de los KnownFacts preparados, sin poder aislar si la limitación es de Athena o de la preparación manual del operador;
- no fue posible correr uno o más casos con un proveedor de Generation real (limitación experimental, Sección 5) — en ese caso el caso afectado no cuenta para ningún veredicto hasta poder re-ejecutarse.

**Al finalizar el Spike debe existir**, para decidir el siguiente paso (seguir con Spike-001, invertir en AKE, o iterar sobre el motor editorial en sí):

- Los 3 (o los que se hayan corrido) archivos de evidencia por caso, completos.
- Un veredicto explícito sobre H-P1: validada / refutada / ambigua.
- La lista de fricciones reales encontradas, separadas por: fricción de preparación manual de conocimiento, fricción del propio motor editorial, fricción de revisión/aprobación humana.
- Una recomendación honesta: ¿vale la pena seguir invirtiendo en Studio/AKE tal como están diseñados, o primero hay que mejorar algo en el motor editorial mismo?

---

## Cierre del Spike (a completar tras la ejecución — no editar antes)

*(pendiente)*
