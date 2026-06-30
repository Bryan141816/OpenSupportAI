namespace OpenSupportAI.Application.DTOS;

public class UpdateKnowledgeBaseDto
{
    public int Id { get; set; }

    public string? Question { get; set; }

    public string? Answer { get; set; }
}