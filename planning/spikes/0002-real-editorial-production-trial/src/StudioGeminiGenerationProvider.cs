using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Athena.Domain.Prompting;
using Athena.Ports.LanguageModel;

namespace Studio.Spike002;

/// <summary>
/// Adapter de Generation PROPIO de Spike-002 (Studio, no AthenaFramework) — Framework First: no
/// modifica AthenaFramework.GeminiGenerationProvider (Spike-007). Existe porque la primera corrida
/// real del Caso 1 contra el GeminiGenerationProvider real de Framework reveló un hallazgo genuino:
/// ese Adapter nunca fue actualizado, tras Spike-012, para pedirle al LLM el campo
/// HonoredBeatClaimIds que Draft ya soporta (opcional, default vacío) y que QualityReviewEngine SÍ
/// exige cuando Structural está activa (blueprint.feature) — por eso rechazaba con BeatIntentLost
/// en el 100% de los Claims, sin importar cuán fiel fuera el Draft. Ver evidencia del Caso 1 para
/// el detalle completo.
///
/// Esta clase es un adapter equivalente, mismo endpoint/modelo real de Gemini, misma separación
/// Decision Boundary (ADR-0011: nunca decide qué Claims usar, solo traduce Prompt→HTTP→Outcome) —
/// la única diferencia es que también pide y transporta honoredBeatClaimIds. No reemplaza ni
/// parchea el código de Framework: es la responsabilidad futura de Framework decidir si adopta
/// este mismo cambio en su propio Adapter (eso queda registrado como hallazgo, no resuelto aquí en
/// su nombre).
/// </summary>
public sealed class StudioGeminiGenerationProvider : IGenerationProvider
{
    private static readonly Regex MarkdownFence =
        new(@"^\s*```(?:json)?\s*(.*?)\s*```\s*$", RegexOptions.Singleline | RegexOptions.Compiled);

    private readonly HttpClient _httpClient;
    private readonly string? _apiKey;
    private readonly string _model;

    public StudioGeminiGenerationProvider(HttpClient httpClient, string? apiKey, string model)
    {
        _httpClient = httpClient;
        _apiKey = apiKey;
        _model = model;
    }

    public async Task<GenerationOutcome> GenerateAsync(Prompt prompt, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(_apiKey))
        {
            return new GenerationOutcome.ProviderError("API key no configurada — no es posible invocar al proveedor.");
        }

        var instruction =
            "Responde EXCLUSIVAMENTE con un objeto JSON, sin explicación adicional y sin envolverlo en " +
            "bloques de código Markdown, con esta forma exacta: " +
            "{\"draftText\": string, \"claimsReferenced\": [string], \"disputedClaimsAcknowledged\": [string], " +
            "\"explainedClaimIds\": [string], \"honoredBeatClaimIds\": [string]}. " +
            "claimsReferenced debe listar los Ids (\"Claim(...)\") de los Claims que efectivamente usaste. " +
            "disputedClaimsAcknowledged debe listar los Ids de los Claims marcados [DISPUTED] que hayas " +
            "mencionado en draftText, presentándolos como en disputa, nunca como hechos asentados. " +
            "explainedClaimIds debe listar los Ids de los Claims para los que el prompt te dio una Explanation " +
            "y cuya explicación efectivamente incorporaste en draftText. " +
            "honoredBeatClaimIds debe listar TODOS los Ids de Claims que aparecen en la sección " +
            "'Arquitectura del discurso (Structural)' del prompt, bajo cualquier beat (Hook/Context/Tension/" +
            "Evidence/Resolution), siempre que tu draftText efectivamente haya incorporado ese Claim respetando " +
            "la instrucción de ese beat — es decir, la lista de Claims cuya arquitectura de discurso asignada " +
            "honraste realmente al escribir.\n\n";

        var requestBody = new GeminiRequest(
            Contents: new[] { new GeminiContent(new[] { new GeminiPart(instruction + prompt.NeutralContent) }) });

        using var httpRequest = new HttpRequestMessage(
            HttpMethod.Post,
            $"https://generativelanguage.googleapis.com/v1beta/models/{_model}:generateContent?key={_apiKey}")
        {
            Content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json")
        };

        HttpResponseMessage httpResponse;
        try
        {
            httpResponse = await _httpClient.SendAsync(httpRequest, ct);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return new GenerationOutcome.ProviderError($"Fallo de red: {ex.Message}");
        }

        var responseBody = await httpResponse.Content.ReadAsStringAsync(ct);

        if (!httpResponse.IsSuccessStatusCode)
        {
            return new GenerationOutcome.ProviderError($"Proveedor respondió {(int)httpResponse.StatusCode} {httpResponse.StatusCode}: {responseBody}");
        }

        return ParseResponse(responseBody);
    }

    internal static GenerationOutcome ParseResponse(string rawHttpResponseBody)
    {
        GeminiResponse? envelope;
        try { envelope = JsonSerializer.Deserialize<GeminiResponse>(rawHttpResponseBody); }
        catch (JsonException ex) { return new GenerationOutcome.ProviderError($"Respuesta no es JSON válido: {ex.Message}"); }

        if (envelope is null) return new GenerationOutcome.ProviderError("Respuesta vacía.");
        if (envelope.PromptFeedback?.BlockReason is { Length: > 0 } blockReason)
            return new GenerationOutcome.Refused($"Bloqueado: {blockReason}");

        var candidateText = envelope.Candidates?.FirstOrDefault()?.Content?.Parts?.FirstOrDefault()?.Text;
        if (string.IsNullOrWhiteSpace(candidateText))
            return new GenerationOutcome.Refused("No devolvió ningún candidato de contenido.");

        var unfenced = StripMarkdownFence(candidateText);

        DraftPayload? payload;
        try { payload = JsonSerializer.Deserialize<DraftPayload>(unfenced, JsonOptions); }
        catch (JsonException ex) { return new GenerationOutcome.ProviderError($"JSON estructurado inválido tras limpiar fences: {ex.Message}"); }

        if (payload is null || string.IsNullOrWhiteSpace(payload.DraftText))
            return new GenerationOutcome.ProviderError("El JSON estructurado no incluyó draftText.");

        var draft = new Draft(
            payload.DraftText,
            ReferencedClaimIds: payload.ClaimsReferenced ?? Array.Empty<string>(),
            AcknowledgedDisputedClaimIds: payload.DisputedClaimsAcknowledged ?? Array.Empty<string>(),
            ExplainedClaimIds: payload.ExplainedClaimIds ?? Array.Empty<string>(),
            HonoredBeatClaimIds: payload.HonoredBeatClaimIds ?? Array.Empty<string>());

        return new GenerationOutcome.Success(draft);
    }

    private static string StripMarkdownFence(string text)
    {
        var match = MarkdownFence.Match(text.Trim());
        return match.Success ? match.Groups[1].Value : text;
    }

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private sealed record GeminiRequest([property: JsonPropertyName("contents")] GeminiContent[] Contents);
    private sealed record GeminiContent([property: JsonPropertyName("parts")] GeminiPart[] Parts);
    private sealed record GeminiPart([property: JsonPropertyName("text")] string Text);
    private sealed record GeminiResponse(
        [property: JsonPropertyName("candidates")] GeminiCandidate[]? Candidates,
        [property: JsonPropertyName("promptFeedback")] GeminiPromptFeedback? PromptFeedback);
    private sealed record GeminiCandidate([property: JsonPropertyName("content")] GeminiContent? Content);
    private sealed record GeminiPromptFeedback([property: JsonPropertyName("blockReason")] string? BlockReason);

    private sealed record DraftPayload(
        [property: JsonPropertyName("draftText")] string DraftText,
        [property: JsonPropertyName("claimsReferenced")] string[]? ClaimsReferenced,
        [property: JsonPropertyName("disputedClaimsAcknowledged")] string[]? DisputedClaimsAcknowledged,
        [property: JsonPropertyName("explainedClaimIds")] string[]? ExplainedClaimIds,
        [property: JsonPropertyName("honoredBeatClaimIds")] string[]? HonoredBeatClaimIds);
}
