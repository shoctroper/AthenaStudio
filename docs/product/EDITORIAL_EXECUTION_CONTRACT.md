# Editorial Execution Contract (mínimo)

- Estado: **Análisis de producto — pausa controlada dentro de Spike-001, 2026-07-17.**
- No modifica RFC-0002, no modifica las Hipótesis A/B/C, no abre ningún ADR, no define entidades ni arquitectura. Describe el flujo desde la perspectiva de uso real, no de implementación.
- Motivo: Spike-001 venía produciendo evidencia válida sobre coordinación interna (Etapas 1-3), pero todavía no se había validado el contrato más básico de todos — qué necesita aportar un operador y qué debe recibir a cambio para obtener un guion editorial de calidad. Este documento cierra ese vacío antes de seguir invirtiendo en arquitectura de coordinación.

---

## 1. Input del operador

### Obligatorio

- **Tema**: de qué se trata el contenido.
- **Intención**: qué se busca lograr — informar, entretener, generar debate, enseñar, denunciar. Sin esto, el sistema no puede razonar qué es relevante ni cómo estructurar la narrativa.
- **Audiencia**: para quién es. Cambia el nivel de detalle, el vocabulario, y qué se puede asumir como conocido.
- **Contexto conocido**: lo que el operador ya sabe o quiere asegurarse que se use, aunque sea parcial o informal. No tiene que ser preciso ni completo — es la semilla, no la investigación.

### Opcional

- **Tono**: formal, humorístico, provocador, neutro.
- **Duración / extensión esperada**: cuánto debería durar o medir el resultado.
- **Referencias**: ejemplos de otros contenidos a imitar o a evitar explícitamente.
- **Postura deseada**: para contenido de opinión, qué punto de vista debería sostenerse, si alguno — nunca implica inventar hechos para sostenerlo.

### Lo que Athena NO debería pedirle al operador

Información que el sistema debería poder adquirir o inferir mediante Knowledge, no investigación manual del operador:

- Hechos específicos, cifras, fechas, cronología de eventos.
- Fuentes primarias ya curadas o evaluadas por confiabilidad.
- Estructura narrativa detallada (ganchos, beats, orden de exposición).
- La redacción en sí.

Si el operador tiene que investigar y pegar hechos a mano antes de empezar, el sistema no está cumpliendo su propósito — esa es, literalmente, la razón de ser de Knowledge Acquisition.

---

## 2. Proceso interno esperado

```
Idea
 ↓
Intake
 ↓
Knowledge Acquisition
 ↓
Validación de hechos
 ↓
Razonamiento editorial
 ↓
Generación
 ↓
Review
 ↓
Aprobación humana
```

| Etapa | Qué problema resuelve | Qué artefacto produce | Quién es responsable |
|---|---|---|---|
| **Idea** | Capturar la intención original sin forzar al operador a hablar "en el idioma del sistema". | Texto libre + Tema/Intención/Audiencia/Contexto mínimos. | El operador. |
| **Intake** | Traducir la idea cruda en algo que el sistema pueda procesar de forma consistente. | Una solicitud editorial estructurada. | Studio (Editorial Orchestration). |
| **Knowledge Acquisition** | Que el sistema nunca invente lo que no sabe; llenar los huecos de conocimiento reales sobre el tema. | Hechos candidatos, listos para revisión humana. | AKE (propone) + el operador (decide). |
| **Validación de hechos** | Que ningún hecho usado sea falso, ambiguo, o esté en conflicto sin que alguien lo sepa. | Hechos aceptados, con su nivel de confianza y conflictos declarados explícitamente. | El operador decide; el Knowledge Repository registra procedencia y confiabilidad. |
| **Razonamiento editorial** | Decidir qué contar, en qué orden y con qué énfasis — antes de escribir una sola palabra. | Un plan de razonamiento: qué es relevante, qué está disputado, cómo se explica, cómo se estructura. | Athena Framework (Thinking). |
| **Generación** | Convertir el razonamiento estructurado en texto natural, sin que el modelo de lenguaje decida qué contar por su cuenta. | Un borrador del guion. | El proveedor de LLM conectado a Framework. |
| **Review** | Verificar que el borrador respeta realmente el razonamiento — que no inventó, no omitió, no ocultó incertidumbre — antes de mostrárselo a un humano. | Un veredicto de calidad editorial, con puntaje y motivo. | Framework (Quality Review). |
| **Aprobación humana** | Que ninguna publicación ocurra sin que una persona la haya revisado y decidido conscientemente. | La decisión final (aprobado/rechazado, con motivo) y, si se aprueba, el guion publicable. | El operador. |

---

## 3. Output esperado

### Output mínimo (para que el operador pueda revisar)

- El texto del borrador.
- Qué hechos se usaron y de dónde salió cada uno.
- Qué quedó marcado como incompleto, disputado, o no conforme — nunca ocultado.
- El veredicto de calidad (aprobado/rechazado y por qué).

### Output publicable

> **⚠ ADVERTENCIA DE USO — 2026-07-19.** Esta definición es **procedimental y demostradamente insuficiente**, y este documento sigue siendo la referencia de evaluación citada por los work packages de ambos Spikes. **Evaluar un caso futuro contra esta sección produciría un falso positivo.**
>
> **Contraejemplo real:** en la corrida de validación del Package, la derivación de Shorts obtuvo `EditorialFidelityScore 1.00`, cero findings, y cumpliría los tres criterios de abajo — y es **impublicable**: comprimió los 7 Claims en 55 segundos donde correspondían 1-2, y se lee denso y acelerado. Quality Review no lo penaliza porque mide fidelidad, no ritmo.
>
> **Criterios de aceptación que la evidencia sí sostiene** — siete dimensiones, de las cuales estas tres son necesarias pero **no suficientes**:
>
> | # | Dimensión | Estado |
> |---|---|---|
> | D1 | Corrección factual | Cubierta (`KnownFact`/`TrustTier`/`Provenance` + validación humana) |
> | D2 | Fidelidad a los Claims | Cubierta **parcialmente** — no alcanza los campos de Publishing Metadata |
> | D3 | Adecuación a la audiencia | **Sin mecanismo** |
> | D4 | Potencial de retención | **Sin mecanismo** — es la dimensión que reprobó el Short |
> | D5 | Reducción de trabajo del creador | **Sin mecanismo y sin un solo dato** |
> | D6 | Consistencia de identidad | **Sin mecanismo** en su mitad externa |
> | D7 | Preparación para la plataforma | **Sin mecanismo** — medir contra la ventana de rendimiento, nunca contra el límite técnico |
>
> Definición completa y su evidencia: [`ATHENA_EDITORIAL_PACKAGE_PRODUCT_DEFINITION.md`](ATHENA_EDITORIAL_PACKAGE_PRODUCT_DEFINITION.md) §4.
>
> **Por qué esta advertencia y no una reescritura:** la extensión de esta sección fue propuesta en `planning/spikes/0002-.../product-pause-guion-vs-articulo.md` §3 y **nunca se ejecutó**; ejecutarla es una decisión de producto que Studio, en estado PAUSED, no toma. La advertencia evita el falso positivo sin comprometer una definición nueva.
>
> **Documentos que afecta:** ambos work packages de Spike (lo citan como referencia de evaluación).
> **Documentos que quedan pendientes:** la extensión propuesta de esta §3.
> **Referencias:** `docs/research/CONTRADICTION_ANALYSIS.md` C-07 · `EPISTEMIC_REVIEW.md` T-01 · `EVIDENCE_INDEX.md` E-S2-19, E-S2-23.

Todo lo del output mínimo, más:

- Aprobación humana explícita registrada (quién, cuándo, por qué).
- Ninguna condición pendiente sin resolver — ningún Human Gate abierto.
- Formato final listo para el medio de salida elegido.

### Evidencia acompañante (siempre, mínimo o publicable)

- **Fuentes**: de dónde salió cada hecho usado.
- **Hechos utilizados**: cuáles, exactamente, y con qué grado de certeza cada uno.
- **Nivel de confianza**: por hecho, y un resumen si aplica.
- **Decisiones humanas**: qué se aprobó, qué se rechazó, quién lo decidió.
- **Advertencias**: qué quedó disputado, incompleto o no conforme — dicho explícitamente, nunca resuelto en silencio a favor de una versión más prolija.

---

## 4. Primer caso realista

**Input del operador:**

> "Quiero hacer un video sobre la nueva ley de alquileres en Argentina."

Traducido al mínimo obligatorio: Tema = la nueva ley de alquileres; Intención = explicar qué cambia para inquilinos y propietarios; Audiencia = público general, sin conocimiento legal previo; Contexto conocido = "sé que se aprobó hace poco, no conozco el detalle articulado".

**Output esperado:**

> Un guion de unos pocos minutos que explique los cambios principales de la ley, basado en hechos verificables (texto de la ley, fecha de sanción, entrada en vigencia) — no en suposiciones del modelo de lenguaje. Las partes técnicamente inciertas o en disputa (por ejemplo, interpretaciones legales contradictorias sobre un artículo) quedan marcadas explícitamente, nunca resueltas a favor de una sola postura. Acompañado de la lista de fuentes usadas, su nivel de confianza, y un veredicto de calidad editorial que explique si el guion es fiel al razonamiento hecho. Pendiente de una aprobación humana explícita antes de considerarse terminado.

Nada de esto asume todavía cómo se construye — es la definición de "bueno", no una solución.

---

## 5. Pregunta final

### ¿Qué partes ya existen en Athena v1?

- **Razonamiento editorial**: existe y es real. Planning y las 4 capacidades de Thinking (Evidentiary, Relevance, Explanatory, Structural) están implementadas y probadas con tests reales (Spikes 003, 004-006, 011 de AthenaFramework).
- **Generación**: existe el contrato (`IGenerationProvider`) y al menos un adaptador real probado contra un proveedor real, Gemini (Spike-007) — sin credencial en este sandbox, pero el mecanismo está validado.
- **Review**: existe y es real (`QualityReviewEngine`, Spike-008) — y se confirmó de nuevo en este mismo Spike de Studio (Etapas 2 y 3): rechazó honestamente un borrador trivial por no referenciar los hechos reales usados, exactamente el comportamiento esperado.
- **Aprobación humana**: existe el mecanismo (`ApproveAsync`/`RejectAsync`, Spike-014 de Framework) — la decisión humana es hoy un argumento de test/programa, no una interfaz real.
- **Modelo de hechos**: `KnownFact`/`TrustTier`/`Provenance`/`TemporalValidity` existen y son reales (Spike-002 de Framework).

### ¿Qué partes todavía no tienen soporte?

- Una interfaz real que traduzca la idea en lenguaje natural del operador a una solicitud estructurada — hoy, incluso en este Spike, se hace con una traducción literal e ingenua (Tema = texto crudo, sin ninguna elaboración).
- **Knowledge Acquisition activa** (AKE): no tiene código real todavía, solo diseño de dominio — confirmado en el discovery de Studio. Sin esto, el sistema no puede llenar un hueco de conocimiento por sí mismo; alguien tiene que cargar los hechos a mano.
- Cualquier interfaz real de operador — revisar candidatos, resolver un Human Gate, ver el resultado — no existe en ningún repo del ecosistema.
- Archivado automático en AthenaLab — sigue siendo enteramente manual.

### ¿Qué es realmente necesario para empezar a producir guiones?

Hallazgo central de esta pausa: **con lo que ya existe hoy en AthenaFramework, es técnicamente posible producir un guion real ahora mismo** — sin esperar a que Spike-001 termine, sin AKE, y sin Studio completo. Alcanza con: (a) cargar a mano los `KnownFact` necesarios en el Knowledge Repository antes de correr el caso, y (b) invocar Framework directamente, de la misma forma en que este mismo Spike ya lo hace (un programa simple que llama a `RunAsync`, exactamente lo que Studio automatizaría después). El camino más corto a un guion real no depende de resolver A/B/C, ni de AKE, ni de que Studio exista como producto terminado.

Lo que sí falta para que esto sea una *experiencia usable* por un operador no técnico — no solo *técnicamente posible* — es exactamente lo que Studio existe para resolver: una forma de cargar una idea, ver candidatos de conocimiento y decidir sobre ellos, y ver el resultado, sin escribir código. Eso es un problema distinto de "poder producir un guion", que ya es posible hoy.

### La bifurcación

Con esto documentado, el trabajo siguiente puede tomar tres caminos, no necesariamente excluyentes:

1. **Terminar Spike-001** (Hipótesis C, y/o extender A/B hasta el archivado) — sigue siendo válido para decidir la forma de Editorial Orchestration, pero por sí solo no acerca ni aleja la calidad del guion.
2. **Abrir un Spike orientado al flujo editorial real** — cargar Known Facts reales sobre un tema real, correr Framework de punta a punta (con un proveedor de Generation real, no un passthrough trivial), y evaluar el guion resultante contra el contrato de esta sección. Esto sí respondería directamente la pregunta de producto que Spike-001, por diseño, no responde.
3. **Empezar pruebas con casos reales** — el camino más corto y más honesto para saber si el objetivo de producto (mejores guiones, menos trabajo manual, más confianza) se está acercando, aunque sea operando Framework directamente, sin ninguna capa de Studio todavía.

Esta pausa no recomienda una de las tres por sí sola — deja el contrato documentado para que la decisión se tome con el producto por delante, no con la arquitectura.

---

Toda la evidencia de Spike-001 (Etapas 1-3, RFC-0002, hipótesis A/B/C) permanece sin cambios — este documento no la reinterpreta, la complementa desde un ángulo que todavía no se había cubierto.
