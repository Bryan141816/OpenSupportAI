using System.Text.Json.Serialization;

public class IntentSeed
{
    [JsonPropertyName("intents")]
    public List<IntentCategorySeed> Intents { get; set; } = [];
}

public class IntentCategorySeed
{
    [JsonPropertyName("category")]
    public string Category { get; set; } = string.Empty;

    [JsonPropertyName("patterns")]
    public List<string> Patterns { get; set; } = [];
}