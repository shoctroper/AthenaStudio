# Risk Register

- **Alcance:** riesgos abiertos del proyecto, clasificados por área. Incluye los del PRD §13 (R1-R5) reevaluados con la evidencia posterior, más los que Spike-001/Spike-002 y la fase de Discovery hicieron visibles.
- **Regla del encargo:** **no se deciden mitigaciones.** Las que se listan son opciones posibles, no recomendaciones ni compromisos.
- **Escalas:** Probabilidad y Impacto en Baja / Media / Alta.
- IDs `RG-nn` para no colisionar con los `R1-R5` del PRD, que se citan explícitamente cuando corresponde.


## Research Graph

| Relación | Documentos |
|---|---|
| **Depende de** | EVIDENCE_INDEX, PRD §13 |
| **Amplía** | PRD §13 (reevalúa R1-R5 con evidencia posterior) |
| **Contradice** | — |
| **Reemplaza** | — |
| **Bloquea** | — |
| **Desbloquea** | Priorización por riesgo |

---

## 1. Producto

### RG-01 — La afirmación central del producto nunca fue verificada

- **Probabilidad:** Alta (ya es el estado actual, no un riesgo futuro) · **Impacto:** Alto
- **Documento donde apareció:** `ATHENA_EDITORIAL_PACKAGE_DISCOVERY_REVIEW.md` §0
- **Evidencia:** E-S2-07, E-S2-26 — evaluación humana en blanco para las 5 derivaciones y para los Casos 1A/1B.
- **Descripción:** todo el concepto de Editorial Package se apoya en que le ahorra trabajo al creador y produce algo que reconoce como propio. Cero datos. Si esa premisa es falsa, el roadmap entero apunta al lugar equivocado.
- **Mitigaciones posibles (no decididas):** completar la evaluación humana pendiente; declarar D5 como criterio de gate antes de cualquier RFC del Package; correr un caso adicional midiendo tiempo de corrección con reloj; aceptar el riesgo explícitamente y seguir.

### RG-02 — Optimizar el motor sin saber si el producto sirve

- **Probabilidad:** Media · **Impacto:** Alto
- **Documento:** `spikes/0001-.../log.md`, "Recalibración de objetivo"
- **Evidencia:** E-S1-12 (A y B idénticas, eje producto: *todavía es imposible saberlo*).
- **Descripción:** es el riesgo que el propio stakeholder pidió vigilar — terminar con arquitectura elegante que nunca demostró mejorar el flujo editorial. La Operationalization Phase lo reproduce a mayor escala: cinco prioridades de infraestructura antes de la primera evaluación humana.
- **Mitigaciones posibles:** mantener el tercer eje del log en todo trabajo futuro; poner un checkpoint de producto entre prioridades; ejecutar la evaluación humana antes de iniciar la fase.

### RG-03 — El Package puede no ser entregable en la práctica

- **Probabilidad:** Alta · **Impacto:** Medio
- **Documento:** `editorial-package-validation-results.md`
- **Evidencia:** E-S2-21, E-S2-25 — 2 de 5 derivaciones rechazadas y sin camino de salida (40% perdido).
- **Descripción:** un Package con 3 de 5 formatos no tiene criterio definido de entregable. No se sabe si eso es un Package parcial o un Package fallido.
- **Mitigaciones posibles:** definir el conjunto mínimo entregable (P1/P2 del Product Definition); mecanismo de reintento; permitir entrega parcial declarada.

### RG-04 — Ningún formato fue jamás aprobado por un humano

- **Probabilidad:** Alta (estado actual) · **Impacto:** Medio
- **Documento:** `case-01-dominio-experto.md`, `editorial-package-validation-results.md`
- **Evidencia:** E-S2-08 — ningún `ApproveAsync`/`RejectAsync` en ninguna corrida.
- **Descripción:** el camino de aprobación y publicación es enteramente teórico. Se sabe que el gate se abre; no se sabe qué ocurre al resolverlo.
- **Mitigaciones posibles:** resolver un gate real en cualquier caso existente; incluir el ciclo de aprobación en el alcance de la prioridad 2 (Publish).

---

## 2. Arquitectura

### RG-05 — La persistencia erosiona el aislamiento entre Engines

- **Probabilidad:** Media · **Impacto:** Alto
- **Documento:** `ATHENA_ECOSYSTEM_ROADMAP.md` §2.4
- **Evidencia:** ninguna empírica — es un riesgo anticipado, declarado antes de construir.
- **Descripción:** un Editorial Case persistido es un atractor natural para que los Engines empiecen a leerse el estado entre sí. El invariante "ningún Engine conoce el estado completo de otro" se rompe justamente ahí, y se rompe en silencio porque romperlo es cómodo.
- **Mitigaciones posibles:** revisión explícita del invariante en cada incremento; prohibir lecturas cruzadas por convención verificable; test de arquitectura.

### RG-06 — RFC-0002 lleva pausado sin haber discriminado nada

- **Probabilidad:** Alta (estado actual) · **Impacto:** Medio
- **Documento:** `rfc/0002-editorial-session-aggregate.md`, `spikes/0001-.../log.md`
- **Evidencia:** E-S1-12 (A ≡ B en resultado), E-S1-13 (C sin implementar, cierre pendiente).
- **Descripción:** el experimento diseñado para elegir entre tres formas de coordinación comparó dos y no las distinguió. Si Studio empieza a construirse, la decisión se tomará por default de implementación, no por evidencia — exactamente lo que el RFC existía para evitar.
- **Mitigaciones posibles:** cerrar Spike-001 con veredicto "ambiguo" formal; implementar C; buscar activamente la condición de carrera que refutaría B; aceptar decidir sin evidencia y documentarlo como tal.

### RG-07 — Los dos ADR aceptados nunca fueron validados

- **Probabilidad:** Media · **Impacto:** Medio
- **Documento:** `adr/0001-...md`, `adr/0002-...md`
- **Evidencia:** T4, T5 de `EVIDENCE_TRACEABILITY_MATRIX.md`.
- **Descripción:** ADR-0002 (archivado) se ratificó sin ningún experimento y su propia validación byte-a-byte obligatoria nunca se ejecutó. ADR-0001 tiene confirmada la mitad ("librería funciona") y sin probar la otra ("el adapter acota la migración").
- **Mitigaciones posibles:** marcarlos como pendientes de validación; ejecutar la comparación byte-a-byte antes de Fase 3; revisitarlos con la evidencia de los Spikes.

### RG-08 — Framework decide "servicio" después de que Studio embebió la librería

- **Probabilidad:** Media · **Impacto:** Alto
- **Documento:** `PRD §13` (R1), `ADR-0001`
- **Evidencia:** lectura documental — Framework declara la decisión abierta.
- **Descripción:** riesgo heredado, sin cambios. Agravado levemente porque el `FrameworkAdapter` que debía contenerlo sigue sin existir.
- **Mitigaciones posibles:** las ya declaradas en ADR-0001; construir el adapter antes de acumular puntos de acoplamiento.

---

## 3. Conocimiento

### RG-09 — El costo de mantener Knowledge no baja con el tiempo

- **Probabilidad:** Alta · **Impacto:** Alto
- **Documento:** `case-01b-...-2026.md`, "Tiempo adicional"
- **Evidencia:** E-S2-12 — refrescar ~15-20 min ≈ crear ~20-25 min; nada en el ecosistema reduce ese costo.
- **Descripción:** cada caso cuesta ~20 minutos de trabajo manual de conocimiento, y cada actualización cuesta lo mismo de nuevo. A escala, el conocimiento es el cuello de botella, no la generación.
- **Mitigaciones posibles:** que AKE ataque vigencia y no solo huecos; reutilizar Knowledge entre casos (hoy imposible: no persiste); aceptar el costo para uso de bajo volumen.

### RG-10 — Contenido fiel pero desactualizado, sin ninguna señal

- **Probabilidad:** Alta · **Impacto:** Alto
- **Documento:** `case-01b-...-2026.md`
- **Evidencia:** E-S2-10 — 1A (2023) y 1B (2025-26) puntuaron ambos 1.00.
- **Descripción:** el sistema puede producir con máxima confianza declarada un contenido cuyo Knowledge caducó. Es un riesgo de credibilidad del creador, no un bug técnico: nada avisa.
- **Mitigaciones posibles:** exponer `TemporalValidity` en el output; separar "fidelidad" de "vigencia" como dos veredictos; alertar por antigüedad de KnownFacts.

### RG-11 — `KnownConflictIds` conflaciona dos cosas distintas

- **Probabilidad:** Alta · **Impacto:** Medio
- **Documento:** `case-01b-...-2026.md` Hallazgo 4; `editorial-package-validation-results.md`
- **Evidencia:** E-S2-13, E-S2-22 — es la **causa raíz de los 2 rechazos** del Package.
- **Descripción:** el modelo no distingue "hecho en disputa" de "dos hechos ciertos en tensión". Produce prosa imprecisa y, ahora se sabe, hace fallar formatos completos.
- **Mitigaciones posibles:** distinguir los dos casos en el modelo de dominio de Core (v2); tratarlo en el prompt sin tocar el modelo; documentarlo como limitación conocida.

---

## 4. LLM

### RG-12 — Toda la evidencia generativa está confundida con un solo proveedor

- **Probabilidad:** Alta (estado actual) · **Impacto:** Medio
- **Documento:** `ATHENA_ECOSYSTEM_ROADMAP.md` §2.3
- **Evidencia:** todo Spike-002 corrió sobre Gemini.
- **Descripción:** no se puede separar "el razonamiento de Athena funciona" de "Gemini escribe bien". Incluye el determinismo de Planning/Thinking (E-S2-20), que podría no sostenerse con otro modelo.
- **Mitigaciones posibles:** prioridad 5 del roadmap; re-correr un caso existente con otro proveedor; declarar los hallazgos como específicos de Gemini hasta entonces.

### RG-13 — Dependencia operativa de cuota y billing externos

- **Probabilidad:** Alta · **Impacto:** Medio
- **Documento:** `case-01-dominio-experto.md` Hallazgo 3
- **Evidencia:** E-S2-05 — tres fallos de credencial encadenados antes de lograr una corrida.
- **Descripción:** no es una limitación de Athena, es fricción real de operar con proveedores externos. Cualquier despliegue depende de tener esto resuelto de antemano.
- **Mitigaciones posibles:** proveedor de respaldo; degradación declarada; verificación de cuota antes de correr un caso.

### RG-14 — Los adapters reales de Framework pueden quedar desactualizados sin que nadie lo note

- **Probabilidad:** Media · **Impacto:** Medio
- **Documento:** `case-01-dominio-experto.md` Hallazgo 2
- **Evidencia:** E-S2-03 — el `GeminiGenerationProvider` real nunca se actualizó tras Spike-012 y falla en el 100% de los Claims contra `blueprint.feature`. Nadie lo había corrido en esas condiciones.
- **Descripción:** existe un adapter real, "probado", que está roto para el Blueprint más exigente. Se descubrió por accidente.
- **Mitigaciones posibles:** cobertura de los adapters reales contra todos los Blueprints; que Framework adopte el cambio de `StudioGeminiGenerationProvider`; test de contrato adapter↔QualityReview.

---

## 5. Experiencia de usuario

### RG-15 — Un rechazo deja al operador sin salida

- **Probabilidad:** Alta · **Impacto:** Alto
- **Documento:** `case-01-dominio-experto.md`, `editorial-package-validation-results.md`
- **Evidencia:** E-S2-04, E-S2-25, E-S1-09 — observado tres veces en dos Spikes distintos.
- **Descripción:** `Lifecycle.Retrying` sin método de reanudación. El operador pierde el trabajo sin explicación ni acción posible. Es el hallazgo más repetido del corpus.
- **Mitigaciones posibles:** camino de reintento en Core v2; que Studio re-ejecute desde cero de forma transparente; exponer el estado al operador aunque no haya acción.

### RG-16 — Una llamada de resume puede devolver el control ya bloqueado de nuevo

- **Probabilidad:** Media · **Impacto:** Bajo
- **Documento:** `spikes/0001-.../log.md` Etapa 2 obs. 4
- **Evidencia:** E-S1-08 — el resume corre todo el pipeline restante en la misma llamada síncrona y puede terminar abriendo otro gate.
- **Descripción:** desde el operador, resolver un gate puede resultar en otro gate inmediato sin señal intermedia de progreso.
- **Mitigaciones posibles:** progreso incremental en la UX; documentar la semántica del resume; nada (aceptar).

### RG-17 — Presión de UX para simplificar el Approval Gate

- **Probabilidad:** Baja · **Impacto:** Alto
- **Documento:** `PRD §13` (R4), `PROJECT_CHARTER.md`
- **Evidencia:** ninguna — riesgo declarado, no observado.
- **Descripción:** heredado del PRD sin cambios. Sigue siendo un invariante del Charter, no un trade-off negociable.
- **Mitigaciones posibles:** las ya declaradas en el PRD.

### RG-18 — 20-25 minutos de preparación manual por caso puede ser inaceptable

- **Probabilidad:** Media · **Impacto:** Medio
- **Documento:** `case-01-dominio-experto.md` §7.1
- **Evidencia:** E-S2-06 — medido, pero **nunca evaluado como carga tolerable**.
- **Descripción:** el PRD asume (Verified) que Studio puede operar sin AKE con aporte manual. Se confirmó que *funciona*; nadie preguntó si un usuario lo *aceptaría*.
- **Mitigaciones posibles:** incluir la pregunta en la evaluación humana pendiente; medirlo en los Casos 2 y 3.

---

## 6. Persistencia

### RG-19 — Nada de lo producido sobrevive a su ejecución

- **Probabilidad:** Alta (estado actual) · **Impacto:** Alto
- **Documento:** `ATHENA_ECOSYSTEM_ROADMAP.md` §2.1
- **Evidencia:** E-S2-04, E-S2-25 — es la premisa entera de la Operationalization Phase.
- **Descripción:** una corrida es un evento: ocurre, imprime, se desvanece. La única persistencia hoy es un Markdown escrito a mano por quien corrió el experimento.
- **Mitigaciones posibles:** prioridades 1-3 del roadmap.

### RG-20 — Publish antes del repositorio endurece un mecanismo provisional

- **Probabilidad:** Media · **Impacto:** Medio
- **Documento:** `ATHENA_ECOSYSTEM_ROADMAP.md` §2.3
- **Evidencia:** ninguna — riesgo de orden, declarado por anticipado.
- **Descripción:** la prioridad 2 (Publish) precede a la 3 (`IEditorialCaseRepository`), así que la primera implementación de Publish persistirá a través de algo temporal. Si ese temporal endurece, la prioridad 3 llega tarde.
- **Mitigaciones posibles:** reordenar; marcar el mecanismo provisional como desechable por contrato; aceptar y vigilar.

### RG-21 — La pregunta abierta #6 del PRD sigue sin responder

- **Probabilidad:** Media · **Impacto:** Medio
- **Documento:** `PRD §9`, pregunta 6; `PRD §13` (R5)
- **Evidencia:** parcial — Spike-001 mostró que tanto A (aggregate) como B (tabla plana) sobreviven la interrupción (E-S1-06, E-S1-10), pero no si Studio necesita persistencia propia en absoluto.
- **Descripción:** el PRD exige que el primer Spike de Architecture resuelva esto antes de comprometer stack de persistencia. Spike-001 se pausó sin resolverlo.
- **Mitigaciones posibles:** responderla dentro de la Operationalization Phase; retomar Spike-001; decidir sin evidencia y documentarlo.

---

## 7. Orquestación

### RG-22 — La decisión de coordinación se tomará por default de implementación

- **Probabilidad:** Media · **Impacto:** Alto
- **Documento:** `rfc/0002-...md`, "Criterio de promoción a ADR"
- **Evidencia:** E-S1-12, E-S1-13.
- **Descripción:** con RFC-0002 pausado y sin discriminación entre A y B, quien escriba el primer código de Studio elegirá de hecho una de las tres. El RFC existe precisamente para evitar que eso ocurra por inercia.
- **Mitigaciones posibles:** cerrar el Spike con veredicto ambiguo explícito; congelar el inicio de Studio hasta resolverlo; aceptar que la implementación decida y registrarlo honestamente.

### RG-23 — El contrato propuesto para AKE puede quedar obsoleto por completo

- **Probabilidad:** Alta · **Impacto:** Medio
- **Documento:** `PRD §13` (R2), `RFC-0001`
- **Evidencia:** lectura documental — AKE excluye integración como Non-Goal explícito.
- **Descripción:** heredado sin cambios. Sigue bloqueado externamente.
- **Mitigaciones posibles:** las ya declaradas (aislar tras `AKEAdapter`, no comprometer el modelo interno).

### RG-24 — Nadie coordina las N derivaciones de un Package

- **Probabilidad:** Alta · **Impacto:** Medio
- **Documento:** `editorial-package-validation-design.md` §5
- **Evidencia:** E-S2-28 — las 5 derivaciones se corrieron a mano, una por una, sin ningún coordinador.
- **Descripción:** el Package existe hoy solo como 5 invocaciones sueltas y un documento que las junta. Studio tendría ese rol y no tiene código.
- **Mitigaciones posibles:** ninguna sin decidir arquitectura — queda fuera de alcance por ahora.

---

## 8. Riesgos del propio proceso de investigación

Incluidos porque afectan la fiabilidad de todo lo anterior.

### RG-25 — Los dos Spikes están abiertos y se los trata como cerrados

- **Probabilidad:** Alta (estado actual) · **Impacto:** Alto
- **Documento:** `spikes/0001-.../README.md`, `spikes/0002-.../README.md` — ambas secciones "Cierre del Spike" en `(pendiente)`
- **Evidencia:** E-S1-13, E-S2-29, E-S2-30.
- **Descripción:** Discovery se cerró y el roadmap del ecosistema se reordenó sobre evidencia de dos Spikes que, según sus propios criterios, no terminaron. Ninguno produjo el veredicto, la lista de fricciones ni la recomendación que sus work packages exigen.
- **Mitigaciones posibles:** completar las secciones de cierre con lo que hay, marcando lo faltante; declarar ambos formalmente "pausados sin veredicto"; aceptar y documentar.

### RG-26 — Documentos de producto anteriores contradicen a los posteriores sin estar marcados

- **Probabilidad:** Alta · **Impacto:** Bajo
- **Documento:** `ATHENA_EDITORIAL_PACKAGE.md` vs. `..._PRODUCT_DEFINITION.md`
- **Evidencia:** ver `CONTRADICTION_ANALYSIS.md` C-09, C-10.
- **Descripción:** el documento de concepto sigue diciendo que las tres opciones de blog son etapas no excluyentes; el de definición descarta la opción C con evidencia. Ninguno referencia al otro en ese punto.
- **Mitigaciones posibles:** nota de superseding; fusionar; dejar como está y confiar en las fechas.

---

## 9. Resumen por área

| Área | Riesgos | Alto impacto | Observación |
|---|---|---|---|
| Producto | RG-01…04 | 2 | El de mayor impacto (RG-01) ya es un hecho, no una probabilidad. |
| Arquitectura | RG-05…08 | 2 | Dos riesgos por decisiones tomadas sin evidencia, no por evidencia adversa. |
| Conocimiento | RG-09…11 | 2 | El área con la evidencia más sólida y las consecuencias más caras. |
| LLM | RG-12…14 | 0 | Ninguno de impacto alto, pero RG-12 contamina la confianza en todo lo demás. |
| Experiencia de usuario | RG-15…18 | 2 | RG-15 es el hallazgo más repetido del corpus (3 veces, 2 Spikes). |
| Persistencia | RG-19…21 | 1 | Es la premisa de la fase siguiente. |
| Orquestación | RG-22…24 | 1 | RG-22 es el riesgo de que un RFC bien diseñado termine siendo irrelevante. |
| Proceso | RG-25…26 | 1 | Afecta la fiabilidad de todos los demás. |

**No se decide ninguna mitigación en este documento.**
