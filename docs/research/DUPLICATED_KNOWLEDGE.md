# Duplicated Knowledge

- **Objetivo:** localizar conceptos repetidos entre documentos, definiciones inconsistentes, y lugares donde un documento debería referenciar a otro en vez de reproducir su contenido.
- **No mueve, no fusiona, no edita nada.** Solo señala.
- **Criterio:** la duplicación no es mala por sí misma — es mala cuando dos copias pueden divergir sin que nadie lo note. Cada entrada indica si ya divergieron.


## Research Graph

| Relación | Documentos |
|---|---|
| **Depende de** | Todo el corpus |
| **Amplía** | — |
| **Contradice** | — |
| **Reemplaza** | — |
| **Bloquea** | — |
| **Desbloquea** | DOCUMENTATION_AUDIT §3 y §5 |

---

## 1. Conceptos con definición duplicada

### 1.1 Editorial Core

| Documento | Sección | Cómo lo define |
|---|---|---|
| `ATHENA_EDITORIAL_PACKAGE.md` | §1 | "un núcleo editorial verificado y compartido (Claims, relevancia, explicaciones, estructura narrativa — lo que Framework ya produce hoy en Thinking)" |
| `..._PRODUCT_DEFINITION.md` | §2.1 | "lo que el contenido afirma y por qué… hechos usados, procedencia, confianza, ángulo, relevancia, tensiones, explicaciones, orden narrativo" + 4 propiedades + evidencia |
| `..._DISCOVERY_REVIEW.md` | §2.1 C2 | Referenciado, no redefinido — **correcto** |

- **¿Divergieron?** No en sustancia. La segunda es un refinamiento de la primera.
- **Riesgo:** medio. Dos definiciones autónomas del concepto central del producto. Si una cambia, nada obliga a actualizar la otra.
- **Recomendación:** que `ATHENA_EDITORIAL_PACKAGE.md` §1 referencie `..._PRODUCT_DEFINITION.md` §2.1 como definición canónica en lugar de sostener la propia.

### 1.2 Athena Editorial Package

| Documento | Sección | Cómo lo define |
|---|---|---|
| `ATHENA_EDITORIAL_PACKAGE.md` | §1 | "(a) un núcleo editorial verificado y compartido, y (b) una o más derivaciones de formato" |
| `..._PRODUCT_DEFINITION.md` | §1 | "un cuerpo de razonamiento editorial verificado, junto con todas las expresiones… y la metadata que cada plataforma exige" + 3 afirmaciones + tabla de "lo que NO es" |

- **¿Divergieron?** **Sí, parcialmente.** La primera definición tiene **dos** componentes (núcleo + derivaciones); la segunda tiene **tres** (Core + Derivations + Publishing Metadata). La Publishing Metadata — la capa que la evidencia demostró más frágil — no existe en la definición original.
- **Riesgo:** alto. Un lector que use la definición vieja se pierde exactamente la capa donde está la fuga de confianza documentada (E-S2-24).
- **Recomendación:** marcar la definición de `ATHENA_EDITORIAL_PACKAGE.md` §1 como superada, o reemplazarla por una referencia.

### 1.3 Métricas de éxito de producto

| Documento | Sección | Qué enumera |
|---|---|---|
| `ATHENA_EDITORIAL_PACKAGE.md` | §5 | 5 métricas: tiempo ahorrado, calidad editorial, facilidad de publicación, consistencia de identidad, reutilización entre plataformas |
| `..._PRODUCT_DEFINITION.md` | §4 | 7 dimensiones: D1 factual correctness … D7 platform readiness |
| `PRD` | §12 | "**Unknown.** No se define una métrica aquí" |

- **¿Divergieron?** **Sí.** Tres documentos, tres respuestas. El mapeo aproximado sería: tiempo ahorrado ≈ D5; calidad editorial ≈ D1+D2; facilidad de publicación ≈ D5+D7; consistencia de identidad ≈ D6; **reutilización entre plataformas no tiene equivalente en D1-D7**; **D3 y D4 no tienen equivalente en las 5 métricas**. Nadie escribió ese mapeo.
- **Riesgo:** alto. Es el vocabulario con el que se juzgará si el producto funciona.
- **Recomendación:** declarar cuál de los dos conjuntos es canónico y mapear el otro. Ver `CONTRADICTION_ANALYSIS.md` C-10.

### 1.4 Elementos obligatorios por formato

| Documento | Sección | Forma |
|---|---|---|
| `ATHENA_EDITORIAL_PACKAGE.md` | §2-3 | Tabla de 6 formatos × elementos obligatorios + notas de convención 2026 |
| `..._PRODUCT_DEFINITION.md` | §3 | Una tabla por formato, con los mismos elementos **más** capa asignada (Core/Derivation/Metadata) y estado observado (✅/⚠️/❌) |

- **¿Divergieron?** No en contenido; sí en propósito. La primera es aspiracional; la segunda está anotada con evidencia real.
- **Riesgo:** medio. Son ~40 filas de detalle de plataforma duplicadas. Las convenciones de plataforma caducan rápido (es la capa que el propio Product Definition define como "perecedera"), y mantener dos copias garantiza que una quede vieja.
- **Recomendación:** una sola tabla canónica. Es la duplicación más voluminosa del corpus.

---

## 2. Conceptos repetidos sin divergencia (pero repetidos muchas veces)

### 2.1 Los cuatro tipos de Human Gate

`Clarification` / `Contribution` / `Escalation` / `Approval` se enumeran en: `PROJECT_CHARTER.md`, `PRD` §4.5, `rfc/0002-...md` (preguntas del Spike), `spikes/0001-.../README.md` §3, `planning/roadmap.md` (Fase 2), `ARCHITECTURE.md` §2.1.

- **Divergencia:** ninguna. Todos los citan igual y todos los atribuyen correctamente a Framework.
- **Riesgo:** bajo — son un tipo de dominio ajeno, estable y congelado.
- **Recomendación:** ninguna. Es repetición aceptable de vocabulario compartido.

### 2.2 Los nueve artefactos de AthenaLab

Enumerados completos (los nueve nombres de archivo) en: `PRD` §4.6, `spikes/0001-.../scenario.md` (paso de archivado), `ADR-0002` (parcial), `RFC-0001` (parcial).

- **Divergencia:** ninguna detectada.
- **Riesgo:** medio — dos enumeraciones completas del mismo contrato de otro repo. Si AthenaLab cambia (el PRD §11 marca ese supuesto como **Provisional**, no confirmado), hay dos lugares que actualizar.
- **Recomendación:** referenciar el repo de AthenaLab en vez de reproducir la lista.

### 2.3 La regla "Framework First"

Enunciada de forma completa e independiente en: `spikes/0001-.../README.md` §9 (5 viñetas + racional), `spikes/0002-.../README.md` §9 y §7.5, `spikes/0001-.../src/VENDORING.md`, `spikes/0002-.../src/VENDORING.md`.

- **Divergencia:** ninguna en sustancia. Spike-002 la aplica de forma levemente más laxa (permitió construir `StudioGeminiGenerationProvider`, un adapter propio que Framework no tiene — coherente con la regla, que prohíbe *modificar* Framework, no construir del lado propio).
- **Riesgo:** bajo, pero **es la regla metodológica más importante del proyecto y vive en cuatro copias**.
- **Recomendación:** promoverla a `planning/spikes/README.md` (que ya es el documento de convención de Spikes) y que los work packages la referencien.

### 2.4 La separación "Producto ≠ Arquitectura ≠ Framework ≠ Studio ≠ AKE"

Una sección de cierre casi idéntica aparece en: `ATHENA_EDITORIAL_PACKAGE.md` ("Separación explícita"), `..._PRODUCT_DEFINITION.md` §8, `..._DISCOVERY_REVIEW.md` §7, `editorial-package-validation-design.md` §6, `product-pause-...md` §5, `case-01b-...md` (encabezado).

- **Divergencia:** ninguna.
- **Riesgo:** bajo en corrección, alto en ruido — **seis repeticiones del mismo párrafo de disciplina**. Su valor es ritual (recordar el límite al escribir), pero infla el corpus y entrena al lector a saltearla.
- **Recomendación:** ninguna urgente. Vale registrar que es la duplicación más frecuente del repo.

### 2.5 El hallazgo de `OutputMedium`

Explicado con nivel de detalle completo (dónde se calcula, dónde se pierde, qué implica) en: `product-pause-...md` §2 y §4, `ATHENA_EDITORIAL_PACKAGE.md` §4, `..._PRODUCT_DEFINITION.md` §8, `..._DISCOVERY_REVIEW.md` C17, `EVIDENCE_INDEX.md` E-S2-16.

- **Divergencia:** ninguna.
- **Riesgo:** bajo. Es un hallazgo, y los hallazgos se citan — eso es correcto. Solo `product-pause` lo *establece*; el resto lo *cita*, que es el patrón deseable.
- **Recomendación:** ninguna. Sirve de ejemplo de duplicación sana frente a §1.1-1.4.

### 2.6 Comportamiento de Quality Review

Descrito en: `EDITORIAL_EXECUTION_CONTRACT.md` §5, `spikes/0001-.../log.md` Etapa 2 obs. 5, `case-01-...md` Hallazgo 2, `editorial-package-validation-results.md`, `..._PRODUCT_DEFINITION.md` §4 (D2).

- **Divergencia:** **sí, por acumulación.** Cada documento describe un límite distinto de Quality Review: rechaza drafts sin referencias a Claims (Spike-001), exige `HonoredBeatClaimIds` cuando Structural está activa (case-01), no mide ritmo ni naturalidad (validation-results), no cubre campos de Publishing Metadata (validation-results). **Ningún documento tiene la lista completa.**
- **Riesgo:** alto. Para saber qué garantiza realmente Quality Review hay que leer cinco documentos y armar la lista uno mismo.
- **Recomendación:** un solo lugar que enumere qué cubre y qué no cubre el sistema de fidelidad. Es, probablemente, la pieza de conocimiento consolidado que más falta en el corpus.

### 2.7 KnownFact / TrustTier / Provenance / TemporalValidity

Descritos en: `EDITORIAL_EXECUTION_CONTRACT.md` §5, `case-01-...md` §7.1 (tabla completa con los 6 facts), `case-01b-...md`, `spikes/0002-.../README.md` §4.

- **Divergencia:** ninguna.
- **Riesgo:** bajo — es vocabulario de dominio de Framework, estable.
- **Recomendación:** ninguna.

---

## 3. Documentos que deberían referenciar en lugar de repetir

| Documento | Qué repite | A quién debería referenciar |
|---|---|---|
| `ATHENA_EDITORIAL_PACKAGE.md` §1 | Definición de Package y de Editorial Core | `..._PRODUCT_DEFINITION.md` §1 y §2.1 |
| `ATHENA_EDITORIAL_PACKAGE.md` §2-3 | Tabla completa de formatos y elementos | `..._PRODUCT_DEFINITION.md` §3 |
| `ATHENA_EDITORIAL_PACKAGE.md` §5 | 5 métricas de éxito | `..._PRODUCT_DEFINITION.md` §4 (o al revés, si se declara canónico el conjunto de 5) |
| `spikes/0001/README.md` §9 y `spikes/0002/README.md` §9 | La regla Framework First completa | `planning/spikes/README.md` |
| `PRD` §4.6 | Los nueve artefactos de AthenaLab | El repo de AthenaLab, o `ADR-0002` |
| `ARCHITECTURE.md` §3 | Las tres hipótesis A/B/C, parafraseadas | `rfc/0002-...md` (ya lo referencia, pero además parafrasea) |
| Los seis documentos con "Separación explícita" | El mismo párrafo de disciplina | Un único documento de disciplina, o `CLAUDE.md` |

---

## 4. Definiciones inconsistentes — resumen

Solo tres casos donde dos documentos dicen cosas materialmente distintas del mismo concepto:

| # | Concepto | Inconsistencia | Gravedad |
|---|---|---|---|
| **1** | **Athena Editorial Package** | 2 capas vs. 3 capas (falta Publishing Metadata en la definición original) | **Alta** — omite la capa donde está la fuga de confianza probada |
| **2** | **Métricas de éxito** | 5 métricas vs. 7 dimensiones vs. "Unknown", sin mapeo | **Alta** — es el criterio con el que se juzgará el producto |
| **3** | **Alcance de Quality Review** | Cinco descripciones parciales, ninguna completa | **Alta** — determina qué se puede confiar del sistema |

Las tres son de gravedad alta y **ninguna es un error**: son el resultado de que la evidencia avanzó más rápido que la consolidación documental.

---

## 5. Observación general

El corpus tiene poca duplicación accidental y bastante duplicación **por capas de tiempo**: cada pausa de producto escribió su propia definición completa en vez de extender la anterior. Eso fue razonable durante el descubrimiento — cada documento debía poder leerse solo — pero ahora hay tres documentos de producto que se solapan (`ATHENA_EDITORIAL_PACKAGE.md`, `..._PRODUCT_DEFINITION.md`, `..._DISCOVERY_REVIEW.md`) y el más viejo es el que un lector encontraría primero por su nombre.

La duplicación más cara no es ninguna de las anteriores: es **§2.6, el alcance real de Quality Review**, porque está repartida en cinco documentos y nadie la ha juntado nunca. Ver `NEXT_DISCOVERY_QUESTIONS.md`.
