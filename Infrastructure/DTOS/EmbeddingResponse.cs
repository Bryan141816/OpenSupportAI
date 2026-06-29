namespace OpenSupportAI.Infrastructure.DTOS;

using System.Text.Json.Serialization;

public class EmbeddingResponse
{
    [JsonPropertyName("embedding")]
    public float[] Embedding { get; set; } = [];
}