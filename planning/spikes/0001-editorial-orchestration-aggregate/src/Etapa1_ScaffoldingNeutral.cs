using Athena.Core;
using Athena.Core.Recovery;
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
using Studio.Spike001.FrameworkPorts;
using Xunit.Abstractions;

namespace Studio.Spike001;

/// <summary>
/// Etapa 1 del Spike-001: pasos 0-5 del escenario (scenario.md) — idea cruda, Intake, construcción
/// del EditorialRequest, entrega a Framework EXACTAMENTE como existe hoy (Framework First, README
/// sección 9: cero modificaciones, cero adaptadores especiales), Planning real, y detección real
/// del Knowledge Gap. Ninguna hipótesis (A/B/C) se elige todavía en esta etapa — es scaffolding
/// neutral, tal como diseñado en el escenario.
/// </summary>
public class Etapa1_ScaffoldingNeutral
{
    private readonly ITestOutputHelper _output;
    public Etapa1_ScaffoldingNeutral(ITestOutputHelper output) => _output = output;

    /// <summary>
    /// Reconstrucción literal del patrón BuildOrchestrator que el propio AthenaFramework usa en
    /// Athena.Core.Tests.Scenarios.EditorialScenarioSuiteTests — mismos tipos reales de Framework
    /// (PlanningEngine, StubKnowledgeEngine, ThinkingEngine, StubContextBuilder, PromptBuilder,
    /// QualityReviewEngine, RecoveryEngine, InMemoryEditorialCaseRepository, InMemoryBlueprintCatalog),
    /// sin un solo cambio. Los únicos tipos nuevos son los adaptadores propios de Studio contra los
    /// Ports públicos (EmptyKnowledgeRepository, NeverCalled*Provider) — nunca modificaciones a Framework.
    /// </summary>
    private static EditorialCaseOrchestrator BuildRealFrameworkOrchestrator() => new(
        planning: new PlanningEngine(new InMemoryBlueprintCatalog()),
        knowledge: new StubKnowledgeEngine(new EmptyKnowledgeRepository()),
        thinking: new ThinkingEngine(),
        contextBuilder: new StubContextBuilder(),
        promptBuilder: new PromptBuilder(),
        generationProvider: new NeverCalledGenerationProvider(),
        qualityReview: new QualityReviewEngine(new NeverCalledEvaluationProvider()),
        recovery: new RecoveryEngine(),
        caseRepository: new InMemoryEditorialCaseRepository());

    [Fact]
    public async Task Pasos_0_a_5_Idea_cruda_hasta_Knowledge_Gap_detectado_contra_Framework_real()
    {
        // Paso 0 — idea cruda. Ningún EditorialRequest existe todavía.
        var rawIdea = new RawIdea("Cobertura de un tema del cual Studio no tiene ningún Known Fact todavía");

        // Paso 1 — Intake: se asigna sessionRef. Chequeo de neutralidad: ninguna hipótesis A/B/C
        // se decide todavía con solo esto.
        var intake = EditorialOrchestrationHarness.Intake(rawIdea);
        Assert.NotEqual(Guid.Empty, intake.SessionRef);

        // Paso 2 — construcción del EditorialRequest borrador (todavía del lado de Studio, no entregado).
        var draftRequest = EditorialOrchestrationHarness.BuildDraftRequest(intake);
        Assert.Equal(rawIdea.Text, draftRequest.Topic);

        // Paso 3 — entrega a Framework EXACTAMENTE como lo consumiría Athena v1: RunAsync real,
        // sin ningún adaptador que reinterprete el contrato.
        var orchestrator = BuildRealFrameworkOrchestrator();
        var recorder = new ExecutionTraceRecorder();
        var editorialCase = await orchestrator.RunAsync(draftRequest, recorder);

        _output.WriteLine($"sessionRef (Studio) = {intake.SessionRef}");
        _output.WriteLine($"EditorialCase.Id (Framework) = {editorialCase.Id}");
        _output.WriteLine($"Lifecycle = {editorialCase.Lifecycle.GetType().Name}");
        _output.WriteLine($"ActiveHumanGate = {editorialCase.ActiveHumanGate?.Kind.ToString() ?? "(ninguno)"}");
        foreach (var entry in recorder.GetTrace(editorialCase.Id))
            _output.WriteLine($"  trace: {entry.GetType().Name}");

        // Evidencia del chequeo de identidad (paso 3 del escenario): dos identificadores distintos,
        // minted independientemente — sessionRef (Studio) y EditorialCase.Id (Framework). Ninguno
        // de los dos "sabe" del otro salvo porque este test los tiene ambos en el mismo scope.
        Assert.NotEqual(intake.SessionRef, editorialCase.Id);

        // Pasos 4-5 — Framework, exclusivamente: Planning resuelve, Knowledge detecta el gap.
        // Mismo assert exacto que el propio Escenario 2 de AthenaFramework (Spike-016) — reutilizado,
        // no reinventado, para confirmar que el comportamiento observado es el documentado, no un
        // efecto secundario de cómo Studio construyó el harness.
        Assert.IsType<Lifecycle.AwaitingKnowledge>(editorialCase.Lifecycle);
        Assert.NotNull(editorialCase.ActiveHumanGate);
        Assert.Equal(HumanGateKind.Contribution, editorialCase.ActiveHumanGate!.Kind);
        Assert.Null(editorialCase.ReasoningOutput);
        Assert.Null(editorialCase.Draft);
    }
}
