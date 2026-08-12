# Graph Report - AthenaStudio  (2026-08-12)

## Corpus Check
- 65 files · ~100,743 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 994 nodes · 1061 edges · 62 communities (60 shown, 2 thin omitted)
- Extraction: 100% EXTRACTED · 0% INFERRED · 0% AMBIGUOUS · INFERRED: 2 edges (avg confidence: 0.8)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `275d76ec`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- 4. Qué significa "publicable"
- Recorrido paso a paso
- 2. Framework (Athena Core)
- Risk Register
- 3. Epistemológicas
- AthenaOS — Discovery
- PRD — Athena Studio
- P2 — Bloquean una decisión concreta
- .GenerateAsync
- StudioGeminiGenerationProvider
- Discovery Log
- Athena Editorial Package — Discovery Review (cierre de fase)
- 2. Prioridad importante
- Documentation Audit
- Case1BKnowledgeRepository
- StudioPackageGenerationProvider
- Contradiction Analysis
- 2. Conceptos repetidos sin divergencia (pero repetidos muchas veces)
- Evidence Index — Spike-001 + Spike-002
- Case1KnowledgeRepository
- Spike-002 — Real Editorial Production Trial
- Studio.Spike001.csproj
- Pending Ecosystem Review
- Editorial Execution Contract (mínimo)
- Decision Closure Plan
- Athena — Roadmap de Ecosistema
- Spike-001: Editorial Orchestration Aggregate
- .HipotesisB_Pasos_6_a_11_Store_independiente_sin_aggregate_compartido
- Methodology Audit
- Hypothesis Status
- .HipotesisA_Pasos_6_a_11_Aggregate_sobrevive_interrupcion_y_Framework_resume
- EmptyKnowledgeRepository
- Editorial Package Validation — resultados (primera corrida real)
- Studio.Spike002.csproj
- Closure Map
- Estado actual
- Corpus Dependency Graph
- RFC-0002: ¿Hace falta un aggregate propio para Editorial Orchestration?
- AthenaStudio — Build Readiness
- AthenaStudio — Índice y mapa de navegación
- Athena Knowledge Graph (mapa textual)
- Evidence Traceability Matrix
- Research Summary — Deep Analysis Work Package 01
- Caso 1B — misma pregunta, Knowledge actualizado a 2025-2026
- Spikes — Athena Studio
- PROJECT CHARTER — Athena Studio
- RFC-0001: Protocolo de Integración Studio ↔ Framework / AKE / AthenaLab
- Editorial Package Validation — diseño experimental (extensión de Spike-002)
- Studio.Spike001.FrameworkPorts
- Arquitectura — Athena Studio
- Backlog — Athena Studio
- Caso 1 — Dominio donde el operador tiene conocimiento profundo
- Pausa de producto — ¿guion o artículo? (después del Caso 1B)
- Athena Editorial Package — concepto de producto
- .BuildDraftRequest
- .Pasos_0_a_5_Idea_cruda_hasta_Knowledge_Gap_detectado_contra_Framework_real
- ADR-0001: Modo de integración con Athena Framework
- ADR-0002: Archivado automático vs. disciplina manual de AthenaLab
- .ProposeCandidates
- Vendoring de AthenaFramework para Spike-001
- Vendoring de AthenaFramework para Spike-002

## God Nodes (most connected - your core abstractions)
1. `Contradiction Analysis` - 18 edges
2. `Recorrido paso a paso` - 18 edges
3. `StudioGeminiGenerationProvider` - 16 edges
4. `StudioPackageGenerationProvider` - 16 edges
5. `PRD — Athena Studio` - 16 edges
6. `Pending Ecosystem Review` - 15 edges
7. `AthenaOS — Discovery` - 15 edges
8. `Case1BKnowledgeRepository` - 12 edges
9. `Case1KnowledgeRepository` - 12 edges
10. `Spike-002 — Real Editorial Production Trial` - 12 edges

## Surprising Connections (you probably didn't know these)
- `EmptyKnowledgeRepository` --implements--> `IKnowledgeRepository`  [EXTRACTED]
  planning/spikes/0001-editorial-orchestration-aggregate/src/FrameworkPorts/EmptyKnowledgeRepository.cs →   _Bridges community 32 → community 14_
- `Case1KnowledgeRepository` --implements--> `IKnowledgeRepository`  [EXTRACTED]
  planning/spikes/0002-real-editorial-production-trial/src/Case1KnowledgeRepository.cs →   _Bridges community 14 → community 19_
- `StudioGeminiGenerationProvider` --implements--> `IGenerationProvider`  [EXTRACTED]
  planning/spikes/0002-real-editorial-production-trial/src/StudioGeminiGenerationProvider.cs →   _Bridges community 8 → community 9_
- `StudioPackageGenerationProvider` --implements--> `IGenerationProvider`  [EXTRACTED]
  planning/spikes/0002-real-editorial-production-trial/src/StudioPackageGenerationProvider.cs →   _Bridges community 8 → community 15_

## Import Cycles
- None detected.

## Communities (62 total, 2 thin omitted)

### Community 0 - "4. Qué significa "publicable""
Cohesion: 0.05
Nodes (43): 0. Qué cambió y por qué esto es Discovery y no Diseño, 1. Qué es un Athena Editorial Package, 2.1 Editorial Core, 2.2 Format Derivation, 2.3 Publishing Metadata, 2.4 Resumen comparativo, 2. Editorial Core / Format Derivation / Publishing Metadata, 3. Qué necesita cada formato (+35 more)

### Community 1 - "Recorrido paso a paso"
Cohesion: 0.05
Nodes (40): Bitácora de evidencia — Spike-001, Estado de las hipótesis A/B/C hasta este punto, Estado de las hipótesis A/B/C hasta este punto, Estado de las hipótesis A/B/C hasta este punto, Etapa 1 — Scaffolding neutral (pasos 0-5 del escenario), Etapa 2 — Hipótesis A (pasos 6-11 del escenario), Etapa 3 — Hipótesis B (mismos pasos 6-11, para comparar contra Etapa 2), Evidencia observada (+32 more)

### Community 2 - "2. Framework (Athena Core)"
Cohesion: 0.05
Nodes (41): 1. Producto, 2. Framework (Athena Core), 3. Studio, 4. AKE, 5. AthenaLab, 6. Lectura general, 7.1 Decisiones ya tomadas — ¿siguen vigentes?, 7.2 Decisiones que la evidencia posterior puso en duda (+33 more)

### Community 3 - "Risk Register"
Cohesion: 0.05
Nodes (37): 1. Producto, 2. Arquitectura, 3. Conocimiento, 4. LLM, 5. Experiencia de usuario, 6. Persistencia, 7. Orquestación, 8. Riesgos del propio proceso de investigación (+29 more)

### Community 4 - "3. Epistemológicas"
Cohesion: 0.05
Nodes (36): 1. Metodológicas, 2. Temporales, 3. Epistemológicas, 4. Conclusiones más fuertes que su evidencia, 5. Evidencia más fuerte que su conclusión, 6. Resumen, E-01 — Se asume que el Package tiene valor, y esa es la premisa de toda la cadena posterior, E-02 — Se asume que la fidelidad importa, sin haber verificado que a alguien le importe (+28 more)

### Community 5 - "AthenaOS — Discovery"
Cohesion: 0.07
Nodes (27): 10. Lo que AthenaOS NO es, 11. Conclusiones, 12. Preguntas abiertas, 13. Separación explícita, 1. Historia, 2.1 ¿Qué hace AthenaFramework?, 2.2 ¿Qué hace AthenaKnowledge (AKP)?, 2.3 ¿Qué hace AthenaStudio? (+19 more)

### Community 6 - "PRD — Athena Studio"
Cohesion: 0.08
Nodes (26): 10. Criterios de aceptación del MVP, 11. Supuestos y dependencias, 12. Métricas de éxito, 13. Matriz de riesgo, 14. Estimación, 1. Producto, 2. Actores, 3. Problema que resuelve (+18 more)

### Community 7 - "P2 — Bloquean una decisión concreta"
Cohesion: 0.08
Nodes (25): Ideas sin evidencia suficiente, registradas aquí por regla del encargo, Next Discovery Questions, P0 — Bloquean todo lo demás, P1 — Bloquean una fase, P2 — Bloquean una decisión concreta, P3 — Mejoran la confianza, Q-01 — ¿El Package le ahorra trabajo real a un creador?, Q-02 — ¿Qué pasa cuando un humano resuelve un Approval Gate? (+17 more)

### Community 8 - ".GenerateAsync"
Cohesion: 0.08
Nodes (20): Draft, DraftType, IEvaluationProvider, IGenerationProvider, CancellationToken, EvaluationOutcome, GenerationOutcome, IReadOnlyCollection (+12 more)

### Community 9 - "StudioGeminiGenerationProvider"
Cohesion: 0.09
Nodes (17): Studio.Spike002, JsonSerializerOptions, CancellationToken, GenerationOutcome, HttpClient, Prompt, Regex, string (+9 more)

### Community 10 - "Discovery Log"
Cohesion: 0.09
Nodes (22): Auditoría de consistencia posterior a DL-001, Decisiones impactadas, Decisiones impactadas, Discovery Log, DL-001 — ¿Existe una v2 de AthenaFramework?, DL-002 — ¿Existe AthenaOS?, DL-003 — ¿Qué debe ser AthenaOS?, Documentos afectados (+14 more)

### Community 11 - "Athena Editorial Package — Discovery Review (cierre de fase)"
Cohesion: 0.09
Nodes (21): 0. Advertencia de integridad — leer antes que el resto, 1. Qué pasó en Spike-002, 2.1 Sobre la unidad de producto, 2.2 Sobre el razonamiento editorial, 2.3 Sobre qué significa "publicable", 2.4 Sobre el costo real del conocimiento, 2.5 Sobre las capacidades reales de Framework v1, 2. Decisiones confirmadas (+13 more)

### Community 12 - "2. Prioridad importante"
Cohesion: 0.09
Nodes (21): 1. Prioridad crítica, 2. Prioridad importante, 3. Prioridad interesante, 4. Cierres pendientes (deuda, no investigación), 5. Archivadas — bajo impacto, no se expanden, 6. Resumen operativo, RB-01 — ¿Cuál es la fase siguiente real del ecosistema? *(Q-19)*, RB-02 — Evaluación humana del Package y de los Casos 1A/1B *(Q-01, Q-02, Q-07)* (+13 more)

### Community 13 - "Documentation Audit"
Cohesion: 0.10
Nodes (20): 1. Inventario por tamaño, 2.1 `planning/backlog.md` — el más desactualizado, 2.2 `docs/product/EDITORIAL_EXECUTION_CONTRACT.md` — desactualizado en su sección más usada, 2.3 `docs/product/ATHENA_EDITORIAL_PACKAGE.md` — parcialmente superado, sin marcar, 2.4 `planning/rfc/0001-integration-protocol.md` — estado desactualizado, 2.5 `docs/prd/PRD.md` §12 — hueco que ya no es hueco, 2. Documentos obsoletos o desactualizados, 3. Documentos duplicados (+12 more)

### Community 14 - "Case1BKnowledgeRepository"
Cohesion: 0.18
Nodes (14): IKnowledgeRepository, CancellationToken, ConcurrentDictionary, IReadOnlyCollection, IReadOnlyDictionary, IReadOnlyList, KnownFact, KnownFactRef (+6 more)

### Community 15 - "StudioPackageGenerationProvider"
Cohesion: 0.14
Nodes (15): CancellationToken, GenerationOutcome, HttpClient, Prompt, Regex, string, Task, GeminiCandidate (+7 more)

### Community 16 - "Contradiction Analysis"
Cohesion: 0.11
Nodes (18): C-01 — Charter ("AthenaLab archiva automáticamente") vs. disciplina manual de AthenaLab, C-02 — Discovery cerrado vs. Spike-002 sin cerrar, C-03 — Spike-001 congelado vs. Spike-001 pausado, C-04 — "Editorial Case pertenece a Athena Core" vs. `EditorialSession` de Studio, C-05 — Framework v1 congelado vs. Operationalization Phase en Core, C-06 — Editorial Execution Contract §1 vs. lo que Spike-002 exigió del operador, C-07 — Editorial Execution Contract §3 vs. la definición de "publicable" del Product Definition, C-08 — PRD §12 ("Métricas de éxito: Unknown") vs. las métricas de los documentos de producto (+10 more)

### Community 17 - "2. Conceptos repetidos sin divergencia (pero repetidos muchas veces)"
Cohesion: 0.11
Nodes (18): 1.1 Editorial Core, 1.2 Athena Editorial Package, 1.3 Métricas de éxito de producto, 1.4 Elementos obligatorios por formato, 1. Conceptos con definición duplicada, 2.1 Los cuatro tipos de Human Gate, 2.2 Los nueve artefactos de AthenaLab, 2.3 La regla "Framework First" (+10 more)

### Community 18 - "Evidence Index — Spike-001 + Spike-002"
Cohesion: 0.11
Nodes (18): 1. Spike-001 — Editorial Orchestration Aggregate, 2.1 Caso 1A (Knowledge 2023), 2.2 Caso 1B (Knowledge 2025-2026), 2.3 Pausa de producto — guion vs. artículo, 2.4 Editorial Package Validation (5 derivaciones), 2.5 Estado formal de Spike-002, 2. Spike-002 — Real Editorial Production Trial, 3. Recuento (+10 more)

### Community 19 - "Case1KnowledgeRepository"
Cohesion: 0.19
Nodes (13): CancellationToken, ConcurrentDictionary, IReadOnlyCollection, IReadOnlyDictionary, IReadOnlyList, KnownFact, KnownFactRef, KnownFactResolutionOutcome (+5 more)

### Community 20 - "Spike-002 — Real Editorial Production Trial"
Cohesion: 0.11
Nodes (17): 10. Criterios objetivos de éxito y de fracaso, 1. Objetivo del Spike, 2. Hipótesis a validar, 3. Casos de prueba candidatos, 4. Input manual inicial (a documentar por caso), 5. Ejecución, 6. Evaluación del resultado, 7.1 Input original (+9 more)

### Community 21 - "Studio.Spike001.csproj"
Cohesion: 0.12
Nodes (6): coverlet.collector (6.0.2), Microsoft.NET.Test.Sdk (17.12.0), xunit (2.9.2), xunit.runner.visualstudio (2.8.2), net9.0, Microsoft.NET.Sdk

### Community 22 - "Pending Ecosystem Review"
Cohesion: 0.12
Nodes (15): Pending Ecosystem Review, PER-01 — El patrón transversal sin nombre, PER-02 — Las dos capas de identidad no se conocen, PER-03 — Nadie mantiene la vigencia de un `KnownFact` ya aceptado, PER-04 — La coordinación de las N derivaciones podría ser innecesaria, PER-05 — El costo de Knowledge se amortiza entre formatos, PER-06 — El sistema de fidelidad es estructuralmente incapaz de cubrir Publishing Metadata, PER-07 — Ningún sistema modela el cuerpo de trabajo a lo largo del tiempo (+7 more)

### Community 23 - "Editorial Execution Contract (mínimo)"
Cohesion: 0.12
Nodes (16): 1. Input del operador, 2. Proceso interno esperado, 3. Output esperado, 4. Primer caso realista, 5. Pregunta final, Editorial Execution Contract (mínimo), Evidencia acompañante (siempre, mínimo o publicable), La bifurcación (+8 more)

### Community 24 - "Decision Closure Plan"
Cohesion: 0.12
Nodes (15): Categoría 1 — Decisiones que pueden cerrarse inmediatamente, Categoría 2 — Decisiones que requieren solo evaluación humana, Categoría 3 — Decisiones que requieren un experimento corto, Categoría 4 — Decisiones que realmente necesitan una nueva RFC, Categoría 5 — Decisiones que no deberían volver a discutirse, Decision Closure Plan, Nota final sobre esta misión, Parte I — Las cinco categorías (+7 more)

### Community 25 - "Athena — Roadmap de Ecosistema"
Cohesion: 0.12
Nodes (16): 1. Dónde estamos, 2.1 Premisa, 2.2 Prioridades, en orden, 2.3 Por qué ese orden, 2.4 Invariantes de la fase, 2.5 Fuera de alcance, explícitamente, 2.6 Qué cierra la fase, 2. Fase 1 — Operationalization Phase (+8 more)

### Community 26 - "Spike-001: Editorial Orchestration Aggregate"
Cohesion: 0.12
Nodes (16): 1. Objetivo del Spike, 2. Hipótesis que intenta validar o refutar, 3. Evidencia mínima que debe producir, 4. Falsification Strategy, 5. Criterios objetivos de éxito y de fracaso, 6. Artefactos que pueden modificarse durante el Spike, y cuáles quedan congelados, 7. Decisiones explícitamente prohibidas durante el Spike, 8. Qué debe existir al finalizar, para decidir sobre RFC-0002 (+8 more)

### Community 27 - ".HipotesisB_Pasos_6_a_11_Store_independiente_sin_aggregate_compartido"
Cohesion: 0.16
Nodes (10): Studio.Spike001.HypothesisB, EditorialCaseOrchestrator, Fact, ITestOutputHelper, Task, Etapa3_HipotesisB, Guid, List (+2 more)

### Community 29 - "Methodology Audit"
Cohesion: 0.13
Nodes (14): 1. Evidence before Automation, 2. Discovery before Architecture, 3. Architecture before Implementation, 4. Human in the Loop, 5. ADR Discipline, 6. RFC Discipline, 7.1 El patrón dominante: excelente al definir, incompleto al cerrar, 7.2 La consecuencia: se avanzó sobre evidencia que nunca se declaró suficiente (+6 more)

### Community 30 - "Hypothesis Status"
Cohesion: 0.14
Nodes (13): 1. Hipótesis de coordinación (RFC-0002 / Spike-001), 2. Hipótesis de producto (Spike-002), 3. Hipótesis de producto (Discovery / Editorial Package), 4. Hipótesis de conocimiento (AKE), 5. Hipótesis del Charter (nunca sometidas a experimento), 6. Recuento, 7.1 Matriz, 7.2 Clasificación en las cinco categorías (+5 more)

### Community 31 - ".HipotesisA_Pasos_6_a_11_Aggregate_sobrevive_interrupcion_y_Framework_resume"
Cohesion: 0.18
Nodes (9): EditorialCaseOrchestrator, Fact, ITestOutputHelper, Task, Etapa2_HipotesisA, Guid, List, EditorialSessionAggregateA (+1 more)

### Community 32 - "EmptyKnowledgeRepository"
Cohesion: 0.32
Nodes (8): CancellationToken, ConcurrentDictionary, IReadOnlyCollection, KnownFact, KnownFactRef, KnownFactResolutionOutcome, Task, EmptyKnowledgeRepository

### Community 33 - "Editorial Package Validation — resultados (primera corrida real)"
Cohesion: 0.15
Nodes (12): Blog (rechazado por Quality Review — ver arriba), Consistencia del núcleo razonado entre las 5 corridas, Contenido generado por formato, Editorial Package Validation — resultados (primera corrida real), Evaluación humana — pendiente, la completa Mario (Sección 4 del diseño), Hallazgo nuevo: los Claims en tensión (no solo los cortos) son los que fallan, Podcast (aprobado, EditorialFidelityScore 1.00), Resumen por formato (+4 more)

### Community 35 - "Closure Map"
Cohesion: 0.17
Nodes (11): 1. Inventario de procesos incompletos, 2.1 El resultado del cálculo, 2. Cálculo de confianza ganada por esfuerzo, 3.1 Dependen de una persona (solo Mario puede hacerlas), 3.2 Dependen de código, 3.3 Dependen únicamente de análisis, 3. Mapa de cierre de Discovery, 4. Qué queda fuera del cierre de Discovery (+3 more)

### Community 36 - "Estado actual"
Cohesion: 0.17
Nodes (12): Dependencias externas explícitas, Estado actual, Fase 0 — Discovery — cerrada (esta sesión), Fase 1 — Editorial Orchestration: primer ciclo completo, Fase 2 — Human Gate UX completo, Fase 3 — Archivado automático en AthenaLab (validado), Fase 4 — Integración con AKE, Fase 5 — Experiencia unificada (objetivo del Charter) (+4 more)

### Community 37 - "Corpus Dependency Graph"
Cohesion: 0.18
Nodes (10): 1. El grafo, 2. Grado entrante — los documentos de los que más cuelga el corpus, 3. Grado saliente — los documentos más vulnerables, 4. Nodos huérfanos — sin dependencias entrantes, 5. Aristas rotas o invertidas, 6. Qué se puede modificar con seguridad, 7. Tres lecturas del grafo, Convención (+2 more)

### Community 38 - "RFC-0002: ¿Hace falta un aggregate propio para Editorial Orchestration?"
Cohesion: 0.18
Nodes (11): Criterio de promoción a ADR, Disciplina heredada de Athena v1, Estado y siguiente paso, Evidencia (observación, no conclusión), Hipótesis candidatas a testear en el Spike, Impacto, Non-Goals, Preguntas que el Spike debe responder (no que este RFC responde) (+3 more)

### Community 39 - "AthenaStudio — Build Readiness"
Cohesion: 0.20
Nodes (9): 1. Lo que está resuelto y no debe rediscutirse, 2. Lo que está listo para construirse hoy, 3. Lo que bloquea el inicio de la construcción, 4. Precondiciones por componente, 5. Lo que un implementador necesita saber antes de escribir código, 6. Deuda que debe cerrarse antes de construir, no durante, 7. Veredicto, AthenaStudio — Build Readiness (+1 more)

### Community 40 - "AthenaStudio — Índice y mapa de navegación"
Cohesion: 0.20
Nodes (10): 1. Por dónde empezar, según qué necesites, 2. Fundacionales, 3. Producto, 4. Planificación, 5. Spikes, 6. Research (21 documentos), 7. Mapa de dependencias — versión corta, 8. Deuda documental abierta (+2 more)

### Community 41 - "Athena Knowledge Graph (mapa textual)"
Cohesion: 0.20
Nodes (9): 1. Cadena principal — de la idea al archivo, 2. El Package sobre la cadena principal, 3. Cadena del conocimiento, 4. Sistemas y propiedad, 5. Documentos y su cadena de autoridad, 6. Relaciones de tensión declaradas, 7. Las ausencias, juntas, Athena Knowledge Graph (mapa textual) (+1 more)

### Community 42 - "Evidence Traceability Matrix"
Cohesion: 0.20
Nodes (9): 1. Decisiones de arquitectura formalmente ratificadas (ADR), 2. Decisiones de producto, 3. Decisiones de roadmap y priorización, 4. Decisiones de invariante (declaradas, no derivadas), 5. Decisiones sin respaldo suficiente — lista consolidada, 6. Lectura general, Estados, Evidence Traceability Matrix (+1 more)

### Community 43 - "Research Summary — Deep Analysis Work Package 01"
Cohesion: 0.20
Nodes (9): 1. ¿Qué sabemos con certeza?, 2. ¿Qué creemos pero aún no demostramos?, 3. ¿Qué está completamente abierto?, 4. ¿Qué decisiones pueden tomarse hoy?, 5. ¿Qué decisiones todavía sería irresponsable tomar?, 6. Las cinco preguntas más importantes del proyecto, Conclusión, Research Graph (+1 more)

### Community 44 - "Caso 1B — misma pregunta, Knowledge actualizado a 2025-2026"
Cohesion: 0.20
Nodes (9): Caso 1B — misma pregunta, Knowledge actualizado a 2025-2026, Diferencia de relevancia, Diferencia narrativa, Draft generado (Generation real, Gemini `gemini-flash-latest`, Knowledge 2025-2026), Fuentes usadas para preparar el Knowledge de 1B (investigación real, no inventada), Hallazgo adicional (Sección 7.5, Framework First — no resuelto), Resultado 1B, ¿Se acerca más a contenido publicable? (+1 more)

### Community 45 - "Spikes — Athena Studio"
Cohesion: 0.20
Nodes (10): Deuda común a ambos Spikes, Estado actual, Formato, Propósito, Qué NO es un Spike, Regla central, Regla transversal: Framework First, Spike-001 — Editorial Orchestration Aggregate · **PAUSADO, sin veredicto** (+2 more)

### Community 46 - "PROJECT CHARTER — Athena Studio"
Cohesion: 0.20
Nodes (10): Core Principle, Development Philosophy, Editorial Philosophy (inherited, applied to Studio), Human in the Loop, Long Term Vision, PROJECT CHARTER — Athena Studio, Success Criteria, Vision (+2 more)

### Community 47 - "RFC-0001: Protocolo de Integración Studio ↔ Framework / AKE / AthenaLab"
Cohesion: 0.22
Nodes (9): Alternativas consideradas, Estado y siguiente paso, Evidencia, Impacto, Non-Goals, Problema, Propuesta, RFC-0001: Protocolo de Integración Studio ↔ Framework / AKE / AthenaLab (+1 more)

### Community 48 - "Editorial Package Validation — diseño experimental (extensión de Spike-002)"
Cohesion: 0.22
Nodes (8): 1. Caso real completo, 2. Input del operador, 3. Output esperado — el Athena Editorial Package completo, 4. Evaluación humana, 5. Qué puede hacer hoy cada sistema — separado explícitamente, 6. Confirmación de límites de este diseño, Editorial Package Validation — diseño experimental (extensión de Spike-002), Objetivo

### Community 49 - "Studio.Spike001.FrameworkPorts"
Cohesion: 0.36
Nodes (4): Studio.Spike001, Studio.Spike001.AkeStub, Studio.Spike001.HypothesisA, Studio.Spike001.FrameworkPorts

### Community 50 - "Arquitectura — Athena Studio"
Cohesion: 0.25
Nodes (8): 1. C4 — Nivel 1: Contexto del sistema, 2.1 Orchestration Core — Editorial Orchestration como core domain (ver PRD sección 6), 2.2 Operational Store, 2. C4 — Nivel 2: Contenedores de Studio, 3. Data model (propio de Studio — no reemplaza los modelos de dominio existentes), 4. Decisión de patrón, 5. Lo que esta arquitectura deja explícitamente sin resolver, Arquitectura — Athena Studio

### Community 51 - "Backlog — Athena Studio"
Cohesion: 0.25
Nodes (8): Backlog — Athena Studio, Diferido — bloqueado externamente, Estado actual, Huecos abiertos, sin RFC/ADR propio todavía, No incluye, Propósito, Responsabilidades, Resueltos en esta pasada de discovery

### Community 52 - "Caso 1 — Dominio donde el operador tiene conocimiento profundo"
Cohesion: 0.25
Nodes (7): 7.1 Input original, 7.2 Pipeline execution trace, 7.3 Evaluación humana final — PENDIENTE, la completa Mario, 7.4 Comparación contra baseline — PENDIENTE, la completa Mario, 7.5 Notas cualitativas y fricciones (Framework First — hallazgos registrados, no resueltos en nombre de Framework), Caso 1 — Dominio donde el operador tiene conocimiento profundo, Draft generado (Generation real, Gemini `gemini-flash-latest`)

### Community 53 - "Pausa de producto — ¿guion o artículo? (después del Caso 1B)"
Cohesion: 0.25
Nodes (7): 1. ¿El output actual representa un guion publicable o solamente un artículo informativo?, 2. ¿Qué artefactos editoriales faltan para acercarlo al objetivo original (generar guiones)?, 3. ¿El Editorial Execution Contract debería extender su sección de Output esperado?, 4. Separación de problemas, 5. Confirmación de límites de esta pausa, 6. Propuesta de ajuste al experimento (no una solución de diseño), Pausa de producto — ¿guion o artículo? (después del Caso 1B)

### Community 54 - "Athena Editorial Package — concepto de producto"
Cohesion: 0.29
Nodes (7): 1. ¿Cuál debería ser la unidad principal de salida de Athena?, 2 y 3. Salidas posibles y elementos que necesita cada una, 4. Elementos que hacían útil el output inicial, y por qué superaban al artículo de Spike-002, 5. Cómo medir éxito desde producto, 6. Cómo debería evolucionar el blog, Athena Editorial Package — concepto de producto, Separación explícita

### Community 55 - ".BuildDraftRequest"
Cohesion: 0.43
Nodes (4): EditorialRequest, EditorialOrchestrationHarness, IntakeResult, RawIdea

### Community 56 - ".Pasos_0_a_5_Idea_cruda_hasta_Knowledge_Gap_detectado_contra_Framework_real"
Cohesion: 0.33
Nodes (5): EditorialCaseOrchestrator, Fact, ITestOutputHelper, Task, Etapa1_ScaffoldingNeutral

### Community 57 - "ADR-0001: Modo de integración con Athena Framework"
Cohesion: 0.33
Nodes (6): ADR-0001: Modo de integración con Athena Framework, Alternativas, Consecuencias, Contexto, Decisión, Estado

### Community 58 - "ADR-0002: Archivado automático vs. disciplina manual de AthenaLab"
Cohesion: 0.33
Nodes (6): ADR-0002: Archivado automático vs. disciplina manual de AthenaLab, Alternativas, Consecuencias, Contexto, Decisión, Estado

### Community 59 - ".ProposeCandidates"
Cohesion: 0.50
Nodes (3): IReadOnlyList, AkeStubClient, CandidateFact

### Community 60 - "Vendoring de AthenaFramework para Spike-001"
Cohesion: 0.40
Nodes (4): Cómo reproducirla, Fricción registrada (ver `../log.md`), Qué se vendorizó, Vendoring de AthenaFramework para Spike-001

## Knowledge Gaps
- **635 isolated node(s):** `net9.0`, `coverlet.collector (6.0.2)`, `Microsoft.NET.Test.Sdk (17.12.0)`, `xunit (2.9.2)`, `xunit.runner.visualstudio (2.8.2)` (+630 more)
  These have ≤1 connection - possible missing edges or undocumented components.
- **2 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Athena Editorial Package — Product Definition (Discovery)` connect `4. Qué significa "publicable"` to `INDEX.md`?**
  _High betweenness centrality (0.025) - this node is a cross-community bridge._
- **Why does `Studio.Spike001.FrameworkPorts` connect `Studio.Spike001.FrameworkPorts` to `.GenerateAsync`?**
  _High betweenness centrality (0.016) - this node is a cross-community bridge._
- **Why does `PRD — Athena Studio` connect `PRD — Athena Studio` to `INDEX.md`?**
  _High betweenness centrality (0.015) - this node is a cross-community bridge._
- **What connects `net9.0`, `coverlet.collector (6.0.2)`, `Microsoft.NET.Test.Sdk (17.12.0)` to the rest of the system?**
  _635 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `4. Qué significa "publicable"` be split into smaller, more focused modules?**
  _Cohesion score 0.046511627906976744 - nodes in this community are weakly interconnected._
- **Should `Recorrido paso a paso` be split into smaller, more focused modules?**
  _Cohesion score 0.046511627906976744 - nodes in this community are weakly interconnected._
- **Should `2. Framework (Athena Core)` be split into smaller, more focused modules?**
  _Cohesion score 0.047619047619047616 - nodes in this community are weakly interconnected._