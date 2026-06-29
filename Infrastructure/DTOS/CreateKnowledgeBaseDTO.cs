namespace OpenSupportAI.Infrastructure.DTOS;

public class CreateKnowledgeBaseDto
{
    public string Question { get; set; } = string.Empty;

    public string Answer { get; set; } = string.Empty;

    public float[]? Embedding { get; set; }
}