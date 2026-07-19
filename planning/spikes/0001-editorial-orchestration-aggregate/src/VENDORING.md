# Vendoring de AthenaFramework para Spike-001

Framework First (`README.md`, sección 9) exige consumir AthenaFramework exactamente como existe hoy, sin modificarlo. Como AthenaFramework no publica todavía ningún paquete distribuible (`docs/api/README.md` de ese repo: "no hay contrato de API todavía"), la única forma de referenciarlo desde este Spike es vendorizar una copia de su código fuente — nunca editarla.

## Qué se vendorizó

Una copia byte-idéntica (verificada con `diff -rq`, sin diferencias) de `AthenaFramework/planning/spikes/0016-editorial-scenario-suite/src` (el Spike más completo y reciente de Framework al momento de este Spike, 2026-07-17), excluyendo únicamente `bin/` y `obj/` (artefactos de build, no código fuente).

## Cómo reproducirla

```bash
rsync -a --exclude 'bin' --exclude 'obj' \
  /ruta/a/AthenaFramework/planning/spikes/0016-editorial-scenario-suite/src/ \
  ./framework-vendor/src/

diff -rq --exclude bin --exclude obj \
  /ruta/a/AthenaFramework/planning/spikes/0016-editorial-scenario-suite/src \
  ./framework-vendor/src
# debe imprimir nada — confirma que la copia es idéntica, no una modificación
```

`framework-vendor/` no se versiona dentro de este repo (evitar duplicar el árbol completo de otro repo); se reconstruye con el comando de arriba antes de compilar `Studio.Spike001.csproj`.

## Fricción registrada (ver `../log.md`)

Esto es en sí mismo un hallazgo del Spike, no solo un detalle mecánico: mientras Framework no decida su propia arquitectura de distribución (ADR-0001 de Studio ya señala esta dependencia externa), cualquier integración real de Studio con Framework enfrenta este mismo problema de vendoring/referencia entre repos — no es exclusivo de este Spike.
