# Next Discovery Questions

- **Regla del encargo:** **no se responde ninguna pregunta.** Solo se formulan.
- Cada una indica: por qué importa · qué decisión desbloquea · qué evidencia existe · qué evidencia falta · prioridad.
- **Prioridad:** P0 (bloquea todo lo demás) · P1 (bloquea una fase) · P2 (bloquea una decisión) · P3 (mejora la confianza).
- Las decisiones referidas son las de `FUTURE_DECISION_MAP.md` (D-nn); la evidencia, la de `EVIDENCE_INDEX.md` (E-Snn).


## Research Graph

| Relación | Documentos |
|---|---|
| **Depende de** | Todos los documentos de research |
| **Amplía** | — |
| **Contradice** | — |
| **Reemplaza** | — |
| **Bloquea** | — |
| **Desbloquea** | RESEARCH_BACKLOG (que le añade costo y dependencias) |

---

## P0 — Bloquean todo lo demás

### Q-01 — ¿El Package le ahorra trabajo real a un creador?

- **Por qué importa:** es la afirmación sobre la que se apoya el concepto entero de producto, el cierre de Discovery y el roadmap del ecosistema. Si es falsa, todo lo construido encima apunta al lugar equivocado.
- **Qué decisión desbloquea:** D-01, D-03, D-04, D-26 — y la Fase 2 completa del roadmap del ecosistema, que la declara precondición dura.
- **Evidencia que existe:** ninguna. El Package existe, se produjo, y nadie lo evaluó.
- **Evidencia que falta:** la Sección 4 de `editorial-package-validation-results.md` para las 5 derivaciones, y 7.3/7.4 de los Casos 1A/1B.
- **Prioridad: P0.** Un solo acto desbloquea cinco decisiones.

### Q-02 — ¿Qué pasa cuando un humano resuelve un Approval Gate?

- **Por qué importa:** el mecanismo de Human in the Loop nunca tuvo un humano dentro. No se sabe si la información presentada alcanza para decidir, cuánto tarda una decisión real, ni qué ocurre después del `ApproveAsync`.
- **Qué decisión desbloquea:** la prioridad 2 de la Operationalization Phase (Publish), que asume un camino nunca ejercitado.
- **Evidencia que existe:** el gate se abre y detiene el pipeline, verificado en ambos Spikes (E-S1-02, E-S2-01). Nada más.
- **Evidencia que falta:** una sola resolución real, en cualquier caso ya existente.
- **Prioridad: P0.** Es la acción más barata del corpus y desbloquea la prioridad 2 entera.

### Q-03 — ¿Los dos Spikes se cierran formalmente, y con qué veredicto?

- **Por qué importa:** Discovery se cerró y el ecosistema se reordenó sobre evidencia de dos Spikes que, por sus propios criterios, no terminaron (C-02). El mecanismo que el proyecto diseñó para decidir cuándo hay evidencia suficiente nunca se usó.
- **Qué decisión desbloquea:** D-17 (hipótesis de coordinación), y la validez formal de todo lo derivado de Spike-002.
- **Evidencia que existe:** toda la de las Etapas 1-3 y los Casos 1A/1B/Package — real y bien registrada.
- **Evidencia que falta:** ninguna nueva. Falta escribir el veredicto con lo que ya hay, incluido "ambiguo" si corresponde.
- **Prioridad: P0.**

---

## P1 — Bloquean una fase

### Q-04 — ¿Persistir el Editorial Case resuelve realmente el 40% perdido?

- **Por qué importa:** es la premisa de la prioridad 1. Nadie probó que persistir el caso baste — podría hacer falta además un mecanismo de reintento, y entonces la prioridad 1 estaría incompleta por diseño.
- **Qué decisión desbloquea:** D-09, y el alcance real de la prioridad 1.
- **Evidencia que existe:** E-S2-04, E-S2-25, E-S1-09 — el problema está probado tres veces. La solución, ninguna vez.
- **Evidencia que falta:** un caso rechazado que se recupere.
- **Prioridad: P1.**

### Q-05 — ¿El determinismo del Core sobrevive fuera de este caso?

- **Por qué importa:** la consistencia entre formatos es lo que hace posible el Package, y toda su evidencia es **1 tema, 7 hechos, 1 Blueprint, 1 proveedor**. Si se rompe con Knowledge ambiguo o con otro modelo, el principio "one reasoning" deja de ser una propiedad y pasa a ser una coincidencia.
- **Qué decisión desbloquea:** D-19, y la viabilidad del Package como concepto.
- **Evidencia que existe:** E-S2-20 — fuerte pero de alcance estrecho, y así lo declara.
- **Evidencia que falta:** una corrida con más Claims en conflicto, u otro tema, u otro Blueprint.
- **Prioridad: P1.**

### Q-06 — ¿Cuánto de lo observado es Athena y cuánto es Gemini?

- **Por qué importa:** todo Spike-002 corrió sobre un solo proveedor. Cada hallazgo de calidad generativa —incluido el determinismo de Q-05— está confundido con esa variable.
- **Qué decisión desbloquea:** la confianza en E-S2-20, E-S2-21, E-S2-22, E-S2-23. Es la prioridad 5 del roadmap.
- **Evidencia que existe:** ninguna — es la ausencia de una variable, no un hallazgo.
- **Evidencia que falta:** re-correr un caso existente con otro proveedor. No hace falta uno nuevo.
- **Prioridad: P1.** El roadmap la pone quinta y admite que es la más barata de postergar y la más cara de nunca hacer.

### Q-07 — ¿Es tolerable que el operador prepare 20-25 minutos de Knowledge por caso?

- **Por qué importa:** el PRD asume como **Verified** que Studio puede operar sin AKE con aporte manual. Se confirmó que *funciona*; nadie preguntó si un usuario lo *aceptaría*. Si no lo es, AKE deja de ser Fase 4 y pasa a ser bloqueante.
- **Qué decisión desbloquea:** D-26, D-23, y la posición de AKE en el roadmap.
- **Evidencia que existe:** E-S2-06, E-S2-12 — el costo está medido con precisión.
- **Evidencia que falta:** el juicio del operador sobre ese costo.
- **Prioridad: P1.** Se responde junto con Q-01, sin trabajo adicional.

---

## P2 — Bloquean una decisión concreta

### Q-08 — ¿Qué cubre y qué no cubre el sistema de fidelidad, en una sola lista?

- **Por qué importa:** hoy hay que leer cinco documentos y armar la lista uno mismo. Se sabe que Quality Review no cubre ritmo, ni Publishing Metadata, ni vigencia, y que exige `HonoredBeatClaimIds` con Structural activa — pero **ningún documento lo tiene junto**. Es imposible saber qué se puede confiar del sistema.
- **Qué decisión desbloquea:** D-12, y cualquier evaluación futura contra el Editorial Execution Contract.
- **Evidencia que existe:** E-S1-09, E-S2-03, E-S2-10, E-S2-23, E-S2-24 — cinco piezas, cinco documentos.
- **Evidencia que falta:** ninguna. Falta consolidar, no investigar.
- **Prioridad: P2.** Es la pieza de conocimiento consolidado que más falta en el corpus.

### Q-09 — ¿Por qué los formatos largos manejan peor los Claims en tensión?

- **Por qué importa:** contradice la intuición y contradice la hipótesis con la que se diseñó el experimento. Sin explicación, no se puede predecir qué formato va a fallar ni por qué el blog —el canal elegido— es el menos confiable.
- **Qué decisión desbloquea:** D-06, D-16.
- **Evidencia que existe:** E-S2-22 — observado dos veces, en una sola corrida. Con 2 puntos de datos podría ser coincidencia.
- **Evidencia que falta:** una explicación, o al menos una repetición del patrón en otro caso.
- **Prioridad: P2.**

### Q-10 — ¿Elegir qué formatos incluye un Package es orquestación o decisión editorial?

- **Por qué importa:** el Core Principle del Charter prohíbe a Studio decidir editorialmente. Ésta es la primera tensión concreta de ese principio en todo el corpus, y no está registrada en ningún documento previo.
- **Qué decisión desbloquea:** D-20, y el límite real de responsabilidad de Studio.
- **Evidencia que existe:** ninguna.
- **Evidencia que falta:** toda. Puede que sea una pregunta de principio, no de evidencia.
- **Prioridad: P2.**

### Q-11 — ¿Qué significa archivar un Package multi-formato?

- **Por qué importa:** los nueve artefactos de AthenaLab asumen un caso = un output. Un Package son N outputs de un mismo razonamiento — hoy serían 5 casos separados, no uno. Ningún documento del corpus lo aborda.
- **Qué decisión desbloquea:** D-29, y el alcance real de la Fase 3 de Studio.
- **Evidencia que existe:** E-S2-28 (5 corridas independientes).
- **Evidencia que falta:** toda.
- **Prioridad: P2.**

### Q-12 — ¿El invariante "Editorial Case pertenece a Athena Core" invalida la Hipótesis A?

- **Por qué importa:** el invariante llegó después de RFC-0002 y puede haber descartado una de sus tres hipótesis sin que nadie lo declarara. RFC-0002 está congelado, así que no puede ajustarse solo.
- **Qué decisión desbloquea:** D-17, D-18.
- **Evidencia que existe:** ninguna — es una pregunta de coherencia documental, no empírica.
- **Evidencia que falta:** una lectura conjunta de ambos documentos por quien pueda decidir.
- **Prioridad: P2.**

### Q-13 — ¿Se extiende la Sección 3 del Editorial Execution Contract?

- **Por qué importa:** el Contract sigue definiendo "publicable" en términos procedimentales que la evidencia ya refutó, y **sigue siendo el documento de referencia contra el cual se evalúan los Spikes**. Evaluar un caso futuro contra él daría un falso positivo.
- **Qué decisión desbloquea:** D-07 — la decisión abierta más barata de todo el mapa.
- **Evidencia que existe:** E-S2-19, E-S2-23.
- **Evidencia que falta:** ninguna.
- **Prioridad: P2.**

### Q-14 — ¿Se traslada a Framework el hallazgo del adapter roto?

- **Por qué importa:** existe un adapter real de Framework, presuntamente probado, que falla en el 100% de los Claims contra el Blueprint más exigente. Se descubrió por accidente y el arreglo vive solo en el código de Spike-002.
- **Qué decisión desbloquea:** D-15.
- **Evidencia que existe:** E-S2-03, E-S2-31.
- **Evidencia que falta:** ninguna.
- **Prioridad: P2.**

---

## P3 — Mejoran la confianza

### Q-15 — ¿TikTok y Reels son un formato o dos?

- **Por qué importa:** se corrieron como uno por conveniencia experimental y el producto podría heredar esa simplificación sin haberla examinado.
- **Qué decisión desbloquea:** D-05.
- **Evidencia que existe:** E-S2-21 (corrieron juntos, fallaron juntos).
- **Evidencia que falta:** una corrida que los separe.
- **Prioridad: P3.**

### Q-16 — ¿ADR-0002 sobrevive su propia validación?

- **Por qué importa:** es una decisión de automatización ratificada sin evidencia, cuya validación obligatoria (comparación byte-a-byte contra casos archivados a mano) nunca se ejecutó.
- **Qué decisión desbloquea:** D-27, y la Fase 3.
- **Evidencia que existe:** ninguna.
- **Evidencia que falta:** la validación que el propio ADR define.
- **Prioridad: P3** — no bloquea nada hoy, pero es deuda de un ADR ya aceptado.

### Q-17 — ¿Hace falta implementar la Hipótesis C, o alcanza con cerrar en ambiguo?

- **Por qué importa:** C nunca se implementó y A/B produjeron resultados idénticos. Puede que implementar C no agregue información, y entonces la respuesta correcta sea cerrar el Spike sin ganador.
- **Qué decisión desbloquea:** D-17, y el destino de RFC-0002.
- **Evidencia que existe:** E-S1-12, E-S1-13.
- **Evidencia que falta:** todo sobre C — o la decisión de que no hace falta.
- **Prioridad: P3.**

### Q-18 — ¿Puede reutilizarse el Knowledge de un caso en otro?

- **Por qué importa:** cada caso cuesta ~20 minutos de conocimiento y nada persiste entre casos. A escala, el conocimiento es el cuello de botella, no la generación.
- **Qué decisión desbloquea:** D-23, y el alcance real de AKE.
- **Evidencia que existe:** E-S2-06, E-S2-12.
- **Evidencia que falta:** una corrida que reutilice KnownFacts de un caso anterior.
- **Prioridad: P3** — conectada con la prioridad 1 de la Operationalization Phase (si el caso persiste, el Knowledge podría persistir con él).

---

## Ideas sin evidencia suficiente, registradas aquí por regla del encargo

Aparecieron durante el análisis, parecen importantes, y **no tienen evidencia que las sostenga**. Se registran como preguntas, no como propuestas.

- **¿El corpus necesita un principio de consistencia documental?** Es la única brecha metodológica que no incumple ningún principio, porque el principio no existe (`METHODOLOGY_AUDIT.md` §7.4). Cinco contradicciones reales siguen abiertas y el backlog describe un estado que ya no es el real.
- **¿La Falsification Strategy debería ser obligatoria en todo Spike futuro?** Se diseñó con rigor poco común y no se ejecutó. Sin un mecanismo que la haga obligatoria, es probable que vuelva a pasar.
- **¿"Consistencia de identidad" es una dimensión o dos?** El Product Definition ya la parte en interna (automatizable) y externa (solo el creador). Si son dos cosas distintas, quizá no deberían compartir nombre.
- **¿El costo de preparar Knowledge escala con el número de formatos?** Los 5 formatos reutilizaron los mismos 7 hechos, así que el costo se amortizó. Nadie lo midió como ventaja del Package, y podría ser su argumento más fuerte.
