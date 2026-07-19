namespace Studio.Spike001.AkeStub;

/// <summary>
/// AthenaKnowledge (AKE) no tiene código real que vendorizar — confirmado en el discovery de
/// Studio (docs/prd/PRD.md, PROJECT_CHARTER.md): AKE está en fase pura de diseño de dominio, sin
/// stack ni implementación. Este stub es una invención deliberada de Studio, fiel al contrato que
/// RFC-0001 propuso (no un hecho consumado) — no está sujeto a Framework First porque no hay
/// Framework (en el sentido de AKE) que consumir todavía.
/// </summary>
public sealed record CandidateFact(string Id, string Statement, string Confidence, string ProvenanceSourceId);

public static class AkeStubClient
{
    /// <summary>Genera 3 candidatos deterministas — suficiente para aceptar al menos uno, rechazar
    /// al menos uno, y dejar al menos uno sin revisar (paso 9 del escenario).</summary>
    public static IReadOnlyList<CandidateFact> ProposeCandidates(string targetKnowledgeArea) => new[]
    {
        new CandidateFact("candidate-1", $"Afirmación candidata #1 sobre '{targetKnowledgeArea}' (confianza media).", "Media", "ake-stub-source-1"),
        new CandidateFact("candidate-2", $"Afirmación candidata #2 sobre '{targetKnowledgeArea}' (confianza baja, rechazada en revisión).", "Baja", "ake-stub-source-2"),
        new CandidateFact("candidate-3", $"Afirmación candidata #3 sobre '{targetKnowledgeArea}' (sin revisar todavía).", "Alta", "ake-stub-source-3"),
    };
}
