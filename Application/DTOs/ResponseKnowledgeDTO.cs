namespace OpenSupportAI.Application.DTOS;

public class ResponseKnowledgeBaseDTO
{
  public int Id { get; set; }
  public string Question { get; set; } = string.Empty;

  public string Answer { get; set; } = string.Empty;
}