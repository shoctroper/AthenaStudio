# Closure Map

- **CP-001, Bloques 6 y 7.** La auditoría de principios está en `METHODOLOGY_AUDIT.md`. Este documento añade lo que faltaba: el **inventario de procesos incompletos**, el **cálculo de confianza ganada por esfuerzo**, y el **mapa de cierre de Discovery**.
- **Decisión que habilita:** en qué orden ejecutar el trabajo pendiente para maximizar confianza por hora invertida, y qué se puede cerrar sin depender de nadie.
- **Mapa, no roadmap:** no hay fases ni secuencia obligatoria. Hay dependencias.


## Research Graph

| Relación | Documentos |
|---|---|
| **Depende de** | METHODOLOGY_AUDIT, HYPOTHESIS_STATUS, EVIDENCE_INDEX |
| **Amplía** | METHODOLOGY_AUDIT (añade el cálculo confianza/esfuerzo) |
| **Contradice** | — |
| **Reemplaza** | — |
| **Bloquea** | — |
| **Desbloquea** | DECISION_CLOSURE_PLAN parte III |

---

## 1. Inventario de procesos incompletos

Todo lo que el proyecto empezó y no terminó. Doce entradas.

| # | Proceso incompleto | Dónde | Qué falta exactamente |
|---|---|---|---|
| **I-01** | Evaluación humana del Package | `editorial-package-validation-results.md` §4 | 5 preguntas × 5 derivaciones |
| **I-02** | Evaluación humana de los Casos 1A/1B | `case-01-...md` §7.3, §7.4 | 4 puntajes + comparación de baseline, ×2 casos |
| **I-03** | Resolver un Approval Gate | Casos 1A, 1B y 3 derivaciones aprobadas | Un solo `ApproveAsync`/`RejectAsync` |
| **I-04** | Cierre de Spike-002 | `spikes/0002-.../README.md` | Veredicto H-P1, lista de fricciones por origen, recomendación |
| **I-05** | Cierre de Spike-001 | `spikes/0001-.../README.md` | Veredicto por hipótesis, resultado de la falsación, respuesta a las 4 preguntas de RFC-0002 |
| **I-06** | Falsification Strategy de Spike-001 | `spikes/0001/README.md` §4 | Buscar activamente las 3 refutaciones definidas |
| **I-07** | Hipótesis C | Spike-001, Etapa 4 | Nunca implementada |
| **I-08** | Casos 2 y 3 de Spike-002 | `spikes/0002-.../README.md` §3 | Nunca ejecutados |
| **I-09** | Validación byte-a-byte de ADR-0002 | `ADR-0002`, backlog S7 | Nunca ejecutada |
| **I-10** | Extensión del Editorial Execution Contract §3 | `product-pause-...md` §3 | Propuesta escrita, nunca aplicada |
| **I-11** | Traslado del hallazgo del adapter a Framework | `case-01-...md` Hallazgo 2 | Registrado, nunca trasladado |
| **I-12** | Actualización de `backlog.md` y `spikes/README.md` | Ambos | Describen un estado que ya no existe |

---

## 2. Cálculo de confianza ganada por esfuerzo

**Confianza ganada** = cuántas hipótesis o decisiones bloqueadas se desbloquean, ponderado por su consecuencia. **Esfuerzo** en horas de trabajo real.

| # | Esfuerzo | Desbloquea | Confianza ganada | Ratio |
|---|---|---|---|---|
| **I-01 + I-02 + I-03** *(un solo acto: sentarse a evaluar)* | **2-3 h** | 4 hipótesis (ahorro de trabajo, identidad, publicabilidad, tolerancia del Knowledge manual) · 5 decisiones (D-01, D-03, D-04, D-26, y la Fase 2 completa) · cierra E-01 y E-04 de `EPISTEMIC_REVIEW` | **Máxima** | **★★★★★** |
| **I-04** *(cerrar Spike-002 como "ambiguo")* | **1 h** | Cierra C-02 · da veredicto formal a H-P1 · elimina la deuda de que Discovery cerró sobre un Spike abierto | **Alta** | **★★★★★** |
| **I-05** *(cerrar Spike-001 con el veredicto que la evidencia ya permite)* | **1-2 h** | Cierra RFC-0002 como "sin discriminar" · desbloquea D-17 · convierte G-01 en conclusión registrada | **Alta** | **★★★★★** |
| **I-10** *(extender el Contract §3)* | **1 h** | Elimina el punto único de fallo del grafo (grado entrante 6) · evita falsos positivos en toda evaluación futura | **Alta** | **★★★★★** |
| **I-12** *(actualizar backlog e índice de Spikes)* | **30 min** | Elimina T-04 y T-05 · repara 2 aristas rotas del grafo | Media | **★★★★☆** |
| **I-11** *(trasladar el hallazgo del adapter)* | **30 min** | Cierra D-15 · evita que otro tropiece con E-S2-03 | Media | **★★★★☆** |
| *Re-correr un caso existente con otro proveedor* | **2-4 h** | Descontamina **todo** hallazgo generativo · ataca E-06 y F-02 | Alta | **★★★★☆** |
| *Una corrida del Package con otro tema* | **4-6 h** | Ataca directamente F-02 y E-03 — el hallazgo de menor confianza sosteniendo la consecuencia mayor | Alta | **★★★☆☆** |
| **I-06** *(ejecutar la falsación)* | **8-16 h** | Daría validez real a A/B — pero solo si Spike-001 se retoma | Media | **★★☆☆☆** |
| **I-09** *(validación de ADR-0002)* | **4-8 h** | Cierra D-27 · valida un ADR aceptado sin evidencia | Media | **★★☆☆☆** |
| **I-07** *(implementar Hipótesis C)* | **8-12 h** | **Probablemente nada** — A y B no discriminaron; no hay razón para creer que C sí | Baja | **★☆☆☆☆** |
| **I-08** *(Casos 2 y 3)* | **8-12 h** | Más evidencia mecánica, **cero evidencia de valor** — la dimensión que falta no es la que estos casos miden | Baja | **★☆☆☆☆** |

### 2.1 El resultado del cálculo

**Cuatro procesos suman ~5-6 horas y desbloquean más que los ocho restantes juntos:** I-01/02/03, I-04, I-05, I-10.

**Los dos procesos con más trabajo asignado por delante —I-07 (Hipótesis C) e I-08 (Casos 2 y 3)— son los de peor ratio.** Ambos figuran como trabajo pendiente en los work packages y ninguno produciría la evidencia que falta. Cerrarlos por decisión, en vez de ejecutarlos, es defendible con la evidencia actual (ver `HYPOTHESIS_STATUS.md` §7.2, "probablemente innecesarias").

---

## 3. Mapa de cierre de Discovery

> *Si el objetivo fuera cerrar completamente Discovery, ¿qué tareas mínimas faltarían?*

**Nueve tareas.** Ninguna requiere construir nada nuevo.

### 3.1 Dependen de una persona (solo Mario puede hacerlas)

| Tarea | Esfuerzo | Sin esto no se puede… |
|---|---|---|
| **P1.** Puntuar las 5 derivaciones del Package (¿lo publicaría? ¿podría grabarlo? corrección 0-5? ¿representa mi identidad? ¿ahorró tiempo?) | 1-2 h | …afirmar que el Package tiene valor. Bloquea la Fase 2 entera. |
| **P2.** Completar 7.3 y 7.4 de los Casos 1A/1B | 30 min | …dar veredicto a H-P1. |
| **P3.** Resolver un Approval Gate en cualquier caso existente | 5 min | …decir que Human in the Loop funciona. Nunca hubo un humano dentro. |
| **P4.** Decidir si la Hipótesis C y los Casos 2/3 se cierran sin ejecutar | 15 min | …liberar ~20 h de trabajo de bajo valor del backlog. |

**Total: ~2-3 horas de una sola persona.** Es todo lo que separa al proyecto de responder su pregunta central.

### 3.2 Dependen de código

| Tarea | Esfuerzo | Aporta |
|---|---|---|
| **C1.** Re-correr un caso existente con un segundo proveedor LLM | 2-4 h | Separa Athena de Gemini. Ataca E-06, F-02, y contamina menos todo lo demás. |
| **C2.** Correr el Package sobre un segundo tema | 4-6 h | Ataca F-02 y E-03 directamente: es el único modo de subir la confianza de E-S2-20 de baja a media. |

**Ninguna de las dos requiere código nuevo** — el harness de Spike-002 ya soporta ambas. Son corridas, no desarrollo.

### 3.3 Dependen únicamente de análisis

| Tarea | Esfuerzo | Aporta |
|---|---|---|
| **A1.** Escribir el cierre de Spike-002 con veredicto "ambiguo" | 1 h | Cierra C-02, la contradicción real más consecuente del corpus. |
| **A2.** Escribir el cierre de Spike-001 con veredicto "sin discriminación" | 1-2 h | Convierte G-01 en conclusión registrada. Desbloquea RFC-0002 sin necesitar la Hipótesis C. |
| **A3.** Extender el Contract §3 con los criterios que la evidencia ya definió | 1 h | Elimina el punto único de fallo del grafo. |

**Total: ~3-4 horas.** No requieren a nadie más ni ninguna corrida. **Se pueden hacer hoy.**

---

## 4. Qué queda fuera del cierre de Discovery

Deuda real, pero que **no bloquea** cerrar Discovery:

- **I-09** — validación de ADR-0002. Pertenece a la Fase 3 de Studio.
- **I-06** — la falsación de Spike-001. Solo tiene sentido si Spike-001 se retoma; si se cierra como ambiguo, deja de ser deuda y pasa a ser una decisión tomada.
- **I-11, I-12** — trabajo de higiene documental. Barato y valioso, pero no es Discovery.
- Las 18 preguntas abiertas del Product Definition (P1-P18) y las 29 decisiones de `FUTURE_DECISION_MAP`. **Discovery no existe para responderlas** — existe para establecer que están bien formuladas y saber cuáles bloquean qué.

---

## 5. Lectura del mapa

**Discovery está a ~9 horas de poder cerrarse**, repartidas entre 2-3 h de una persona, 3-4 h de análisis puro, y 6-10 h de corridas que ya son posibles con el harness existente.

**Tres cosas destacan al mirar el mapa completo:**

1. **La ruta crítica es una persona durante dos horas.** Cuatro hipótesis de riesgo máximo y coste nulo esperan un solo acto de evaluación. Ninguna cantidad de trabajo técnico las sustituye.

2. **Un tercio del cierre no depende de nadie.** A1, A2 y A3 se pueden ejecutar hoy, solas, y las tres atacan las contradicciones más consecuentes del corpus (C-02, C-07, y el bloqueo de RFC-0002).

3. **El trabajo con más horas asignadas es el de menor valor.** I-07 e I-08 suman ~20 horas y producirían evidencia que no falta. La decisión de **no** ejecutarlos vale más que ejecutarlos, y es una decisión de 15 minutos.
