# Documentation Audit

- **Alcance:** los 26 documentos Markdown de AthenaStudio previos a esta fase de investigación (2848 líneas), más los 12 creados en `docs/research/`.
- **Regla del encargo:** **no se mueve ni se edita ningún archivo. Solo se recomienda.**


## Research Graph

| Relación | Documentos |
|---|---|
| **Depende de** | Todo el corpus, DUPLICATED_KNOWLEDGE |
| **Amplía** | — |
| **Contradice** | — |
| **Reemplaza** | — |
| **Bloquea** | — |
| **Desbloquea** | Las 7 recomendaciones documentales de §8 |

---

## 1. Inventario por tamaño

| Documento | Líneas | Observación |
|---|---|---|
| `docs/product/ATHENA_EDITORIAL_PACKAGE_PRODUCT_DEFINITION.md` | 395 | El más grande del repo. Ver §5. |
| `planning/spikes/0002-.../README.md` | 233 | Work package extenso, justificado. |
| `docs/product/ATHENA_EDITORIAL_PACKAGE_DISCOVERY_REVIEW.md` | 216 | — |
| `docs/prd/PRD.md` | 178 | — |
| `PROJECT_CHARTER.md` | 175 | — |
| `docs/product/EDITORIAL_EXECUTION_CONTRACT.md` | 149 | **Desactualizado.** Ver §2. |
| `planning/spikes/0001-.../scenario.md` | 146 | Sin referencias entrantes. Ver §4. |
| `planning/ATHENA_ECOSYSTEM_ROADMAP.md` | 141 | Nuevo. |
| `planning/spikes/0001-.../log.md` | 137 | Contiene evidencia poco citada. Ver §4. |
| `planning/spikes/0001-.../README.md` | 134 | Cierre pendiente. |
| `docs/architecture/ARCHITECTURE.md` | 110 | — |
| `planning/spikes/0002-.../case-01-dominio-experto.md` | 95 | Secciones 7.3/7.4 en blanco. |
| `planning/spikes/0002-.../editorial-package-validation-results.md` | 87 | Sección 4 en blanco. |
| `docs/product/ATHENA_EDITORIAL_PACKAGE.md` | 84 | **Superado en parte.** Ver §2. |
| `planning/spikes/0002-.../editorial-package-validation-design.md` | 80 | Diseño ya ejecutado. |
| `planning/rfc/0002-editorial-session-aggregate.md` | 71 | Proposed, congelado. |
| `planning/spikes/0002-.../case-01b-...-2026.md` | 68 | — |
| `planning/roadmap.md` | 61 | Subordinado. |
| `planning/spikes/0002-.../product-pause-guion-vs-articulo.md` | 60 | Contiene una propuesta sin ejecutar. |
| `planning/rfc/0001-integration-protocol.md` | 58 | Estado desactualizado. Ver §2. |
| `planning/backlog.md` | 37 | **El más desactualizado del repo.** Ver §2. |
| `planning/adr/0001`, `0002` | 28 c/u | Correctos, sin validar. |
| `planning/spikes/README.md` | 27 | Ver §6. |
| Los dos `VENDORING.md` | 26, 24 | Correctos y necesarios. |

**Ningún documento es "demasiado grande" en sentido absoluto.** El repo entero cabe en una lectura. El problema no es volumen — es deriva.

---

## 2. Documentos obsoletos o desactualizados

### 2.1 `planning/backlog.md` — el más desactualizado

- **Qué dice:** S13 ("Ejecutar el Spike de dominio de RFC-0002") figura como pendiente y como "prerequisito de entrada a Fase 1", que "bloquea el inicio de `FrameworkAdapter`".
- **Qué es cierto hoy:** el Spike se ejecutó parcialmente (Etapas 1-3, dos hipótesis de tres), está pausado, y Fase 1 ya no es la siguiente fase — la Operationalization Phase la precede.
- **Además:** S5 (persistencia) ahora está en tensión con el invariante "Editorial Case pertenece a Athena Core", y el backlog no lo registra.
- **Recomendación:** actualizar S13 con el estado real y añadir una nota de subordinación al roadmap del ecosistema, igual que se hizo con `roadmap.md`. Es el cambio de menor esfuerzo y mayor efecto del repo.

### 2.2 `docs/product/EDITORIAL_EXECUTION_CONTRACT.md` — desactualizado en su sección más usada

- **Qué dice:** §3 define "Output publicable" en términos procedimentales (aprobado, sin gates pendientes, "formato final listo para el medio elegido").
- **Qué es cierto hoy:** la evidencia refutó que eso baste — el Short cumpliría estos criterios y es impublicable (E-S2-23). La pausa guion/artículo **propuso extender esta sección y la extensión nunca se ejecutó** (E-S2-19).
- **Gravedad alta:** este documento **sigue siendo la referencia de evaluación citada por los work packages de los Spikes**. Evaluar un caso futuro contra él daría un falso positivo.
- **Recomendación:** ejecutar la extensión ya propuesta, o marcar §3 como superada por `..._PRODUCT_DEFINITION.md` §4.

### 2.3 `docs/product/ATHENA_EDITORIAL_PACKAGE.md` — parcialmente superado, sin marcar

- **Qué dice:** define el Package con **dos** capas (núcleo + derivaciones) y presenta las tres opciones del blog como "etapas no excluyentes", con la prioridad deliberadamente sin decidir.
- **Qué es cierto hoy:** el Package tiene **tres** capas — falta Publishing Metadata, justamente la que la evidencia demostró más frágil. Y la opción C del blog fue **descartada por evidencia** en `..._PRODUCT_DEFINITION.md` §6.2.
- **Gravedad alta por un motivo no obvio:** es el documento que un lector encuentra primero, por nombre. Quien busque "qué es el Editorial Package" abrirá éste y obtendrá la definición incompleta y la posición que la evidencia refutó.
- **Recomendación:** nota de superseding al encabezado apuntando a `..._PRODUCT_DEFINITION.md`, o fusión (ver §5).

### 2.4 `planning/rfc/0001-integration-protocol.md` — estado desactualizado

- **Qué dice:** Estado `Proposed`.
- **Qué es cierto hoy:** dos de sus tres partes fueron promovidas a ADR aceptados (ADR-0001, ADR-0002); solo la de AKE sigue bloqueada.
- **Gravedad baja** — no confunde contenido, solo proceso.
- **Recomendación:** marcar la promoción parcial en el propio estado del RFC.

### 2.5 `docs/prd/PRD.md` §12 — hueco que ya no es hueco

- **Qué dice:** "Métricas de éxito: **Unknown**. No se define una métrica aquí."
- **Qué es cierto hoy:** existen dos conjuntos de métricas de producto (5 métricas y 7 dimensiones) en documentos posteriores, que el PRD no referencia.
- **Recomendación:** referenciarlos, sin absorberlos.

---

## 3. Documentos duplicados

Detalle completo en `DUPLICATED_KNOWLEDGE.md`. Resumen desde el punto de vista de archivos:

| Solapamiento | Documentos | Gravedad |
|---|---|---|
| Definición del Package y del Editorial Core | `ATHENA_EDITORIAL_PACKAGE.md` §1 ↔ `..._PRODUCT_DEFINITION.md` §1-2 | **Alta** — ya divergieron (2 capas vs. 3) |
| Tabla de formatos y elementos obligatorios | `ATHENA_EDITORIAL_PACKAGE.md` §2-3 ↔ `..._PRODUCT_DEFINITION.md` §3 | **Alta** — ~40 filas duplicadas de convenciones perecederas |
| Métricas de éxito | `ATHENA_EDITORIAL_PACKAGE.md` §5 ↔ `..._PRODUCT_DEFINITION.md` §4 ↔ `PRD` §12 | **Alta** — tres respuestas distintas |
| Regla Framework First | Ambos `README.md` de Spike + ambos `VENDORING.md` | Media — 4 copias de la regla metodológica más importante |
| Sección "Separación explícita" | 6 documentos de producto | Baja — ruido, no riesgo |

---

## 4. Documentos sin referencias entrantes

Documentos que nadie cita y que contienen evidencia que se está perdiendo:

### 4.1 `planning/spikes/0001-.../log.md`

Contiene el hallazgo más importante y menos citado de todo el corpus: **A y B produjeron un resultado byte-idéntico** (E-S1-12) — es decir, el experimento diseñado para elegir entre hipótesis no las discriminó. Ningún documento posterior lo menciona. También contiene los tres protocolos de clasificación de evidencia (dos ejes, luego tres), que ningún otro documento hereda.

**Recomendación:** citarlo desde el cierre de Spike-001 cuando se escriba. Su evidencia no está en ningún resumen.

### 4.2 `planning/spikes/0001-.../scenario.md`

146 líneas, 17 pasos anotados, y solo el `README.md` del mismo Spike lo referencia. Contiene dos ajustes metodológicos honestos (el reordenamiento por ADR-0004/0007 y la interrupción deliberada añadida para no favorecer a B/C) que no aparecen en ningún otro lado.

**Recomendación:** ninguna urgente — es un anexo de un Spike pausado. Pero si Spike-001 se retoma, es el documento de entrada, no el `README.md`.

### 4.3 `planning/spikes/0002-.../editorial-package-validation-design.md`

Es un diseño ya ejecutado. Su valor residual es la pregunta metodológica que planteaba (¿las derivaciones comparten `ReasoningOutput`?), que el experimento respondió.

**Recomendación:** añadir al encabezado un puntero al documento de resultados. Hoy hay que saber que existe.

---

## 5. Documentos que deberían dividirse o fusionarse

### 5.1 Los tres documentos de producto deberían consolidarse

`ATHENA_EDITORIAL_PACKAGE.md` (84) + `..._PRODUCT_DEFINITION.md` (395) + `..._DISCOVERY_REVIEW.md` (216) = **695 líneas con solapamiento sustancial**.

- El primero está parcialmente superado por el segundo (§2.3).
- El tercero consolida y reparte responsabilidades, pero repite las definiciones del segundo.
- **Recomendación:** fusionar el primero dentro del segundo (o marcarlo como histórico), y dejar el tercero como el documento de cierre que referencia sin repetir. **No dividir ninguno** — `..._PRODUCT_DEFINITION.md` es grande pero internamente coherente, y partirlo crearía exactamente el problema de deriva que ya tiene el repo.

### 5.2 Nada más debería dividirse

Ningún otro documento supera el umbral donde partirlo ayude. Los work packages de Spike son largos por diseño (contienen criterios de éxito, falsación y prohibiciones) y eso es correcto.

---

## 6. Documentos que ya no tienen utilidad

**Ninguno.** Todos los documentos del repo siguen teniendo función: fuente de evidencia, mandato, o registro histórico de cómo se llegó a una posición.

Dos matices:

- **`planning/spikes/README.md`** no ha cumplido su función de consolidación: su sección "Estado actual" dice que Spike-001 está "en diseño, pendiente de revisión del stakeholder antes de ejecutarse", cuando se ejecutó en tres etapas y luego se pausó. Y **no menciona Spike-002 en absoluto.** Es el índice de Spikes y está desactualizado respecto a los dos Spikes que existen.
  **Recomendación:** actualizar "Estado actual" con ambos Spikes y su estado real. Además, es el lugar natural para consolidar la regla Framework First (§3).

- **`editorial-package-validation-design.md`** ya se ejecutó, pero conserva valor como registro de qué se decidió medir antes de medirlo — que es exactamente la disciplina que el proyecto quiere preservar. **No archivar.**

---

## 7. Documentos con secciones en blanco que bloquean decisiones

No es un problema de documentación sino de trabajo pendiente, pero se registra aquí porque son huecos dentro de archivos existentes:

| Documento | Sección en blanco | Qué bloquea |
|---|---|---|
| `case-01-dominio-experto.md` | 7.3 y 7.4 (evaluación humana, baseline) | H-P1, Q-01 |
| `editorial-package-validation-results.md` | Sección 4 (5 derivaciones) | El concepto entero de Package |
| `spikes/0001-.../README.md` | "Cierre del Spike" | RFC-0002, D-17 |
| `spikes/0002-.../README.md` | "Cierre del Spike" | La validez formal de todo Discovery |

**Las cuatro son la misma deuda:** el proyecto produce evidencia y no la cierra. Ver `METHODOLOGY_AUDIT.md` §7.1.

---

## 8. Recomendaciones ordenadas por costo/beneficio

| # | Recomendación | Costo | Efecto |
|---|---|---|---|
| 1 | Actualizar "Estado actual" de `planning/spikes/README.md` con ambos Spikes | Muy bajo | El índice de Spikes deja de mentir |
| 2 | Nota de superseding en `ATHENA_EDITORIAL_PACKAGE.md` | Muy bajo | Evita que el lector encuentre primero la definición incompleta |
| 3 | Actualizar S13 y añadir subordinación en `backlog.md` | Bajo | Elimina el documento más desactualizado |
| 4 | Ejecutar la extensión ya propuesta de `EDITORIAL_EXECUTION_CONTRACT.md` §3 | Bajo | Elimina un falso positivo en toda evaluación futura |
| 5 | Consolidar en un solo lugar qué cubre y qué no cubre Quality Review | Medio | Cierra la brecha de conocimiento más citada (Q-08) |
| 6 | Fusionar `ATHENA_EDITORIAL_PACKAGE.md` en `..._PRODUCT_DEFINITION.md` | Medio | Elimina la duplicación de mayor gravedad |
| 7 | Completar las cuatro secciones en blanco de §7 | Alto (requiere al operador) | Desbloquea P0 completo |

**Ninguna se ejecuta en este documento.**
