using Athena.Domain.Prompting;
using Athena.Domain.Review;
using DraftType = Athena.Domain.Prompting.Draft;
using Athena.Ports.LanguageModel;

namespace Studio.Spike001.FrameworkPorts;

/// <summary>
/// Adaptadores propios de Studio contra los Ports reales de Generation/Evaluation (ADR-0011).
/// Etapa 1 del escenario nunca llega a Thinking/Generation/Quality Review (el pipeline se detiene
/// en Knowledge, ver Escenario 2 de Framework) — estos adaptadores existen solo para satisfacer la
/// firma del constructor de EditorialCaseOrchestrator, y lanzan si algo los invoca, en vez de
/// devolver una respuesta inventada. Ninguna modificación a Framework: son implementaciones nuevas
/// de sus propios Ports públicos, exactamente lo que Framework First exige.
/// </summary>
public sealed class NeverCalledGenerationProvider : IGenerationProvider
{
    public Task<GenerationOutcome> GenerateAsync(Prompt prompt, CancellationToken ct = default)
        => throw new InvalidOperationException(
            "NeverCalledGenerationProvider invocado — Etapa 1 no debería alcanzar Generation. " +
            "Si esto se dispara, el caso no se detuvo en Knowledge Gap como se esperaba: revisar EmptyKnowledgeRepository.");
}

public sealed class NeverCalledEvaluationProvider : IEvaluationProvider
{
    public EvaluationOutcome Evaluate(DraftType draft, IReadOnlyCollection<string> criteria)
        => throw new InvalidOperationException(
            "NeverCalledEvaluationProvider invocado — Etapa 1 no debería alcanzar Quality Review.");
}
