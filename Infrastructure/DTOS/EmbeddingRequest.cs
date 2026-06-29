namespace OpenSupportAI.Infrastructure.DTOS;

public class EmbeddingRequest
{
    public string Model { get; set; } = "nomic-embed-text";
    public string Prompt { get; set; } = string.Empty;
}