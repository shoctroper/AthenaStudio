# Research Backlog

- **Archivo permanente.** Toda investigación pendiente vive aquí. Ninguna queda "en el aire".
- **Regla de expansión:** solo entra lo que puede modificar **arquitectura**, **producto** o **metodología**. Lo demás se archiva explícitamente en §5.
- **Principio de saturación:** cada ítem declara cuál de las cuatro condiciones lo cerrará — evidencia converge · evidencia en conflicto (→ RFC) · evidencia insuficiente (→ Spike) · pierde impacto (→ archivo).

## Research Graph — este documento

| Relación | Documentos |
|---|---|
| **Depende de** | `DISCOVERY_LOG.md`, `CLOSURE_MAP.md`, `NEXT_DISCOVERY_QUESTIONS.md`, `HYPOTHESIS_STATUS.md` |
| **Amplía** | `NEXT_DISCOVERY_QUESTIONS.md` (añade costo, tiempo, dependencias, sistema, criterio de saturación y falsación) |
| **Contradice** | Nada |
| **Reemplaza** | Nada — `NEXT_DISCOVERY_QUESTIONS.md` sigue siendo la formulación de las preguntas; éste es su registro operativo |
| **Bloquea** | Nada |
| **Desbloquea** | La priorización de trabajo de investigación |

---

## 1. Prioridad crítica

Impacto alto × Riesgo alto × Dependencias altas. Bloquean decisiones de producto o arquitectura.

### RB-01 — ¿Cuál es la fase siguiente real del ecosistema? *(Q-19)*

| Campo | Valor |
|---|---|
| **Sistema afectado** | AthenaFramework, AthenaStudio, roadmap del ecosistema |
| **Prioridad** | **Crítica** |
| **Costo** | Bajo — es análisis, no experimento |
| **Tiempo** | 2-3 h |
| **Dependencias** | Ninguna. Ya se tiene toda la evidencia (DL-001) |
| **Riesgo si no se hace** | **Máximo.** Cuatro prioridades de trabajo apuntan a capacidades ya construidas. Ejecutarlas sería duplicar Spike-013/014/015 |
| **Saturación** | Evidencia converge → replanteo del roadmap |

### RB-02 — Evaluación humana del Package y de los Casos 1A/1B *(Q-01, Q-02, Q-07)*

| Campo | Valor |
|---|---|
| **Sistema afectado** | Producto · Discovery |
| **Prioridad** | **Crítica** |
| **Costo** | **Nulo** — no requiere código, corridas ni terceros |
| **Tiempo** | 2-3 h de una sola persona |
| **Dependencias** | Solo Mario |
| **Riesgo si no se hace** | **Máximo.** 4 hipótesis y 6 decisiones bloqueadas. La afirmación central del producto sigue sin un solo dato |
| **Saturación** | Evidencia converge (o se refuta el Package, que también es un cierre válido) |

**Falsación** — *¿el Package le ahorra trabajo real a un creador?*

- **Confirmaría:** que Mario publicaría ≥3 de las 5 derivaciones con correcciones menores, y que el tiempo total es sensiblemente menor al de producir los 5 formatos a mano.
- **Debilitaría:** que solo 1-2 derivaciones sean publicables, o que el ahorro sea marginal frente a los ~20 min de preparación de Knowledge.
- **Refutaría:** que ninguna sea publicable sin reescritura, o que el tiempo total iguale o supere al de escribirlos a mano — criterio ya definido en `spikes/0002/README.md` §10.
- **Experimento:** ninguno. Es lectura y puntuación de artefactos que ya existen.
- **Costo:** 2-3 h. **Riesgo que elimina:** RG-01, el de mayor impacto del registro.

### RB-03 — ¿Qué otros hallazgos de Studio ya están resueltos en los otros repos? *(Q-22)*

| Campo | Valor |
|---|---|
| **Sistema afectado** | AthenaFramework, AthenaKnowledge, AthenaLab |
| **Prioridad** | **Crítica** |
| **Costo** | Bajo |
| **Tiempo** | 3-4 h |
| **Dependencias** | Repos montados (lo están) |
| **Riesgo si no se hace** | Alto. DL-001 demostró que el riesgo es real y ya se materializó una vez. AthenaKnowledge tiene documentos de discovery (`D01`, `D02`) que este corpus nunca consultó |
| **Saturación** | Evidencia converge |

### RB-04 — Trasladar a Framework los hallazgos que le pertenecen *(Q-14)*

| Campo | Valor |
|---|---|
| **Sistema afectado** | AthenaFramework |
| **Prioridad** | **Crítica** (por costo casi nulo, no por impacto) |
| **Costo** | Muy bajo |
| **Tiempo** | 30 min |
| **Dependencias** | Autorización para escribir en AthenaFramework |
| **Riesgo si no se hace** | Medio. **E-S2-03 no figura en ningún documento de Framework**: existe un adapter real roto contra `blueprint.feature` y ellos no lo saben. E-S2-13 aporta evidencia empírica a su G18 |
| **Saturación** | Evidencia converge |

---

## 2. Prioridad importante

Modifican producto o metodología, pero no bloquean la decisión inmediata.

### RB-05 — ¿Cuánto de lo observado es Athena y cuánto es Gemini? *(Q-06)*

| Campo | Valor |
|---|---|
| **Sistema afectado** | AthenaFramework · toda conclusión generativa |
| **Prioridad** | Importante |
| **Costo** | Bajo — el harness ya existe |
| **Tiempo** | 2-4 h |
| **Dependencias** | Credencial de un segundo proveedor (RG-13) |
| **Riesgo si no se hace** | Alto. Contamina la confianza en E-S2-20, 21, 22, 23 |
| **Saturación** | Evidencia converge, o entra en conflicto → Spike |

**Falsación:** *confirmaría* que el Angle y los Claims se mantengan estables con otro modelo; *debilitaría* que varíe el Angle manteniendo los Claims; *refutaría* que varíen ambos — en cuyo caso el determinismo sería propiedad de Gemini, no de Planning/Thinking, y E-S2-20 caería. **Riesgo que elimina:** E-06, F-02.

### RB-06 — ¿El determinismo del Core sobrevive fuera de este caso? *(Q-05)*

| Campo | Valor |
|---|---|
| **Sistema afectado** | Producto (viabilidad del Package) |
| **Prioridad** | Importante |
| **Costo** | Medio |
| **Tiempo** | 4-6 h |
| **Dependencias** | Preparar Knowledge de un segundo tema (~20 min según E-S2-06) |
| **Riesgo si no se hace** | **Alto.** Es el hallazgo de **menor confianza sosteniendo la consecuencia mayor** de todo el corpus |
| **Saturación** | Evidencia converge, o insuficiente → Spike |

**Falsación:** *confirmaría* Angle y Claims idénticos en N corridas de otro tema; *debilitaría* variación menor en el Angle; *refutaría* divergencia de Claims entre corridas — el Package dejaría de ser sostenible sin coordinación explícita. **Bonus:** responde también Q-09 (formatos largos vs. tensión) y Q-04 (blog como canal) sin trabajo adicional.

### RB-07 — Consolidar qué cubre y qué no cubre el sistema de fidelidad *(Q-08)*

| Campo | Valor |
|---|---|
| **Sistema afectado** | AthenaFramework · Editorial Execution Contract |
| **Prioridad** | Importante |
| **Costo** | Bajo — consolidación, no investigación |
| **Tiempo** | 2 h |
| **Dependencias** | Ninguna |
| **Riesgo si no se hace** | Alto. Hoy hay que leer cinco documentos para saber qué garantiza Quality Review. Con DL-001, ahora también hay que leer los Spikes de Framework |
| **Saturación** | Evidencia converge |

### RB-08 — ¿El `ATHENA_V2_ROADMAP.md` de Framework está desactualizado? *(Q-21)*

| Campo | Valor |
|---|---|
| **Sistema afectado** | AthenaFramework |
| **Prioridad** | Importante |
| **Costo** | Muy bajo |
| **Tiempo** | 1 h |
| **Dependencias** | Ninguna |
| **Riesgo si no se hace** | Medio. El v2 roadmap dice que Structural es *"stub puro en los 10 Spikes de v1"*; `CURRENT_STATE.md` dice que las 4 capacidades tienen instanciación real desde Spike-011. Si el roadmap está desactualizado, otros ítems suyos también podrían estarlo |
| **Saturación** | Evidencia converge |

### RB-09 — ¿Por qué tres sesiones no consultaron un repo montado? *(Q-20)*

| Campo | Valor |
|---|---|
| **Sistema afectado** | **Metodología** |
| **Prioridad** | Importante |
| **Costo** | Nulo |
| **Tiempo** | 1 h |
| **Dependencias** | Ninguna |
| **Riesgo si no se hace** | Alto. La causa raíz no fue falta de rigor sino que **el alcance se definió como "el corpus de Studio" y nunca se cuestionó ese límite**. Sin un mecanismo, se repetirá |
| **Saturación** | Evidencia converge → regla metodológica |

---

### RB-21 — ¿Los cuatro vacíos del ecosistema son alcance de Framework v2? *(Q-24)*

| Campo | Valor |
|---|---|
| **Sistema afectado** | AthenaFramework · la existencia misma de AthenaOS |
| **Prioridad** | **Crítica** |
| **Costo** | Nulo — es una decisión, no una investigación |
| **Tiempo** | 1 h |
| **Dependencias** | **Q-29** (qué significa AthenaOS para el stakeholder) |
| **Riesgo si no se hace** | **Máximo.** Se podría crear un quinto repositorio para resolver vacíos que Framework ya reclama en su propia *Future Research* |
| **Saturación** | Evidencia converge, o entra en conflicto → RFC |

**Falsación:** *confirmaría* H-OS3 que los cuatro vacíos aparezcan reclamados en `ATHENA_V2_ROADMAP.md` — **tres ya lo están**; *la debilitaría* evidencia de que un vacío no puede resolverse dentro de un Charter existente sin violarlo; *la refutaría* que un vacío requiera demostrablemente un dueño que ningún Charter permita. **Riesgo que elimina:** construir un sistema redundante.

### RB-22 — ¿Quién mantiene la vigencia de un `KnownFact` ya aceptado? *(Q-25)*

| Campo | Valor |
|---|---|
| **Sistema afectado** | AthenaKnowledge · AthenaFramework (G17) |
| **Prioridad** | **Crítica** |
| **Costo** | Bajo |
| **Tiempo** | 2 h |
| **Dependencias** | Ninguna |
| **Riesgo si no se hace** | Alto. AKP cubre la **entrada** del conocimiento; **nadie cubre su envejecimiento**. Confirmado desde dos repos independientes: E-S2-10 (Studio) y el hallazgo 3 de Spike-016 (Framework, *"`TemporalValidity` no filtra nada todavía"*) |
| **Saturación** | Evidencia en conflicto → RFC en AKP |

### RB-23 — ¿Deben relacionarse `AthenaLab/identity/` y `AthenaFramework/knowledge/voice|profiles/`? *(Q-26, Q-27)*

| Campo | Valor |
|---|---|
| **Sistema afectado** | AthenaLab · AthenaFramework |
| **Prioridad** | **Crítica** |
| **Costo** | Bajo |
| **Tiempo** | 2 h |
| **Dependencias** | Ninguna |
| **Riesgo si no se hace** | Alto. Dos capas de identidad, en dos repos, **sin una sola referencia cruzada**. `identity/` se autodenomina *"la capa durable del segundo cerebro"*; Framework lista *"versionado de voz/estilo editorial"* como `[Posible cambio de arquitectura]`. Ninguno sabe del otro |
| **Saturación** | Evidencia converge, o insuficiente → Spike |

### RB-24 — El patrón sin nombre: ¿principio transversal o dominio propio? *(Q-28)*

| Campo | Valor |
|---|---|
| **Sistema afectado** | AthenaFramework (`docs/architecture/principios-transversales.md`) · potencialmente AthenaOS |
| **Prioridad** | Importante |
| **Costo** | Nulo |
| **Tiempo** | 1 h |
| **Dependencias** | Ninguna |
| **Riesgo si no se hace** | Medio. *"Estado epistémico + procedencia + append-only"* está implementado **cuatro veces de forma independiente** y no tiene nombre ni dueño, a diferencia de *Never Fail Silently* y *Decision Boundary*, que sí están registrados. Es el hallazgo conceptual más sólido del Discovery de AthenaOS |
| **Saturación** | Evidencia converge |

---

## 3. Prioridad interesante

Entran al registro pero no se expanden hasta que suba su impacto.

| ID | Investigación | Sistema | Costo | Tiempo | Riesgo si no se hace |
|---|---|---|---|---|---|
| **RB-10** | ¿Qué es AthenaOS? *(Q-23)* | Desconocido | Nulo | 15 min | Bajo — no bloquea nada, pero la directiva lo trata como sistema existente |
| **RB-11** | ¿TikTok y Reels son un formato o dos? *(Q-15)* | Producto | Bajo | 2 h | Bajo |
| **RB-12** | ¿Elegir formatos viola el Core Principle? *(Q-10)* | Studio · Charter | Nulo | 1 h | Medio — es una pregunta de principio, no de evidencia |
| **RB-13** | ¿Qué significa archivar un Package multi-formato? *(Q-11)* | AthenaLab | Bajo | 2 h | Medio |
| **RB-14** | ¿El invariante de Core invalida la Hipótesis A? *(Q-12)* | Studio · RFC-0002 | Nulo | 1 h | Medio |
| **RB-15** | ¿Puede reutilizarse el Knowledge entre casos? *(Q-18)* | AKE · Framework | Medio | 3 h | Medio — conecta con el cuello de botella real (E-S2-12) |
| **RB-16** | ¿ADR-0002 sobrevive su validación byte-a-byte? *(Q-16)* | AthenaLab · Studio | Medio | 4-8 h | Bajo hoy — pertenece a Fase 3 |

---

## 4. Cierres pendientes (deuda, no investigación)

No producen evidencia nueva: convierten evidencia existente en conclusión registrada. **Mejor ratio del registro.**

| ID | Cierre | Costo | Tiempo | Desbloquea |
|---|---|---|---|---|
| **RB-17** | Cerrar Spike-002 como *ambiguo* | Nulo | 1 h | C-02, veredicto de H-P1 |
| **RB-18** | Cerrar Spike-001 como *el caso de prueba no discrimina* | Nulo | 1-2 h | RFC-0002, D-17, G-01 |
| **RB-19** | Extender el Editorial Execution Contract §3 | Nulo | 1 h | Elimina el punto único de fallo del grafo documental |
| **RB-20** | Actualizar `backlog.md` y `spikes/README.md` | Nulo | 30 min | T-04, T-05 |

---

## 5. Archivadas — bajo impacto, no se expanden

Registradas para que no reaparezcan como preguntas nuevas.

| ID | Investigación | Motivo de archivo |
|---|---|---|
| **RB-A01** | Implementar la Hipótesis C | A y B no discriminaron con el mismo caso de prueba (E-S1-12). No hay razón para creer que C sí. ~8-12 h de valor esperado bajo |
| **RB-A02** | Casos 2 y 3 de Spike-002 | Producirían más evidencia mecánica y cero evidencia de valor — la dimensión que falta no es la que miden. ~8-12 h |
| **RB-A03** | "¿Consistencia de identidad es una o dos dimensiones?" | Curiosidad conceptual. No modifica arquitectura, producto ni metodología |
| **RB-A04** | Ejecutar la Falsification Strategy de Spike-001 | Solo tiene sentido si Spike-001 se retoma. Si se cierra vía RB-18, deja de ser deuda y pasa a ser decisión tomada |

---

## 6. Resumen operativo

| Bloque | Ítems | Tiempo total | Nota |
|---|---|---|---|
| **Cierres pendientes** (RB-17…20) | 4 | **~4 h** | Costo nulo, no dependen de nadie, se pueden hacer hoy |
| **Crítica** (RB-01…04) | 4 | **~9 h** | RB-02 es la ruta crítica y solo Mario puede recorrerla |
| **Importante** (RB-05…09) | 5 | ~11 h | RB-06 ataca la asimetría más peligrosa del corpus |
| **Interesante** (RB-10…16) | 7 | ~14 h | No se expanden hasta que suba su impacto |
| **Archivadas** | 4 | ~20 h evitadas | Liberadas por decisión, no por ejecución |

**Lectura:** ~13 horas entre cierres y prioridad crítica dejarían el proyecto con su incertidumbre principal resuelta. De esas, **2-3 horas son insustituibles** — nadie más que Mario puede emitir el juicio de RB-02.

**El cambio más grande respecto de la sesión anterior:** RB-01 no existía. Apareció porque la directiva obligó a mirar fuera del corpus de Studio, y desplazó a cuatro de las cinco prioridades que se creían siguientes.
