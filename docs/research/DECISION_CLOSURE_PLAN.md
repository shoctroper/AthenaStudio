# Decision Closure Plan

> *¿Cuál es la secuencia mínima de trabajo para pasar de un proyecto con evidencia sólida a un producto funcional?*

- **CP-001 — misión adicional, con el Executive Decision Report (Bloque 8) integrado.**
- **No es un roadmap.** No dice qué construir. Dice **qué decisiones pueden cerrarse, en qué orden, y con qué evidencia** — para que la implementación empiece sobre decisiones cerradas y no sobre un ciclo de descubrimiento que se reabre solo.
- **Toda afirmación se cita.** Referencias: `E-Snn` (`EVIDENCE_INDEX`), `D-nn` (`FUTURE_DECISION_MAP`), `C-nn` (`CONTRADICTION_ANALYSIS`), `F-nn`/`G-nn`/`M-nn`/`E-nn` (`EPISTEMIC_REVIEW`), `I-nn`/`P`/`C`/`A` (`CLOSURE_MAP`).


## Research Graph

| Relación | Documentos |
|---|---|
| **Depende de** | Todos los documentos de research |
| **Amplía** | RESEARCH_SUMMARY §4-5 |
| **Contradice** | — |
| **Reemplaza** | RESEARCH_SUMMARY §4-5 como referencia de decisiones |
| **Bloquea** | — |
| **Desbloquea** | Las 8 decisiones de Categoría 1, ejecutables sin evidencia adicional |

---

## Parte I — Las cinco categorías

### Categoría 1 — Decisiones que pueden cerrarse inmediatamente

Nada falta. Solo falta escribirlas.

| # | Decisión a cerrar | Con qué evidencia | Esfuerzo |
|---|---|---|---|
| **1.1** | **Spike-002 se cierra con veredicto *ambiguo* sobre H-P1.** | Es uno de los tres veredictos que su propio work package contempla (§10): *"no fue posible correr uno o más casos… el caso afectado no cuenta para ningún veredicto"*. Se corrió 1 de 3 casos, sin evaluación humana. `E-S2-29, E-S2-30, A1` | 1 h |
| **1.2** | **Spike-001 se cierra con veredicto *el caso de prueba no discrimina entre A, B y C*.** | A y B produjeron resultado **byte-idéntico**: mismo trace, mismo Lifecycle final. Eso es un resultado sobre el instrumento, no sobre las hipótesis. `E-S1-12, G-01, A2` | 1-2 h |
| **1.3** | **No implementar la Hipótesis C.** | Si A y B no discriminaron con el mismo caso de prueba, no hay razón para creer que C sí. `E-S1-12, HYPOTHESIS_STATUS §7.2` | 15 min |
| **1.4** | **No ejecutar los Casos 2 y 3 de Spike-002 como vía para validar H-P1.** | El Caso 1 ya demostró la dimensión mecánica y nunca fue evaluado en la que importa. Más casos producirían más evidencia mecánica y cero evidencia de valor. `E-S2-01, E-S2-26` | 15 min |
| **1.5** | **Extender el Editorial Execution Contract §3.** | La propuesta está escrita desde la pausa guion/artículo y nunca se ejecutó; el documento tiene grado entrante 6 y sigue siendo la referencia de evaluación de ambos Spikes. `E-S2-19, C-07, T-01, A3` | 1 h |
| **1.6** | **Trasladar a Framework el hallazgo del adapter roto.** | El `GeminiGenerationProvider` real falla en el 100% de los Claims contra `blueprint.feature`; el arreglo vive solo en Spike-002. `E-S2-03, E-S2-31, D-15` | 30 min |
| **1.7** | **Incluir la semántica de `KnownConflictIds` en el alcance de Core v2.** | Causa raíz probada de los 2 rechazos del Package. Es la decisión de Core con mejor respaldo empírico del corpus. `E-S2-13, E-S2-22, D-13` | 15 min |
| **1.8** | **Actualizar `backlog.md` y `spikes/README.md`.** | Ambos describen un estado que dejó de existir; el índice de Spikes no menciona Spike-002. `T-04, T-05, I-12` | 30 min |

**Total: ~5 horas. Ninguna depende de otra persona ni de ninguna corrida.**

---

### Categoría 2 — Decisiones que requieren solo evaluación humana

**Un solo acto de ~2-3 horas las desbloquea todas.**

| # | Decisión bloqueada | Qué acto la desbloquea |
|---|---|---|
| **2.1** | ¿El Package tiene valor? → habilita o descarta toda la Fase 2 | Puntuar las 5 derivaciones (P1) |
| **2.2** | ¿Cuál es el conjunto mínimo entregable de un Package? `D-01` | Idem |
| **2.3** | ¿Cómo se evalúan D3-D7 de "publicable"? `D-03, D-04` | Idem |
| **2.4** | ¿Es tolerable preparar 20-25 min de Knowledge por caso? `D-26` | Idem — el dato ya está medido, falta el juicio. `E-S2-06, E-S2-12` |
| **2.5** | ¿H-P1 alcanzó Nivel 1 en el Caso 1? | Completar 7.3/7.4 (P2) |
| **2.6** | ¿Human in the Loop funciona con un humano dentro? | Resolver un Approval Gate (P3) — 5 minutos, nunca se hizo. `E-S2-08` |

**Por qué esto es la ruta crítica y no una tarea más:** cuatro hipótesis de **coste nulo y riesgo máximo** dependen de un solo acto (`HYPOTHESIS_STATUS §7.3`). Ninguna cantidad de trabajo técnico las sustituye. El corpus trata al operador como un instrumento de medición **que jamás se usó** (`E-04`).

---

### Categoría 3 — Decisiones que requieren un experimento corto

Ambos experimentos son **corridas con el harness existente**, no desarrollo.

| # | Decisión | Experimento | Esfuerzo | Por qué importa |
|---|---|---|---|---|
| **3.1** | ¿Los hallazgos generativos son de Athena o de Gemini? | Re-correr un caso existente con un segundo proveedor (C1) | 2-4 h | Descontamina **todo** hallazgo generativo. Hoy no se puede separar el sistema del modelo. `E-06, F-02` |
| **3.2** | ¿El determinismo del Core sobrevive fuera de este caso? | Correr el Package sobre un segundo tema, idealmente con más Claims en conflicto (C2) | 4-6 h | **El hallazgo de menor confianza sostiene la consecuencia mayor.** Es la asimetría más peligrosa del corpus. `E-S2-20, E-03, F-02` |
| **3.3** | ¿Por qué los formatos largos manejan peor la tensión narrativa? | Se responde de paso con 3.2 | — | 2 puntos de datos en 1 corrida podrían ser coincidencia. `E-S2-22, D-16` |
| **3.4** | ¿El blog funciona como canal? | Idem 3.2 | — | La única evidencia sobre su desempeño apunta en contra. `E-S2-21, D-06` |

**Nota de eficiencia:** 3.2 responde también 3.3 y 3.4 sin trabajo adicional.

---

### Categoría 4 — Decisiones que realmente necesitan una nueva RFC

Cuatro. **Ninguna puede abrirse antes de completar la Categoría 2.**

| # | Decisión | Por qué necesita RFC | Precondición |
|---|---|---|---|
| **4.1** | **Cómo se materializa el Editorial Package** (entidad, vista, colección; quién coordina; qué se persiste) | Cruza Core y Studio, y compromete modelo de dominio. `D-19, P1/P5 del Product Definition` | Categoría 2 completa. El roadmap del ecosistema ya lo declara precondición dura. |
| **4.2** | **Cómo se controla la veracidad de Publishing Metadata** | El sistema de fidelidad basado en Claims es **estructuralmente incapaz** de cubrir campos que no derivan de Claims — no es una omisión de cobertura, es un límite de diseño. `G-03, E-S2-24, D-12` | Ninguna. Puede abrirse en cuanto se decida priorizarla. |
| **4.3** | **Persistencia del Editorial Case y su relación con el aislamiento entre Engines** | Es donde el invariante "ningún Engine conoce el estado completo de otro" se rompe en silencio. `RG-05, D-18, PRD pregunta #6` | Categoría 1.2 cerrada (para saber qué queda de RFC-0002). |
| **4.4** | **Qué significa archivar un Package multi-formato** | Los nueve artefactos asumen un caso = un output. Ningún documento lo aborda. `D-29` | 4.1. |

**Explícitamente NO necesitan RFC:**

- **La coordinación de las N derivaciones.** Cinco ejecuciones independientes convergieron sin coordinación alguna (`E-S2-20, E-S2-28`). La evidencia sugiere que el mecanismo que Studio iba a construir **podría ser innecesario** (`G-02`). Antes de una RFC, corresponde verificar si aporta algo más que presentación.
- **Las cinco prioridades de la Operationalization Phase.** Ya están decididas por el stakeholder. Necesitan alcance de v2, no una RFC.

---

### Categoría 5 — Decisiones que no deberían volver a discutirse

La evidencia ya las resolvió. Reabrirlas es coste puro.

| # | Decisión resuelta | Evidencia que la cierra |
|---|---|---|
| **5.1** | **La fidelidad al Core no basta para definir contenido publicable.** | El Short obtuvo `EditorialFidelityScore 1.00` y es inutilizable. Basta un contraejemplo para refutar una implicación universal. `E-S2-23` |
| **5.2** | **La compresión del formato no predice el fallo de fidelidad.** | El más comprimido aprobó; el menos comprimido falló. `E-S2-22` |
| **5.3** | **El blog no es la fuente primaria de los derivados (opción C descartada).** | El blog fue rechazado y las otras 3 derivaciones aprobaron igual, porque son independientes. Esa independencia salvó el 60% del Package. `E-S2-21` |
| **5.4** | **"One reasoning, multiple expressions" es una propiedad del resultado, no de la ejecución.** | Se razonó 5 veces de forma independiente y el principio se cumplió igual. `E-S2-20, E-S2-28` |
| **5.5** | **La frescura del Knowledge es invisible al sistema de fidelidad.** | Hechos de 2023 y de 2026 puntuaron ambos 1.00 con utilidad muy distinta. Comparación controlada limpia. `E-S2-10` |
| **5.6** | **Un rechazo en etapa de contenido no tiene salida hoy.** | Observado 3 veces, en 2 Spikes, por 2 vías. 40% del Package perdido. `E-S1-09, E-S2-04, E-S2-25` |
| **5.7** | **Framework v1 se consume como librería embebida sin fricción de tipos.** | Compiló y corrió en ambos Spikes sin adaptador que reinterprete el contrato. `E-S1-01` |

**Advertencia sobre 5.4:** está cerrada *dentro de su alcance observado*. Lo que sigue abierto no es el principio, sino su **generalización** — y eso es 3.2, no una reapertura.

---

## Parte II — Executive Decision Report

### ¿Qué puede decidir Mario mañana?

Ocho decisiones de la Categoría 1, ~5 horas, sin depender de nadie. Las cuatro de mayor efecto:

1. **Cerrar ambos Spikes** con los veredictos que la evidencia ya permite: *ambiguo* para H-P1, *el caso de prueba no discrimina* para A/B/C. Esto elimina C-02 —la contradicción real más consecuente del corpus— y desbloquea RFC-0002 sin necesitar la Hipótesis C.
2. **Cancelar la Hipótesis C y los Casos 2/3.** ~20 horas de trabajo que no producirían la evidencia que falta. La decisión de no ejecutarlos vale más que ejecutarlos.
3. **Extender el Contract §3.** Es el punto único de fallo del grafo documental: grado entrante 6, contenido refutado, referencia de evaluación vigente de ambos Spikes.
4. **Sentarse dos horas a evaluar el Package.** No es Categoría 1 —depende de él como persona— pero es la única acción que desbloquea las cuatro hipótesis de riesgo máximo del proyecto.

### ¿Qué todavía sería irresponsable decidir?

1. **Abrir la RFC del Editorial Package** (4.1). Su afirmación central no tiene un solo punto de dato. El propio roadmap lo declara precondición dura.
2. **Elegir entre A, B o C.** El experimento no discriminó. Elegir ahora sería hacerlo por default de implementación — exactamente lo que RFC-0002 existe para evitar. `RG-22`
3. **Comprometer el data model de persistencia.** La pregunta #6 del PRD sigue abierta y ahora está en tensión con un invariante posterior. `C-04`
4. **Generalizar cualquier hallazgo generativo.** Un solo proveedor. `E-06`
5. **Automatizar el archivado.** ADR-0002 se ratificó sin evidencia y su validación obligatoria nunca corrió.
6. **Declarar validada H-P1.** Su propio criterio es hoy imposible de cumplir.

### ¿Qué decisiones ya están bloqueadas?

| Decisión | Bloqueada por | Tipo de bloqueo |
|---|---|---|
| RFC del Editorial Package (4.1) | Evaluación humana | **Interno** — se desbloquea en 2 h |
| Conjunto mínimo entregable, D3-D7, tolerancia del Knowledge manual | Evaluación humana | **Interno** — mismo acto |
| A/B/C y el data model de Studio | Spike-001 sin cerrar + C-04 sin declarar | **Interno** — 1.2 lo desbloquea parcialmente |
| Alcance de Core v2 | Que Framework decida abrir v2 | **Externo** |
| Contrato real de AKE | Que AKE publique su RFC de arquitectura | **Externo** |
| Archivado de un Package (4.4) | 4.1 | **En cadena** |

**Cuatro de los seis bloqueos son internos, y tres de ellos se levantan con el mismo acto de dos horas.**

### ¿Qué evidencia hace falta para desbloquearlas?

Solo tres piezas, en total:

| Evidencia faltante | Cómo se obtiene | Desbloquea |
|---|---|---|
| **El juicio del operador sobre el Package** | 2-3 h de una persona | 6 decisiones + la Fase 2 completa |
| **Una corrida con un segundo proveedor** | 2-4 h, harness existente | Descontamina todo hallazgo generativo |
| **Una corrida del Package con otro tema** | 4-6 h, harness existente | Sube E-S2-20 de confianza baja a media — el hallazgo que sostiene el producto |

**Nada más.** No falta más investigación: faltan tres actos concretos y cerrar lo que ya se investigó.

---

## Parte III — La secuencia mínima

Respuesta directa a la pregunta que abre este documento.

```
PASO 1 — Análisis puro (~5 h, hoy, sin depender de nadie)
   Cerrar Spike-002 (ambiguo) · Cerrar Spike-001 (no discrimina)
   Cancelar Hipótesis C y Casos 2/3 · Extender Contract §3
   Trasladar hallazgo del adapter · Actualizar backlog e índice
        ▼
PASO 2 — Evaluación humana (~2-3 h, solo Mario)
   Puntuar las 5 derivaciones · Completar 7.3/7.4 · Resolver un Approval Gate
        ▼
   ¿El Package tiene valor?
        │
        ├── NO ──▶ Discovery cierra con un producto refutado.
        │           Es un resultado válido y barato, y el corpus está
        │           preparado para registrarlo. Se replantea el objetivo
        │           antes de escribir una línea de código.
        │
        └── SÍ ──▶ PASO 3 — Dos corridas (~6-10 h, harness existente)
                     Segundo proveedor · Segundo tema
                          ▼
                   PASO 4 — Abrir 4.1 y 4.2 como RFC, con evidencia
                          ▼
                   PASO 5 — Implementación
```

**Total hasta poder abrir la primera RFC con fundamento: ~15-20 horas.**

De esas, **2-3 horas son la ruta crítica** y solo Mario puede recorrerlas.

---

## Nota final sobre esta misión

La regla principal de CP-001 pide que cada documento responda *"¿qué decisión importante puede tomarse ahora gracias a este documento?"*.

**La respuesta de éste:** las ocho de la Categoría 1 pueden tomarse mañana, sin evidencia adicional; y las seis de la Categoría 2 quedan reducidas a un solo acto de dos horas, en vez de repartidas entre seis documentos distintos.

**El hallazgo que más pesa en todo el análisis** no es una carencia sino lo contrario: el corpus tiene **cinco conclusiones que no extrajo de evidencia que ya posee** (`EPISTEMIC_REVIEW §5`). G-01 permite cerrar hoy un Spike bloqueado. G-02 sugiere que una capa de coordinación podría ser innecesaria. G-05 es el mejor argumento cuantitativo a favor del Package —que las 5 derivaciones amortizaron un solo costo de Knowledge— y **nadie lo escribió nunca**.

El proyecto no necesita más evidencia para avanzar. Necesita terminar de leer la que tiene.
