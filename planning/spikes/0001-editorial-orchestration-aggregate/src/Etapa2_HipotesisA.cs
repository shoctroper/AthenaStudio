using Athena.Core;
using Athena.Core.Recovery;
using Athena.Domain.Knowledge;
using Athena.Domain.ValueObjects;
using Athena.Infrastructure.Catalogs;
using Athena.Infrastructure.Persistence;
using Athena.Modules.ContextBuilder;
using Athena.Modules.Generation;
using Athena.Modules.Knowledge;
using Athena.Modules.Planning;
using Athena.Modules.Review;
using Athena.Modules.Thinking;
using Athena.Ports.Observability;
using Studio.Spike001.AkeStub;
using Studio.Spike001.FrameworkPorts;
using Studio.Spike001.HypothesisA;
using Xunit.Abstractions;

namespace Studio.Spike001;

/// <summary>
/// Etapa 2 del Spike-001: pasos 6-11 del escenario, primera hipótesis puesta a prueba (Hipótesis A
/// — aggregate root unificador, RFC-0002). Reutiliza el mismo caso hasta el paso 5 (Etapa 1) y
/// continúa: Studio despacha a AKE, AKE (stub) propone 3 candidatos, interrupción deliberada
/// (serializar/destruir/deserializar — simula reinicio real), revisión humana (acepta 1, rechaza 1,
/// deja 1 sin revisar), traducción a KnownFact, y reanudación real contra Framework.
/// </summary>
public class Etapa2_HipotesisA
{
    private readonly ITestOutputHelper _output;
    public Etapa2_HipotesisA(ITestOutputHelper output) => _output = output;

    private static EditorialCaseOrchestrator BuildRealFrameworkOrchestrator() => new(
        planning: new PlanningEngine(new InMemoryBlueprintCatalog()),
        knowledge: new StubKnowledgeEngine(new EmptyKnowledgeRepository()),
        thinking: new ThinkingEngine(),
        contextBuilder: new StubContextBuilder(),
        promptBuilder: new PromptBuilder(),
        generationProvider: new SimplePassthroughGenerationProvider(),
        qualityReview: new QualityReviewEngine(new SimpleApprovingEvaluationProvider()),
        recovery: new RecoveryEngine(),
        caseRepository: new InMemoryEditorialCaseRepository());

    [Fact]
    public async Task HipotesisA_Pasos_6_a_11_Aggregate_sobrevive_interrupcion_y_Framework_resume()
    {
        // --- Repite pasos 0-5 (Etapa 1) para llegar al Knowledge Gap ---
        var rawIdea = new RawIdea("Cobertura de un tema del cual Studio no tiene ningún Known Fact todavía (Etapa 2)");
        var intake = EditorialOrchestrationHarness.Intake(rawIdea);
        var draftRequest = EditorialOrchestrationHarness.BuildDraftRequest(intake);
        var orchestrator = BuildRealFrameworkOrchestrator();
        var recorder = new ExecutionTraceRecorder();
        var editorialCase = await orchestrator.RunAsync(draftRequest, recorder);
        Assert.IsType<Lifecycle.AwaitingKnowledge>(editorialCase.Lifecycle);
        Assert.Equal(HumanGateKind.Contribution, editorialCase.ActiveHumanGate!.Kind);

        // --- Paso 6: Studio (Hipótesis A) lee el KnowledgeRequest REAL de Framework (no inventado)
        // y construye el aggregate — HumanGateInboxItem/KnowledgeReviewItem conceptuales, aquí como
        // PendingCandidate dentro del mismo aggregate (Hipótesis A: todo vive junto). ---
        var realKnowledgeRequest = editorialCase.KnowledgeRequestHistory.Last().Request;
        _output.WriteLine($"KnowledgeRequest real de Framework: area={realKnowledgeRequest.TargetKnowledgeArea}, attemptsSoFar={realKnowledgeRequest.AttemptsSoFar}");

        var aggregateA = new EditorialSessionAggregateA
        {
            SessionRef = intake.SessionRef,
            EditorialCaseId = editorialCase.Id,
            State = "AwaitingKnowledgeMediation",
        };

        // --- Paso 7: AKE (stub) propone candidatos ---
        var candidates = AkeStubClient.ProposeCandidates(realKnowledgeRequest.TargetKnowledgeArea.ToString());
        foreach (var c in candidates)
            aggregateA.PendingCandidates.Add(new PendingCandidate { CandidateId = c.Id, Statement = c.Statement });
        Assert.Equal(3, aggregateA.PendingCandidates.Count);

        // --- Paso 8: interrupción deliberada — serializar, destruir la instancia, "reiniciar" ---
        var persistedJson = aggregateA.ToJson();
        _output.WriteLine($"Aggregate serializado (simula persistencia): {persistedJson.Length} caracteres");
        aggregateA = null; // fuerza a que lo que sigue dependa SOLO del JSON persistido, no de memoria de proceso
        var rehydrated = EditorialSessionAggregateA.FromJson(persistedJson);
        Assert.Equal(intake.SessionRef, rehydrated.SessionRef);
        Assert.Equal(editorialCase.Id, rehydrated.EditorialCaseId);
        Assert.Equal(3, rehydrated.PendingCandidates.Count);

        // --- Paso 9: revisión humana — acepta 1, rechaza 1, deja 1 sin revisar ---
        rehydrated.PendingCandidates[0].Decision = "Accept";
        rehydrated.PendingCandidates[1].Decision = "Reject";
        // PendingCandidates[2] queda sin decisión — evidencia deliberada del escenario.

        // --- Paso 10: traducir el aceptado a KnownFact real de Framework; el rechazado se descarta ---
        var acceptedCandidate = rehydrated.PendingCandidates.Single(c => c.Decision == "Accept");
        var knownFact = new KnownFact(
            Id: acceptedCandidate.CandidateId,
            Statement: acceptedCandidate.Statement,
            Provenance: new Provenance(new[] { "ake-stub" }, DateTimeOffset.UtcNow, null, AddedBySource.KnowledgeRequestFulfillment),
            TrustTier: KnownFactTrustTier.Provisional,
            TemporalValidity: new TemporalValidity(DateTimeOffset.UtcNow, null, Volatility.Stable),
            KnownConflictIds: Array.Empty<string>());

        // --- Paso 11: resolución del gate y reanudación REAL contra Framework ---
        var resumed = await orchestrator.ResumeAfterKnowledgeContributionAsync(editorialCase, knownFact, recorder);

        _output.WriteLine($"Lifecycle tras resume = {resumed.Lifecycle.GetType().Name}");
        _output.WriteLine($"ActiveHumanGate tras resume = {resumed.ActiveHumanGate?.Kind.ToString() ?? "(ninguno)"}");
        foreach (var entry in recorder.GetTrace(resumed.Id))
            _output.WriteLine($"  trace: {entry.GetType().Name}");

        // Hallazgo real (no anticipado, ver log.md): el resume NO llega limpiamente a
        // AwaitingHumanApproval con un Draft trivial (SimplePassthroughGenerationProvider no
        // referencia ningún Claim real). Quality Review real detecta la infidelidad, Recovery
        // decide Retry, y el caso vuelve a abrir un HumanGate — aquí, de nuevo Contribution.
        // Se documenta exactamente lo observado, no lo asumido: la salida real fue
        // Lifecycle.Retrying con ActiveHumanGate.Kind == Contribution otra vez, no un camino
        // limpio de una sola vuelta a Approval. Esto ya no depende de ninguna hipótesis A/B/C —
        // es un límite de este adaptador de Generation deliberadamente trivial, y sí es evidencia
        // relevante: confirma que un ciclo de resume puede no ser "una vez y listo" para ninguna
        // hipótesis, sea cual sea el aggregate/coordinación elegida.
        Assert.IsNotType<Lifecycle.AwaitingKnowledge>(resumed.Lifecycle);
        Assert.IsType<Lifecycle.Retrying>(resumed.Lifecycle);
    }
}
