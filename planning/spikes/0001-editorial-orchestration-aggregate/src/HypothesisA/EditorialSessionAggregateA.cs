using System.Text.Json;

namespace Studio.Spike001.HypothesisA;

/// <summary>
/// Implementación de la Hipótesis A de RFC-0002: un aggregate root único que abarca Intake,
/// mediación de conocimiento, y (en etapas futuras) archivado. ToJson/FromJson simulan
/// persistencia real para poder ejercitar honestamente el paso 8 del escenario (interrupción
/// deliberada) sin depender de memoria de proceso — si el aggregate no sobrevive un ciclo
/// serializar→destruir→deserializar, tampoco sobreviviría un reinicio real de Studio.
/// </summary>
public sealed class PendingCandidate
{
    public string CandidateId { get; set; } = "";
    public string Statement { get; set; } = "";
    /// <summary>null = sin revisar todavía; "Accept" | "Reject" tras el paso 9.</summary>
    public string? Decision { get; set; }
}

public sealed class EditorialSessionAggregateA
{
    public Guid SessionRef { get; set; }
    public Guid? EditorialCaseId { get; set; }
    public List<PendingCandidate> PendingCandidates { get; set; } = new();
    public string State { get; set; } = "Drafting";

    public string ToJson() => JsonSerializer.Serialize(this);

    public static EditorialSessionAggregateA FromJson(string json) =>
        JsonSerializer.Deserialize<EditorialSessionAggregateA>(json)
        ?? throw new InvalidOperationException("Deserialización de EditorialSessionAggregateA devolvió null.");
}
