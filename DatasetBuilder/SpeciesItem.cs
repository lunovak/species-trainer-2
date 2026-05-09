namespace SpeciesTrainer.DatasetBuilder;

public class SpeciesItem
{
    public string Category { get; set; } = "";
    public string NameCs { get; set; } = "";
    public string? NameLatin { get; set; }
    public string? WikidataId { get; set; }
    public string? ImageUrl { get; set; }
    public string? Summary { get; set; }
    public string? WikipediaUrl { get; set; }
    public string Status { get; set; } = "missing";
}
