using System.Text.Json.Serialization;

namespace OpenSupportAI.Infrastructure.DTOS;

public class EmbeddingRequest
{
    [JsonPropertyName("model")]
    public string Model { get; set; } = "nomic-embed-text";
    public string Prompt { get; set; } = string.Empty;
}

public class BatchEmbeddingRequest
{
    [JsonPropertyName("model")]
    public string Model { get; set; } = "nomic-embed-text";
    [JsonPropertyName("input")]
    public string[] Prompt { get; set; } = [];
}