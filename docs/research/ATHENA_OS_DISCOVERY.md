# AthenaOS — Discovery

- **Fase:** Discovery. **No es diseño.** No contiene arquitectura, clases, APIs, componentes, diagramas ni tecnologías.
- **Regla epistémica:** toda afirmación cita un documento existente. Donde no hay evidencia suficiente: **UNKNOWN**, sin completar con suposición.
- **Alcance de lectura:** los cuatro repos del ecosistema — AthenaFramework (~4.500 líneas), AthenaKnowledge (~4.000), AthenaLab (~1.400), AthenaStudio (~2.850 + 18 docs de research).
- **AthenaOS no puede heredar responsabilidades** de Framework, Studio, Knowledge o Lab sin evidencia documental. Este documento verifica esa condición.

## Research Graph

| Relación | Documentos |
|---|---|
| **Depende de** | Los cuatro Charters, `ATHENA_V2_ROADMAP.md`, `ATHENA_LAB.md`, `VISION_AND_NON_GOALS.md`, `DISCOVERY_LOG.md` |
| **Amplía** | `DISCOVERY_LOG.md` DL-002 (que solo estableció que AthenaOS no existía documentalmente) |
| **Contradice** | Nada |
| **Reemplaza** | Nada |
| **Bloquea** | Cualquier decisión de crear un quinto repositorio |
| **Desbloquea** | La decisión de si AthenaOS debe existir |

---

## 1. Historia

**Evidencia disponible sobre el origen del nombre: una sola fuente.**

`AthenaFramework/PROJECT_CHARTER.md`, sección *Long Term Vision*:

> *"Athena should evolve into a complete **Editorial Operating System**. The final system should be capable of assisting a creator from the birth of an idea until publication."*

Y el ciclo de nueve pasos que declara a continuación:

```
Idea → Research → Fact checking → Thinking → Storytelling →
Writing → Review → Publishing → Post-publication corrections → Knowledge improvement
```

La segunda y última mención está en `AthenaFramework/ATHENA_V2_ROADMAP.md`, sección *Future Research*:

> *"**Circuito completo del Editorial Operating System** (el pipeline de 9 pasos del Long Term Vision del Charter — Idea→Research→…→Publishing→Feedback→Mejora de Knowledge; **hoy Athena implementa una porción central, no el circuito de retroalimentación**) — [Posible cambio de arquitectura]. Depende de decisiones aún no tomadas sobre cómo el desempeño de contenido publicado se traduce en señales de Knowledge."*

**Hallazgo fundacional:** el término *"Editorial Operating System"* **existe en el corpus desde el Charter de Framework**, y describe una aspiración del propio Framework — no un sistema separado.

**El nombre "AthenaOS" no aparece en ninguno de los cuatro repositorios.** Cero ocurrencias, verificado por `grep -ril` sobre el ecosistema completo. Su primera aparición documentada es la directiva del stakeholder del 2026-07-19 (`DISCOVERY_LOG.md` DL-002).

**Estado: la identidad de AthenaOS como sistema separado — UNKNOWN.** La única evidencia disponible ancla el concepto *dentro* de Framework, no fuera.

---

## 2. Contexto — mapa de responsabilidades *(Objetivo 1)*

### 2.1 ¿Qué hace AthenaFramework?

**Razonamiento editorial.** Convierte un `EditorialRequest` en un `Draft` verificado.

| Responsabilidad | Evidencia |
|---|---|
| Separar el pensar del escribir | Charter, *Core Principle*: *"Thinking belongs to Athena. Writing belongs to the AI model."* |
| Orquestar 9 pasos vía Athena Core como mediador | `FOUNDATIONS.md` Cap. 12; ADR-0010 |
| Poseer el `EditorialCase` | `FOUNDATIONS.md` Cap. 2: *"agregado exclusivo de Core… los Engines nunca lo ven completo"* |
| 4 capacidades de razonamiento | Cap. 3; ADR-0003 |
| Consumir Knowledge, nunca curarlo | Cap. 4: *"Búsqueda/matching y curación (quién decide trustTier) quedan fuera"* |
| Human Gates como transición de estado | Cap. 10; ADR-0006 |
| Persistencia, Publish y observabilidad | Spikes 013/014/015 — **implementados** |
| Independencia del proveedor LLM | Cap. 13; ADR-0011 |

**Estado:** v1 congelado y cerrado (`ATHENA_V1_FINAL_REPORT.md`), 16 Spikes, 185 tests, `ATHENA_V2_ROADMAP.md` abierto.

### 2.2 ¿Qué hace AthenaKnowledge (AKP)?

**Adquisición y curación de conocimiento verificable.** Fuentes públicas → `CandidateFacts` → revisión humana → `KnownFacts`.

Sus **Non-Goals son los límites más explícitos del ecosistema** (`VISION_AND_NON_GOALS.md`, los 10 declarados `Verified`):

> 1. *"AKP nunca escribe artículos ni contenido editorial."*
> 2. *"AKP nunca razona sobre un caso editorial."*
> 3. *"AKP nunca escribe directamente al Knowledge Repository."*
> 10. *"AKP vive enteramente dentro de Knowledge."*

**Origen declarado:** no una hipótesis, sino una limitación observada — *"el costo marginal de incorporar nuevo conocimiento verificable a Athena Framework es actualmente 100% manual, y ese costo no escala"* (Charter §3).

**Estado:** Domain Baseline congelada (RFC-001…004), cero código, sin RFC de arquitectura.

### 2.3 ¿Qué hace AthenaStudio?

**La experiencia operativa.** Un solo lugar desde el cual usar los otros tres.

> *"Studio orchestrates. Studio never decides editorially, never curates knowledge, and never approves on the operator's behalf… **Studio routes. It does not think.**"* — Charter, *Core Principle*

**Estado:** discovery completo, dos Spikes (uno pausado, uno abierto), **cero código**.

### 2.4 ¿Qué hace AthenaLab?

**Dos cosas distintas**, y esta distinción es central para el resto del documento.

**(a) Evidencia de uso.** Casos reales archivados con nueve artefactos, findings promovidos desde ≥2 casos independientes, revisiones periódicas.

> *"acá no se diseña, no se implementa y no se documenta el framework — se usa, y se registra cómo se usó"* — `AthenaLab/README.md`

**(b) `identity/` — la capa durable del operador.** El propio README la separa explícitamente de las otras tres áreas:

> *"a diferencia de las tres anteriores (que registran ejecución/proceso), esta es la **capa durable del operador**: principios, patrones de decisión, valores, preferencias, capacidades y aprendizajes que siguen siendo útiles con el tiempo"*

Y `identity/README.md` la nombra literalmente:

> *"`identity/` es la capa de conocimiento **durable** del operador… la capa durable del **segundo cerebro**"*

**Estado:** operativo y manual. 4 casos archivados, 1 finding, 9 entradas de Identity + 3 hipótesis. Sin automatización.

---

## 3. Duplicidades *(Objetivo 2)*

| # | Responsabilidad | Aparece en | Dueño real (según evidencia) | Naturaleza |
|---|---|---|---|---|
| **D1** | Archivar casos con 9 artefactos | `AthenaFramework/ATHENA_LAB.md` §2-3 · `AthenaLab/README.md` §2 · `Studio/PRD` §4.6 · `Studio/ADR-0002` | **AthenaLab** — Framework declara explícitamente que el caso *"vive, por diseño, fuera de este repositorio"* | **Histórica.** Framework definió la convención antes de que Lab existiera; Lab la heredó literalmente |
| **D2** | Triage de un caso que salió mal | `ATHENA_LAB.md` §5 (5 preguntas) · `AthenaLab/README.md` §6 (*"se aplica igual acá, no se repite"*) | **AthenaFramework** | **Resuelta correctamente** — Lab referencia en vez de repetir. Es el único caso del ecosistema donde la duplicación se evitó de forma explícita |
| **D3** | Umbral de promoción de un finding (≥2-3 casos independientes) | `ATHENA_LAB.md` §6 · `AthenaLab/README.md` §7 | **AthenaLab** | **Accidental** — misma regla enunciada dos veces, ambas completas |
| **D4** | Human Gate y sus 4 tipos | Framework Cap. 10 · AKP Charter §9 · Studio Charter/PRD/RFC-0002 · Lab | **AthenaFramework** (ADR-0006) | **Aceptable** — vocabulario compartido, atribuido correctamente en los cuatro |
| **D5** | "Human in the Loop es inmutable" | Los cuatro Charters | **AthenaFramework** (Charter: *"This principle is immutable"*) | **Aceptable** — herencia declarada, no duplicación |
| **D6** | Curación de Knowledge / asignación de `trustTier` | Framework Cap. 4 (*"queda fuera"*) · Framework G17 (*"hoy es invisible incluso en código"*) · AKP Non-Goal 3 (*"nunca escribe directamente"*) · AKP §7 (*"flujo de revisión humana"*) | **Ambiguo** — ver §4.2 | **Contradicción parcial** |
| **D7** | Registro de conocimiento durable del operador | `AthenaLab/identity/` · Framework `knowledge/voice/`, `knowledge/profiles/` (Cap. 4-5) | **UNKNOWN** — ver §4.3 | **Contradicción** — dos capas de identidad sin relación declarada |
| **D8** | "Nunca sobrescribir en silencio" | `KnownFact.Provenance` · `feedback.md` · `identity/` · `AthenaLab` git · `Studio/ADR-0002` | **AthenaFramework** (dominio) | **Aceptable** — principio heredado deliberadamente, y así lo declara Lab |
| **D9** | Observabilidad / traza de ejecución | Framework Spike-015 (`ExecutionTrace`) · Studio `Operational Store` (*"log propio, independiente de los traces internos"*) | **Ambos, en planos distintos** | **Accidental pero justificada** — Studio lo declara explícitamente como registro propio, no espejo |

**Ninguna duplicidad detectada requiere un sistema nuevo para resolverse.** D1, D3 y D9 son de higiene documental. D2, D4, D5 y D8 son herencia correcta. D6 y D7 son huecos, no duplicaciones — se tratan en §4.

---

## 4. El vacío *(Objetivo 3)*

> **Si elimináramos AthenaOS, ¿qué dejaría de existir?**

Cuatro candidatos. Cada uno se evalúa con la misma pregunta: **¿algún sistema existente lo reclama?**

### 4.1 El circuito de retroalimentación — *el candidato más fuerte*

El Charter de Framework declara un ciclo de 9 pasos que **termina donde vuelve a empezar**: `Publishing → Post-publication corrections → Knowledge improvement`.

**Qué existe hoy:**

| Pieza | Estado |
|---|---|
| `feedback.md` por caso, append-only | **Existe** — `AthenaLab/README.md` §6 |
| Promoción de observaciones a `findings/` | **Existe** — manual, ≥2-3 casos independientes |
| `findings/` como insumo de `ATHENA_V2_ROADMAP.md` | **Declarado** — `ATHENA_LAB.md` §6.5 |
| Que una corrección viaje de vuelta a Knowledge | **NO EXISTE** |

Evidencia directa de la ausencia, del propio Framework:

> *"**Correcciones post-publicación / ciclo de mejora de Knowledge** (cierre del Long Term Vision del Charter) — [Posible cambio de arquitectura]. Depende de que Publish exista primero y **no tiene ningún ADR que modele cómo una corrección viaja de vuelta a Knowledge**."* — `ATHENA_V2_ROADMAP.md`

**¿Quién lo reclama?**

- **Framework:** lo tiene en *Future Research*, `[Posible cambio de arquitectura]`, sin ADR. **Lo reclama como candidato, no lo posee.**
- **AKP:** Non-Goal 2 — *"nunca razona sobre un caso editorial"*. El feedback es sobre un caso publicado. **No puede reclamarlo sin violar su propio Charter.**
- **Studio:** *"Studio routes. It does not think."* Decidir que un feedback invalida un `KnownFact` es juicio. **No puede reclamarlo.**
- **Lab:** captura el feedback y explícitamente no razona sobre él — *"Un finding nunca implica, por sí solo, abrir un ADR ni escribir código."* **Lo almacena, no lo cierra.**

**Estado: VACÍO REAL Y DOCUMENTADO.** Es el único punto del ecosistema donde los cuatro sistemas declaran, cada uno por su cuenta, que no le pertenece.

**Salvedad que impide concluir:** Framework lo lista como candidato de su propia v2. Que el vacío exista **no demuestra que requiera un sistema nuevo** — ver §11.

### 4.2 La gobernanza de Knowledge en el tiempo

- **Framework:** *"Búsqueda/matching y curación (quién decide `trustTier`) quedan fuera, todavía sin diseñar"* (Cap. 4). G17 en backlog: *"quién asigna `trustTier`/`temporalValidity` inicial… hoy es invisible incluso en código"*, `[Posible cambio de arquitectura]`.
- **AKP:** produce `CandidateFacts` con `Confidence` derivada, y su §7 sí incluye *"un flujo de revisión humana"*. **Reclama la curación en el momento de la adquisición.**
- **Lo que nadie reclama:** el mantenimiento **posterior** de un `KnownFact` ya aceptado. Evidencia de Studio: E-S2-10 (la fidelidad no detecta obsolescencia) y E-S2-12 (refrescar cuesta lo mismo que crear, ~15-20 min, y nada reduce ese costo con el tiempo). Confirmado independientemente por Framework: hallazgo 3 de Spike-016 — *"`TemporalValidity` no filtra nada todavía"*.

**Estado: VACÍO PARCIAL.** AKP cubre la entrada; **nadie cubre el envejecimiento**. G18 (detección de `KnowledgeConflict`) está en la misma situación.

### 4.3 La continuidad de la identidad editorial

- **Framework:** *"Versionado de voz/estilo editorial a lo largo del tiempo… hoy `KnownFact` tiene `TemporalValidity`, pero **nada modela la evolución de la Voz/Storytelling en sí**"* — `ATHENA_V2_ROADMAP.md`, `[Posible cambio de arquitectura]`.
- **Lab:** `identity/` captura principios, patrones, valores, preferencias, capacidades y aprendizajes del operador, con estado epistémico por entrada.
- **Lo que no existe:** ninguna relación declarada entre `AthenaLab/identity/` y `AthenaFramework/knowledge/voice/`. Son dos capas de identidad en dos repos, **sin ninguna referencia cruzada en ninguno de los dos**.

**Estado: VACÍO REAL.** Es D7 de §3, visto desde el otro lado.

### 4.4 La visión transversal a múltiples casos

Todo el ecosistema está modelado **por caso**. `EditorialCase` es la unidad de Framework; una carpeta es la unidad de Lab; `cases/INDEX.md` es un índice manual, append-only.

Ningún documento del ecosistema modela **el cuerpo de trabajo del creador a lo largo del tiempo** — qué temas cubrió, qué hechos reutiliza, cómo evolucionó su ángulo, qué Knowledge se amortiza entre casos.

Evidencia colateral de Studio: la observación **G-05** de `EPISTEMIC_REVIEW.md` — las 5 derivaciones del Package amortizaron un solo costo de Knowledge entre 5 piezas, y **nadie lo formuló nunca como ventaja**. Es un fenómeno multi-caso que ningún sistema tiene dónde registrar.

**Estado: VACÍO REAL, con la menor evidencia documental de los cuatro.**

---

## 5. Matriz de capacidades *(Objetivo 4)*

Capacidades actuales y planeadas. `●` implementado · `◐` documentado sin implementar · `○` declarado fuera de alcance · `—` no aplica · `?` UNKNOWN

| # | Capacidad | Framework | Studio | Knowledge | Lab | OS |
|---|---|---|---|---|---|---|
| 1 | Razonamiento editorial (4 capacidades) | **●** | ○ | ○ | — | ○ |
| 2 | Selección de Blueprint y Angle | **●** | ○ | — | — | ○ |
| 3 | Ensamblado de `KnowledgeBundle` | **●** | — | — | — | — |
| 4 | Generación de texto vía LLM | **●** | ○ | ○ | — | ○ |
| 5 | Quality Review / fidelidad | **●** | ○ | — | — | ○ |
| 6 | Recovery y reintentos | **●** | — | — | — | — |
| 7 | Human Gates (4 tipos) | **●** | ◐ presentar | — | — | ? |
| 8 | Ciclo de vida del `EditorialCase` | **●** | ○ | — | — | ○ |
| 9 | Persistencia del caso | **●** Spike-013 | ◐ vista operativa | — | — | ○ |
| 10 | Publish (paso 9) | **●** Spike-014 | ◐ presentar | — | — | ○ |
| 11 | Observabilidad de ejecución | **●** Spike-015 | ◐ log propio | — | — | ? |
| 12 | Reanudación tras rechazo de contenido | ◐ `[Expansión]` | — | — | — | — |
| 13 | Segundo Adapter de LLM | ◐ `[Implementación]` | — | ◐ | — | — |
| 14 | Interfaz real de Human in the Loop | ◐ *Future Research* | ◐ razón de ser | — | — | **?** |
| 15 | Intake de una idea en lenguaje natural | ○ *"no origina temas"* | ◐ | — | **●** manual | ? |
| 16 | Descubrimiento de fuentes públicas | — | — | ◐ | — | — |
| 17 | Generación de `CandidateFacts` | — | ○ | ◐ | — | — |
| 18 | Revisión humana de `CandidateFacts` | — | ◐ presentar | ◐ | — | — |
| 19 | Asignación inicial de `trustTier` | ○ Cap. 4 | ○ | ◐ | — | — |
| 20 | **Mantenimiento de vigencia de Knowledge** | ○ G17 | ○ | **?** | — | **?** |
| 21 | **Detección de `KnowledgeConflict`** | ◐ G18 | ○ | ? | — | ? |
| 22 | Archivado de casos reales | ○ *"fuera de este repo"* | ◐ ADR-0002 | — | **●** manual | ○ |
| 23 | Promoción de findings | — | — | — | **●** manual | ? |
| 24 | Registro de identidad del operador | ? `knowledge/voice/` | — | — | **●** manual | **?** |
| 25 | **Evolución de la voz en el tiempo** | ◐ *Future Research* | — | — | ? | **?** |
| 26 | **Feedback post-publicación → Knowledge** | ◐ *Future Research*, sin ADR | ○ | ○ Non-Goal 2 | **●** captura, no cierra | **?** |
| 27 | **Visión multi-caso / cuerpo de trabajo** | — | — | — | ◐ `INDEX.md` manual | **?** |
| 28 | Orquestación multi-modelo / ruteo de LLM | ◐ *Future Research* | — | — | — | ? |
| 29 | Satire/Opinion como reglas de dominio | ◐ *Future Research* | — | — | — | — |
| 30 | Convergencia con CIP | ◐ *Future Research* | — | — | — | — |

**Lectura de la matriz:** la columna OS está vacía de `●` y `◐`, y contiene **9 signos `?`**. Ocho de esos nueve corresponden a capacidades que **algún otro sistema ya reclama** — la mayoría, Framework en su sección *Future Research*.

Las filas donde la columna OS es el único candidato no descartado: **20, 25, 26, 27** — vigencia de Knowledge, evolución de la voz, cierre del feedback, y visión multi-caso. **Son exactamente los cuatro vacíos de §4.**

---

## 6. Centro gravitacional *(Objetivo 5)*

> ¿Cuál es el activo principal del ecosistema?

**Respuesta con evidencia directa: el conocimiento.**

`AthenaFramework/PROJECT_CHARTER.md`, última línea de *Success Criteria*:

> *"**The knowledge base should become the project's greatest asset.**"*

Confirmado desde tres direcciones independientes:

1. **AKP existe únicamente por eso.** Su Charter §3 nombra el costo manual de Knowledge como el problema fundacional del proyecto entero.
2. **La evidencia de Studio lo corrobora cuantitativamente.** E-S2-12: refrescar Knowledge (~15-20 min) cuesta lo mismo que crearlo (~20-25 min), y nada en el ecosistema reduce ese costo con el tiempo. E-S2-11: la diferencia narrativa entre dos Drafts del mismo Topic fue **enteramente atribuible al Knowledge** — el pipeline no cambió nada.
3. **Framework lo confirma por omisión.** Su modelo distingue `KnownFact` (persistente) de `Claim` (efímero, Cap. 4). Lo persistente es el conocimiento; el razonamiento se descarta.

**Descartados como centro, con evidencia:**

| Candidato | Por qué no |
|---|---|
| Código | Charter: *"A future developer should be able to read only the documentation and reconstruct the entire framework"* |
| Editoriales / Casos | Son la salida, no el activo. Lab los archiva como *evidencia de uso*, no como valor acumulado |
| Workflows | ADR-0003: razonar *"no es una secuencia fija"*. El workflow es consecuencia del Blueprint |
| Observabilidad | Spike-015 la implementó como instrumento, nunca como activo |
| Operación | Es lo que Studio existe para eliminar como fricción |
| **Memoria** | **UNKNOWN** — ver abajo |

**Sobre "memoria":** es el único candidato que la evidencia no descarta ni confirma. Existe en dos formas no relacionadas — `AthenaLab/identity/` (autodescrita como *"la capa durable del segundo cerebro"*) y `AthenaFramework/knowledge/voice|profiles/`. **Ningún documento del ecosistema declara que la memoria sea un activo, ni relaciona ambas capas.** Estado: **UNKNOWN**, y es probablemente la pregunta abierta más importante de este Discovery (ver §9, Q-27).

---

## 7. Patrones comunes *(Objetivo 6)*

Conceptos presentes en más de un repositorio:

| Concepto | Framework | Studio | Knowledge | Lab | Dueño |
|---|---|---|---|---|---|
| Case | `EditorialCase` | `OperationalCase` (hipótesis) | — | carpeta | Framework |
| Human Gate | 4 kinds, extensible | presenta | Review Decision (8 valores) | registra | Framework |
| Evidence | `Provenance`, `Source` | evidencia acompañante | `Document`, `Provenance` | 9 artefactos | Compartido |
| Lifecycle | `Lifecycle` + `EditorialStatus` | refleja | `CandidateFact` state machine | estado final | Por contexto |
| Estado epistémico | `Certainty`, `TrustTier` | Verified/Provisional/Unknown | Verified/Provisional/Unknown + 3 tipos de Unknown | 4 estados en `identity/` | **Compartido, sin fuente única** |
| Never Fail Silently | principio transversal | *Never Fail Silently* | *Never Fail Silently, Never Succeed Silently* | — | Framework |
| Decision Boundary | 5 instancias registradas | Core Principle | *Decision Boundaries* | triage §5 | Framework |
| Append-only | `Provenance` | — | — | `feedback.md`, `identity/`, INDEX | Framework (dominio) → Lab (convención) |

### ¿Existe un patrón superior que nadie nombró?

**Sí, y con evidencia fuerte: el ecosistema entero está construido sobre un mismo mecanismo — *una afirmación nunca se guarda sin su estado epistémico y su procedencia, y nunca se sobrescribe*.**

Ese mecanismo aparece **cuatro veces, implementado de forma independiente, para cuatro tipos de objeto distintos**:

| Objeto | Estado epistémico | Procedencia | Append-only |
|---|---|---|---|
| `KnownFact` (Framework) | `TrustTier`, `TemporalValidity`, `Certainty` | `Provenance`, `Source` | sí |
| `CandidateFact` (AKP) | `Confidence`, `ReviewReadiness` | `Provenance`, `Document`, `Source` | sí (`PredecessorCandidateIds`) |
| Entrada de `identity/` (Lab) | 4 estados epistémicos | campo `Fuente` obligatorio | sí (promoción sin borrar) |
| Afirmación documental (los 4 repos) | Verified/Provisional/Unknown | cita al documento | sí (ADR superseded, nunca borrado) |

**Nadie nombró este patrón.** No tiene nombre en ningún glosario, ni un documento que lo declare como principio transversal — a diferencia de *Never Fail Silently* y *Decision Boundary*, que sí están registrados formalmente (`docs/architecture/principios-transversales.md`).

**Es el patrón más repetido del ecosistema y el único sin dueño declarado.**

**Estado: patrón CONFIRMADO por evidencia en los cuatro repos. Que constituya la identidad de AthenaOS — UNKNOWN.**

---

## 8. Sistemas comparables *(Objetivo 7)*

Identificación de **rol**, no de implementación. Ejercicio de encuadre: ninguna fila es evidencia sobre AthenaOS.

| Sistema | ¿Cuál sería el rol equivalente? | ¿Qué del ecosistema Athena ya lo ocupa? |
|---|---|---|
| **Kubernetes** | Plano de control: reconcilia estado deseado y estado real, de forma continua y transversal a los workloads | **Nadie.** Athena Core orquesta *un* caso; nada reconcilia el ecosistema |
| **VS Code** | Superficie única donde convergen herramientas heterogéneas mediante extensiones | **AthenaStudio** — es literalmente su Charter |
| **Obsidian** | Grafo de conocimiento personal: notas enlazadas, durables, del propio autor | **`AthenaLab/identity/`**, parcialmente y de forma manual |
| **Notion** | Espacio de trabajo unificado: documentos + bases de datos + workflows | Repartido entre Studio (workflows) y Lab (registro) |
| **GitHub** | Sustrato de colaboración y historia: quién cambió qué, cuándo y por qué, de forma inmutable | **AthenaLab** — es git, y su disciplina append-only es explícita |
| **Windows / macOS** | Gestión de recursos, identidad de usuario, persistencia, ciclo de vida de procesos | Repartido: ciclo de vida en Framework, identidad en Lab, operación en Studio |
| **Microsoft 365 / Google Workspace** | Capa de identidad y continuidad que atraviesa aplicaciones distintas | **Nadie** |

**Observación:** los dos roles que **ningún sistema del ecosistema ocupa** son *plano de control transversal* (Kubernetes) y *capa de identidad y continuidad entre aplicaciones* (Workspace).

Ambos coinciden con los vacíos de §4: continuidad, retroalimentación y visión multi-caso.

**Advertencia epistémica:** una analogía **no es evidencia**. Que ningún sistema ocupe el rol de "plano de control" puede significar que falta, o que un ecosistema de cuatro repos con un solo operador no lo necesita. La evidencia disponible no distingue entre esas dos lecturas.

---

## 9. Hipótesis

Tres, mutuamente excluyentes. Cada una con su criterio de falsación.

### H-OS1 — AthenaOS es el circuito de retroalimentación y continuidad

**Enunciado:** AthenaOS es lo que cierra el ciclo del Charter — feedback post-publicación → mejora de Knowledge → continuidad de identidad a través de los casos.

- **La confirmaría:** que Framework, AKP, Studio y Lab declaren cada uno, en su propia documentación, que el ciclo no les pertenece. **Parcialmente cumplido ya** (§4.1).
- **La debilitaría:** que Framework v2 absorba el circuito como `[Posible cambio de arquitectura]` propio — **cosa que su roadmap ya contempla**.
- **La refutaría:** que se demuestre que el ciclo se cierra sin ningún componente nuevo, solo con convenciones de Lab y decisiones humanas.
- **Estado: PROVISIONAL.** Es la hipótesis con más evidencia y también la que Framework ya reclama.

### H-OS2 — AthenaOS es la capa de memoria e identidad del operador

**Enunciado:** AthenaOS es el "segundo cerebro" — la capa durable que hoy vive incompleta en `AthenaLab/identity/` y desconectada de `AthenaFramework/knowledge/voice/`.

- **La confirmaría:** evidencia de que la identidad del operador debe influir en el razonamiento editorial, y que ningún sistema puede proveerla.
- **La debilitaría:** que `identity/` resulte suficiente como convención manual.
- **La refutaría:** que `knowledge/profiles|voice/` de Framework ya cubra el rol y solo falte poblarlo.
- **Estado: UNKNOWN.** `identity/` se autodenomina *"la capa durable del segundo cerebro"*, pero **ningún documento declara que deba conectarse con Framework**. La conexión es una inferencia, no evidencia.

### H-OS3 — AthenaOS no debe existir

**Enunciado:** los cuatro vacíos de §4 son alcance de Framework v2 y de convenciones de Lab. Crear un quinto sistema añadiría coordinación sin resolver nada.

- **La confirmaría:** que los cuatro vacíos aparezcan ya reclamados en `ATHENA_V2_ROADMAP.md`. **Tres de los cuatro lo están** (§4.1, §4.2, §4.3 figuran en *Future Research* o en el backlog G17/G18).
- **La debilitaría:** evidencia de que un vacío no puede resolverse dentro de un sistema existente sin violar su propio Charter.
- **La refutaría:** que un vacío requiera, demostrablemente, un dueño que ningún Charter existente permita.
- **Estado: PROVISIONAL, y con más soporte documental del que resulta cómodo.** La regla del propio encargo — *"si la respuesta es «nada», AthenaOS no debería existir"* — obliga a mantenerla viva.

---

## 10. Lo que AthenaOS NO es

Derivado de los Non-Goals ya declarados. Ninguna de estas responsabilidades puede heredarse sin violar un Charter existente:

| AthenaOS no es | Por qué | Fuente |
|---|---|---|
| Un motor de razonamiento editorial | Es Framework, y su Core Principle lo declara inmutable | Framework Charter |
| Un generador de contenido | *"AKP nunca escribe artículos ni contenido editorial"* aplica igual a cualquier sistema fuera de Framework | AKP Non-Goal 1 |
| Un adquiridor de conocimiento | Es AKP, enteramente | AKP Charter §4 |
| Una interfaz de operación | Es Studio: *"la única pieza cuyo propósito entero es la experiencia del operador"* | Studio Charter |
| Un archivo de evidencia | Es Lab: *"se usa, y se registra cómo se usó"* | Lab README |
| Un sistema que publique por su cuenta | *"The AI never publishes… This principle is immutable"* | Framework Charter |
| Un reemplazo de ninguno de los cuatro | Ninguno declara estar incompleto de forma que otro sistema deba absorberlo | Los 4 Charters |
| Un orquestador de los orquestadores | Framework Core ya es mediador; Studio ya orquesta los cuatro. **Un tercer nivel no tiene evidencia** | FOUNDATIONS Cap. 2 · Studio Charter |

---

## 11. Conclusiones

**1. El concepto existe; el sistema no.** *"Editorial Operating System"* está en el Charter de Framework desde el origen, describiendo **en qué debe convertirse Framework**, no un sistema aparte. `grep` sobre los cuatro repos: cero ocurrencias de "AthenaOS".

**2. Hay cuatro vacíos reales y documentados** (§4): el cierre del feedback, el mantenimiento de vigencia del Knowledge, la evolución de la identidad editorial, y la visión multi-caso. Los cuatro están confirmados por la propia documentación de los sistemas que declaran no poseerlos.

**3. Tres de los cuatro ya están reclamados por Framework v2.** Feedback post-publicación, versionado de voz y el circuito completo figuran en *Future Research* de `ATHENA_V2_ROADMAP.md`; G17 y G18 están en su backlog. **La pregunta no es si los vacíos existen — es si requieren un sistema nuevo o son alcance de v2.** Esa pregunta es **UNKNOWN**, y ningún documento del corpus la responde.

**4. El único vacío que ningún sistema reclama es la visión multi-caso** (§4.4, capacidad 27). También es el que menos evidencia documental tiene: una sola observación indirecta (G-05).

**5. El centro gravitacional es el conocimiento**, con evidencia explícita y triple confirmación. Si AthenaOS existiera, la evidencia sugiere que debería girar alrededor de la **continuidad del conocimiento en el tiempo** — no de la operación, ni del contenido, ni de la observabilidad.

**6. Existe un patrón transversal sin nombre ni dueño** (§7): estado epistémico + procedencia + append-only, implementado cuatro veces de forma independiente. Es el hallazgo conceptual más sólido de este Discovery. **Que sea la identidad de AthenaOS es UNKNOWN** — podría ser, simplemente, el principio transversal que falta registrar en Framework junto a *Never Fail Silently* y *Decision Boundary*.

**7. Aplicando la regla del propio encargo.** *"Si elimináramos AthenaOS, ¿qué dejaría de existir?"* — La respuesta honesta con la evidencia actual: **hoy, nada, porque AthenaOS no existe y el ecosistema opera.** Lo que dejaría de existir es la posibilidad de que alguien **posea** los cuatro vacíos. Pero tres de ellos ya tienen un dueño candidato declarado.

> **Veredicto de este Discovery: la existencia de AthenaOS como sistema separado no está justificada por la evidencia disponible — y tampoco está refutada. Estado: UNKNOWN.**
>
> Lo que **sí** está establecido es que los cuatro vacíos son reales. Lo que falta es una decisión de propiedad, no un sistema nuevo.

---

## 12. Preguntas abiertas

| # | Pregunta | Clasificación | Qué decisión desbloquea |
|---|---|---|---|
| **Q-24** | ¿Los cuatro vacíos de §4 son alcance de Framework v2 o requieren un dueño nuevo? | **Crítica** | La existencia misma de AthenaOS. **Solo Framework puede responderla** |
| **Q-25** | ¿Quién mantiene la vigencia de un `KnownFact` ya aceptado? AKP cubre la entrada; nadie el envejecimiento | **Crítica** | El alcance real de AKP (D-23) |
| **Q-26** | ¿`AthenaLab/identity/` y `AthenaFramework/knowledge/voice|profiles/` deben relacionarse? | **Crítica** | H-OS2 por completo |
| **Q-27** | ¿Es la memoria un activo del ecosistema? Ningún documento lo declara | **Crítica** | El centro gravitacional (§6) |
| **Q-28** | El patrón *estado epistémico + procedencia + append-only*: ¿principio transversal a registrar en Framework, o dominio de un sistema propio? | **Importante** | §7, y posiblemente la identidad de AthenaOS |
| **Q-29** | ¿Qué significa "AthenaOS" para el stakeholder? El término no existe en el corpus | **Crítica** | Todo lo anterior. **Es la única pregunta que este Discovery no puede responder con evidencia** |
| **Q-30** | ¿El ecosistema necesita visión multi-caso, o es una necesidad proyectada? Un solo dato indirecto (G-05) | **Importante** | §4.4 |
| **Q-31** | ¿Un ecosistema de 4 repos con un operador necesita un plano de control? | **Interesante** | §8 — no expandir hasta que suba su impacto |

---

## 13. Separación explícita

- **Este documento no diseña.** No hay arquitectura, componentes, APIs ni tecnologías. Donde apareció la tentación, quedó como pregunta en §12.
- **No modifica ningún repositorio.** Framework, Knowledge, Lab y los documentos protegidos de Studio quedan intactos.
- **No hereda ninguna responsabilidad.** §10 enumera lo que AthenaOS no puede ser sin violar un Charter existente.
- **No abre RFC ni ADR.**
- **Q-29 es la pregunta que bloquea a las demás.** Este Discovery estableció qué vacíos existen en el ecosistema. **No puede establecer qué tenía el stakeholder en mente al nombrar AthenaOS**, porque esa información no está en ningún documento.
