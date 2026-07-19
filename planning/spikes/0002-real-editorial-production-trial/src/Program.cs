using System.Diagnostics;
using Athena.Core;
using Athena.Core.Recovery;
using Athena.Domain.Planning;
using Athena.Domain.Reasoning;
using Athena.Infrastructure.Catalogs;
using Athena.Infrastructure.LanguageModel;
using Athena.Infrastructure.Persistence;
using Athena.Modules.ContextBuilder;
using Athena.Modules.Knowledge;
using Athena.Modules.Generation;
using Athena.Modules.Planning;
using Athena.Modules.Review;
using Athena.Modules.Thinking;
using Athena.Ports.Observability;
using Studio.Spike002;

// Harness de ejecución del Caso 1 de Spike-002. La API key NUNCA vive en este archivo ni en
// ningún otro de este repo — se lee exclusivamente de la variable de entorno GEMINI_API_KEY al
// momento de ejecutar (`GEMINI_API_KEY='...' dotnet run`), y no se persiste en ningún lado.
var apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
Console.WriteLine(string.IsNullOrWhiteSpace(apiKey)
    ? "ADVERTENCIA: GEMINI_API_KEY no configurada. Se ejecuta igual para documentar el ProviderError como limitación experimental (Sección 5)."
    : "GEMINI_API_KEY presente. Generation/Quality Review usarán un proveedor LLM real.");

// Iteración 1B (comparación de frescura de Knowledge): `dotnet run -- 1B` usa
// Case1BKnowledgeRepository (hechos 2025-2026) en vez de Case1KnowledgeRepository (hechos 2023),
// manteniendo idéntico el resto del pipeline (mismo Topic, Blueprint, Audience, modelo Gemini).
var variant = args.Length > 0 ? args[0].Trim().ToUpperInvariant() : "1A";
Console.WriteLine($"Variante ejecutada: Caso {variant}");

using var httpClient = new HttpClient();
Athena.Ports.Persistence.IKnowledgeRepository repository = variant switch
{
    "1B" => new Case1BKnowledgeRepository(),
    _ => new Case1KnowledgeRepository(),
};

var orchestrator = new EditorialCaseOrchestrator(
    planning: new PlanningEngine(new InMemoryBlueprintCatalog()),
    knowledge: new StubKnowledgeEngine(repository),
    thinking: new ThinkingEngine(),
    contextBuilder: new StubContextBuilder(),
    promptBuilder: new PromptBuilder(),
    // StudioGeminiGenerationProvider (propio de Spike-002, no de Framework) — ver su doc-comment
    // y case-01-dominio-experto.md Sección 7.5 para el motivo: el GeminiGenerationProvider real de
    // Framework (Spike-007) nunca fue actualizado para pedir HonoredBeatClaimIds (Spike-012),
    // causando rechazo sistemático de Quality Review contra blueprint.feature con contenido real.
    generationProvider: new StudioGeminiGenerationProvider(httpClient, apiKey, "gemini-flash-latest"),
    qualityReview: new QualityReviewEngine(new GeminiEvaluationProvider(httpClient, apiKey, "gemini-flash-latest")),
    recovery: new RecoveryEngine(),
    caseRepository: new InMemoryEditorialCaseRepository());

var request = new EditorialRequest(
    Topic: "¿La IA está cambiando realmente la fotografía o solo las herramientas del fotógrafo?",
    SuggestedBlueprintId: Case1KnowledgeRepository.BlueprintId,
    Audience: "Creadores de contenido y fotógrafos con experiencia práctica, interesados en tecnología");

Console.WriteLine();
Console.WriteLine("=== INPUT ORIGINAL (Sección 7.1) ===");
Console.WriteLine($"Topic: {request.Topic}");
Console.WriteLine($"SuggestedBlueprintId: {request.SuggestedBlueprintId}");
Console.WriteLine($"Audience: {request.Audience}");
Console.WriteLine("NOTA: EditorialRequest (ADR-0004) no tiene campos para Intención ni Contexto inicial " +
    "-solo Topic/SuggestedBlueprintId/Audience/Deadline/Angle/OutputMedium- por lo tanto esos dos datos " +
    "del input manual (Sección 4 del Spike) no tienen dónde vivir en el contrato real hoy; se documentan " +
    "aparte en el archivo de evidencia, no llegan al pipeline.");

var recorder = new ExecutionTraceRecorder();
var sw = Stopwatch.StartNew();
var result = await orchestrator.RunAsync(request, recorder);
sw.Stop();

Console.WriteLine();
Console.WriteLine("=== PIPELINE EXECUTION TRACE (Sección 7.2) ===");
foreach (var entry in recorder.GetTrace(result.Id))
{
    Console.WriteLine($"[{entry.Timestamp:HH:mm:ss.fff}] {entry.GetType().Name}");
}

Console.WriteLine();
Console.WriteLine($"Lifecycle final: {result.Lifecycle.GetType().Name}" + (result.Lifecycle is Athena.Domain.ValueObjects.Lifecycle.Aborted ab ? $" -- Reason: {ab.Reason}" : ""));
Console.WriteLine($"ActiveHumanGate: {result.ActiveHumanGate?.Kind.ToString() ?? "(ninguno)"}");
Console.WriteLine($"EditorialStatus.IsSound: {result.EditorialStatus.IsSound} (flags: {string.Join(",", result.EditorialStatus.Flags)})");

if (result.Plan is not null)
{
    Console.WriteLine();
    Console.WriteLine("=== PLANNING RESULT ===");
    Console.WriteLine($"BlueprintRef: {result.Plan.BlueprintRef}");
    Console.WriteLine($"Angle: {result.Plan.Angle}");
    Console.WriteLine($"Audience: {result.Plan.Audience}");
    Console.WriteLine($"ActiveReasoningCapabilities: {string.Join(", ", result.Plan.ActiveReasoningCapabilities)}");
}

if (result.KnowledgeBundle is not null)
{
    Console.WriteLine();
    Console.WriteLine("=== KNOWLEDGE BUNDLE ===");
    Console.WriteLine($"ResolvedFacts: {result.KnowledgeBundle.ResolvedFacts.Count}");
    foreach (var f in result.KnowledgeBundle.ResolvedFacts)
        Console.WriteLine($"  - [{f.Id}] ({f.TrustTier}, {f.TemporalValidity.Volatility}, conflicts={f.KnownConflictIds.Count}) {f.Statement}");
}

if (result.ReasoningOutput is not null)
{
    Console.WriteLine();
    Console.WriteLine("=== THINKING OUTPUT ===");
    Console.WriteLine($"ReasoningSessionId: {result.ReasoningOutput.ReasoningSessionId}");
    Console.WriteLine($"Evidentiary: {(result.ReasoningOutput.Evidentiary?.IsSuccess() ?? false ? "Success" : "Failed/Ausente")}");
    Console.WriteLine($"Relevance:   {(result.ReasoningOutput.Relevance?.IsSuccess() ?? false ? "Success" : "Failed/Ausente")}");
    Console.WriteLine($"Explanatory: {(result.ReasoningOutput.Explanatory?.IsSuccess() ?? false ? "Success" : "Failed/Ausente")}");
    Console.WriteLine($"Structural:  {(result.ReasoningOutput.Structural?.IsSuccess() ?? false ? "Success" : "Failed/Ausente")}");
}

if (result.Verdict is not null)
{
    Console.WriteLine();
    Console.WriteLine("=== QUALITY REVIEW RESULT ===");
    Console.WriteLine($"Decision: {result.Verdict.Decision}");
    Console.WriteLine($"EditorialFidelityScore: {result.Verdict.EditorialFidelityScore:0.00}");
    Console.WriteLine($"Findings: {result.Verdict.Findings.Count}");
    foreach (var finding in result.Verdict.Findings)
        Console.WriteLine($"  - {finding.Kind} (Claim {finding.ClaimId}): {finding.Detail}");
    Console.WriteLine($"WritingQuality (Gemini, informativo): {result.Verdict.WritingQuality.GetType().Name}");
    if (result.Verdict.WritingQuality is Athena.Domain.Review.EvaluationOutcome.Success wq)
        Console.WriteLine($"  score={wq.Verdict.Score:0.00} rationale={wq.Verdict.Rationale}");
    else if (result.Verdict.WritingQuality is Athena.Domain.Review.EvaluationOutcome.ProviderError pe)
        Console.WriteLine($"  ProviderError: {pe.Reason}");
    else if (result.Verdict.WritingQuality is Athena.Domain.Review.EvaluationOutcome.Inconclusive inc)
        Console.WriteLine($"  Inconclusive: {inc.Reason}");
}

if (result.Draft is not null)
{
    Console.WriteLine();
    Console.WriteLine("=== DRAFT (Generation real) ===");
    Console.WriteLine(result.Draft.RawText);
    Console.WriteLine();
    Console.WriteLine($"ReferencedClaimIds ({result.Draft.ReferencedClaimIds.Count}): {string.Join(", ", result.Draft.ReferencedClaimIds)}");
    Console.WriteLine($"AcknowledgedDisputedClaimIds ({result.Draft.AcknowledgedDisputedClaimIds.Count}): {string.Join(", ", result.Draft.AcknowledgedDisputedClaimIds)}");
    Console.WriteLine($"ExplainedClaimIds ({result.Draft.ExplainedClaimIds.Count}): {string.Join(", ", result.Draft.ExplainedClaimIds)}");
}
else
{
    Console.WriteLine();
    Console.WriteLine("=== SIN DRAFT ===");
    Console.WriteLine("El pipeline se detuvo antes de Generation (ver Lifecycle/HumanGate arriba) o Generation falló.");
}

Console.WriteLine();
Console.WriteLine($"=== TIEMPO DE EJECUCIÓN DEL PIPELINE (Sección 7.1/7.4, no incluye preparación de Knowledge): {sw.ElapsedMilliseconds} ms ===");
