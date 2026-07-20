# Athena Editorial Package — Discovery Review (cierre de fase)

- **Estado:** cierre de la fase de Product Discovery abierta por Spike-002. Documento de consolidación, no de diseño.
- **Qué cierra:** la pregunta *"¿qué debe producir Athena?"*. No cierra *"¿cómo se construye?"* — eso no se abre aquí.
- **Congelado y no modificado por este documento:** AthenaFramework v1, RFC-0002, Hipótesis A/B/C de Spike-001, AKE, Studio Architecture, Charter, PRD. **No se abre ningún ADR.**
- **Alcance explícito:** consolidar hallazgos, separar lo confirmado de lo hipotético, y repartir cada hallazgo entre Product / Athena Core / Studio / AKE. Nada más.
- **Documentos que consolida:** `case-01-dominio-experto.md`, `case-01b-dominio-experto-2026.md`, `product-pause-guion-vs-articulo.md`, `editorial-package-validation-design.md`, `editorial-package-validation-results.md`, `EDITORIAL_EXECUTION_CONTRACT.md`, `ATHENA_EDITORIAL_PACKAGE.md`, `ATHENA_EDITORIAL_PACKAGE_PRODUCT_DEFINITION.md`.

---

## 0. Advertencia de integridad — leer antes que el resto

Esta fase se cierra con **su métrica central sin medir.**

La afirmación de producto que sostiene todo el concepto de Package es *"le ahorra trabajo al creador y produce algo que se reconoce como propio"*. Esa afirmación **no tiene ni un solo dato**:

- Sección 4 de `editorial-package-validation-results.md` (¿lo publicarías? ¿podrías grabarlo? ¿cuánto corregirías 0-5? ¿representa tu identidad? ¿te ahorró tiempo?) — **en blanco para las 5 derivaciones.**
- Secciones 7.3 y 7.4 de `case-01-dominio-experto.md` (utilidad, corrección factual, calidad narrativa, trabajo requerido, comparación contra baseline) — **en blanco para 1A y 1B.**
- Ningún `ApproveAsync`/`RejectAsync` fue llamado en ningún caso. **Ninguna pieza producida por Athena fue jamás aprobada por un humano.**

Todo lo que sigue está medido **por el propio sistema sobre sí mismo** (Quality Review, `EditorialFidelityScore`, trazas de ejecución). Eso es evidencia real y sirve — pero es evidencia de que el pipeline hace lo que dice hacer, no de que el resultado le sirva a alguien.

**Consecuencia para este cierre:** la fase de Discovery se cierra porque el *concepto* de producto quedó definido con evidencia suficiente. **No se cierra porque el producto esté validado.** Las dimensiones D3-D7 de `ATHENA_EDITORIAL_PACKAGE_PRODUCT_DEFINITION.md` — y muy en particular D5 (creator effort reduction) y D6-externa (identidad) — siguen sin un solo punto de dato. Cualquier decisión posterior que dependa de que el Package "ahorra trabajo" está apoyada en una hipótesis, no en un hallazgo.

---

## 1. Qué pasó en Spike-002

Spike-002 se abrió con una hipótesis de producto (H-P1): *¿puede Framework v1, alimentado a mano con los KnownFacts necesarios, producir un borrador de guion utilizable?*

Se ejecutó en cuatro tramos, cada uno redirigido por la evidencia del anterior:

| Tramo | Pregunta que se hizo | Qué contestó la evidencia |
|---|---|---|
| **Caso 1A** — tema de dominio experto, Knowledge 2023 | ¿Framework produce algo? | Sí, con un proveedor LLM real, sin Studio y sin AKE. Fidelidad 1.00 tras corregir el Adapter. |
| **Caso 1B** — mismo tema, Knowledge 2025-2026 | ¿Importa la frescura del conocimiento? | Sí, y de forma invisible para el sistema: misma fidelidad, utilidad real muy distinta. |
| **Pausa guion vs. artículo** | ¿Esto es un guion? | No. Es un artículo, por diseño de `blueprint.feature`. `OutputMedium` nunca llega al Prompt. |
| **Editorial Package Validation** — 5 derivaciones | ¿La unidad correcta es multi-formato? | El núcleo razonado se mantuvo idéntico en 5 corridas independientes. 3 aprobaron, 2 fueron rechazadas. |

**El objetivo se movió por evidencia, no por preferencia.** La hipótesis inicial ("generar guiones") no fue refutada — fue *reencuadrada*: el guion resultó ser una expresión posible entre varias, no la salida del sistema. Esto es lo que justifica cerrar Discovery en vez de simplemente continuar el Spike.

---

## 2. Decisiones confirmadas

Confirmado = respaldado por al menos una corrida real, con el artefacto de evidencia citado. Ninguna se apoya en razonamiento de escritorio.

### 2.1 Sobre la unidad de producto

| # | Decisión confirmada | Evidencia |
|---|---|---|
| **C1** | La unidad de valor es un **Athena Editorial Package**, no un guion ni un artículo aislado. | Las 5 derivaciones del mismo razonamiento (`editorial-package-validation-results.md`). |
| **C2** | El Package se descompone en **tres capas conceptuales**: Editorial Core / Format Derivations / Publishing Metadata. | Product Definition §2, derivada del comportamiento observado de las 5 corridas. |
| **C3** | Blog, YouTube long-form, Shorts, TikTok/Reels y Podcast son **expresiones distintas del mismo razonamiento**, no versiones recortadas unas de otras. | Mismo Angle y mismos 7 Claims, 5 corridas independientes. |
| **C4** | El **blog es un canal editorial de primera clase** (opción B), no la fuente primaria de los derivados (opción C, descartada). | El blog fue rechazado mientras las otras derivaciones aprobaron: si hubieran dependido de él, el rechazo se habría propagado. |

### 2.2 Sobre el razonamiento editorial

| # | Decisión confirmada | Evidencia |
|---|---|---|
| **C5** | El núcleo razonado **se mantiene consistente entre formatos sin ningún mecanismo de estado compartido**. | Angle y los 7 Claims **idénticos** en 5 ejecuciones completas e independientes de `RunAsync`. |
| **C6** | Por lo tanto, *"one reasoning, multiple expressions"* es una afirmación sobre el **resultado**, no sobre la **ejecución**. | Se razonó 5 veces y el principio se cumplió igual. |
| **C7** | Planning y Thinking son **deterministas** mientras Knowledge y Blueprint no cambien. | Corolario directo de C5, confirmado contra la propia documentación de Framework. |

### 2.3 Sobre qué significa "publicable"

| # | Decisión confirmada | Evidencia |
|---|---|---|
| **C8** | **La fidelidad al Core no alcanza para definir contenido publicable.** | Shorts: `EditorialFidelityScore 1.00` y aun así impublicable — comprimió los 7 Claims en 55s, denso e ilegible. Contraejemplo limpio. |
| **C9** | **La compresión no predice el fallo de fidelidad; la tensión narrativa sí.** | Shorts (el más comprimido) aprobó 1.00; Blog (el menos comprimido) fue rechazado 0.71. Ambos rechazos trazan a los mismos 2 Claims — los únicos con `KnownConflictIds`. |
| **C10** | **Publishing Metadata no tiene ningún control de veracidad.** | El CTA del podcast prometió *"nuestro repositorio en GitHub"* — recurso inexistente, sin respaldo en ningún KnownFact, no detectado por Quality Review. |
| **C11** | La fidelidad se mide contra el Knowledge entregado, **nunca contra si ese Knowledge sigue vigente**. | 1A (hechos 2023) y 1B (hechos 2025-26) obtuvieron ambos fidelidad 1.00 con utilidad real materialmente distinta. |

### 2.4 Sobre el costo real del conocimiento

| # | Decisión confirmada | Evidencia |
|---|---|---|
| **C12** | **Refrescar conocimiento no es más barato que crearlo.** ~15-20 min para actualizar 1B vs. ~20-25 min para escribir 1A desde cero. | Medición con reloj real en ambos casos. |
| **C13** | Nada en el ecosistema actual reduce ese costo con el tiempo. Es la evidencia más concreta hasta hoy de **qué debería resolver AKE**: mantener hechos vigentes, no solo llenar huecos. | Corolario de C12. |

### 2.5 Sobre las capacidades reales de Framework v1

| # | Decisión confirmada | Evidencia |
|---|---|---|
| **C14** | Framework v1 **ya produce contenido real end-to-end** con un proveedor LLM real, sin Studio y sin AKE, con KnownFacts cargados a mano. | Casos 1A, 1B y las 5 derivaciones. |
| **C15** | Un rechazo en la etapa de contenido deja el caso en `Lifecycle.Retrying` **sin ningún camino de reanudación**. | Caso 1A (Hallazgo 2) y confirmado de nuevo: 2 de 5 derivaciones quedaron inaccesibles — **40% del Package no entregado**. |
| **C16** | `EditorialRequest` **no tiene campo para Intención ni Contexto inicial** — 2 de los 4 inputs obligatorios del Editorial Execution Contract no tienen dónde vivir. | Lectura del contrato real (ADR-0004). |
| **C17** | `OutputMedium` se calcula en Planning y **se descarta silenciosamente antes de Generation**. Ningún Blueprint apunta a un formato hablado. | Lectura del código real de Framework, no inferencia. |
| **C18** | `KnownConflictIds` **no distingue "hecho en disputa" de "dos hechos ciertos en tensión narrativa"**. | Hallazgo de 1B, recurrente en la validación — es la causa raíz de los 2 rechazos. |
| **C19** | La disponibilidad de un proveedor LLM real es una **precondición operativa**, no un detalle. | Tres fallos de credencial encadenados antes de lograr una corrida (cuota cero, saldo insuficiente, familia de modelos sin cuota gratuita). |

---

## 3. Hipótesis abiertas

Todo lo que la evidencia **no** respalda todavía. Nada de esto debe tratarse como hallazgo.

### 3.1 Sin ninguna evidencia

| # | Hipótesis | Por qué está vacía |
|---|---|---|
| **H1** | El Package **le ahorra trabajo al creador** frente a producir N formatos a mano. | Evaluación humana nunca completada. Es la afirmación central del producto (D5). |
| **H2** | El resultado **representa la identidad del creador**. | Solo el creador puede juzgarlo (D6-externa). Nunca recogido. |
| **H3** | Alguna de las piezas producidas es **efectivamente publicable**. | Ningún Approval Gate fue resuelto jamás. |

### 3.2 Con una sola corrida a favor

| # | Hipótesis | Límite de la evidencia |
|---|---|---|
| **H4** | La consistencia del Core se sostiene con Knowledge más ambiguo, más Claims en conflicto, u otros temas. | Confirmado con **1 tema y 7 hechos**. Es toda la evidencia que existe. |
| **H5** | El determinismo de Planning/Thinking se mantiene con otros Blueprints y otros proveedores LLM. | Todo Spike-002 corrió sobre **un solo proveedor (Gemini)**. Cada hallazgo de calidad generativa está confundido con esa variable. |

### 3.3 Sin explicación

| # | Hipótesis | Estado |
|---|---|---|
| **H6** | Los formatos largos manejan **peor** los Claims en tensión que los cortos. | Observado dos veces, contraintuitivo, sin ninguna explicación. |
| **H7** | Omitir Claims en un formato comprimido es editorialmente legítimo; usar un Claim disputado sin señalar su disputa no lo es. | Regla propuesta en Product Definition §5.4, **no validada**. |
| **H8** | TikTok y Reels son dos formatos, no uno. | La corrida los trató como uno por conveniencia experimental. Sin evidencia propia. |
| **H9** | El blog funciona como canal, pese a haber sido el único formato largo rechazado. | C4 lo confirma como *rol correcto*; su *desempeño* quedó abierto. |

---

## 4. Reparto de responsabilidades

Cada hallazgo pertenece a exactamente un sistema. Esta sección **no propone soluciones** — solo declara dónde vive cada problema.

### 4.1 Product

**Le pertenece:** definir qué se entrega y con qué criterio se juzga.

- Qué es un Package y cuál es su unidad mínima entregable (C1, C2, C3).
- Las 7 dimensiones de "publicable" (C8, C10, C11) y quién las evalúa.
- El rol del blog (C4).
- El principio *one reasoning, multiple expressions* como promesa hacia la audiencia (C5, C6).
- **Toda la deuda de evaluación humana** (H1, H2, H3) — no es delegable a ningún sistema.

**No le pertenece:** cómo se materializa nada de lo anterior.

### 4.2 Athena Core (Framework)

**Le pertenece:** el razonamiento editorial, el ciclo de vida del caso y las garantías de fidelidad.

- El ciclo de vida del Editorial Case y su transición terminal (C15).
- El contrato de entrada del caso — Intención y Contexto sin lugar donde vivir (C16).
- `OutputMedium` descartado antes del Prompt y la ausencia de Blueprints hablados (C17).
- La semántica de `KnownConflictIds` (C18) — causa raíz de los 2 rechazos.
- La **cobertura del sistema de fidelidad**: hoy alcanza el cuerpo narrativo y no los campos de Publishing Metadata (C10).
- El determinismo de Planning/Thinking como propiedad declarada (C7).

**Invariantes que ningún trabajo posterior puede romper** (restricciones del stakeholder, registradas aquí como límite, no como diseño):

1. Core es **mediador/orquestador** — no absorbe el trabajo de los Engines.
2. **Ningún Engine conoce el estado completo de otro Engine.**
3. **Editorial Case pertenece a Athena Core** — no a Studio, no a un adapter.
4. **Human-in-the-loop es una transición de estado**, no una notificación ni un paso opcional.

**Nota de congelamiento:** Framework **v1 sigue congelado**. Todo lo anterior queda registrado como alcance de una futura **v2**, sin diseñar y sin ADR. Ningún hallazgo de Spike-002 autoriza tocar v1.

### 4.3 Studio

**Le pertenece:** coordinar y hacer visible, nunca decidir editorialmente.

- Coordinar N derivaciones y presentarlas al operador **como un solo Package** — hoy son 5 corridas sueltas.
- Capturar Intención y Contexto del operador aunque el contrato de Core no los acepte todavía (C16 desde el lado del operador).
- Hacer visible qué le queda por hacer al creador — la medición de D5 (H1).
- La experiencia del rechazo: hoy el operador simplemente pierde el 40% del Package sin explicación (C15 desde el lado de la experiencia).
- Observabilidad operativa de las corridas, incluida la fricción de credenciales (C19).

**Estado:** cero líneas de código. Spike-001 sigue **pausado, no cerrado** — RFC-0002 y las Hipótesis A/B/C permanecen intactas y sin reinterpretar. La evidencia de C5 (consistencia sin estado compartido) **no resuelve** la pregunta de Editorial Orchestration: la roza y nada más.

### 4.4 AKE

**Le pertenece:** que el conocimiento exista y siga siendo cierto.

- **Mantener hechos vigentes, no solo llenar huecos** (C12, C13) — el hallazgo más accionable de todo Spike-002 para AKE, y no estaba en su alcance original.
- Proponer hechos con procedencia y confianza para sostener N formatos del mismo tema.

**Estado:** sin cambios. AKE no participó en ninguna corrida de Spike-002; todo el Knowledge fue preparado a mano. Su RFC de arquitectura sigue sin existir.

---

## 5. Qué queda deliberadamente sin responder

Registrado para que nadie lo confunda con un olvido:

- Cómo se materializa un Package (entidad, vista, colección) — **arquitectura**.
- Cómo se persiste, coordina o reintenta cualquier cosa — **arquitectura**.
- Si el Package es una capacidad de Core, de Studio, o repartida — **es exactamente la pregunta que la futura RFC debe abrir**.
- Cómo se evalúan D3-D7 — mecanismo, no definición.
- Cuál de las 18 preguntas abiertas (P1-P18 de Product Definition §7) se ataca primero.

---

## 6. Estado de cierre

**Product Discovery: cerrada.** El concepto de producto está definido, con la evidencia y los vacíos declarados.

**Qué se puede afirmar al cerrar:** Athena transforma conocimiento verificado en múltiples expresiones coherentes entre sí, y el razonamiento se mantiene estable entre formatos sin mecanismo alguno que lo fuerce.

**Qué NO se puede afirmar:** que eso le sirva a un creador. Esa pregunta sigue abierta y **solo se responde con la evaluación humana pendiente** (§0).

**Regla de promoción, sin excepciones:** ninguna afirmación de este documento puede convertirse en ADR sin evidencia empírica adicional. Lo confirmado por una sola corrida está etiquetado como tal y **no** cuenta como propiedad del sistema.

**Siguiente fase:** `planning/ATHENA_ECOSYSTEM_ROADMAP.md` — Operationalization Phase. Su premisa es que el siguiente problema **no es generación, sino convertir una ejecución en un activo editorial persistente, auditable y reutilizable.** Esa premisa es coherente con este cierre: C14 confirma que Athena ya genera; C15 confirma que lo generado se pierde.

---

## 7. Separación explícita

- **Este documento:** consolida evidencia y reparte responsabilidades. No diseña.
- **AthenaFramework v1:** congelado. No modificado, no reinterpretado.
- **RFC-0002 / Hipótesis A/B/C / Spike-001:** congelados. Pausados, no cerrados ni descartados.
- **AKE:** sin cambios.
- **Studio Architecture / Charter / PRD:** sin cambios.
- **ADR:** ninguno abierto.
