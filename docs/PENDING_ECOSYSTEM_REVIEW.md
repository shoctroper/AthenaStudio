# Pending Ecosystem Review

- **Propósito:** registrar ideas surgidas durante el análisis **sin desarrollarlas**. AthenaStudio está en PAUSED; ninguna idea nueva se convierte en RFC, ADR, arquitectura ni capacidad hasta que AthenaOS defina el ecosistema.
- **Formato fijo por entrada:** Idea · Evidencia · Impacto esperado · Proyecto propietario (si puede inferirse) · Estado.
- **Estado de todas las entradas:** `Pending Ecosystem Review`.
- **Regla:** este documento **no argumenta a favor de ninguna idea**. Registra que existe y quién probablemente debería decidirla.

## Research Graph

| Relación | Documentos |
|---|---|
| **Depende de** | `research/EVIDENCE_INDEX.md`, `research/EPISTEMIC_REVIEW.md`, `research/ATHENA_OS_DISCOVERY.md` |
| **Amplía** | Nada |
| **Contradice** | Nada |
| **Reemplaza** | Nada |
| **Bloquea** | Nada |
| **Desbloquea** | La revisión de ownership que AthenaOS debe hacer |

**Historial:** creado 2026-07-19, al entrar Studio en PAUSED.

---

## PER-01 — El patrón transversal sin nombre

- **Idea:** existe un mecanismo implementado **cuatro veces de forma independiente** en el ecosistema: *una afirmación nunca se guarda sin su estado epistémico y su procedencia, y nunca se sobrescribe.* No tiene nombre ni dueño en ningún glosario.
- **Evidencia:** `KnownFact` (`TrustTier`/`TemporalValidity`/`Provenance`, Framework) · `CandidateFact` (`Confidence`/`ReviewReadiness`/`Provenance`/`PredecessorCandidateIds`, AKP) · entradas de `identity/` (4 estados epistémicos + campo `Fuente` obligatorio, Lab) · afirmaciones documentales (Verified/Provisional/Unknown, los 4 repos). Contrasta con *Never Fail Silently* y *Decision Boundary*, que **sí** están registrados en `docs/architecture/principios-transversales.md` de Framework.
- **Impacto esperado:** podría ser el principio transversal que falta registrar, o el dominio de AthenaOS. No se sabe cuál.
- **Proyecto propietario:** **AthenaFramework** si es un principio transversal · **AthenaOS** si es un dominio. **Sin determinar.**
- **Estado:** `Pending Ecosystem Review`

## PER-02 — Las dos capas de identidad no se conocen

- **Idea:** `AthenaLab/identity/` y `AthenaFramework/knowledge/voice|profiles/` son dos capas de identidad del operador, en dos repos, **sin una sola referencia cruzada en ninguno de los dos**.
- **Evidencia:** `AthenaLab/identity/README.md` se autodenomina *"la capa durable del segundo cerebro"*. `AthenaFramework/ATHENA_V2_ROADMAP.md` lista *"Versionado de voz/estilo editorial a lo largo del tiempo… nada modela la evolución de la Voz/Storytelling en sí"* como `[Posible cambio de arquitectura]`. Ninguno menciona al otro.
- **Impacto esperado:** si deben conectarse, afecta al modelo de Knowledge de Framework y a la convención de Lab.
- **Proyecto propietario:** **AthenaLab + AthenaFramework**, conjuntamente. Ninguno puede decidirlo solo.
- **Estado:** `Pending Ecosystem Review`

## PER-03 — Nadie mantiene la vigencia de un `KnownFact` ya aceptado

- **Idea:** AKP cubre la **entrada** del conocimiento (fuentes → `CandidateFacts` → revisión humana). **Nadie cubre su envejecimiento.**
- **Evidencia:** confirmado de forma independiente desde dos repos. Studio: E-S2-10 (1A con hechos 2023 y 1B con hechos 2026 puntuaron **ambos 1.00** con utilidad real muy distinta) y E-S2-12 (refrescar cuesta ~15-20 min, igual que crear ~20-25 min, y nada reduce ese costo con el tiempo). Framework: hallazgo 3 de Spike-016 — *"`TemporalValidity` no filtra nada todavía; un `KnownFact` `Deprecated` con `ValidUntil` vencido sigue llegando íntegro a Evidentiary"*. Framework G17 lo tiene en backlog como `[Posible cambio de arquitectura]`.
- **Impacto esperado:** alto. El conocimiento es el activo declarado del ecosistema (*"The knowledge base should become the project's greatest asset"*), y su mantenimiento no tiene dueño.
- **Proyecto propietario:** **AthenaKnowledge**, probablemente — pero su Charter §7 acota el alcance a la adquisición, no al mantenimiento posterior.
- **Estado:** `Pending Ecosystem Review`

## PER-04 — La coordinación de las N derivaciones podría ser innecesaria

- **Idea:** Studio tenía asignada la responsabilidad de coordinar las derivaciones de un Package para mantenerlas consistentes. La evidencia sugiere que la consistencia **aparece sola**.
- **Evidencia:** E-S2-20 + E-S2-28 — cinco ejecuciones completas e independientes de `RunAsync`, **sin ningún mecanismo de estado compartido** (por instrucción explícita), produjeron Angle y los 7 Claims **idénticos**. Registrado como conclusión no extraída en `research/EPISTEMIC_REVIEW.md` G-02.
- **Impacto esperado:** si se confirma, elimina una capa entera del alcance previsto de Studio. Si se refuta con Knowledge más ambiguo, la capa vuelve.
- **Proyecto propietario:** **AthenaStudio** — pero está en PAUSED, y la verificación requiere una corrida (RB-06), no una decisión.
- **Estado:** `Pending Ecosystem Review`

## PER-05 — El costo de Knowledge se amortiza entre formatos

- **Idea:** las 5 derivaciones del Package reutilizaron los mismos 7 `KnownFacts`. Un solo costo de preparación (~20 min) se repartió entre 5 piezas en vez de 1. **Es el argumento cuantitativo más fuerte a favor del Package que existe, y nadie lo formuló nunca.**
- **Evidencia:** E-S2-06, E-S2-12, E-S2-28. Registrado como conclusión no extraída en `research/EPISTEMIC_REVIEW.md` G-05. **Ningún documento del corpus lo menciona como ventaja.**
- **Impacto esperado:** medio-alto. Podría cambiar cómo se justifica el Package — de "coherencia entre formatos" a "amortización del activo caro".
- **Proyecto propietario:** **AthenaStudio** (producto). Pendiente hasta que exista la evaluación humana.
- **Estado:** `Pending Ecosystem Review`

## PER-06 — El sistema de fidelidad es estructuralmente incapaz de cubrir Publishing Metadata

- **Idea:** que Quality Review no cubra CTA, hashtags ni ideas visuales **no es una omisión de cobertura sino un límite de diseño**: el sistema mide fidelidad *contra Claims*, y esos campos no derivan de ningún Claim. Ampliar su alcance no lo resolvería sin un mecanismo distinto.
- **Evidencia:** E-S2-24 — el CTA del podcast prometió *"nuestro repositorio en GitHub"*, recurso inexistente y no respaldado por ningún `KnownFact`, sin que nada lo detectara. Registrado como conclusión no extraída en `research/EPISTEMIC_REVIEW.md` G-03.
- **Impacto esperado:** alto — es la única fuga de confianza concreta del corpus, y toca la capa que más directamente ve el público.
- **Proyecto propietario:** **AthenaFramework** (el sistema de fidelidad es suyo). No figura en su v2 roadmap.
- **Estado:** `Pending Ecosystem Review`

## PER-07 — Ningún sistema modela el cuerpo de trabajo a lo largo del tiempo

- **Idea:** todo el ecosistema está modelado **por caso**. Nada modela qué temas cubrió el creador, qué hechos reutiliza, cómo evolucionó su ángulo.
- **Evidencia:** `EditorialCase` es la unidad de Framework; una carpeta es la unidad de Lab; `cases/INDEX.md` es un índice manual append-only. Es el único de los cuatro vacíos de `research/ATHENA_OS_DISCOVERY.md` §4 que **ningún sistema reclama** — y también el de menor evidencia (una observación indirecta, G-05).
- **Impacto esperado:** desconocido. Podría ser una necesidad real o una proyección.
- **Proyecto propietario:** **UNKNOWN.** Candidato natural a AthenaOS, sin evidencia que lo confirme.
- **Estado:** `Pending Ecosystem Review`

## PER-08 — Falta un principio de consistencia documental

- **Idea:** el ecosistema tiene disciplina para **producir** documentos y ninguna para mantenerlos **coherentes entre sí**. Es la única brecha metodológica que no incumple ningún principio, porque el principio no existe.
- **Evidencia:** `research/METHODOLOGY_AUDIT.md` §7.4. Cinco contradicciones reales abiertas, tres definiciones centrales divergidas, y dos documentos que describían estados inexistentes hasta esta pasada. El caso C-01 (Charter vs. disciplina de AthenaLab, resuelto por ADR-0002) demuestra que **el mecanismo existe** — se usó una sola vez.
- **Impacto esperado:** medio, acumulativo. Afecta a los cuatro repos por igual.
- **Proyecto propietario:** **UNKNOWN.** Es una regla de gobierno del ecosistema, no de un repo.
- **Estado:** `Pending Ecosystem Review`

## PER-09 — La Falsification Strategy debería ser obligatoria

- **Idea:** Spike-001 diseñó una estrategia de falsación con rigor poco común y **no la ejecutó**. Sin un mecanismo que la haga obligatoria, es probable que vuelva a ocurrir.
- **Evidencia:** `research/EPISTEMIC_REVIEW.md` M-01. El work package advertía literalmente contra el error que después se cometió: *"no limitarse a construir cada hipótesis y observar pasivamente si funciona"*.
- **Impacto esperado:** medio. Afecta la validez de todo Spike futuro del ecosistema.
- **Proyecto propietario:** **UNKNOWN** — probablemente regla de gobierno, no de un repo.
- **Estado:** `Pending Ecosystem Review`

## PER-10 — El protocolo de evidencia de tres ejes se abandonó sin declararlo

- **Idea:** el tercer eje obligatorio (*"¿cómo cambia esto la capacidad de producir mejores guiones?"*) se incorporó para vigilar el riesgo de construir arquitectura elegante sin valor demostrado, y **Spike-002 no lo aplicó** — el Spike donde el eje de producto era el tema central.
- **Evidencia:** `research/EPISTEMIC_REVIEW.md` M-03. Ningún documento registra el abandono.
- **Impacto esperado:** bajo hoy, alto si se retoman los Spikes sin recuperarlo.
- **Proyecto propietario:** **AthenaStudio** (es su protocolo). Pendiente hasta salir de PAUSED.
- **Estado:** `Pending Ecosystem Review`

## PER-12 — Colisión de nombre: "AthenaStudio" designa hoy dos productos distintos

> **Nota de procedencia:** detectado el 2026-07-19 durante la verificación de integridad, minutos después de PER-11. `AthenaKnowledge/docs/integration/athena-studio/PRD.md` (Draft, fechado 2026-07-18) **no existía** al inicio de la jornada. **No fue creado ni modificado desde esta sesión** — solo leído.

- **Idea:** el PRD nuevo declara: *"'AthenaStudio' reemplaza el nombre de trabajo 'Athena Creator'… Mismo producto, mismo alcance de MVP — nombre refinado."* **El nombre AthenaStudio designa ahora dos cosas materialmente distintas.**
- **Evidencia — comparación literal de ambos alcances:**

| | **AthenaStudio (repo actual)** | **AthenaStudio (PRD nuevo en AKP)** |
|---|---|---|
| Definición | *"el entorno operativo desde el cual un creador usa todo el ecosistema"* | *"Idea → Video listo para grabar"*, meta 10 minutos |
| Rol declarado | *"Studio orchestrates… Studio routes. It does not think."* | Envoltorio que **omite** `Planning → Knowledge → Thinking` |
| Usuario | Operador, con Human Gates visibles | *"Mario Colli, exclusivamente"* |
| Interfaz | Su razón de ser (*"la única pieza cuyo propósito entero es la experiencia del operador"*) | *"Sin interfaz gráfica"* |
| Human Gates | *"la única pantalla alrededor de la cual Studio está construido"* | No mencionados; el Execution Contract lo declara pregunta abierta |
| Éxito | Cualitativo (Charter, Success Criteria) | *"si el resultado es mejor y más rápido que un prompt suelto, juzgado por el propio Mario al usarlo"* |

- **Impacto esperado: alto.** Tres observaciones, ninguna es objeción:
  1. **El criterio de éxito del PRD nuevo es exactamente D5** (reducción del trabajo del creador) — la dimensión que el corpus de Studio identificó como la afirmación central del producto **sin un solo dato** (`research/EPISTEMIC_REVIEW.md` E-01). El PRD nuevo la convierte en **la** métrica. Eso es coherente con la evidencia acumulada, no contrario a ella.
  2. **La meta de 10 minutos es medible contra datos que ya existen.** E-S2-06 y E-S2-12 midieron ~20-25 min solo de preparación manual de Knowledge, sin contar el pipeline. Es un punto de contraste real, ya disponible.
  3. **Dos documentos con el mismo nombre de producto y alcances incompatibles** es el escenario que la deuda de consistencia documental (PER-08) predice y que ningún principio del ecosistema cubre hoy.
- **Proyecto propietario:** **UNKNOWN.** Un PRD sobre AthenaStudio vive en el repositorio de AthenaKnowledge, describiendo un producto que consume Framework. **Es literalmente la pregunta de ownership que motivó el estado PAUSED.**
- **Estado:** `Pending Ecosystem Review`

## PER-11 — Apareció un quinto producto: "Athena Creator" *(renombrado a AthenaStudio — ver PER-12)*

> **Nota de procedencia:** detectado el 2026-07-19 durante la verificación de integridad de esta sesión. El archivo **no existía** cuando se leyó AthenaKnowledge al inicio de la jornada y apareció mientras Studio consolidaba. **No fue creado ni modificado desde esta sesión** — solo leído. Se registra porque afecta directamente al ownership que motivó el estado PAUSED de Studio.

- **Idea:** existe un `EXECUTION_CONTRACT.md` (Draft, fechado 2026-07-18) en `AthenaKnowledge/docs/integration/athena-creator/` que declara un producto nuevo y separado, **Athena Creator**, y establece que **AthenaKnowledge entra en Feature Freeze**.
- **Evidencia (citas literales del documento):**
  - *"AthenaKnowledge entra en Feature Freeze; el objetivo pasa a construir **Athena Creator** (working title), un producto separado que demuestra que AthenaKnowledge puede generar contenido significativamente mejor que un prompt tradicional."*
  - *"Athena Creator es un **envoltorio (wrapper) sobre el Athena Framework real**… Reutiliza directamente sus componentes `Context Builder`, `Prompt Builder`, y `Quality Review`."*
  - *"**no** reimplementa `EditorialRequest → Planning → Knowledge → Thinking`… las **reemplaza** con su propio par `Script Request → Knowledge Retrieval`, entrando a Athena Framework directamente en `Context Builder`."*
  - *"Esta sustitución es la decisión de producto más importante de este contrato, y **no está verificada técnicamente todavía**."*
- **Impacto esperado: alto, y en tres frentes distintos.** Se registran como observaciones, no como objeciones — el propio documento declara honestamente sus supuestos sin verificar:
  1. **Tensión con el Core Principle de Framework.** Entrar en `Context Builder` omite Planning y las 4 capacidades de Thinking — es decir, omite el razonamiento editorial. El Charter de Framework declara *"Thinking belongs to Athena. Writing belongs to the AI model"* como principio central. La evidencia de Studio es concurrente: E-S2-20 muestra que el Editorial Core (Angle + Claims) **se produce precisamente en Planning+Thinking**; sin esos pasos, no está claro qué alimentaría a `Context Builder`.
  2. **Tensión con el Approval Gate.** El contrato reconoce que *"este MVP no lo menciona como paso propio… puede que el MVP esté aceptando guiones sin aprobación humana explícita"*. Framework declara el Approval Gate **invariante inmutable y obligatorio siempre, nunca condicional** (`FOUNDATIONS.md` Cap. 10; Charter: *"This principle is immutable"*).
  3. **Solapamiento con el alcance de Studio.** Un producto que convierte una idea en un guion usando el ecosistema está muy cerca de lo que Studio existía para hacer. **Es exactamente el riesgo de ownership que motivó el estado PAUSED de Studio.**
- **Además, modifica el estado de otras entradas:** el Feature Freeze de AthenaKnowledge afecta a **PER-03** (nadie mantiene la vigencia del Knowledge) — si AKP congela features, ese vacío no se cierra desde ahí.
- **Proyecto propietario:** **UNKNOWN.** El documento vive en AthenaKnowledge pero describe un producto separado que consume Framework. Es precisamente la pregunta de ownership que AthenaOS debe resolver.
- **Estado:** `Pending Ecosystem Review`

---

## Resumen por propietario

| Propietario inferido | Entradas |
|---|---|
| **AthenaFramework** | PER-06 · PER-01 (parcial) |
| **AthenaKnowledge** | PER-03 |
| **AthenaLab + AthenaFramework** | PER-02 |
| **AthenaStudio** | PER-04 · PER-05 · PER-10 |
| **UNKNOWN / AthenaOS** | PER-07 · PER-08 · PER-09 · PER-11 · PER-12 · PER-01 (parcial) |

**Seis de las doce no tienen propietario inferible.** Las seis son transversales al ecosistema, y son exactamente el tipo de pregunta que el Discovery de AthenaOS existe para responder.

**PER-11 y PER-12 son las más urgentes, y son una sola situación vista en dos momentos:** describen trabajo **ya en curso** en otro repositorio, con dos tensiones declaradas contra invariantes de Framework y una **colisión directa de nombre y alcance con este mismo proyecto**. Las otras diez entradas son huecos; éstas dos son una colisión activa.

**Consecuencia para el estado PAUSED:** la pausa de Studio se decidió porque *"el siguiente riesgo no es técnico sino de ownership y de límites entre proyectos"*. PER-11 y PER-12 son la confirmación empírica de ese diagnóstico, aparecida el mismo día. **La pausa era correcta.**

**Ninguna entrada de este documento se desarrolla mientras Studio esté en PAUSED.**

---

**Documentos que afecta:** ninguno — es un registro terminal.
**Documentos que quedan pendientes:** todos los de la tabla anterior, hasta que AthenaOS resuelva el ownership.
