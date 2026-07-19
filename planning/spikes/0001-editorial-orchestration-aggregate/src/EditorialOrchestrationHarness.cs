using Athena.Domain.Planning;

namespace Studio.Spike001;

/// <summary>
/// Escenario, pasos 0-2: scaffolding deliberadamente neutral entre las Hipótesis A/B/C
/// (planning/spikes/0001-editorial-orchestration-aggregate/scenario.md). No es un aggregate, no
/// es un bounded context con estado propio — es la traducción mínima de una idea cruda a un
/// EditorialRequest válido, más un identificador de correlación (sessionRef) que las tres
/// hipótesis necesitan por igual (chequeo de neutralidad documentado en el paso 1 del escenario).
/// </summary>
public sealed record RawIdea(string Text);

public sealed record IntakeResult(Guid SessionRef, RawIdea Idea);

public static class EditorialOrchestrationHarness
{
    /// <summary>Paso 1 — Intake: asigna sessionRef, no toca todavía nada de Framework.</summary>
    public static IntakeResult Intake(RawIdea idea) => new(Guid.NewGuid(), idea);

    /// <summary>
    /// Paso 2 — construcción del EditorialRequest borrador. Traducción literal (Topic = texto
    /// crudo) porque esta etapa del Spike no pone a prueba la calidad de esa traducción, solo la
    /// coordinación posterior — ver scenario.md paso 2 para la tensión real (¿dónde vive este
    /// borrador si el proceso se interrumpe antes del paso 3?).
    /// </summary>
    public static EditorialRequest BuildDraftRequest(IntakeResult intake) =>
        new(Topic: intake.Idea.Text);
}
