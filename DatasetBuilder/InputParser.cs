namespace SpeciesTrainer.DatasetBuilder;

public static class InputParser
{
    public static List<SpeciesItem> Parse(string filePath)
    {
        var items = new List<SpeciesItem>();
        string currentCategory = "";

        foreach (var line in File.ReadLines(filePath))
        {
            var trimmed = line.Trim();
            if (string.IsNullOrWhiteSpace(trimmed))
                continue;

            // All-caps line = category header
            if (trimmed == trimmed.ToUpperInvariant() && trimmed.Any(char.IsLetter))
            {
                currentCategory = trimmed;
            }
            else
            {
                items.Add(new SpeciesItem
                {
                    Category = currentCategory,
                    NameCs = trimmed
                });
            }
        }

        return items;
    }
}
