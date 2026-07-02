namespace OpenSupportAI.Infrastructure.DTOS;

using System.Text.Json.Serialization;

public class EmbeddingResponse
{
    [JsonPropertyName("embedding")]
    public float[] Embedding { get; set; } = [];
}


public class BatchEmbeddingResponse
{
    [JsonPropertyName("embeddings")]
    public float[][] Embeddings { get; set; } = [];
}