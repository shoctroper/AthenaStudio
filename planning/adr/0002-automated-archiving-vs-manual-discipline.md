# ADR-0002: Archivado automático vs. disciplina manual de AthenaLab

## Estado

Accepted v0.1 — 2026-07-17 (promovido de [RFC-0001](../rfc/0001-integration-protocol.md))

## Contexto

El flujo esperado de Athena Studio, tal como lo define el Charter, exige que "AthenaLab archiva automáticamente el caso completo" al publicarse. Pero el repositorio real de AthenaLab establece exactamente lo contrario como principio operativo: archivado 100% manual, un commit atómico por caso, `feedback.md` como única excepción append-only, y una advertencia explícita del propio README contra escribir o sobreescribir en silencio. Esto es una **contradicción real**, no aparente, entre el requisito de producto de Studio y la disciplina ya vigente de AthenaLab — el tipo exacto de situación para la que este pipeline reserva un ADR.

## Decisión

- Studio automatiza el **procedimiento mecánico** de archivado (copiar la estructura de `_templates/case/`, poblar los nueve artefactos ya producidos por Framework/AKE, ejecutar el commit), no la **disciplina** que ese procedimiento protege.
- Cada invariante que AthenaLab ya exige a mano se preserva explícitamente en la automatización: un commit atómico por caso, `feedback.md` tratado aparte como append-only, y ningún archivo se sobreescribe sin que quede reflejado en el historial de git.
- La automatización no introduce ningún dato en el paquete de archivo que un humano no pueda auditar directamente en el commit resultante — Studio no "resume" ni "limpia" nada antes de archivar; entrega los mismos artefactos que un operador entregaría a mano hoy.
- Antes de reemplazar el proceso manual, el `AthenaLabArchiver` se valida ejecutándolo contra casos ya archivados manualmente y comparando el resultado byte a byte con el archivo real existente (ver Roadmap, MVP-3) — la automatización debe demostrar que produce el mismo resultado que la disciplina humana, no un resultado "equivalente" a criterio de Studio.

## Alternativas

- **No automatizar el archivado; el operador sigue archivando a mano incluso usando Studio para todo lo demás.** Rechazada — contradice directamente el flujo que el Charter define como objetivo final, y reintroduce exactamente la fricción de coordinación manual que Studio existe para eliminar.
- **Automatizar el archivado sin preservar las invariantes de AthenaLab (por ejemplo, un solo commit acumulativo para todos los casos, o sobreescritura silenciosa de `feedback.md`).** Rechazada — viola "Máxima trazabilidad" y "nunca ocultar incertidumbre" del Charter de Studio, y directamente contradice la disciplina ya vigente y deliberada de AthenaLab.
- **Pedir a AthenaLab que cambie su propia disciplina para facilitar la automatización (por ejemplo, aceptar un formato distinto).** Rechazada — invierte la relación de dependencia; AthenaLab es el sistema de registro de evidencia, su disciplina no se negocia para conveniencia de un orquestador nuevo.

## Consecuencias

- Resuelve la contradicción entre el flujo del Charter y la disciplina real de AthenaLab sin reabrir ninguna de las dos: el Charter mantiene "archivado automático" como experiencia del operador, AthenaLab mantiene su disciplina git intacta como implementación de esa experiencia.
- El `AthenaLabArchiver` (ver Architecture, sección 2) queda con una responsabilidad estrecha y auditable: empaquetar, nunca decidir.
- Introduce un paso de validación obligatorio (comparación contra casos archivados a mano) antes de MVP-3, que no existiría si se hubiera elegido automatizar sin preservar la disciplina — ver Roadmap.
