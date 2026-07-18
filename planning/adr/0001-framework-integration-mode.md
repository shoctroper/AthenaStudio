# ADR-0001: Modo de integración con Athena Framework

## Estado

Accepted v0.1 — 2026-07-17 (promovido de [RFC-0001](../rfc/0001-integration-protocol.md))

## Contexto

Athena Framework no expone ningún contrato de API. Se invoca hoy exclusivamente como llamada .NET in-process (`IEditorialCaseOrchestrator.RunAsync`). El propio repo de Framework declara la decisión librería-vs-servicio como abierta (`docs/api/README.md`). Studio no puede esperar indefinidamente a que Framework resuelva esa decisión sin dejar de avanzar por completo — pero tampoco puede fingir que la decisión ya está tomada.

## Decisión

- Studio consume Framework como **librería .NET embebida** en su primera versión (MVP-0 en adelante), corriendo en el mismo proceso/despliegue que el `Orchestration Core` de Studio.
- Todo acceso a Framework pasa exclusivamente por `FrameworkAdapter` (puerto propio de Studio) — ningún otro componente de Studio referencia tipos de Framework directamente.
- Esta decisión se marca explícitamente **revisable, no congelada**: si Framework decide en el futuro exponer un servicio HTTP o de otro tipo, solo `FrameworkAdapter` cambia de implementación; el resto de Studio no se entera.
- Studio no bloquea su propio desarrollo esperando que Framework tome esa decisión — construir contra la librería embebida hoy genera evidencia real (Spike) que puede informar la decisión de Framework, en vez de solo esperarla.

## Alternativas

- **Esperar a que Framework decida servicio-vs-librería antes de empezar Studio.** Rechazada — bloquea indefinidamente sin necesidad; Framework no tiene fecha comprometida para esa decisión.
- **Studio fuerza a Framework a exponer un servicio ahora, como condición para integrarse.** Rechazada — invierte la relación de dependencia; Framework está congelado en v1 y esa no es una decisión que Studio pueda ni deba imponer desde afuera.
- **Referenciar tipos de Framework directamente en todo Studio, sin adaptador.** Rechazada — acopla el Orchestration Core entero a una decisión de despliegue ajena y todavía abierta; viola el Core Principle del Charter de Studio (orquestar sin absorber acoplamientos de dominio ajenos).

## Consecuencias

- Studio y Framework comparten proceso de despliegue en el corto plazo — trade-off aceptado explícitamente, no accidental.
- Si Framework decide "servicio" más adelante, el costo de migración queda acotado a `FrameworkAdapter` — validado por diseño, no solo por intención.
- Este ADR queda `superseded` automáticamente el día que Framework cierre su propia decisión de librería-vs-servicio con un ADR propio; en ese momento Studio revisa `FrameworkAdapter`, no esta decisión desde cero.
