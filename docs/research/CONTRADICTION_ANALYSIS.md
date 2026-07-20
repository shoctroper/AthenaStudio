# Contradiction Analysis

- **Objetivo:** localizar contradicciones entre documentos del corpus. **No se resuelve ninguna.**
- **Clasificación por contradicción:** *Real* o *Aparente* · *Resuelta* o *Abierta*.
  - **Real** — los dos documentos afirman cosas incompatibles.
  - **Aparente** — parecen incompatibles pero describen planos distintos (estado actual vs. objetivo, alcance distinto, momentos distintos).
  - **Resuelta** — existe un documento posterior que la cierra explícitamente.
  - **Abierta** — nadie la ha cerrado.


## Research Graph

| Relación | Documentos |
|---|---|
| **Depende de** | Todo el corpus |
| **Amplía** | — |
| **Contradice** | — |
| **Reemplaza** | — |
| **Bloquea** | El cierre de Discovery mientras C-02 siga abierta |
| **Desbloquea** | EPISTEMIC_REVIEW (que añade las no textuales) |

---

## C-01 — Charter ("AthenaLab archiva automáticamente") vs. disciplina manual de AthenaLab

- **Documentos:** `PROJECT_CHARTER.md`, Vision ↔ `AthenaLab/README.md` (archivado 100% manual)
- **Naturaleza:** **Real**
- **Estado:** **Resuelta** — `ADR-0002` la cierra explícitamente y la nombra como "contradicción real, no aparente": Studio automatiza el *procedimiento*, nunca la *disciplina*.
- **Nota:** es el único caso del corpus donde una contradicción fue detectada, nombrada como tal y resuelta con un ADR. Sirve de referencia de cómo se manejan las demás.

---

## C-02 — Discovery cerrado vs. Spike-002 sin cerrar

- **Documentos:** `ATHENA_EDITORIAL_PACKAGE_DISCOVERY_REVIEW.md` §6 ("Product Discovery: cerrada") ↔ `spikes/0002-.../README.md` §10 y sección "Cierre del Spike" (`(pendiente)`)
- **Naturaleza:** **Real**
- **Estado:** **Abierta**
- **Detalle:** el work package de Spike-002 define qué debe existir al finalizar: los archivos de evidencia por caso completos, un veredicto explícito sobre H-P1, la lista de fricciones separada por origen, y una recomendación honesta. **Ninguno de los cuatro existe.** Solo se corrió 1 de 3 casos (E-S2-29), sin evaluación humana (E-S2-07), y la sección de cierre sigue vacía (E-S2-30).
- **Atenuante, no resolución:** el Discovery Review declara abiertamente en su §0 que cierra porque el *concepto* quedó definido, **no** porque el producto esté validado. Es honesto sobre el hueco, pero no reconcilia el hecho de que el Spike del que extrae su evidencia sigue formalmente abierto.

---

## C-03 — Spike-001 congelado vs. Spike-001 pausado

- **Documentos:** `spikes/0001-.../README.md` §6 (lista `roadmap.md` y `backlog.md` como congelados "durante la ejecución del Spike") ↔ `planning/roadmap.md` (editado con el bloque de subordinación) y `ATHENA_ECOSYSTEM_ROADMAP.md`
- **Naturaleza:** **Aparente**
- **Estado:** **Resuelta** por interpretación, no por documento
- **Detalle:** el congelamiento aplica "durante la ejecución"; Spike-001 está pausado, no ejecutándose. Se registra igual porque la distinción no está escrita en ningún lado — depende de leer "ejecución" en sentido estricto. Un lector futuro podría razonablemente considerar que se violó una regla del work package.

---

## C-04 — "Editorial Case pertenece a Athena Core" vs. `EditorialSession` de Studio

- **Documentos:** `ATHENA_ECOSYSTEM_ROADMAP.md` §2.4 (invariante 3) ↔ `rfc/0002-...md` Hipótesis A ↔ `ARCHITECTURE.md` §3 (tabla de entidades candidatas)
- **Naturaleza:** **Real**
- **Estado:** **Abierta**
- **Detalle:** si el Editorial Case pertenece a Core, no está claro qué queda de la Hipótesis A, que propone un aggregate propio de Studio abarcando el ciclo completo. Puede que sean compatibles (el `EditorialSession` referenciaría al caso de Core por Id, sin duplicarlo — como el PRD §6 ya exige), pero **nadie lo ha declarado**, y RFC-0002 está congelado, así que no puede ajustarse.
- **Por qué importa:** el invariante llegó después del RFC y podría haber invalidado una de sus tres hipótesis sin que nadie lo notara.

---

## C-05 — Framework v1 congelado vs. Operationalization Phase en Core

- **Documentos:** `PRD §11` ("Framework permanece congelado en v1 — **Verified**") ↔ `ATHENA_ECOSYSTEM_ROADMAP.md` §2.2 (Persistent Editorial Case, Publish, `IEditorialCaseRepository`, todos marcados "Athena Core")
- **Naturaleza:** **Real**
- **Estado:** **Resuelta** — el propio roadmap la cierra en §2.5: el congelamiento aplica a v1; la Operationalization Phase define alcance de una futura v2, sin diseñar y sin ADR.
- **Nota:** la resolución es una decisión de esta fase, no una reconciliación documental. El PRD sigue diciendo "congelado" sin matiz de versión.

---

## C-06 — Editorial Execution Contract §1 vs. lo que Spike-002 exigió del operador

- **Documentos:** `EDITORIAL_EXECUTION_CONTRACT.md` §1 ("Lo que Athena NO debería pedirle al operador: hechos específicos, cifras, fechas, fuentes ya curadas") ↔ `case-01`/`case-01b` (el operador redactó a mano los 6-7 KnownFacts con Statement, TrustTier, Provenance, TemporalValidity)
- **Naturaleza:** **Aparente**
- **Estado:** **Resuelta** por diseño
- **Detalle:** el Contract describe el estado objetivo; el Spike midió la brecha contra él. No es contradicción, es exactamente la medición que el Contract habilita. Se registra porque leído fuera de contexto parece que el sistema viola su propio contrato — y en cierto sentido lo hace, solo que a propósito y con la brecha cuantificada (~20-25 min por caso).

---

## C-07 — Editorial Execution Contract §3 vs. la definición de "publicable" del Product Definition

- **Documentos:** `EDITORIAL_EXECUTION_CONTRACT.md` §3 ("Output publicable" = output mínimo + aprobación humana + sin gates abiertos + "formato final listo para el medio elegido") ↔ `..._PRODUCT_DEFINITION.md` §4 (7 dimensiones, de las cuales D1/D2 son necesarias pero no suficientes)
- **Naturaleza:** **Real**
- **Estado:** **Abierta**
- **Detalle:** el Contract define publicable en términos puramente procedimentales (aprobado, sin gates pendientes). El Product Definition demuestra con evidencia que eso no alcanza: el Short cumpliría los criterios del Contract y sería impublicable (E-S2-23). La pausa guion/artículo §3 **propuso extender la Sección 3 del Contract y esa extensión nunca se ejecutó** (E-S2-19).
- **Por qué importa:** el Contract sigue siendo el documento citado como referencia de evaluación en los work packages de los Spikes. Evaluar un caso futuro contra él daría un falso positivo.

---

## C-08 — PRD §12 ("Métricas de éxito: Unknown") vs. las métricas de los documentos de producto

- **Documentos:** `PRD §12` ↔ `ATHENA_EDITORIAL_PACKAGE.md` §5 (5 métricas) ↔ `..._PRODUCT_DEFINITION.md` §4 (7 dimensiones)
- **Naturaleza:** **Aparente** (desactualización, no conflicto)
- **Estado:** **Abierta**
- **Detalle:** el PRD declara explícitamente que no define métricas y remite al Charter, que es cualitativo por diseño. Dos documentos posteriores sí las definen, y el PRD no los referencia. No hay conflicto lógico; hay deriva documental.

---

## C-09 — Las tres opciones del blog: "etapas no excluyentes" vs. "(C) descartada"

- **Documentos:** `ATHENA_EDITORIAL_PACKAGE.md` §6 ("las tres opciones no son excluyentes — son tres etapas de un mismo camino", prioridad deliberadamente sin decidir) ↔ `..._PRODUCT_DEFINITION.md` §6.2 (blog = opción B; **opción C descartada por evidencia**; opción A reclasificada como actividad distinta)
- **Naturaleza:** **Real**
- **Estado:** **Abierta**
- **Detalle:** el documento posterior contradice al anterior con evidencia (E-S2-21), y el anterior no está marcado como superseded en ese punto. Un lector que abra primero `ATHENA_EDITORIAL_PACKAGE.md` obtendrá la posición que la evidencia refutó.

---

## C-10 — Dos vocabularios de éxito de producto que nunca se reconciliaron

- **Documentos:** `ATHENA_EDITORIAL_PACKAGE.md` §5 (tiempo ahorrado, calidad editorial, facilidad de publicación, consistencia de identidad, reutilización entre plataformas) ↔ `..._PRODUCT_DEFINITION.md` §4 (D1 factual correctness … D7 platform readiness)
- **Naturaleza:** **Aparente** (solapamiento sin mapeo)
- **Estado:** **Abierta**
- **Detalle:** las cinco métricas y las siete dimensiones cubren en gran parte el mismo terreno con nombres distintos ("facilidad de publicación" ≈ D5 + D7; "consistencia de identidad" ≈ D6; "reutilización entre plataformas" no tiene equivalente en D1-D7). Nadie declaró cuál reemplaza a cuál. Ver `DUPLICATED_KNOWLEDGE.md` §2.

---

## C-11 — "Framework v1 produce contenido end-to-end" vs. el adapter que hubo que construir

- **Documentos:** `ATHENA_EDITORIAL_PACKAGE_DISCOVERY_REVIEW.md` C14 ("Framework v1 **ya produce contenido real end-to-end** con un proveedor LLM real, sin Studio y sin AKE") ↔ `case-01-dominio-experto.md` Hallazgo 2 (el `GeminiGenerationProvider` real de Framework falla en el 100% de los Claims contra `blueprint.feature`; hubo que construir `StudioGeminiGenerationProvider`)
- **Naturaleza:** **Real**, aunque de matiz
- **Estado:** **Abierta**
- **Detalle:** C14 es cierto si "Framework v1" significa su motor de razonamiento, y engañoso si significa "Framework tal como se distribuye". El corpus depende de esta afirmación: es la primera mitad de la premisa entera de la Operationalization Phase ("Athena ya genera; lo que no hace es conservar"). La versión precisa sería: *el motor de razonamiento de Framework v1 produce contenido end-to-end, siempre que se le provea un adapter de Generation corregido que Framework todavía no incluye.*
- **Registrado en:** E-S2-31, marcado `PARTIALLY CONFIRMED`.

---

## C-12 — Backlog S13 vs. el estado real de Spike-001

- **Documentos:** `planning/backlog.md` (S13: "Ejecutar el Spike de dominio de RFC-0002… **Bloquea el inicio de `FrameworkAdapter`** — es el prerequisito de entrada a Fase 1") ↔ `planning/roadmap.md` (encabezado: Fase 1 pausada) ↔ `ATHENA_ECOSYSTEM_ROADMAP.md` (Operationalization Phase pasa adelante)
- **Naturaleza:** **Aparente** (desactualización)
- **Estado:** **Abierta**
- **Detalle:** el backlog sigue describiendo S13 como el prerequisito de entrada a una fase que ya no es la siguiente, y no registra que el Spike se ejecutó parcialmente (Etapas 1-3) ni que está pausado. Es el documento más desactualizado del repo respecto al estado real.

---

## C-13 — Charter Core Principle vs. las responsabilidades que el Product Definition asigna a Studio

- **Documentos:** `PROJECT_CHARTER.md` Core Principle ("Studio orquesta. Studio nunca decide editorialmente… Studio enruta, no piensa") ↔ `..._PRODUCT_DEFINITION.md` §4.3 (Studio debe "coordinar N derivaciones y presentarlas como un solo Package")
- **Naturaleza:** **Aparente**, con un borde real sin explorar
- **Estado:** **Abierta**
- **Detalle:** coordinar y presentar es orquestación — no hay conflicto. Pero **elegir qué formatos componen un Package** sí podría ser una decisión editorial, y el Product Definition no aclara de qué lado cae. Es la primera tensión concreta del Core Principle en todo el corpus, y no está registrada en ningún documento existente (aparece como D-20 en `FUTURE_DECISION_MAP.md`).

---

## C-14 — RFC-0001 sigue `Proposed` mientras dos ADR ya lo promovieron

- **Documentos:** `rfc/0001-integration-protocol.md` (Estado: **Proposed**) ↔ `adr/0001-...md` y `adr/0002-...md` (ambos "promovido de RFC-0001", Accepted)
- **Naturaleza:** **Aparente** (deriva de estado)
- **Estado:** **Abierta**
- **Detalle:** dos de las tres partes de RFC-0001 (Framework, AthenaLab) fueron promovidas a ADR aceptados; la tercera (AKE) sigue bloqueada externamente. El RFC no registra esa promoción parcial en su propio estado. No es un conflicto de contenido, es un rastro de proceso incompleto.

---

## C-15 — El work package de Spike-002 congela los docs de Studio; la fase de Discovery creó cuatro

- **Documentos:** `spikes/0002-.../README.md` §8 ("Congelado: toda la documentación de Studio… `docs/product/EDITORIAL_EXECUTION_CONTRACT.md` se usa como referencia de evaluación, no se edita") ↔ `docs/product/ATHENA_EDITORIAL_PACKAGE.md`, `..._PRODUCT_DEFINITION.md`, `..._DISCOVERY_REVIEW.md`, `planning/ATHENA_ECOSYSTEM_ROADMAP.md` (todos creados mientras Spike-002 estaba abierto)
- **Naturaleza:** **Aparente**
- **Estado:** **Resuelta** por interpretación
- **Detalle:** el congelamiento prohíbe *modificar*, no *crear*. Ningún documento congelado fue editado (`roadmap.md` recibió un encabezado, y ocurrió después de que el trabajo de producto se declarara fuera del Spike). Se registra por la misma razón que C-03: la distinción crear/modificar no está escrita, y un lector estricto podría objetarla.

---

## Resumen

| Estado | Cantidad | IDs |
|---|---|---|
| **Real + Abierta** | 5 | C-02, C-04, C-07, C-09, C-11 |
| **Real + Resuelta** | 2 | C-01, C-05 |
| **Aparente + Abierta** | 5 | C-08, C-10, C-12, C-13, C-14 |
| **Aparente + Resuelta** | 3 | C-03, C-06, C-15 |

**Las cinco que más importan** (Real + Abierta), en orden de consecuencia:

1. **C-02** — Discovery se cerró sobre un Spike que sigue abierto. Afecta la validez de todo lo construido encima.
2. **C-11** — la premisa de la fase siguiente ("Athena ya genera") es cierta con un matiz que no está en el documento que la enuncia.
3. **C-07** — el Contract sigue definiendo "publicable" de una forma que la evidencia ya refutó, y sigue siendo la referencia de evaluación de los Spikes.
4. **C-04** — un invariante nuevo puede haber invalidado una hipótesis de un RFC congelado, sin que nadie lo declarara.
5. **C-09** — dos documentos de producto dan respuestas opuestas sobre el rol del blog; el que la evidencia respalda no está marcado como superseding.

**Patrón:** ninguna contradicción del corpus proviene de un error de razonamiento. Todas provienen de **documentos que siguieron siendo válidos mientras la evidencia debajo de ellos cambiaba**, sin un mecanismo que marcara la deriva. C-01 es la excepción que muestra que el mecanismo existe (un ADR) — solo que se usó una vez.

**No se resuelve ninguna en este documento.**
