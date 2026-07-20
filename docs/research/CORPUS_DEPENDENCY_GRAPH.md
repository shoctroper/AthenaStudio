# Corpus Dependency Graph

- **CP-001, Bloque 1 (delta).** El propósito, alcance, contradicciones, duplicaciones y evidencia por documento ya están en `DOCUMENTATION_AUDIT.md`, `DUPLICATED_KNOWLEDGE.md`, `CONTRADICTION_ANALYSIS.md` y `EVIDENCE_INDEX.md`. **Este documento añade solo lo que faltaba: el grafo de dependencias.**
- **Decisión que habilita:** cuál documento puede modificarse sin romper otros, y cuáles son los puntos únicos de fallo del corpus.
- **No modifica ningún documento.**

## Convención

- `A ──▶ B` — A depende de B (A lo cita, se apoya en él, o carece de sentido sin él).
- **Grado entrante** = cuántos documentos dependen de éste. Alto = cambiarlo tiene efecto amplio.
- **Grado saliente** = de cuántos depende. Alto = es vulnerable a cambios ajenos.


## Research Graph

| Relación | Documentos |
|---|---|
| **Depende de** | Todo el corpus |
| **Amplía** | DOCUMENTATION_AUDIT (añade el grafo) |
| **Contradice** | — |
| **Reemplaza** | — |
| **Bloquea** | — |
| **Desbloquea** | Saber qué documento puede modificarse sin romper otros |

---

## 1. El grafo

```
                        PROJECT_CHARTER.md
                        (raíz — no depende de nada)
                               ▲
              ┌────────────────┼────────────────┐
              │                │                │
          PRD.md         ARCHITECTURE.md   EDITORIAL_EXECUTION_
              ▲                ▲            CONTRACT.md
              │                │                ▲
              │        ┌───────┴───────┐        │
              │        │               │        │
         RFC-0001   RFC-0002      backlog.md    │
              ▲        ▲                        │
      ┌───────┴──┐     │                        │
      │          │     │                        │
  ADR-0001   ADR-0002  │                        │
              ▲        │                        │
              │        │                        │
         roadmap.md    │                        │
                       │                        │
              spikes/README.md                  │
                   ▲       ▲                    │
                   │       │                    │
        Spike-001/README   Spike-002/README ────┘
              ▲     ▲            ▲   ▲   ▲
              │     │            │   │   │
        scenario  log.md    case-01 │  VENDORING
              │                     │
              └── (huérfano) ───────┤
                                    │
                              case-01b
                                    ▲
                                    │
                    product-pause-guion-vs-articulo
                                    ▲
                                    │
                       ATHENA_EDITORIAL_PACKAGE.md
                                    ▲
                    ┌───────────────┼───────────────┐
                    │               │               │
      editorial-package-      ..._PRODUCT_    (validation-results)
      validation-design       DEFINITION.md          ▲
                    ▲               ▲                │
                    └───────────────┴────────────────┘
                                    ▲
                                    │
                    ..._DISCOVERY_REVIEW.md
                                    ▲
                                    │
                    ATHENA_ECOSYSTEM_ROADMAP.md
                                    ▲
                                    │
                            roadmap.md (subordinado)
                                    ▲
                                    │
                    ┌───────────────┴───────────────┐
                    │      docs/research/ (16)       │
                    │  dependen de casi todo lo de   │
                    │  arriba; nada depende de ellos │
                    └────────────────────────────────┘
```

---

## 2. Grado entrante — los documentos de los que más cuelga el corpus

| Documento | Grado entrante | Quién depende de él | Riesgo de modificarlo |
|---|---|---|---|
| **`PROJECT_CHARTER.md`** | **~12** | PRD, Architecture, ambos RFC, ambos work packages de Spike, todos los docs de producto | **Máximo.** Es la raíz. Cambiar el Core Principle o Human in the Loop invalida razonamiento en todo el corpus. |
| **`PRD.md`** | **~8** | Architecture, RFC-0001, RFC-0002, backlog, roadmap, Spike-001 | Alto. Sus `Unknown` numerados (#1-#6) se citan por número desde varios documentos. |
| **`EDITORIAL_EXECUTION_CONTRACT.md`** | **~6** | Ambos work packages de Spike (como **referencia de evaluación**), product-pause, los 3 docs de producto | **Alto y subestimado.** Está desactualizado (C-07) y sigue siendo el criterio contra el cual se evalúan los casos. Es el punto único de fallo más peligroso del corpus. |
| **`rfc/0002-...md`** | **~5** | Spike-001 (README, scenario, log), Architecture §3, backlog S13 | Alto, pero está congelado — el riesgo es el inverso: **no puede ajustarse aunque la evidencia lo exija** (C-04). |
| **`..._PRODUCT_DEFINITION.md`** | **~4** | Discovery Review, ecosystem roadmap, 4 docs de research | Medio-alto. Es el documento de producto canónico de facto. |
| **`spikes/0002-.../editorial-package-validation-results.md`** | **~5** | Product Definition, Discovery Review, ecosystem roadmap, EVIDENCE_INDEX | **Alto.** Es la fuente primaria de 12 de los 44 hallazgos. Un error aquí se propaga a todo lo posterior. |

---

## 3. Grado saliente — los documentos más vulnerables

| Documento | Grado saliente | De qué depende | Vulnerabilidad |
|---|---|---|---|
| **`..._DISCOVERY_REVIEW.md`** | **~9** | Los 4 archivos de evidencia de Spike-002, el Contract, ambos docs de producto, el Charter | **Máxima.** Consolida sin fuente propia: si cualquier hallazgo de Spike-002 cae, este documento pierde una fila. Y ya arrastra C-11 (su C14 es más fuerte que su evidencia). |
| **`ATHENA_ECOSYSTEM_ROADMAP.md`** | **~6** | Discovery Review, resultados de validación, case-01, roadmap de Studio | Alta. Su premisa entera cuelga de E-S2-04/E-S2-25 (confianza alta) y su Fase 2 de E-S2-20 (confianza baja). |
| **`docs/research/*` (16 docs)** | **~26 c/u** | Prácticamente todo el corpus | Alta por construcción — son documentos derivados. Ninguno tiene fuente propia. |
| **`..._PRODUCT_DEFINITION.md`** | **~7** | Validation results, case-01b, product-pause, Package concept, Contract | Media-alta. |

---

## 4. Nodos huérfanos — sin dependencias entrantes

Documentos que nadie cita:

| Documento | Contiene | Por qué importa |
|---|---|---|
| **`spikes/0001-.../log.md`** | E-S1-01…12, incluido **E-S1-12** (A ≡ B, el experimento no discriminó) y los tres protocolos de clasificación de evidencia | **El huérfano más caro del corpus.** Ningún documento posterior cita su hallazgo central. La conclusión de que Spike-001 no discriminó existe únicamente aquí y en `docs/research/`. |
| **`spikes/0001-.../scenario.md`** | 17 pasos anotados + dos ajustes metodológicos honestos | Solo lo cita el README de su propio Spike. Si Spike-001 se retoma, es el documento de entrada real. |
| **`spikes/*/VENDORING.md`** (×2) | Cómo reproducir la copia de Framework | Huérfanos por diseño; son instrucciones operativas. Sin riesgo. |
| **`editorial-package-validation-design.md`** | Qué se decidió medir antes de medirlo | Su resultado no lo referencia de vuelta. |

**Patrón:** los cuatro huérfanos no triviales pertenecen a **Spike-001**. El Spike pausado es, en la práctica, un subgrafo desconectado del resto del corpus.

---

## 5. Aristas rotas o invertidas

Casos donde la dependencia declarada no coincide con la real:

| # | Arista | Problema |
|---|---|---|
| **1** | `backlog.md` ──▶ `roadmap.md` (Fase 1) | El backlog describe S13 como prerequisito de entrada a una fase que ya no es la siguiente. **La dependencia apunta a un estado que dejó de existir.** |
| **2** | `spikes/README.md` ──▶ Spike-001, Spike-002 | El índice dice que Spike-001 está "en diseño, pendiente de revisión" (se ejecutó en 3 etapas) y **no menciona Spike-002 en absoluto.** El nodo índice no conoce a sus hijos. |
| **3** | Work packages de Spike ──▶ `EDITORIAL_EXECUTION_CONTRACT.md` | Dependencia **vigente hacia un documento desactualizado**. Un caso futuro evaluado contra él daría un falso positivo (C-07). |
| **4** | `..._DISCOVERY_REVIEW.md` ──▶ `spikes/0002-.../README.md` | Depende de un Spike cuya sección de cierre está vacía. **Un documento cerrado dependiendo de uno abierto** (C-02). |
| **5** | `ATHENA_EDITORIAL_PACKAGE.md` ↮ `..._PRODUCT_DEFINITION.md` | Sin arista declarada en ninguna dirección, pese a que el segundo supera al primero en dos puntos. El lector no tiene forma de saber cuál leer (C-09). |
| **6** | `rfc/0002-...md` ↮ `ATHENA_ECOSYSTEM_ROADMAP.md` §2.4 | El invariante puede invalidar una hipótesis del RFC. **Arista faltante** — ninguno cita al otro (C-04). |

---

## 6. Qué se puede modificar con seguridad

| Documento | Efecto de modificarlo |
|---|---|
| `backlog.md`, `spikes/README.md` | **Ninguno.** Nadie depende de ellos en su contenido actual, y ambos están desactualizados. Modificarlos solo puede mejorar el grafo. |
| `docs/research/*` | Ninguno hacia afuera — son hojas del grafo. |
| `ATHENA_EDITORIAL_PACKAGE.md` | Bajo — 2 dependientes, ambos posteriores y más completos. |
| `roadmap.md` | Bajo — ya subordinado. |
| `EDITORIAL_EXECUTION_CONTRACT.md` | **Alto.** 6 dependientes, incluidos ambos work packages de Spike. Modificarlo es necesario (C-07) y hay que hacerlo sabiendo que toca la referencia de evaluación de todo experimento futuro. |
| `PRD.md`, `PROJECT_CHARTER.md` | **Máximo.** Protegidos, y con razón. |
| `rfc/0002`, ADRs, Spike Reports | Protegidos por la misión. |

---

## 7. Tres lecturas del grafo

**1. El corpus tiene un punto único de fallo desactualizado.** `EDITORIAL_EXECUTION_CONTRACT.md` tiene grado entrante 6, es la referencia de evaluación de ambos Spikes, y define "publicable" de una forma que la evidencia ya refutó. Es la combinación más peligrosa del grafo: mucha dependencia, contenido inválido, y nadie lo ha marcado.

**2. Spike-001 es un subgrafo desconectado.** Sus cuatro documentos no triviales no tienen dependencias entrantes desde fuera del propio Spike. Su hallazgo más importante —que el experimento no discriminó entre hipótesis— no llegó a ningún documento posterior. Está pausado y, en términos de grafo, **ya está aislado del resto del proyecto**.

**3. La cadena de producto es lineal y sin verificación cruzada.** `case-01b → product-pause → PACKAGE → PRODUCT_DEFINITION → DISCOVERY_REVIEW → ECOSYSTEM_ROADMAP` es una cadena de seis eslabones donde cada uno depende del anterior y ninguno vuelve a verificar los de más atrás. Un error en el segundo eslabón llegaría intacto al sexto. C-11 es exactamente eso: un matiz perdido en `case-01` que llegó al roadmap convertido en premisa.
