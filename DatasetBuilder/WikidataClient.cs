using System.Net.Http.Json;
using System.Text.Json;

namespace SpeciesTrainer.DatasetBuilder;

public class WikidataClient
{
    private readonly HttpClient _http;

    public WikidataClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<(string? wikidataId, string? latinName, string? imageUrl, string? csWikiTitle)> LookupAsync(string czechName)
    {
        // Step 1: search
        var searchUrl = $"https://www.wikidata.org/w/api.php?action=wbsearchentities&search={Uri.EscapeDataString(czechName)}&language=cs&format=json&origin=*";

        JsonDocument? searchDoc;
        try
        {
            searchDoc = await _http.GetFromJsonAsync<JsonDocument>(searchUrl);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  [error] search failed for '{czechName}': {ex.Message}");
            return (null, null, null, null);
        }

        if (searchDoc == null)
            return (null, null, null, null);

        var searchResults = searchDoc.RootElement.GetProperty("search");
        if (searchResults.GetArrayLength() == 0)
        {
            Console.WriteLine($"  [missing] no result for '{czechName}'");
            return (null, null, null, null);
        }

        // Step 2: pick best result – prefer exact label match
        string? bestId = null;
        foreach (var result in searchResults.EnumerateArray())
        {
            var label = result.TryGetProperty("label", out var lProp) ? lProp.GetString() : null;
            var id = result.TryGetProperty("id", out var idProp) ? idProp.GetString() : null;
            if (id == null) continue;

            if (bestId == null)
                bestId = id;

            if (string.Equals(label, czechName, StringComparison.OrdinalIgnoreCase))
            {
                bestId = id;
                break;
            }
        }

        if (bestId == null)
        {
            Console.WriteLine($"  [missing] no valid entity for '{czechName}'");
            return (null, null, null, null);
        }

        // Step 3: fetch entity detail
        var detailUrl = $"https://www.wikidata.org/wiki/Special:EntityData/{bestId}.json";
        JsonDocument? detailDoc;
        try
        {
            detailDoc = await _http.GetFromJsonAsync<JsonDocument>(detailUrl);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  [error] entity detail failed for '{bestId}': {ex.Message}");
            return (bestId, null, null, null);
        }

        if (detailDoc == null)
            return (bestId, null, null, null);

        var entities = detailDoc.RootElement.GetProperty("entities");
        if (!entities.TryGetProperty(bestId, out var entity))
            return (bestId, null, null, null);

        // Latin name: labels.la -> labels.en
        string? latinName = null;
        if (entity.TryGetProperty("labels", out var labels))
        {
            if (labels.TryGetProperty("la", out var la))
                latinName = la.GetProperty("value").GetString();
            else if (labels.TryGetProperty("en", out var en))
                latinName = en.GetProperty("value").GetString();
        }

        // Image: claims.P18
        string? imageUrl = null;
        if (entity.TryGetProperty("claims", out var claims) &&
            claims.TryGetProperty("P18", out var p18) &&
            p18.GetArrayLength() > 0)
        {
            var firstClaim = p18[0];
            var fileName = firstClaim
                .GetProperty("mainsnak")
                .GetProperty("datavalue")
                .GetProperty("value")
                .GetString();

            if (!string.IsNullOrWhiteSpace(fileName))
            {
                imageUrl = $"https://commons.wikimedia.org/wiki/Special:FilePath/{Uri.EscapeDataString(fileName)}";
            }
        }

        if (imageUrl == null)
            Console.WriteLine($"  [missing image] '{czechName}' ({bestId})");

        // Czech Wikipedia page title via sitelinks
        string? csWikiTitle = null;
        if (entity.TryGetProperty("sitelinks", out var sitelinks) &&
            sitelinks.TryGetProperty("cswiki", out var cswiki))
        {
            csWikiTitle = cswiki.GetProperty("title").GetString();
        }

        return (bestId, latinName, imageUrl, csWikiTitle);
    }
}
