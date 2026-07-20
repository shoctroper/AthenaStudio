using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Athena.Domain.Prompting;
using Athena.Ports.LanguageModel;

namespace Studio.Spike002;

/// <summary>
/// Adapter de Generation propio de Spike-002 (no de Framework) para el experimento "Editorial
/// Package Validation". Genera, para un mismo Prompt neutral (ya construido por el PromptBuilder
/// REAL de Framework, sin modificar), una derivación de formato distinta según <see cref="Format"/>
/// — Blog, YouTube long-form, Shorts, TikTok/Reels o Podcast — pidiéndole al LLM los campos
/// específicos que cada formato necesita (ver docs/product/ATHENA_EDITORIAL_PACKAGE.md, Sección 2).
///
/// Sigue el mismo Decision Boundary que StudioGeminiGenerationProvider (Caso 1A/1B): nunca decide
/// qué Claims usar, solo traduce Prompt→HTTP→Outcome. El Draft.RawText final se compone en código
/// (no se deja a criterio del LLM) a partir de los campos estructurados que el LLM devuelve, para
/// que el resultado sea legible y auditable por formato.
/// </summary>
public enum PackageFormat
{
    Blog,
    YouTubeLongForm,
    Shorts,
    TikTokReels,
    Podcast
}

public sealed class StudioPackageGenerationProvider : IGenerationProvider
{
    private static readonly Regex MarkdownFence =
        new(@"^\s*```(?:json)?\s*(.*?)\s*```\s*$", RegexOptions.Singleline | RegexOptions.Compiled);

    private readonly HttpClient _httpClient;
    private readonly string? _apiKey;
    private readonly string _model;
    private readonly PackageFormat _format;

    public StudioPackageGenerationProvider(HttpClient httpClient, string? apiKey, string model, PackageFormat format)
    {
        _httpClient = httpClient;
        _apiKey = apiKey;
        _model = model;
        _format = format;
    }

    public async Task<GenerationOutcome> GenerateAsync(Prompt prompt, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(_apiKey))
        {
            return new GenerationOutcome.ProviderError("API key no configurada.");
        }

        var instruction = BuildInstruction(_format);

        var requestBody = new GeminiRequest(
            Contents: new[] { new GeminiContent(new[] { new GeminiPart(instruction + prompt.NeutralContent) }) });

        using var httpRequest = new HttpRequestMessage(
            HttpMethod.Post,
            $"https://generativelanguage.googleapis.com/v1beta/models/{_model}:generateContent?key={_apiKey}")
        {
            Content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json")
        };

        HttpResponseMessage httpResponse;
        try { httpResponse = await _httpClient.SendAsync(httpRequest, ct); }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return new GenerationOutcome.ProviderError($"Fallo de red: {ex.Message}");
        }

        var responseBody = await httpResponse.Content.ReadAsStringAsync(ct);
        if (!httpResponse.IsSuccessStatusCode)
        {
            return new GenerationOutcome.ProviderError($"Proveedor respondió {(int)httpResponse.StatusCode}: {responseBody}");
        }

        return ParseResponse(responseBody, _format);
    }

    private static string CommonTrailerFields =>
        "\"claimsReferenced\": [string], \"disputedClaimsAcknowledged\": [string], " +
        "\"explainedClaimIds\": [string], \"honoredBeatClaimIds\": [string]";

    private static string CommonTrailerInstruction =>
        "claimsReferenced debe listar los Ids (\"Claim(...)\") de los Claims que efectivamente usaste. " +
        "disputedClaimsAcknowledged debe listar los Ids de los Claims marcados [DISPUTED] que hayas mencionado, " +
        "presentándolos como en disputa, nunca como hechos asentados. explainedClaimIds debe listar los Ids de " +
        "los Claims cuya Explanation efectivamente incorporaste. honoredBeatClaimIds debe listar los Ids de " +
        "Claims de la sección 'Arquitectura del discurso (Structural)' que tu contenido efectivamente honró. " +
        "Nota: en formatos cortos (Shorts/TikTok-Reels) es aceptable y esperado NO usar todos los Claims " +
        "disponibles — usa solo los más relevantes para el ángulo compacto que ese formato exige; reporta " +
        "honestamente solo los que efectivamente usaste, nunca completes la lista para que 'parezca' completo.\n\n";

    private static string BuildInstruction(PackageFormat format)
    {
        var tono = "Tono conversacional — el operador es fotógrafo y usa IA como desarrollador de software, pero no en su propia fotografía; escribe como alguien con criterio técnico propio, no como un comunicado de prensa.\n\n";

        return format switch
        {
            PackageFormat.Blog =>
                "Genera la derivación 'Blog article' de un Athena Editorial Package. " + tono +
                "Responde EXCLUSIVAMENTE con un JSON, sin markdown, con esta forma: " +
                "{\"title\": string, \"dek\": string, \"body\": string, \"metaDescription\": string, \"tags\": [string], " +
                CommonTrailerFields + "}. " +
                "title = titular real. dek = subtítulo de 1-2 líneas. body = el artículo completo, con subtítulos internos si aplica. " +
                "metaDescription = resumen SEO de ~150 caracteres. tags = categorías del blog.\n\n" + CommonTrailerInstruction,

            PackageFormat.YouTubeLongForm =>
                "Genera la derivación 'YouTube long-form' de un Athena Editorial Package. " + tono +
                "Responde EXCLUSIVAMENTE con un JSON, sin markdown, con esta forma: " +
                "{\"title\": string, \"hook\": string, \"chapters\": [{\"timestampLabel\": string, \"title\": string}], " +
                "\"script\": string, \"description\": string, \"tags\": [string], \"visualIdeas\": [string], \"cta\": string, " +
                CommonTrailerFields + "}. " +
                "title = optimizado para CTR. hook = 5-15 segundos iniciales, AISLADO del resto del guion, no el mismo texto del script. " +
                "chapters = 3-6 capítulos con timestamp estimado (mm:ss) y título corto. script = guion narrado completo, hablado, no escrito para lectura. " +
                "description = resumen + fuentes mencionadas + qué encontrará el espectador. tags = hashtags/tags de YouTube. " +
                "visualIdeas = 1 idea de qué mostrar en pantalla por cada segmento importante. cta = llamado a la acción final.\n\n" + CommonTrailerInstruction,

            PackageFormat.Shorts =>
                "Genera la derivación 'YouTube Shorts' de un Athena Editorial Package. " + tono +
                "Responde EXCLUSIVAMENTE con un JSON, sin markdown, con esta forma: " +
                "{\"hook\": string, \"script\": string, \"durationTargetSeconds\": number, \"cta\": string, \"hashtags\": [string], " +
                CommonTrailerFields + "}. " +
                "hook = primeros 1-3 segundos, debe funcionar solo, sin contexto previo. script = un solo ángulo/idea, comprimido, hablado. " +
                "durationTargetSeconds = apunta a 50-58 segundos (ventana de mejor rendimiento real, el tope técnico es 180s pero no es el objetivo). " +
                "cta = breve, una sola acción. hashtags = 1-2, no más.\n\n" + CommonTrailerInstruction,

            PackageFormat.TikTokReels =>
                "Genera la derivación 'TikTok/Instagram Reels' de un Athena Editorial Package. " + tono +
                "Responde EXCLUSIVAMENTE con un JSON, sin markdown, con esta forma: " +
                "{\"hook\": string, \"script\": string, \"durationTargetSeconds\": number, \"onScreenCta\": string, \"hashtags\": [string], " +
                CommonTrailerFields + "}. " +
                "hook = primeros 1-3 segundos, más directo/coloquial que YouTube. script = compacto, un solo ángulo. " +
                "durationTargetSeconds = apunta a 15-30 segundos (rango real de mejor alcance en ambas plataformas, no el máximo técnico). " +
                "onScreenCta = texto en pantalla, no solo hablado (Reels prioriza texto visual). hashtags = 2-4, mezcla nicho + amplio.\n\n" + CommonTrailerInstruction,

            PackageFormat.Podcast =>
                "Genera la derivación 'Podcast' de un Athena Editorial Package. " + tono +
                "Responde EXCLUSIVAMENTE con un JSON, sin markdown, con esta forma: " +
                "{\"hookShowNotes\": string, \"talkingPoints\": [string], \"chapters\": [{\"timestampLabel\": string, \"title\": string}], " +
                "\"showNotes\": string, \"cta\": string, " + CommonTrailerFields + "}. " +
                "hookShowNotes = 100-200 palabras, lo único que un oyente casual lee antes de decidir escuchar. " +
                "talkingPoints = guía de conversación por punto (no necesariamente palabra por palabra, es una guía, no un guion cerrado). " +
                "chapters = 5-8 momentos clave con timestamp estimado. showNotes = cuerpo con fuentes y citas. cta = una sola acción por episodio.\n\n" + CommonTrailerInstruction,

            _ => throw new NotSupportedException($"PackageFormat no soportado: {format}")
        };
    }

    internal static GenerationOutcome ParseResponse(string rawHttpResponseBody, PackageFormat format)
    {
        GeminiResponse? envelope;
        try { envelope = JsonSerializer.Deserialize<GeminiResponse>(rawHttpResponseBody); }
        catch (JsonException ex) { return new GenerationOutcome.ProviderError($"JSON inválido: {ex.Message}"); }

        if (envelope is null) return new GenerationOutcome.ProviderError("Respuesta vacía.");
        if (envelope.PromptFeedback?.BlockReason is { Length: > 0 } blockReason)
            return new GenerationOutcome.Refused($"Bloqueado: {blockReason}");

        var candidateText = envelope.Candidates?.FirstOrDefault()?.Content?.Parts?.FirstOrDefault()?.Text;
        if (string.IsNullOrWhiteSpace(candidateText))
            return new GenerationOutcome.Refused("Sin candidato de contenido.");

        var unfenced = StripMarkdownFence(candidateText);

        try
        {
            using var doc = JsonDocument.Parse(unfenced, new JsonDocumentOptions());
            var root = doc.RootElement;

            string GetString(string name) => root.TryGetProperty(name, out var v) ? v.GetString() ?? "" : "";
            string[] GetArray(string name) => root.TryGetProperty(name, out var v)
                ? v.EnumerateArray().Select(e => e.GetString() ?? "").ToArray()
                : Array.Empty<string>();
            (string label, string title)[] GetChapters(string name)
            {
                if (!root.TryGetProperty(name, out var v)) return Array.Empty<(string, string)>();
                return v.EnumerateArray()
                    .Select(e => (e.TryGetProperty("timestampLabel", out var t) ? t.GetString() ?? "" : "",
                                  e.TryGetProperty("title", out var ti) ? ti.GetString() ?? "" : ""))
                    .ToArray();
            }

            var claimsReferenced = GetArray("claimsReferenced");
            var disputedAck = GetArray("disputedClaimsAcknowledged");
            var explained = GetArray("explainedClaimIds");
            var honoredBeats = GetArray("honoredBeatClaimIds");

            string rawText = format switch
            {
                PackageFormat.Blog =>
                    $"TÍTULO: {GetString("title")}\n\nDEK: {GetString("dek")}\n\nCUERPO:\n{GetString("body")}\n\n" +
                    $"META-DESCRIPCIÓN: {GetString("metaDescription")}\n\nTAGS: {string.Join(", ", GetArray("tags"))}",

                PackageFormat.YouTubeLongForm =>
                    $"TÍTULO: {GetString("title")}\n\nHOOK: {GetString("hook")}\n\nCAPÍTULOS:\n" +
                    string.Join("\n", GetChapters("chapters").Select(c => $"  {c.label} {c.title}")) +
                    $"\n\nGUION:\n{GetString("script")}\n\nDESCRIPCIÓN:\n{GetString("description")}\n\n" +
                    $"TAGS: {string.Join(", ", GetArray("tags"))}\n\nIDEAS VISUALES:\n" +
                    string.Join("\n", GetArray("visualIdeas").Select(i => $"  - {i}")) +
                    $"\n\nCTA: {GetString("cta")}",

                PackageFormat.Shorts =>
                    $"HOOK: {GetString("hook")}\n\nGUION:\n{GetString("script")}\n\n" +
                    $"DURACIÓN OBJETIVO: {(root.TryGetProperty("durationTargetSeconds", out var d1) ? d1.ToString() : "?")}s\n\n" +
                    $"CTA: {GetString("cta")}\n\nHASHTAGS: {string.Join(", ", GetArray("hashtags"))}",

                PackageFormat.TikTokReels =>
                    $"HOOK: {GetString("hook")}\n\nGUION:\n{GetString("script")}\n\n" +
                    $"DURACIÓN OBJETIVO: {(root.TryGetProperty("durationTargetSeconds", out var d2) ? d2.ToString() : "?")}s\n\n" +
                    $"CTA EN PANTALLA: {GetString("onScreenCta")}\n\nHASHTAGS: {string.Join(", ", GetArray("hashtags"))}",

                PackageFormat.Podcast =>
                    $"HOOK / SHOW NOTES INTRO:\n{GetString("hookShowNotes")}\n\nGUÍA DE CONVERSACIÓN:\n" +
                    string.Join("\n", GetArray("talkingPoints").Select(p => $"  - {p}")) +
                    "\n\nCAPÍTULOS:\n" + string.Join("\n", GetChapters("chapters").Select(c => $"  {c.label} {c.title}")) +
                    $"\n\nSHOW NOTES:\n{GetString("showNotes")}\n\nCTA: {GetString("cta")}",

                _ => throw new NotSupportedException()
            };

            if (string.IsNullOrWhiteSpace(rawText))
                return new GenerationOutcome.ProviderError("El JSON no produjo contenido reconocible.");

            var draft = new Draft(rawText, claimsReferenced, disputedAck, explained, honoredBeats);
            return new GenerationOutcome.Success(draft);
        }
        catch (Exception ex)
        {
            return new GenerationOutcome.ProviderError($"No se pudo parsear/componer el resultado: {ex.Message}");
        }
    }

    private static string StripMarkdownFence(string text)
    {
        var match = MarkdownFence.Match(text.Trim());
        return match.Success ? match.Groups[1].Value : text;
    }

    private sealed record GeminiRequest([property: JsonPropertyName("contents")] GeminiContent[] Contents);
    private sealed record GeminiContent([property: JsonPropertyName("parts")] GeminiPart[] Parts);
    private sealed record GeminiPart([property: JsonPropertyName("text")] string Text);
    private sealed record GeminiResponse(
        [property: JsonPropertyName("candidates")] GeminiCandidate[]? Candidates,
        [property: JsonPropertyName("promptFeedback")] GeminiPromptFeedback? PromptFeedback);
    private sealed record GeminiCandidate([property: JsonPropertyName("content")] GeminiContent? Content);
    private sealed record GeminiPromptFeedback([property: JsonPropertyName("blockReason")] string? BlockReason);
}
