# Athena — Roadmap de Ecosistema

> ## ⚠ CORRECCIÓN — 2026-07-19: la premisa de la Fase 1 está refutada
>
> Este roadmap se escribió **sin haber consultado el repo de AthenaFramework**, que estaba montado y accesible. La lectura directa (registrada en [`docs/research/DISCOVERY_LOG.md`](../docs/research/DISCOVERY_LOG.md) DL-001) refuta su premisa central.
>
> **Lo que este documento afirma:** *"Athena ya genera contenido real y coherente entre formatos; lo que no hace es conservarlo."*
>
> **Lo que es cierto:** Framework **sí conserva**. `CURRENT_STATE.md` de AthenaFramework declara: *"Fase 'Operationalization' iniciada en Spike-013 (persistencia real), continuada en Spike-014 (Publish) y Spike-015 (Execution Trace & Observability). Los 9 pasos de ADR-0010 tienen instanciación real y trazabilidad de punta a punta."*
>
> **Cuatro de las cinco prioridades de §2.2 ya están implementadas:**
>
> | Prioridad | Estado real |
> |---|---|
> | 1. Persistent Editorial Case | **Implementado** — Framework Spike-013 |
> | 2. Publish (Step 9) | **Implementado** — Framework Spike-014, con Approval Gate real |
> | 3. `IEditorialCaseRepository` | **Implementado** — Framework Spike-013 (falta solo confirmarlo contra PostgreSQL real: falta entorno, no código) |
> | 4. Observability | **Implementado** — Framework Spike-015 |
> | 5. Segundo proveedor LLM | **Pendiente** — única de las cinco que sobrevive intacta |
>
> Además, **Framework ya usa el nombre "Operationalization"** para su propia fase, con un alcance distinto. Y `ATHENA_V2_ROADMAP.md` existe desde el 2026-07-16, dos días antes de que se escribiera este documento.
>
> **Qué sobrevive:** el hallazgo de que un rechazo en etapa de contenido deja el caso sin salida (`E-S2-04`, `E-S2-25`) **es real y no lo cubre Spike-014** — el propio v2 roadmap de Framework lo registra como *"Abstracción general de Resume"*, clasificado `[Expansión]`. Studio y Framework encontraron la misma brecha por separado.
>
> **Este documento no se reescribe.** Fue aprobado por el stakeholder y la decisión de replantear la fase es suya. La nota queda para que nadie ejecute §2.2 sin leer DL-001 primero. La pregunta abierta que lo reemplaza es **Q-19: ¿cuál es la fase siguiente real del ecosistema?**

## Propósito

Ordenar las grandes piezas de **los cuatro sistemas de Athena** (Core/Framework, Studio, AKE, AthenaLab) en una sola línea de tiempo. Existe porque Spike-002 produjo evidencia que cruza los cuatro repos, y ningún roadmap por repo puede ordenarla sin contradecir a los demás.

**Relación con los roadmaps por repo:** este documento es el **superior**. `AthenaStudio/planning/roadmap.md` queda subordinado — sus fases siguen siendo válidas, pero su orden lo dicta este documento. Los roadmaps de Framework, AKE y AthenaLab **todavía no están reconciliados con este** (ver §6).

## Nota de ubicación

Este archivo vive en el repo de Studio **por accidente de acceso, no por propiedad**: es el único repo montado en la sesión donde se escribió. Un roadmap de ecosistema no le pertenece a Studio. Mover o duplicar según se decida — la ubicación es provisional; el contenido no.

## No incluye

- Diseño, entidades, contratos o mecanismos → ninguna sección propone implementación.
- Decisiones cerradas → `adr/` del repo correspondiente. **Ningún ADR se abre desde aquí.**
- Tareas puntuales → `backlog.md` de cada repo.

---

## 1. Dónde estamos

**Fase 0 — Discovery: cerrada.** Documentada en `docs/product/ATHENA_EDITORIAL_PACKAGE_DISCOVERY_REVIEW.md`.

Resultado en una línea: **Athena ya genera contenido real y coherente entre formatos; lo que no hace es conservarlo.**

Dos hallazgos de Spike-002 sostienen todo el orden que sigue:

- **C14** — Framework v1 produce contenido real end-to-end, con un proveedor LLM real, sin Studio y sin AKE.
- **C15** — un rechazo en etapa de contenido deja el caso en `Lifecycle.Retrying` sin camino de reanudación. En la corrida real, **2 de 5 derivaciones quedaron inaccesibles: 40% del Package, perdido.**

Un sistema que genera bien y no conserva nada no tiene un problema de generación.

---

## 2. Fase 1 — Operationalization Phase

### 2.1 Premisa

> El siguiente problema a resolver **no es generación, sino convertir una ejecución de Athena en un activo editorial persistente, auditable y reutilizable.**

Hoy una corrida de Athena es un evento: ocurre, imprime, y se desvanece. Nada de lo que Spike-002 produjo sobrevive fuera de un archivo Markdown escrito a mano por quien corrió el experimento. Mientras eso siga así:

- **Persistente** — no se puede retomar un caso rechazado, ni volver a un Package producido ayer.
- **Auditable** — la evidencia acompañante (fuentes, hechos, confianza, decisiones humanas) que el Editorial Execution Contract exige no tiene dónde vivir.
- **Reutilizable** — un Editorial Core que costó 20 minutos de preparación de conocimiento se tira a la basura al terminar la corrida (C12: refrescar no es más barato que crear).

Ninguna mejora de generación arregla esto, y toda mejora de generación se pierde igual.

### 2.2 Prioridades, en orden

| # | Capacidad | Qué desbloquea | Sistema |
|---|---|---|---|
| **1** | **Persistent Editorial Case** | Que un caso exista después de la corrida. Precondición de todo lo demás. | Athena Core (v2) |
| **2** | **Publish (Step 9)** | Que un caso llegue a un estado terminal deliberado. Sin esto, "activo editorial" no tiene punto final. | Athena Core (v2) |
| **3** | **`IEditorialCaseRepository`** | El puerto por el que el caso se conserva, sin que Core adopte una decisión de persistencia concreta. | Athena Core (v2) |
| **4** | **Observability** | Que la ejecución sea legible sin leer stdout. Hoy toda la traza de Spike-002 se leyó a mano. | Athena Core (v2) + Studio |
| **5** | **Segundo proveedor LLM** | Separar "el razonamiento de Athena funciona" de "Gemini escribe bien". | Athena Core (v2) |

### 2.3 Por qué ese orden

**1 antes que todo:** un caso que no persiste no puede publicarse, ni auditarse, ni observarse a lo largo del tiempo. Es la única prioridad sin la cual las otras cuatro no significan nada.

**2 antes que 3:** Publish es lo que convierte una ejecución en un *activo*. Un caso persistido que nunca alcanza un estado terminal deliberado es un registro, no un activo editorial. Publish define **qué se está conservando**; el repositorio define **cómo**. El qué precede al cómo.

> **Riesgo de orden, declarado y no resuelto:** poner Publish (2) antes del repositorio (3) implica que la primera implementación de Publish persistirá a través de algún mecanismo provisional. Es un costo aceptado conscientemente, no un descuido — pero si ese mecanismo provisional endurece, el punto 3 llega tarde. Vigilarlo es parte de la fase.

**4 después de 1-3:** la observabilidad observa algo. Antes de que el caso persista y tenga estados terminales, no hay sujeto que observar.

**5 último, y no por poco importante:** **todo Spike-002 corrió sobre un único proveedor (Gemini)**. Cada hallazgo sobre calidad generativa está confundido con esa variable (H5 del Discovery Review). Un segundo proveedor es lo que separa una propiedad de Athena de una propiedad de Gemini. Va quinto porque mejora la **confianza en los hallazgos**, no el problema del activo — pero es la prioridad que más barato sale postergar y más caro sale nunca hacer.

### 2.4 Invariantes de la fase

Restricciones del stakeholder. Cualquier trabajo que las rompa está fuera de fase, aunque funcione.

1. **Core sigue siendo mediador/orquestador.** La persistencia no lo convierte en dueño del trabajo de los Engines.
2. **Ningún Engine conoce el estado completo de otro Engine.**
3. **Editorial Case pertenece a Athena Core.** No a Studio, no a un adapter, no a la capa de persistencia.
4. **Human-in-the-loop es una transición de estado.** Publish ocurre *porque* un humano decidió, nunca automáticamente ni por omisión.

> **Riesgo principal de la fase, declarado por adelantado:** un Editorial Case persistido es un **atractor natural** para que los Engines empiecen a leerse el estado entre sí — es exactamente el lugar donde el invariante 2 se rompe sin que nadie lo note, porque romperlo resulta cómodo. Nombrarlo ahora es más barato que descubrirlo después.

### 2.5 Fuera de alcance, explícitamente

- **Diseñar cómo se implementa el Editorial Package.** El Package es el objetivo de producto; **no es el objeto de esta fase**.
- Modificar AthenaFramework **v1** — sigue congelado. Todo lo anterior es alcance de una futura **v2**, sin diseñar.
- Tocar RFC-0002, las Hipótesis A/B/C, o cualquier cosa de Spike-001.
- Abrir cualquier ADR.
- Elegir motor de persistencia, esquema, stack o formato de telemetría.
- Resolver las 18 preguntas abiertas del Product Definition (P1-P18).

### 2.6 Qué cierra la fase

La Operationalization Phase termina cuando **una corrida de Athena sobrevive a su propia ejecución**: un caso que se puede recuperar, cuyo estado terminal fue decidido por una persona, cuya evidencia acompañante está completa, y cuya traza se puede leer sin haber estado presente cuando corrió.

No termina cuando el código compile ni cuando los tests pasen — esos ya pasan hoy y el caso se pierde igual.

---

## 3. Fase 2 — Editorial Package (candidata, no comprometida)

Con la Fase 1 cerrada, recién ahí tiene sentido preguntar **qué capacidades del Editorial Package justifican una RFC**. No antes: hoy no habría dónde persistir un Package aunque se decidiera construirlo.

Esta fase **no está planificada**. Es un marcador. Su contenido saldrá de las 18 preguntas abiertas (P1-P18) y de la evaluación humana pendiente, no de este documento.

**Precondición dura, sin excepción:** la evaluación humana pendiente (§0 del Discovery Review — Sección 4 de la validación, Secciones 7.3/7.4 de los Casos 1A/1B) debe estar completa. **El Package no puede justificar una RFC mientras su afirmación central — que le ahorra trabajo al creador — siga sin un solo punto de dato.**

---

## 4. Fases heredadas del roadmap de Studio

Siguen siendo válidas y **se reordenan detrás de la Fase 1**, porque todas asumen un caso que persiste:

| Fase (Studio) | Estado tras este roadmap |
|---|---|
| Editorial Orchestration — primer ciclo completo | **Pausada.** Spike-001 sigue pausado, no cerrado. RFC-0002 intacto. |
| Human Gate UX completo | Detrás de Operationalization — un gate sobre un caso que no persiste no es resoluble más tarde. |
| Archivado automático en AthenaLab (ADR-0002) | Detrás de Operationalization — archivar exige un estado terminal, que es la prioridad 2. |
| Integración con AKE | **Sigue bloqueada externamente.** Sin cambios. C12/C13 le agregan alcance (mantener hechos vigentes), no la desbloquean. |
| Experiencia unificada | Sin cambios — sigue siendo el objetivo del Charter. |

---

## 5. Dependencias externas

- **Framework v2 no existe ni tiene fecha.** Las prioridades 1-3 y 5 son suyas. Este roadmap las declara; no puede ejecutarlas ni comprometerlas.
- **AKE sigue sin RFC de arquitectura.** Bloqueo sin cambios.
- **Proveedor LLM real con cuota resuelta** — precondición operativa, no detalle (C19: tres fallos de credencial encadenados antes de lograr una corrida).
- **La evaluación humana pendiente** es una dependencia sobre una sola persona, y bloquea la Fase 2 por completo.

---

## 6. Deuda de este roadmap

Declarada para que no se lea como más firme de lo que es:

1. **Solo un repo estaba montado cuando se escribió.** Framework, AKE y AthenaLab **no fueron leídos** — sus roadmaps propios no están reconciliados con este. Es un roadmap de ecosistema escrito desde un solo vértice.
2. **Las prioridades 1-5 llegaron como decisión del stakeholder**, no derivadas de este análisis. Aquí se justifica su orden y se declaran sus riesgos; no se validaron de forma independiente.
3. **Ninguna prioridad tiene estimación.** Deliberado: estimar alcance de una v2 que no existe sería inventar.

Este roadmap se revisa cuando (a) Framework abra su v2, (b) AKE publique su RFC, o (c) la evaluación humana pendiente se complete. No cuando alguien termine una tarea.
