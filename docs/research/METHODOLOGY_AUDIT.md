# Methodology Audit

- **Objetivo:** evaluar si el proyecto realmente sigue los principios que declara, no si los enuncia bien.
- **Método:** para cada principio — dónde se cumple, dónde se rompe, dónde falta evidencia para saberlo.
- **Regla:** un principio "se cumple" solo si hay un artefacto verificable. Declararlo en un documento no cuenta como cumplimiento.
- **Etiqueta final por principio:** `CONFIRMED` · `PARTIALLY CONFIRMED` · `NOT ENOUGH EVIDENCE` · `REFUTED`


## Research Graph

| Relación | Documentos |
|---|---|
| **Depende de** | Charter, CLAUDE.md, ambos work packages de Spike |
| **Amplía** | — |
| **Contradice** | — |
| **Reemplaza** | — |
| **Bloquea** | — |
| **Desbloquea** | CLOSURE_MAP §1 (inventario de procesos incompletos) |

---

## 1. Evidence before Automation

> *"Studio automatiza procedimiento — enrutar, empaquetar, invocar — nunca juicio. Donde Framework, AKE o AthenaLab todavía no tienen evidencia de que un mecanismo sea seguro de automatizar, Studio no fuerza la automatización para parecer completo."* — Charter, Editorial Philosophy

**Dónde se cumple:**

- **La regla Framework First es el mejor ejemplo del corpus.** Cuando el adapter real de Framework falló contra `blueprint.feature` (E-S2-03), no se modificó Framework: se construyó un adapter propio y **el hallazgo quedó registrado sin resolver en nombre de Framework**. La necesidad de cambio se trató como evidencia, no como obstáculo.
- Cuando `EmptyKnowledgeRepository` falló por un comportamiento no documentado de `RecoveryEngine` (E-S1-05), se corrigió del lado del Spike y se registró la sorpresa, en vez de "esconderla" arreglando Framework.
- La instrucción explícita de **no construir** un mecanismo de "razonar una vez, generar N veces" antes de tener evidencia de que hacía falta (E-S2-28) resultó correcta: el experimento demostró que no hacía falta (E-S2-20). Es un caso donde la disciplina evitó trabajo inútil, medible.
- Ningún mock reemplazó a un proveedor real para "hacer pasar" un caso. Cuando faltó credencial, se documentó como limitación (E-S2-05).

**Dónde se rompe:**

- **ADR-0002 se ratificó sin ninguna evidencia**, y su propia validación obligatoria (comparación byte-a-byte contra casos archivados a mano) nunca se ejecutó. Es literalmente una decisión de automatización tomada antes de la evidencia que el principio exige.
- La **Operationalization Phase prioriza cinco capacidades de infraestructura antes de la primera evaluación humana**. No es automatización de juicio, pero sí es construir antes de saber si el producto sirve — el riesgo que el propio stakeholder pidió vigilar en la recalibración de Spike-001.

**Dónde falta evidencia:** el principio nunca fue puesto a prueba en su caso difícil — Studio no tiene código, así que nunca hubo una oportunidad real de automatizar juicio por conveniencia.

**Estado: PARTIALLY CONFIRMED.** Fuerte y verificable en el trabajo experimental; roto en la única decisión de automatización formalmente ratificada.

---

## 2. Discovery before Architecture

> *"Documentation First. Architecture First. Knowledge First. Implementation Second."* — CLAUDE.md · *"Studio no debe ser conducido por decisiones de UI antes de que sus contratos de orquestación se entiendan."* — Charter

**Dónde se cumple:**

- Es el principio mejor cumplido del proyecto. Charter → PRD → Architecture → RFC → ADR → Roadmap → Backlog se escribieron antes de una sola línea de código de Studio, y **Studio sigue sin tener código** después de dos Spikes.
- El discovery se apoyó en **investigación directa de los tres repos**, no en supuestos: cada `Unknown` del PRD está confirmado leyendo el repo correspondiente. Eso reencuadró el discovery completo alrededor de la ausencia de contratos, en vez de asumirla resuelta.
- Cuando la evidencia contradijo el objetivo (Spike-002 mostró que el output no era un guion), la respuesta fue **abrir una fase de Product Discovery**, no ajustar el código.
- El PRD etiqueta cada afirmación Verified/Provisional/Unknown. Es disciplina epistémica poco común y se sostuvo en todo el documento.

**Dónde se rompe:**

- Nada material.

**Dónde falta evidencia:**

- El principio no se ha probado bajo presión de entrega. Nunca hubo una fecha comprometida que tentara a saltarlo.

**Estado: CONFIRMED.**

---

## 3. Architecture before Implementation

> *"La arquitectura debe conducir la implementación. No al revés. No se escribe código para Studio hasta que Charter, PRD, Architecture y los RFC existan y sean internamente consistentes."* — Charter

**Dónde se cumple:**

- Cero código de Studio. La regla se respetó literalmente.
- `ARCHITECTURE.md` §3 hace algo poco frecuente y correcto: **se retracta de su propia versión anterior**. Una revisión intermedia había introducido `EditorialSession` como aggregate ya decidido; la versión actual lo descarta explícitamente y lo devuelve a "entidades candidatas bajo Hipótesis A", porque comprometer un aggregate sin evidencia repetiría el error que Framework v1 ya aprendió a evitar.

**Dónde se rompe:**

- La condición dice "y sean internamente consistentes". `CONTRADICTION_ANALYSIS.md` registra **cinco contradicciones reales abiertas** entre documentos fundacionales. La consistencia interna no se verifica hoy con ningún mecanismo; se asume.

**Dónde falta evidencia:**

- Como en el principio 2, nunca se probó bajo presión.

**Estado: PARTIALLY CONFIRMED.** El "antes" se cumple sin excepción; el "internamente consistentes" no se verifica.

---

## 4. Human in the Loop

> *"La IA nunca publica. La IA propone. El creador decide."* — Charter · *"Ningún camino de Studio puede resolver un Human Gate… sin una decisión humana explícita. **Verified**."* — PRD §7

**Dónde se cumple:**

- **Arquitectónicamente, sin fisuras.** El gate se abre y el pipeline se detiene, verificado con código real en ambos Spikes (E-S1-02, E-S2-01). Nunca se llamó `ApproveAsync` para "destrabar" un experimento, ni siquiera cuando habría sido cómodo.
- Las evaluaciones humanas (7.3, 7.4, Sección 4) se dejaron **explícitamente en blanco** con la razón escrita: son juicios de confianza que el harness no puede auto-asignarse. Rellenarlas habría sido trivial y falso; no se hizo.
- Cuando 2 de 5 derivaciones fueron rechazadas, **no se reintentaron para "forzar" una aprobación** — se registró el resultado del primer intento, honestamente.

**Dónde se rompe:**

- **El humano nunca cerró el loop.** Ningún Approval Gate fue jamás resuelto (E-S2-08). Ninguna evaluación humana fue jamás completada (E-S2-07, E-S2-26). El principio está perfectamente implementado del lado del sistema y **completamente sin ejercitar del lado humano**.
- Consecuencia práctica: el proyecto tiene un mecanismo de Human in the Loop que nunca ha tenido un humano dentro. No se sabe si el gate es usable, si la información presentada alcanza para decidir, ni cuánto tarda una decisión real.

**Dónde falta evidencia:** todo lo referido a si el gate *funciona para una persona*, no solo si *se abre*.

**Estado: PARTIALLY CONFIRMED.** La mitad que depende del sistema: cumplida y verificada. La mitad que depende del humano: nunca ocurrió. **Es el hueco metodológico más grande del proyecto.**

---

## 5. ADR Discipline

> *"Cada decisión arquitectónica debe documentarse. Cada decisión importante debería crear o actualizar un ADR."* — CLAUDE.md

**Dónde se cumple:**

- Los dos ADR existentes tienen la estructura completa: Contexto, Decisión, **Alternativas con motivo de rechazo**, Consecuencias. Las alternativas rechazadas están argumentadas, no listadas por formalidad.
- ADR-0001 se declara a sí mismo revisable y define su propia condición de obsolescencia (queda superseded el día que Framework cierre su decisión librería-vs-servicio). Eso es disciplina real.
- **No se abrió ningún ADR desde entonces**, pese a múltiples oportunidades tentadoras (el concepto de Package, la Operationalization Phase, las tres capas). Cada pausa de producto declaró explícitamente "no se abre ADR". Esa contención es el cumplimiento más difícil y se sostuvo en seis documentos consecutivos.

**Dónde se rompe:**

- Los dos ADR se tomaron **antes de que existiera cualquier Spike ejecutado**, lo que contradice la disciplina heredada de Framework v1 ("Spikes por encima de ADR"). El propio RFC-0002 nombra ese orden como el error a evitar — y los ADR-0001/0002 son anteriores a esa toma de conciencia.
- **Ninguno de los dos fue revisitado** con la evidencia posterior, aunque E-S1-01 confirma parcialmente ADR-0001 y nada confirma ADR-0002.

**Dónde falta evidencia:** si la disciplina resiste cuando haya presión para promover algo — el corpus tiene 18 preguntas abiertas y 29 decisiones pendientes, y ninguna se convirtió en ADR prematuro.

**Estado: PARTIALLY CONFIRMED.**

---

## 6. RFC Discipline

> *"Nada de lo que sigue está adoptado. Es el conjunto de hipótesis que el Spike debe poner a prueba… Razonamiento de escritorio no es criterio suficiente."* — RFC-0002

**Dónde se cumple:**

- **RFC-0002 es el mejor documento metodológico del corpus.** Declara explícitamente que su propio nombre de archivo "es más una etiqueta que un compromiso", que el resultado puede ser "no hace falta ningún aggregate", y que **su propio razonamiento no cuenta como evidencia**. Su sección de Non-Goals enumera ocho cosas que no decide.
- La Falsification Strategy del work package de Spike-001 va más lejos que la práctica habitual: para cada hipótesis define qué observación la debilitaría, qué la descartaría de inmediato, qué solo bajaría la confianza, y qué resultado sería ambiguo. Y establece que si ninguna sobrevive, **eso no es un fracaso sino el disparador correcto para una cuarta hipótesis**.
- Los tres estados de cierre posibles (promover / mantener abierto / descartar y abrir una cuarta) están definidos por adelantado, no elegidos después.

**Dónde se rompe:**

- **La Falsification Strategy nunca se ejecutó.** El work package obliga a *buscar activamente* la evidencia refutatoria, no a observar pasivamente si la hipótesis "funciona". Ninguna de las tres refutaciones definidas se buscó: no se intentó reproducir la condición de carrera que descartaría B, ni se llevó a A al punto donde tendría que cachear contenido ajeno, ni se implementó C. Lo que las Etapas 2 y 3 hicieron fue exactamente lo que el documento advertía contra: construir cada hipótesis y ver si funcionaba.
- **RFC-0001 sigue `Proposed`** mientras dos ADR ya lo promovieron parcialmente (C-14). Deriva de estado, menor.
- Ningún RFC nuevo se abrió para el Editorial Package, y eso es correcto — pero significa que las decisiones de producto más importantes del corpus viven en documentos que no son ni RFC ni ADR.

**Dónde falta evidencia:** el criterio de promoción de RFC-0002 nunca se puso a prueba, porque el Spike nunca llegó a su cierre.

**Estado: PARTIALLY CONFIRMED.** Diseño de disciplina excelente; ejecución incompleta en el punto que más importaba.

---

## 7. Hallazgos transversales

### 7.1 El patrón dominante: excelente al definir, incompleto al cerrar

Los seis principios muestran la misma forma. Los work packages, los criterios de éxito, las estrategias de falsación y los Non-Goals están escritos con un rigor poco común. **Ninguno de los dos Spikes tiene su sección de cierre completa.** Ninguna hipótesis fue formalmente resuelta. Ningún veredicto se emitió.

El proyecto es sistemáticamente más fuerte antes de ejecutar que después.

### 7.2 La consecuencia: se avanzó sobre evidencia que nunca se declaró suficiente

Discovery se cerró y el roadmap del ecosistema se reordenó apoyándose en dos Spikes que, según sus propios criterios, no terminaron (C-02). Ninguno de los dos produjo el veredicto que su work package exige. Esto no invalida los hallazgos — son reales y están bien registrados — pero significa que **el mecanismo formal que el proyecto diseñó para decidir cuándo hay evidencia suficiente nunca se usó**. La decisión de avanzar se tomó por juicio, no por el criterio escrito.

### 7.3 La honestidad epistémica sí se sostuvo

Contrapeso necesario, y no menor:

- El log de Spike-001 registra que A y B produjeron **resultados idénticos** — es decir, que su propio experimento no discriminó. Nadie lo maquilló.
- Se agregó un tercer eje al protocolo de evidencia ("¿esto acerca el objetivo de producto?") y la respuesta honesta fue *"todavía es imposible saberlo"* para ambas hipótesis.
- Durante el experimento del Package se reportó Blog como listo leyendo solo la cola del archivo; el error se detectó, se corrigió y **se registró en el propio documento de resultados** (E-S2-27).
- Los rechazos no se reintentaron para mejorar el número.
- El Discovery Review abre con una advertencia de integridad que declara que la fase cierra sin su métrica central.

Un proyecto que oculta resultados no escribe ninguna de esas cinco cosas.

### 7.4 Lo que ningún principio cubre

No existe ningún principio declarado sobre **consistencia entre documentos**. Cinco contradicciones reales siguen abiertas, tres definiciones centrales divergieron, y el backlog describe un estado que ya no es el real. El corpus tiene disciplina para producir documentos y ninguna para mantenerlos coherentes entre sí. Es la única brecha metodológica que no aparece como incumplimiento de ningún principio, porque el principio no existe.

---

## 8. Resumen

| Principio | Estado | Dónde falla |
|---|---|---|
| Evidence before Automation | **PARTIALLY CONFIRMED** | ADR-0002 ratificado sin evidencia; su validación obligatoria nunca corrió |
| Discovery before Architecture | **CONFIRMED** | — |
| Architecture before Implementation | **PARTIALLY CONFIRMED** | "internamente consistentes" no se verifica: 5 contradicciones reales abiertas |
| Human in the Loop | **PARTIALLY CONFIRMED** | El humano nunca cerró el loop: 0 gates resueltos, 0 evaluaciones completadas |
| ADR Discipline | **PARTIALLY CONFIRMED** | Los 2 ADR preceden a todo Spike y nunca se revisitaron |
| RFC Discipline | **PARTIALLY CONFIRMED** | La Falsification Strategy se diseñó y no se ejecutó |

**Ninguno REFUTED. Ninguno con evidencia insuficiente para juzgarlo.** Los cinco `PARTIALLY CONFIRMED` fallan por la misma causa: **falta de cierre**, no falta de rigor.
