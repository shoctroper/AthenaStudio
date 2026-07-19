using System.Text.Json;

namespace Studio.Spike001.HypothesisB;

/// <summary>
/// Implementación de la Hipótesis B de RFC-0002: Knowledge Mediation como bounded context
/// independiente, SIN ningún aggregate compartido que lo una a Editorial Orchestration. A
/// diferencia de EditorialSessionAggregateA (Hipótesis A), esta clase no conoce sessionRef en
/// absoluto — se correlaciona exclusivamente por EditorialCaseId, que es lo único que Knowledge
/// Mediation necesita para hablar con Framework. Deliberadamente NO es un aggregate root de
/// Studio: es solo una tabla plana, tal como Hipótesis B propone.
/// </summary>
public sealed class PendingCandidateRecord
{
    public Guid EditorialCaseId { get; set; }
    public string CandidateId { get; set; } = "";
    public string Statement { get; set; } = "";
    /// <summary>null = sin revisar todavía; "Accept" | "Reject" tras el paso 9.</summary>
    public string? Decision { get; set; }
}

public sealed class KnowledgeMediationStore
{
    public List<PendingCandidateRecord> Records { get; set; } = new();

    public string ToJson() => JsonSerializer.Serialize(this);

    public static KnowledgeMediationStore FromJson(string json) =>
        JsonSerializer.Deserialize<KnowledgeMediationStore>(json)
        ?? throw new InvalidOperationException("Deserialización de KnowledgeMediationStore devolvió null.");
}
