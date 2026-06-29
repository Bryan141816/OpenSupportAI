using OpenSupportAI.Application.DTOS.Request;
using OpenSupportAI.Infrastructure.DTOS;
using OpenSupportAI.Infrastructure.Integrations.Embeddings;
using OpenSupportAI.Infrastructure.Integrations.Embeddings.Interface;
using OpenSupportAI.Infrastructure.Repositories.Interface;

namespace OpenSupportAI.Application.CQRS;

public class SearcKnowledgeBase
{
  private readonly IEmbedding _embedding;
  private readonly IKnowledgebaseRepositoy _knowledgebase;

  public SearcKnowledgeBase(IEmbedding embedding, IKnowledgebaseRepositoy knowledgebase)
  {
    _embedding = embedding;
    _knowledgebase = knowledgebase;
  }
  public async Task<KnowledgeBaseReq> Search(string value)
  {
    try
    {
      var embedding = await _embedding.Generate(value);
      if (embedding != null)
      {
        var result = await _knowledgebase.SearchEmbedding(embedding);
        if (result == null)
        {
          throw new Exception("Error occured while searching");
        }
        return new KnowledgeBaseReq
        {
          Question = result.Question,
          Answer = result.Answer
        };
      }
      throw new Exception("Error occured while searching");
    }
    catch (Exception e)
    {
      throw new Exception("Error occured while searching");
    }
  }
}