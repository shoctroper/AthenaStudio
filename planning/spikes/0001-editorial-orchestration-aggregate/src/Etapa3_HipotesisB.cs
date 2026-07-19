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
using Studio.Spike001.HypothesisB;
using Xunit.Abstractions;

namespace Studio.Spike001;

/// <summary>
/// Etapa 3 del Spike-001: mismos pasos 6-11 del escenario que la Etapa 2, ahora bajo la Hipótesis
/// B (bounded contexts independientes, RFC-0002) — sin ningún aggregate/objeto que una Intake con
/// Knowledge Mediation. Deliberadamente NO se usa sessionRef en ningún punto de este test: la
/// correlación es exclusivamente por EditorialCaseId (el único identificador que Framework ya
/// provee), para probar honestamente si Hipótesis B puede prescindir del identificador propio de
/// Studio o si su ausencia genera fricción real.
/// </summary>
public class Etapa3_HipotesisB
{
    private readonly ITestOutputHelper _output;
    public Etapa3_HipotesisB(ITestOutputHelper output) => _output = output;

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
    public async Task HipotesisB_Pasos_6_a_11_Store_independiente_sin_aggregate_compartido()
    {
        // --- Pasos 0-5: idénticos a la Etapa 1/2, hasta el Knowledge Gap ---
        var rawIdea = new RawIdea("Cobertura de un tema del cual Studio no tiene ningún Known Fact todavía (Etapa 3)");
        var intake = EditorialOrchestrationHarness.Intake(rawIdea); // sessionRef existe, pero Hipótesis B decide no usarlo más abajo
        var draftRequest = EditorialOrchestrationHarness.BuildDraftRequest(intake);
        var orchestrator = BuildRealFrameworkOrchestrator();
        var recorder = new ExecutionTraceRecorder();
        var editorialCase = await orchestrator.RunAsync(draftRequest, recorder);
        Assert.IsType<Lifecycle.AwaitingKnowledge>(editorialCase.Lifecycle);
        Assert.Equal(HumanGateKind.Contribution, editorialCase.ActiveHumanGate!.Kind);

        // --- Paso 6: Knowledge Mediation (Hipótesis B) reacciona SOLO al EditorialCaseId real de
        // Framework — no crea ni consulta ningún aggregate de sesión, no toca sessionRef. ---
        var realKnowledgeRequest = editorialCase.KnowledgeRequestHistory.Last().Request;
        var store = new KnowledgeMediationStore();

        // --- Paso 7: AKE (stub) propone candidatos ---
        var candidates = AkeStubClient.ProposeCandidates(realKnowledgeRequest.TargetKnowledgeArea.ToString());
        foreach (var c in candidates)
            store.Records.Add(new PendingCandidateRecord { EditorialCaseId = editorialCase.Id, CandidateId = c.Id, Statement = c.Statement });
        Assert.Equal(3, store.Records.Count);

        // --- Paso 8: misma interrupción deliberada que en la Etapa 2 — serializar, destruir, "reiniciar" ---
        var persistedJson = store.ToJson();
        _output.WriteLine($"Store serializado (simula persistencia): {persistedJson.Length} caracteres");
        store = null; // fuerza a depender solo del JSON persistido
        var rehydrated = KnowledgeMediationStore.FromJson(persistedJson);
        Assert.Equal(3, rehydrated.Records.Count);
        Assert.All(rehydrated.Records, r => Assert.Equal(editorialCase.Id, r.EditorialCaseId));

        // --- Paso 9: revisión humana — acepta 1, rechaza 1, deja 1 sin revisar (mismo patrón) ---
        rehydrated.Records[0].Decision = "Accept";
        rehydrated.Records[1].Decision = "Reject";

        // --- Paso 10: traducir el aceptado a KnownFact real; el rechazado se descarta ---
        // Nota de diseño (Hipótesis B): para saber A QUÉ EditorialCase corresponde esta decisión,
        // el handler solo tiene el EditorialCaseId ya guardado en el propio record — no necesita
        // consultar ningún objeto "padre". Es la prueba directa de si eso alcanza.
        var acceptedRecord = rehydrated.Records.Single(r => r.Decision == "Accept");
        Assert.Equal(editorialCase.Id, acceptedRecord.EditorialCaseId); // la correlación vive en el propio record, no en un aggregate

        var knownFact = new KnownFact(
            Id: acceptedRecord.CandidateId,
            Statement: acceptedRecord.Statement,
            Provenance: new Provenance(new[] { "ake-stub" }, DateTimeOffset.UtcNow, null, AddedBySource.KnowledgeRequestFulfillment),
            TrustTier: KnownFactTrustTier.Provisional,
            TemporalValidity: new TemporalValidity(DateTimeOffset.UtcNow, null, Volatility.Stable),
            KnownConflictIds: Array.Empty<string>());

        // --- Paso 11: resolución del gate y reanudación real contra Framework ---
        var resumed = await orchestrator.ResumeAfterKnowledgeContributionAsync(editorialCase, knownFact, recorder);

        _output.WriteLine($"Lifecycle tras resume = {resumed.Lifecycle.GetType().Name}");
        _output.WriteLine($"ActiveHumanGate tras resume = {resumed.ActiveHumanGate?.Kind.ToString() ?? "(ninguno)"}");
        foreach (var entry in recorder.GetTrace(resumed.Id))
            _output.WriteLine($"  trace: {entry.GetType().Name}");

        // Mismo resultado esperado que en la Etapa 2 (mismos providers triviales, mismo caso real
        // de Framework) — se repite el patrón Retrying/Contribution, no específico de Hipótesis B.
        Assert.IsNotType<Lifecycle.AwaitingKnowledge>(resumed.Lifecycle);
        Assert.IsType<Lifecycle.Retrying>(resumed.Lifecycle);
    }
}
