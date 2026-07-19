using System.Collections.Concurrent;
using Athena.Domain.Knowledge;
using Athena.Ports.Persistence;

namespace Studio.Spike002;

/// <summary>
/// KnowledgeRepository preparado a mano para el Caso 1 de Spike-002 ("¿La IA está cambiando
/// realmente la fotografía o solo las herramientas del fotógrafo?"). Los KnownFacts fueron
/// redactados por el operador (con asistencia) a partir de hechos públicos y verificables, NO
/// generados por el mismo LLM que luego escribe el Draft — separación deliberada entre quien
/// aporta conocimiento y quien redacta, igual que Framework exige (ADR-0008/0011).
///
/// Los facts fact.samsung-moon-controversy tienen KnownConflictIds cruzados a propósito: es un
/// caso real y documentado de desacuerdo genuino (¿el "Space Zoom" de Samsung inventa detalle via
/// IA o solo "realza" la imagen?), no una disputa fabricada para forzar el camino de Structural.
/// </summary>
public sealed class Case1KnowledgeRepository : IKnowledgeRepository
{
    public const string BlueprintId = "blueprint.feature";

    private static readonly IReadOnlyList<KnownFact> Facts = new List<KnownFact>
    {
        Fact(
            "fact.computational-photography",
            "Los smartphones modernos usan fotografía computacional -fusión de múltiples exposiciones y modelos de machine learning- para producir fotos de baja luz y modo retrato, en vez de depender solo de óptica y sensor.",
            KnownFactTrustTier.Verified, Volatility.Stable),

        Fact(
            "fact.generative-fill-2023",
            "En mayo de 2023 Adobe lanzó Generative Fill en Photoshop, una herramienta que usa el modelo de difusión Firefly para agregar, extender o reemplazar contenido de una imagen a partir de instrucciones de texto.",
            KnownFactTrustTier.Verified, Volatility.Evolving),

        Fact(
            "fact.sony-award-controversy-2023",
            "En abril de 2023 el fotógrafo Boris Eldagsen ganó la categoría creativa del Sony World Photography Awards con una imagen generada enteramente por IA, y luego rechazó el premio públicamente para abrir un debate sobre si ese tipo de imagen debía competir junto a fotografías reales.",
            KnownFactTrustTier.Verified, Volatility.Stable),

        Fact(
            "fact.samsung-moon-controversy-2023",
            "En marzo de 2023 un usuario demostró que la función Space Zoom de Samsung agregaba detalle a fotos de la Luna que no estaba presente en la imagen borrosa original, usando un modelo de IA entrenado con imágenes lunares.",
            KnownFactTrustTier.Provisional, Volatility.Stable,
            conflictIds: new[] { "conflict.samsung-space-zoom-es-manipulacion" }),

        Fact(
            "fact.samsung-official-response-2023",
            "Samsung respondió a la controversia del Space Zoom afirmando que la función 'mejora' la imagen mediante procesamiento de IA basado en detalle real captado por el sensor, sin llamarlo una fabricación de contenido inexistente.",
            KnownFactTrustTier.Provisional, Volatility.Stable,
            conflictIds: new[] { "conflict.samsung-space-zoom-es-manipulacion" }),

        Fact(
            "fact.c2pa-content-credentials",
            "Desde 2023 fabricantes de cámaras como Canon, Nikon y Sony, junto con Adobe, impulsaron el estándar C2PA (Content Credentials) para incrustar metadatos criptográficos que certifiquen si una imagen fue capturada ópticamente o editada/generada con inteligencia artificial.",
            KnownFactTrustTier.Verified, Volatility.Evolving),
    }.AsReadOnly();

    private readonly IReadOnlyDictionary<string, KnownFact> _byId = Facts.ToDictionary(f => f.Id);
    private readonly ConcurrentDictionary<string, KnownFact> _saved = new();

    private static KnownFact Fact(
        string id, string statement, KnownFactTrustTier trustTier, Volatility volatility,
        IReadOnlyList<string>? conflictIds = null) => new(
        Id: id,
        Statement: statement,
        Provenance: new Provenance(new[] { $"operator-prepared.{id}" }, DateTimeOffset.UtcNow, null, AddedBySource.Human),
        TrustTier: trustTier,
        TemporalValidity: new TemporalValidity(DateTimeOffset.UtcNow, null, volatility),
        KnownConflictIds: conflictIds ?? Array.Empty<string>());

    public Task<IReadOnlyCollection<KnownFactRef>> GetBlueprintDefaultFactsAsync(string blueprintId, CancellationToken ct = default)
        => Task.FromResult<IReadOnlyCollection<KnownFactRef>>(
            blueprintId == BlueprintId ? Facts.Select(f => new KnownFactRef(f.Id)).ToList() : Array.Empty<KnownFactRef>());

    public Task<KnownFactResolutionOutcome> ResolveAsync(IReadOnlyCollection<KnownFactRef> refs, CancellationToken ct = default)
    {
        var resolved = new List<KnownFact>();
        var missing = new List<string>();
        foreach (var r in refs)
        {
            if (_byId.TryGetValue(r.KnownFactId, out var fact)) resolved.Add(fact);
            else if (_saved.TryGetValue(r.KnownFactId, out var savedFact)) resolved.Add(savedFact);
            else missing.Add(r.KnownFactId);
        }

        KnownFactResolutionOutcome outcome = missing.Count == 0
            ? new KnownFactResolutionOutcome.Success(resolved)
            : resolved.Count == 0
                ? new KnownFactResolutionOutcome.Unavailable($"Ningún Known Fact resuelto de {refs.Count} solicitados.")
                : new KnownFactResolutionOutcome.PartiallyResolved(resolved, missing);

        return Task.FromResult(outcome);
    }

    public Task<KnownFact?> GetKnownFactAsync(string id, CancellationToken ct = default)
        => Task.FromResult(_byId.TryGetValue(id, out var f) ? f : _saved.GetValueOrDefault(id));

    public Task SaveKnownFactAsync(KnownFact fact, CancellationToken ct = default)
    {
        _saved[fact.Id] = fact;
        return Task.CompletedTask;
    }

    // Caso 1 no ejercita el ciclo de Knowledge Mediation/Contribution (eso es Spike-001) — todos
    // los Known Facts necesarios se preparan de antemano, como exige el diseño de Spike-002
    // (Sección 4: medir cuánto conocimiento hay que preparar manualmente ANTES de correr el caso).
    public Task<IReadOnlyCollection<KnownFactRef>> GetSupplementaryFactsAsync(
        string blueprintId, IReadOnlyCollection<string> excludeKnownFactIds, CancellationToken ct = default)
        => Task.FromResult<IReadOnlyCollection<KnownFactRef>>(Array.Empty<KnownFactRef>());
}
