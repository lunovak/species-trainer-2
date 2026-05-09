using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using SpeciesTrainer.DatasetBuilder;

if (args.Length == 0)
{
    Console.WriteLine("Usage: dotnet run <input.txt>");
    return 1;
}

var inputFile = args[0];
if (!File.Exists(inputFile))
{
    Console.WriteLine($"File not found: {inputFile}");
    return 1;
}

Console.WriteLine($"Parsing {inputFile}...");
var items = InputParser.Parse(inputFile);
Console.WriteLine($"Found {items.Count} organisms.");

using var httpClient = new HttpClient();
httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("SpeciesTrainer/1.0 (personal educational project; contact: ludekn@seznam.cz)");

var wikidata = new WikidataClient(httpClient);
var wikipedia = new WikipediaClient(httpClient);

for (int i = 0; i < items.Count; i++)
{
    var item = items[i];
    Console.WriteLine($"[{i + 1}/{items.Count}] {item.NameCs}");

    var (wikidataId, latinName, imageUrl, csWikiTitle) = await wikidata.LookupAsync(item.NameCs);

    item.WikidataId = wikidataId;
    item.NameLatin = latinName;
    item.ImageUrl = imageUrl;
    item.Status = imageUrl != null ? "ok" : (wikidataId != null ? "missing" : "missing");

    if (csWikiTitle != null)
    {
        await Task.Delay(500);
        var (summary, wikiUrl) = await wikipedia.GetSummaryAsync(csWikiTitle, "cs");
        item.Summary = summary;
        item.WikipediaUrl = wikiUrl;
    }

    // Be polite to the APIs
    await Task.Delay(3000);
}

var outputPath = "dataset.json";
var jsonOptions = new JsonSerializerOptions
{
    WriteIndented = true,
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
};

var json = JsonSerializer.Serialize(items, jsonOptions);
await File.WriteAllTextAsync(outputPath, json);

Console.WriteLine($"\nDone. Written to {outputPath}");
Console.WriteLine($"  ok: {items.Count(x => x.Status == "ok")}");
Console.WriteLine($"  missing: {items.Count(x => x.Status == "missing")}");
Console.WriteLine($"  ambiguous: {items.Count(x => x.Status == "ambiguous")}");

return 0;
