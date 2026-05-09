using System.Net.Http.Json;
using System.Text.Json;

namespace SpeciesTrainer.DatasetBuilder;

public class WikipediaClient
{
    private const int MaxSummaryLength = 300;
    private readonly HttpClient _http;

    public WikipediaClient(HttpClient http)
    {
        _http = http;
    }

    /// <summary>
    /// Fetches a short summary for the given Wikipedia page title.
    /// Tries Czech first, falls back to English.
    /// Returns (summary, canonicalUrl) or (null, null) on failure.
    /// </summary>
    public async Task<(string? summary, string? url)> GetSummaryAsync(string pageTitle, string lang = "cs")
    {
        var result = await FetchAsync(pageTitle, lang);
        if (result.summary != null)
            return result;

        // Fallback: try English
        if (lang != "en")
        {
            Console.WriteLine($"  [wiki] no {lang} summary, trying 'en' for '{pageTitle}'");
            result = await FetchAsync(pageTitle, "en");
        }

        return result;
    }

    private async Task<(string? summary, string? url)> FetchAsync(string pageTitle, string lang)
    {
        var encodedTitle = Uri.EscapeDataString(pageTitle.Replace(' ', '_'));
        var url = $"https://{lang}.wikipedia.org/api/rest_v1/page/summary/{encodedTitle}";

        JsonDocument? doc;
        try
        {
            doc = await _http.GetFromJsonAsync<JsonDocument>(url);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  [wiki] summary request failed for '{pageTitle}' ({lang}): {ex.Message}");
            return (null, null);
        }

        if (doc == null)
            return (null, null);

        var root = doc.RootElement;

        string? extract = root.TryGetProperty("extract", out var extractProp)
            ? extractProp.GetString()
            : null;

        if (string.IsNullOrWhiteSpace(extract))
            return (null, null);

        // Truncate to ~300 characters at a sentence/word boundary
        if (extract.Length > MaxSummaryLength)
        {
            extract = extract[..MaxSummaryLength].TrimEnd();
            // Cut at last space to avoid mid-word truncation
            int lastSpace = extract.LastIndexOf(' ');
            if (lastSpace > MaxSummaryLength / 2)
                extract = extract[..lastSpace];
            extract += "…";
        }

        string? pageUrl = root.TryGetProperty("content_urls", out var contentUrls) &&
                          contentUrls.TryGetProperty("desktop", out var desktop) &&
                          desktop.TryGetProperty("page", out var page)
            ? page.GetString()
            : null;

        return (extract, pageUrl);
    }
}
