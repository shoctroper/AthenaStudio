using System.Collections.Concurrent;
using Athena.Domain.Knowledge;
using Athena.Ports.Persistence;

namespace Studio.Spike001.FrameworkPorts;

/// <summary>
/// Adaptador propio de Studio contra el Port real de Framework (Athena.Ports.Persistence.IKnowledgeRepository),
/// no una modificación de Framework ni una reutilización de sus test doubles internos (Framework First,
/// ver planning/spikes/0001-editorial-orchestration-aggregate/README.md sección 9).
///
/// Empieza sin ningún Known Fact — el disparador exacto del Escenario 2 de Framework (Spike-016)
/// para abrir HumanGate(Contribution).
///
/// Dos hallazgos reales durante la implementación (ver log.md):
/// (1) Etapa 1 — GetSupplementaryFactsAsync SÍ se invoca para un repositorio vacío (RecoveryEngine
///     despacha RequestMoreKnowledge antes de abrir el gate), contra lo que el docstring de
///     StubKnowledgeEngine.AssembleAsync sugería. Corregido devolviendo vacío también ahí.
/// (2) Etapa 2 — ResumeAfterKnowledgeContributionAsync SÍ invoca SaveKnownFactAsync (vía
///     StubKnowledgeEngine.ContributeAsync) para persistir el aporte humano — confirma ADR-0007
///     ("el aporte humano se persiste como un KnownFact") con código real, no solo con el texto
///     del ADR. Este adaptador ahora guarda de verdad (diccionario en memoria, suficiente para el
///     Spike) en vez de lanzar — lanzar aquí habría sido un error de expectativa de Studio, no un
///     límite real de Framework.
/// </summary>
public sealed class EmptyKnowledgeRepository : IKnowledgeRepository
{
    private readonly ConcurrentDictionary<string, KnownFact> _savedFacts = new();

    public Task<IReadOnlyCollection<KnownFactRef>> GetBlueprintDefaultFactsAsync(string blueprintId, CancellationToken ct = default)
        => Task.FromResult<IReadOnlyCollection<KnownFactRef>>(Array.Empty<KnownFactRef>());

    public Task<IReadOnlyCollection<KnownFactRef>> GetSupplementaryFactsAsync(
        string blueprintId, IReadOnlyCollection<string> excludeKnownFactIds, CancellationToken ct = default)
        => Task.FromResult<IReadOnlyCollection<KnownFactRef>>(Array.Empty<KnownFactRef>());

    public Task<KnownFactResolutionOutcome> ResolveAsync(IReadOnlyCollection<KnownFactRef> refs, CancellationToken ct = default)
        => throw new InvalidOperationException(
            "EmptyKnowledgeRepository.ResolveAsync no debería invocarse: tanto GetBlueprintDefaultFactsAsync " +
            "como GetSupplementaryFactsAsync devuelven vacío, y StubKnowledgeEngine solo llama a ResolveAsync " +
            "cuando alguna de las dos anteriores devuelve al menos una referencia.");

    public Task<KnownFact?> GetKnownFactAsync(string id, CancellationToken ct = default)
        => Task.FromResult(_savedFacts.TryGetValue(id, out var fact) ? fact : null);

    public Task SaveKnownFactAsync(KnownFact fact, CancellationToken ct = default)
    {
        _savedFacts[fact.Id] = fact;
        return Task.CompletedTask;
    }
}
