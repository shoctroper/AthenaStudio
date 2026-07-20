# Epistemic Review

- **CP-001, Bloques 5 y 9.** Las contradicciones **documentales** ya están en `CONTRADICTION_ANALYSIS.md` (C-01…15). Este documento añade lo que faltaba: contradicciones **metodológicas, temporales y epistemológicas**, y la revisión de alineación entre conclusiones y evidencia.
- **Decisión que habilita:** qué afirmaciones del corpus pueden citarse tal como están escritas, y cuáles hay que reformular antes de apoyarse en ellas.
- **No se propone solución. No se modifica ningún documento.**


## Research Graph

| Relación | Documentos |
|---|---|
| **Depende de** | EVIDENCE_INDEX, CONTRADICTION_ANALYSIS |
| **Amplía** | CONTRADICTION_ANALYSIS (añade metodológicas, temporales y epistemológicas) |
| **Contradice** | F-01 señala que DISCOVERY_REVIEW C14 excede su evidencia |
| **Reemplaza** | — |
| **Bloquea** | La cita literal de 5 conclusiones sobre-extendidas |
| **Desbloquea** | G-01 permite cerrar Spike-001; G-02 y G-05 habilitan conclusiones no extraídas |

---

## Parte I — Contradicciones no textuales

### 1. Metodológicas

Casos donde el proyecto declara un método y ejecuta otro.

#### M-01 — La Falsification Strategy se diseñó y no se ejecutó

- **Declarado:** *"el Spike no está diseñado para demostrar que A, B o C es correcta. Está diseñado para intentar romper cada una activamente… quien implemente debe buscar activamente la evidencia listada abajo — no limitarse a construir cada hipótesis y observar pasivamente si funciona."* (`spikes/0001/README.md` §4)
- **Ejecutado:** las Etapas 2 y 3 construyeron A y B y observaron que funcionaban. Ninguna de las tres refutaciones definidas se buscó: no se intentó reproducir la condición de carrera que descartaría B, no se llevó a A al punto donde tendría que cachear contenido ajeno, no se ejercitó la pregunta operativa que rompería C.
- **Naturaleza:** el documento describe con precisión el error a evitar, y el experimento lo comete.
- **Consecuencia:** la evidencia a favor de A y de B (E-S1-06, E-S1-10) vale menos de lo que aparenta. Sobrevivir sin ser atacado no es sobrevivir.

#### M-02 — "Spikes por encima de ADR", pero los dos ADR preceden a todo Spike

- **Declarado:** RFC-0002 nombra el congelamiento por razonamiento de escritorio como el error a evitar, heredado de Framework v1.
- **Ejecutado:** ADR-0001 y ADR-0002 se ratificaron antes de que existiera un solo Spike ejecutado. ADR-0002 sin ninguna evidencia.
- **Naturaleza:** la disciplina se adoptó **después** de las únicas dos decisiones a las que habría aplicado, y nunca se aplicó retroactivamente.

#### M-03 — El protocolo de evidencia de tres ejes se abandonó sin declararlo

- **Declarado:** el stakeholder incorporó un tercer eje obligatorio (*"¿cómo cambia esto la capacidad de producir mejores guiones?"*) a toda observación importante, precisamente para no terminar con arquitectura elegante sin valor demostrado.
- **Ejecutado:** Spike-002 —el Spike donde el eje de producto era **el** tema— no lo aplicó en ninguna de sus observaciones.
- **Naturaleza:** el instrumento diseñado para vigilar el riesgo dejó de usarse justo donde el riesgo era mayor. Ningún documento registra el abandono.

#### M-04 — Discovery se cerró sin usar el criterio de cierre que el proyecto había definido

- **Declarado:** el work package de Spike-002 §10 define veredictos posibles (validada / refutada / ambigua) y qué debe existir al finalizar.
- **Ejecutado:** Discovery se cerró y el ecosistema se reordenó sin emitir ninguno de esos veredictos. La decisión de avanzar se tomó por juicio.
- **Naturaleza:** el mecanismo formal para decidir *cuándo hay evidencia suficiente* existe, está bien diseñado, y **nunca se usó**.

#### M-05 — Se prohibió el passthrough trivial en Generation y se usó en Spike-001

- **Declarado:** Spike-002 §5 prohíbe explícitamente providers triviales porque "el resultado no sería representativo".
- **Ejecutado:** Spike-001 usó `SimplePassthroughProviders` en las Etapas 2 y 3.
- **Naturaleza:** **aparente, no real.** Los objetivos son distintos: Spike-001 mide coordinación, no calidad editorial. Se registra porque produjo un efecto secundario real —E-S1-09, el caso que nunca llega a Approval— que se interpretó como hallazgo de dominio cuando es, en parte, artefacto del provider trivial.

---

### 2. Temporales

Casos donde un documento sigue siendo citado como vigente después de que la evidencia bajo él cambió.

#### T-01 — El Contract define "publicable" antes de que existiera evidencia de qué significa

- **Cronología:** el Contract se escribió en la pausa de Spike-001 → E-S2-23 (Short 1.00 e inutilizable) llegó después → la extensión propuesta nunca se ejecutó.
- **Estado:** el documento sigue siendo la referencia de evaluación de ambos work packages de Spike, con grado entrante 6.
- **Naturaleza:** contradicción temporal pura. El Contract no está equivocado para el momento en que se escribió; está desactualizado para el uso que se le sigue dando.

#### T-02 — RFC-0002 no puede responder a un invariante posterior a él

- **Cronología:** RFC-0002 define A/B/C → Spike-001 ejecuta parcialmente → el invariante "Editorial Case pertenece a Athena Core" aparece en 2026-07-18 → RFC-0002 queda congelado.
- **Naturaleza:** el invariante pudo haber invalidado la Hipótesis A, y el documento que la contiene **no tiene forma de enterarse**. Un documento congelado no puede responder a evidencia posterior; eso es correcto como disciplina y peligroso como estado permanente.

#### T-03 — `ATHENA_EDITORIAL_PACKAGE.md` describe un mundo de dos capas

- **Cronología:** se escribió antes de la corrida de validación. Su definición del Package tiene 2 capas y presenta las tres opciones del blog como etapas no excluyentes.
- **Estado:** ambas posiciones fueron superadas por evidencia y ninguna está marcada. Es el documento que un lector encuentra primero por nombre.

#### T-04 — El backlog describe un futuro que ya pasó

- S13 figura como "prerequisito de entrada a Fase 1" cuando el Spike se ejecutó parcialmente, se pausó, y Fase 1 ya no es la siguiente fase.

#### T-05 — El índice de Spikes no conoce a Spike-002

- `spikes/README.md` dice que Spike-001 está "en diseño, pendiente de revisión del stakeholder antes de ejecutarse" y no menciona Spike-002. **El nodo índice quedó anterior a ambos Spikes que indexa.**

---

### 3. Epistemológicas

Casos donde un documento asume como sabido algo que nunca se demostró.

#### E-01 — Se asume que el Package tiene valor, y esa es la premisa de toda la cadena posterior

`..._PRODUCT_DEFINITION`, `..._DISCOVERY_REVIEW` y `ATHENA_ECOSYSTEM_ROADMAP` se construyen sobre que el Package es la unidad correcta de valor. La evidencia disponible demuestra que el motor **produce** N formatos coherentes. Que eso constituya **valor** para alguien no tiene un solo dato.

El Discovery Review declara esto abiertamente en su §0 — y aun así los tres documentos siguen razonando como si el valor estuviera establecido. **Declarar un hueco no lo cierra.**

#### E-02 — Se asume que la fidelidad importa, sin haber verificado que a alguien le importe

`EditorialFidelityScore` es la métrica central de todo el corpus. Que la fidelidad a los Claims sea lo que hace confiable un contenido **para un lector real** nunca se verificó. Es una hipótesis de diseño de Framework heredada sin examen. Podría ser correcta y sigue sin evidencia.

#### E-03 — Se asume que 5 corridas son una muestra

E-S2-20 se cita como el hallazgo que habilita el Package. Son 5 corridas sobre **1 tema, 7 hechos, 1 Blueprint, 1 proveedor**. Cinco repeticiones de la misma configuración no son cinco observaciones independientes: son una observación repetida. El Product Definition lo declara honestamente; los documentos posteriores lo citan sin el matiz.

#### E-04 — Se asume que el operador puede juzgar lo que nunca juzgó

Todo el diseño experimental descansa en que el operador emitirá juicios de utilidad e identidad. Nunca emitió ninguno. **No se sabe si esos juicios son emitibles** — si un creador puede responder "¿esto suena a mí?" sobre un texto que no escribió, de forma estable y no dependiente del ánimo del día. El corpus trata al operador como un instrumento de medición calibrado que jamás se usó.

#### E-05 — Se asume que Framework v1 es una línea base estable

"Framework v1 congelado" se cita como garantía. E-S2-03 mostró que contiene un adapter real **roto** para el Blueprint más exigente, que nadie había ejercitado. Congelado significa *que no cambia*, no *que funciona*. El corpus usa el primer sentido y confía en el segundo.

#### E-06 — Se asume que los hallazgos de Gemini son hallazgos de Athena

Todo Spike-002 corrió sobre un proveedor. El determinismo de Planning/Thinking (E-S2-20), la calidad narrativa, el comportamiento ante Claims en tensión — todo podría ser propiedad del modelo. El roadmap lo reconoce y lo pone quinto en prioridad, lo que significa que **se seguirá razonando sobre evidencia contaminada durante toda la fase siguiente**.

---

## Parte II — Alineación entre conclusión y evidencia

### 4. Conclusiones más fuertes que su evidencia

#### F-01 — "Framework v1 ya produce contenido real end-to-end, sin Studio y sin AKE"

- **Dónde:** `..._DISCOVERY_REVIEW.md` C14, y como premisa de `ATHENA_ECOSYSTEM_ROADMAP.md` §1.
- **Evidencia real:** el motor produjo contenido **con un adapter de Generation construido ad hoc por Spike-002**, porque el de Framework falla en el 100% de los Claims contra `blueprint.feature`.
- **Brecha:** la conclusión dice "Framework v1"; la evidencia dice "el motor de razonamiento de Framework v1 más un adapter que Framework no incluye".
- **Formulación que la evidencia sí sostiene:** *el motor de razonamiento de Framework v1 produce contenido end-to-end, siempre que se le provea un adapter de Generation corregido.*

#### F-02 — "El núcleo razonado se mantiene consistente entre formatos"

- **Dónde:** citado sin matiz en el Discovery Review y en el ecosystem roadmap.
- **Evidencia real:** 1 tema, 7 hechos, 1 Blueprint, 1 proveedor. Confianza **baja** (`EVIDENCE_INDEX §4.3`).
- **Brecha:** se enuncia como propiedad del sistema; es una observación de una configuración.
- **Agravante:** es el hallazgo de **menor confianza sosteniendo la consecuencia más grande** de todo el corpus.

#### F-03 — "La compresión no predice el fallo; la tensión narrativa sí"

- **Evidencia real:** 2 puntos de datos en 1 corrida.
- **Brecha:** la primera mitad (la compresión no predice) está bien sostenida — basta un contraejemplo. La segunda (la tensión sí predice) es una inferencia causal sobre dos casos. Podría ser coincidencia.

#### F-04 — "Lo que AKE debe resolver es mantener hechos vigentes, no llenar huecos"

- **Evidencia real:** dos mediciones informales de tiempo, un tema, un operador.
- **Brecha:** sostiene una **redefinición completa del propósito de un sistema**. La medición es real; la inferencia es amplia.

#### F-05 — PRD §11: "Studio puede operar sin AKE — **Verified**"

- **Evidencia real:** los experimentos corrieron con Knowledge manual, sí. Pero "puede operar" se etiqueta `Verified` cuando lo verificado es que *es técnicamente posible*, no que sea *operable* por un usuario. Nadie evaluó si 20-25 min por caso es tolerable.
- **Brecha:** la etiqueta `Verified` del PRD es más fuerte que lo que respalda. Es la única etiqueta epistémica del PRD que este análisis cuestiona.

---

### 5. Evidencia más fuerte que su conclusión

Casos donde el corpus observó más de lo que se atrevió a concluir. **Son oportunidades, no errores.**

#### G-01 — E-S1-12: A y B produjeron un resultado byte-idéntico

- **Lo que el log concluye:** "Neutral (sin diferencia observable entre A y B con este caso de prueba)".
- **Lo que la evidencia permite concluir:** que **el caso de prueba no es capaz de discriminar entre modelos de coordinación**. Eso no es neutralidad: es un resultado sobre el instrumento, no sobre las hipótesis.
- **Consecuencia:** habilita cerrar Spike-001 como *ambiguo* hoy, con veredicto fundado, sin implementar la Hipótesis C. La conclusión disponible es más útil que la registrada.

#### G-02 — E-S2-20 + E-S2-28: se razonó cinco veces sin coordinación y salió idéntico

- **Lo que se concluye:** el Core es consistente entre formatos.
- **Lo que la evidencia también permite:** que **el mecanismo de coordinación que Studio iba a construir para el Package podría ser innecesario**. Si cinco ejecuciones independientes convergen, la coordinación no aporta consistencia — aporta, a lo sumo, presentación.
- **Consecuencia:** toca directamente a RFC-0002 y a D-19, y ningún documento lo dice.

#### G-03 — E-S2-24: el CTA inventó un recurso inexistente

- **Lo que se concluye:** Publishing Metadata no tiene control de veracidad.
- **Lo que la evidencia también permite:** que **el sistema de fidelidad basado en Claims es estructuralmente incapaz de cubrir campos que no derivan de Claims**. No es una omisión de cobertura — es un límite de diseño. Ampliar Quality Review no lo resolvería sin un mecanismo distinto.

#### G-04 — E-S2-10: 1A y 1B puntuaron 1.00 con utilidad muy distinta

- **Lo que se concluye:** la fidelidad no mide vigencia.
- **Lo que la evidencia también permite:** que **`EditorialFidelityScore` es insuficiente como métrica de confianza publicable**, y que el corpus lo ha estado usando como si midiera calidad. Conecta con E-02.

#### G-05 — El costo de Knowledge se amortizó entre 5 formatos

- **Observado y no concluido:** las 5 derivaciones reutilizaron los mismos 7 KnownFacts. El costo de preparación (~20 min) se repartió entre 5 piezas en vez de 1.
- **Lo que permite concluir:** **es el argumento cuantitativo más fuerte a favor del Package que existe en el corpus**, y nadie lo formuló. Ningún documento lo menciona como ventaja.

---

## 6. Resumen

| Categoría | Cantidad | Las que más importan |
|---|---|---|
| Metodológicas | 5 (4 reales, 1 aparente) | **M-01** — la falsación nunca se ejecutó; **M-04** — Discovery cerró sin usar su propio criterio |
| Temporales | 5 | **T-01** — el Contract desactualizado sigue siendo la referencia de evaluación |
| Epistemológicas | 6 | **E-01** — el valor del Package se asume en toda la cadena; **E-04** — el operador es un instrumento nunca calibrado |
| Conclusiones > evidencia | 5 | **F-02** — el hallazgo de menor confianza sostiene la consecuencia mayor |
| Evidencia > conclusiones | 5 | **G-01** — permite cerrar Spike-001 hoy; **G-05** — el mejor argumento a favor del Package está sin formular |

**La observación central:** el corpus tiene cinco conclusiones sobre-extendidas y cinco sub-extendidas, y **las sub-extendidas son más valiosas**. G-01 permitiría cerrar un Spike bloqueado hace días. G-05 es un argumento a favor del producto que nadie escribió. G-02 podría hacer innecesaria una capa de coordinación entera.

El proyecto no tiene un problema de exceso de conclusiones. Tiene un problema de conclusiones **no extraídas de evidencia que ya posee**.
