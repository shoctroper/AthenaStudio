using System.Collections.Concurrent;
using Athena.Domain.Knowledge;
using Athena.Ports.Persistence;

namespace Studio.Spike002;

/// <summary>
/// Iteración 1B del Caso 1 (mismo Topic/Blueprint/pipeline que Case1KnowledgeRepository, "1A") —
/// KnownFacts actualizados a 2025-2026 en vez de 2023, para comparar si la frescura del Knowledge
/// cambia el resultado editorial. Redactados a partir de búsquedas web reales realizadas al
/// preparar este caso (no inventados) — ver case-01b-dominio-experto-2026.md para las fuentes.
///
/// fact.camera-brands-anti-genai-2026 y fact.samsung-s25-c2pa-partial-2025 comparten
/// KnownConflictIds a propósito: representan una tensión real y vigente en 2026 (fabricantes de
/// cámara tradicionales rechazan la IA generativa dentro de sus cuerpos, mientras que fabricantes
/// de smartphones -Samsung- certifican C2PA solo para fotos generadas/editadas por IA, dejando sin
/// certificar la mayoría de las capturas reales) — no una disputa fabricada para forzar Structural.
/// </summary>
public sealed class Case1BKnowledgeRepository : IKnowledgeRepository
{
    public const string BlueprintId = "blueprint.feature";

    private static readonly IReadOnlyList<KnownFact> Facts = new List<KnownFact>
    {
        Fact(
            "fact.pixel10-c2pa-2025",
            "En septiembre de 2025 Google anunció que el Pixel 10 es el primer smartphone masivo en enviar con Content Credentials (C2PA) nativas: cada foto tomada con la app de Cámara se firma criptográficamente con claves respaldadas por hardware en el chip Titan M2, alcanzando el Assurance Level 2 del programa de conformidad C2PA.",
            KnownFactTrustTier.Verified, Volatility.Stable),

        Fact(
            "fact.samsung-s25-c2pa-partial-2025",
            "Samsung fue el primer gran fabricante de smartphones en enviar credenciales C2PA, con el Galaxy S25 a inicios de 2025 — pero solo para fotos creadas o editadas con IA generativa, no para capturas estándar, dejando sin certificar la mayoría de las fotos reales que toma un usuario común.",
            KnownFactTrustTier.Verified, Volatility.Evolving,
            conflictIds: new[] { "conflict.disclosure-ia-generativa-vs-marketing-2026" }),

        Fact(
            "fact.camera-brands-anti-genai-2026",
            "En marzo de 2026 múltiples fabricantes de cámaras (Canon, Nikon, Sony, Fujifilm, OM System, Panasonic, Sigma) coincidieron públicamente en que la IA generativa no debería usarse para crear contenido de imagen dentro de sus cámaras, priorizando en cambio mecanismos de autenticidad que certifiquen que la foto fue capturada y no generada.",
            KnownFactTrustTier.Verified, Volatility.Stable,
            conflictIds: new[] { "conflict.disclosure-ia-generativa-vs-marketing-2026" }),

        Fact(
            "fact.samsung-oneui8-moon-2026",
            "En la beta de One UI 8 (2025-2026), Samsung ajustó su función de zoom lunar para reducir la confusión entre fotografiar la Luna real y generar una imagen de la Luna asistida por IA — un reconocimiento indirecto de que la función Space Zoom producía contenido generado, no solo capturado ópticamente.",
            KnownFactTrustTier.Provisional, Volatility.Evolving),

        Fact(
            "fact.contest-ai-policies-2026",
            "Para el ciclo de premios de fotografía de 2026, prácticamente todos los concursos adoptaron políticas explícitas contra imágenes generadas por IA, exigiendo que las fotos sean efectivamente capturadas por una cámara — un cambio marcado respecto a 2023-2024, cuando la mayoría de los concursos no tenía ninguna política al respecto.",
            KnownFactTrustTier.Verified, Volatility.Evolving),

        Fact(
            "fact.c2pa-conformance-program-2025",
            "El Programa de Conformidad C2PA se lanzó a mediados de 2025, creando un registro público de cámaras y smartphones que efectivamente superaron pruebas de conformidad — pero la cadena de autenticidad se rompe en cuanto las plataformas de subida o transcodificación eliminan esos metadatos, un problema todavía no resuelto en 2026.",
            KnownFactTrustTier.Verified, Volatility.Evolving),

        Fact(
            "fact.autenticidad-como-diferencial-2026",
            "Hacia 2026, fotógrafos y medios especializados documentan un giro cultural: ante la saturación de imágenes técnicamente perfectas generadas por IA, la autenticidad y la imperfección se volvieron un diferencial deliberado para fotógrafos humanos, en vez de un defecto a corregir.",
            KnownFactTrustTier.Provisional, Volatility.Evolving),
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

    public Task<IReadOnlyCollection<KnownFactRef>> GetSupplementaryFactsAsync(
        string blueprintId, IReadOnlyCollection<string> excludeKnownFactIds, CancellationToken ct = default)
        => Task.FromResult<IReadOnlyCollection<KnownFactRef>>(Array.Empty<KnownFactRef>());
}
