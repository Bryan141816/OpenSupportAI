namespace OpenSupportAI.Application.DTOS.Request;

public class KnowledgeBaseReq
{
  public string Question { get; set; } = string.Empty;

  public string Answer { get; set; } = string.Empty;
}