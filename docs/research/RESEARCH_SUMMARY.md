# Research Summary — Deep Analysis Work Package 01

Cierre de la fase de consolidación. Responde seis preguntas y nada más. Todo lo demás está en los once documentos de `docs/research/`.


## Research Graph

| Relación | Documentos |
|---|---|
| **Depende de** | Los 11 documentos de research previos |
| **Amplía** | — |
| **Contradice** | — |
| **Reemplaza** | — |
| **Bloquea** | — |
| **Desbloquea** | Lectura ejecutiva; superado en decisiones por DECISION_CLOSURE_PLAN |

---

## 1. ¿Qué sabemos con certeza?

Once afirmaciones respaldadas por código ejecutado o medición real. Los IDs remiten a `EVIDENCE_INDEX.md`.

**Sobre el motor editorial:**

1. El motor de razonamiento produce contenido real end-to-end con un proveedor LLM real, sin Studio y sin AKE — con la salvedad de que hizo falta un adapter de Generation corregido que Framework todavía no incluye. `E-S2-01, E-S2-31`
2. **El núcleo razonado es idéntico entre formatos sin ningún mecanismo de estado compartido.** Cinco corridas independientes produjeron el mismo Angle y los mismos 7 Claims. `E-S2-20`
3. Por lo tanto, *"one reasoning, multiple expressions"* es una propiedad del **resultado**, no de la ejecución. Se razonó cinco veces y el principio se cumplió igual. `E-S2-28`

**Sobre los límites del sistema:**

4. **La fidelidad al Core no basta para que algo sea publicable.** El Short obtuvo 1.00 y es inutilizable. Contraejemplo limpio. `E-S2-23`
5. **La compresión no predice el fallo; la tensión narrativa sí.** El formato más comprimido aprobó; el menos comprimido falló. Ambos rechazos trazan a los mismos 2 Claims, los únicos con `KnownConflictIds`. `E-S2-22`
6. **Publishing Metadata no tiene ningún control de veracidad.** El CTA del podcast prometió un repositorio inexistente y nada lo detectó. `E-S2-24`
7. **La fidelidad mide contra el Knowledge entregado, nunca contra si sigue vigente.** Hechos de 2023 y de 2026 puntuaron ambos 1.00 con utilidad real muy distinta. `E-S2-10`
8. `OutputMedium` se calcula en Planning y se descarta antes de Generation. Aunque el operador lo pidiera, no cambiaría nada. `E-S2-16`
9. **Un rechazo en etapa de contenido deja el caso sin salida.** Observado tres veces en dos Spikes. En la corrida del Package, 2 de 5 derivaciones quedaron inaccesibles — 40% perdido. `E-S1-09, E-S2-04, E-S2-25`

**Sobre el costo del conocimiento:**

10. Preparar Knowledge cuesta ~20-25 min por caso; **refrescarlo cuesta lo mismo** (~15-20 min). Nada en el ecosistema reduce ese costo con el tiempo. `E-S2-06, E-S2-12`
11. Los dos Spikes respetaron Framework First sin excepción: ningún archivo de Framework fue modificado, y cada necesidad de cambio se registró como evidencia en vez de resolverse. `E-S2-03, E-S1-05`

---

## 2. ¿Qué creemos pero aún no demostramos?

- **Que el Package le ahorra trabajo a un creador.** Es la afirmación central del producto y tiene **cero datos**.
- **Que el determinismo del Core sobrevive fuera de este caso.** Toda la evidencia es 1 tema, 7 hechos, 1 Blueprint, 1 proveedor.
- **Que lo observado es Athena y no Gemini.** Todo Spike-002 corrió sobre un solo proveedor. Cada hallazgo generativo está confundido con esa variable.
- **Que el blog funciona como canal.** Su rol está decidido; la única evidencia sobre su desempeño apunta en contra — fue el único formato largo rechazado.
- **Que AKE debe enfocarse en vigencia y no en huecos.** La medición que lo sugiere es sólida; la inferencia es razonamiento sobre una sola medición.
- **Que persistir el Editorial Case resuelve el 40% perdido.** El problema está probado tres veces; la solución, ninguna.
- **Que aportar Knowledge a mano es tolerable para un usuario.** Se confirmó que *funciona*; nadie preguntó si alguien lo *aceptaría*.

---

## 3. ¿Qué está completamente abierto?

- **Las tres hipótesis de coordinación (A/B/C).** A y B produjeron un resultado **byte-idéntico** — el experimento no las discriminó. C nunca se implementó. RFC-0002 sigue Proposed.
- **H-P1.** Su propio criterio exige ≥2 de 3 casos en Nivel 1. Se corrió 1, sin evaluación humana. Ambos Spikes tienen la sección "Cierre" en `(pendiente)`.
- **Cuatro de las siete dimensiones de "publicable"** (D3, D5, D6, D7) no tienen mecanismo de evaluación.
- **Qué significa archivar un Package multi-formato** en un esquema de nueve artefactos diseñado para un output por caso. Ningún documento lo aborda.
- **Si elegir qué formatos incluye un Package viola el Core Principle del Charter.** Primera tensión concreta de ese principio; no está registrada en ningún documento previo.
- **Si el invariante "Editorial Case pertenece a Athena Core" invalida la Hipótesis A** de un RFC que está congelado y no puede ajustarse.

---

## 4. ¿Qué decisiones pueden tomarse hoy?

Cuatro, y las cuatro son baratas porque no esperan evidencia — esperan que alguien decida.

1. **Extender la Sección 3 del Editorial Execution Contract.** La propuesta está escrita desde la pausa guion/artículo y nunca se ejecutó. Mientras tanto, el Contract sigue siendo la referencia de evaluación de los Spikes y **daría un falso positivo** en cualquier caso futuro. `D-07`
2. **Trasladar a Framework el hallazgo del adapter roto.** Existe un adapter real, presuntamente probado, que falla en el 100% de los Claims contra el Blueprint más exigente. El arreglo vive solo en el código de Spike-002. `D-15`
3. **Arreglar la semántica de `KnownConflictIds`** en el alcance de Core v2. Es la decisión con mejor respaldo empírico de todo el mapa: causa raíz probada de los 2 rechazos del Package. `D-13`
4. **Actualizar `backlog.md` y `planning/spikes/README.md`.** Ambos describen un estado que ya no existe. El índice de Spikes ni siquiera menciona Spike-002. Costo casi nulo. `DOCUMENTATION_AUDIT §8`

---

## 5. ¿Qué decisiones todavía sería irresponsable tomar?

1. **Abrir una RFC del Editorial Package.** Su afirmación central no tiene un solo punto de dato. El propio roadmap del ecosistema ya lo declara precondición dura.
2. **Promover RFC-0002 a ADR, o elegir A/B/C.** El experimento no discriminó y C nunca se implementó. Si Studio empieza a construirse antes de cerrar esto, la decisión se tomará por default de implementación — exactamente lo que el RFC existe para evitar. `RG-22`
3. **Comprometer el data model de persistencia.** La pregunta abierta #6 del PRD sigue sin responder, y ahora está en tensión con un invariante que llegó después.
4. **Declarar validada H-P1.** Su propio criterio es imposible de cumplir hoy: existe 1 caso de 3, y ni ese alcanzó Nivel 1, porque Nivel 1 requiere el juicio del operador.
5. **Generalizar cualquier hallazgo generativo.** Con un solo proveedor, no se puede separar el sistema del modelo.
6. **Automatizar el archivado.** ADR-0002 se ratificó sin evidencia y su propia validación byte-a-byte obligatoria nunca se ejecutó.

---

## 6. Las cinco preguntas más importantes del proyecto

**1. ¿El Package le ahorra trabajo real a un creador?**
Sostiene el concepto de producto, el cierre de Discovery y el roadmap. Cero datos. Un solo acto — completar la evaluación pendiente — desbloquea cinco decisiones y la Fase 2 entera. `Q-01`

**2. ¿Qué pasa cuando un humano resuelve un Approval Gate?**
El mecanismo de Human in the Loop nunca tuvo un humano dentro. Ningún gate fue jamás resuelto. Es la acción más barata del corpus y desbloquea la prioridad 2 de la Operationalization Phase. `Q-02`

**3. ¿Se cierran formalmente los dos Spikes, y con qué veredicto?**
Discovery se cerró y el ecosistema se reordenó sobre evidencia de dos Spikes que, por sus propios criterios, no terminaron. El mecanismo que el proyecto diseñó para decidir cuándo hay evidencia suficiente **nunca se usó**. `Q-03`

**4. ¿Cuánto de lo observado es Athena y cuánto es Gemini?**
Un solo proveedor contamina la confianza en todo lo demás, incluido el determinismo del Core. Se responde re-corriendo un caso que ya existe. `Q-06`

**5. ¿Qué cubre y qué no cubre el sistema de fidelidad?**
Se sabe que Quality Review no cubre ritmo, ni Publishing Metadata, ni vigencia — pero **ningún documento lo tiene junto**. Hay que leer cinco para armar la lista. Es imposible saber qué se puede confiar del sistema. No requiere investigación, solo consolidación. `Q-08`

---

## Conclusión

El proyecto tiene evidencia mecánica sólida y **cero evidencia de valor**. Sabe con precisión qué hace su motor, dónde falla y por qué; no sabe si a alguien le sirve.

El patrón metodológico dominante lo explica: el proyecto es sistemáticamente **más fuerte al definir que al cerrar**. Los work packages, los criterios de falsación y los Non-Goals están escritos con rigor poco común, y ninguno de los dos Spikes tiene su sección de cierre completa. Las cinco auditorías de principios que resultan `PARTIALLY CONFIRMED` fallan todas por la misma causa: falta de cierre, no falta de rigor.

Contrapeso, y no menor: la honestidad epistémica se sostuvo en todo el corpus. Se registró que el propio experimento no discriminó entre hipótesis. Se respondió *"todavía es imposible saberlo"* cuando correspondía. Se corrigió públicamente un resultado mal leído. No se reintentaron los rechazos para mejorar el número. No se rellenó ninguna evaluación humana que el sistema no podía asignarse. Un proyecto que oculta resultados no hace ninguna de esas cinco cosas.

**Lo que falta no es más investigación. Es cerrar la que ya se hizo.**
