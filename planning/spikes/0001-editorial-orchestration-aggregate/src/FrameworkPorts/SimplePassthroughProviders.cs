using Athena.Domain.Prompting;
using Athena.Domain.Review;
using Athena.Ports.LanguageModel;

namespace Studio.Spike001.FrameworkPorts;

/// <summary>
/// A diferencia de NeverCalledGenerationProvider/NeverCalledEvaluationProvider (Etapa 1, donde el
/// pipeline nunca debía llegar aquí), Etapa 2 SÍ alcanza Generation/Quality Review: el propio
/// ResumeAfterKnowledgeContributionAsync de Framework retoma "el resto del pipeline normal" en la
/// misma llamada (ver XML doc de IEditorialCaseOrchestrator) — hallazgo confirmado ejecutando el
/// escenario real, no asumido de antemano. Estos adaptadores son deliberadamente triviales (no
/// evalúan contenido real) porque esta etapa del Spike pone a prueba la coordinación de Editorial
/// Orchestration, no la calidad editorial — mismo criterio que Framework aplicó en sus propios
/// Spikes tempranos (StubContextBuilder, FaithfulGenerationProvider) antes de que cada Engine
/// tuviera una implementación real. Ninguna modificación a Framework: son implementaciones nuevas
/// de sus propios Ports públicos.
/// </summary>
public sealed class SimplePassthroughGenerationProvider : IGenerationProvider
{
    public Task<GenerationOutcome> GenerateAsync(Prompt prompt, CancellationToken ct = default) =>
        Task.FromResult<GenerationOutcome>(new GenerationOutcome.Success(
            new Draft(prompt.NeutralContent, Array.Empty<string>(), Array.Empty<string>(), Array.Empty<string>())));
}

public sealed class SimpleApprovingEvaluationProvider : IEvaluationProvider
{
    public EvaluationOutcome Evaluate(Draft draft, IReadOnlyCollection<string> criteria) =>
        new EvaluationOutcome.Success(new Verdict(
            VerdictDecision.Approved, 1.0,
            "Aprobado automáticamente por SimpleApprovingEvaluationProvider — Etapa 2 no evalúa fidelidad editorial real, eso es alcance de un Spike de Framework, no de este Spike de Studio."));
}
