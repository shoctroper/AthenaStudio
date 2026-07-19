# Vendoring de AthenaFramework para Spike-002

Mismo criterio Framework First que Spike-001 (ver `../0001-editorial-orchestration-aggregate/src/VENDORING.md`): AthenaFramework no se distribuye como paquete, así que se vendoriza una copia byte-idéntica de su código fuente para poder compilar contra él sin modificarlo ni un carácter.

Fuente vendorizada: `AthenaFramework/planning/spikes/0016-editorial-scenario-suite/src` (el Spike más completo de Framework — incluye todos los Engines reales: Planning, Knowledge, Thinking, ContextBuilder, PromptBuilder, QualityReview, Recovery, y los Adapters reales de Generation/Evaluation contra Gemini).

Para reproducir:

```bash
mkdir -p framework-vendor/src
rsync -a --exclude bin --exclude obj \
  <ruta-a-AthenaFramework>/planning/spikes/0016-editorial-scenario-suite/src/ \
  framework-vendor/src/
diff -rq --exclude bin --exclude obj \
  <ruta-a-AthenaFramework>/planning/spikes/0016-editorial-scenario-suite/src/ \
  framework-vendor/src/
# debe imprimir nada (byte-idéntico)
```

`framework-vendor/` se deja deliberadamente fuera de este repo (no versionado) — mismo motivo que en Spike-001: es una copia de otro repo, no código propio de Studio.

## Diferencia con Spike-001

Spike-002 usa Adapters de Generation/Evaluation **reales** contra un proveedor LLM real (no providers triviales) — ver `StudioGeminiGenerationProvider.cs` en este mismo directorio para el motivo por el cual Spike-002 necesitó su propio Adapter de Generation en vez de usar `Athena.Infrastructure.LanguageModel.GeminiGenerationProvider` de Framework tal cual (hallazgo real, documentado en `case-01-dominio-experto.md`, Sección 7.5).
