using OpenSupportAI.Application.DTOS.Request;
using OpenSupportAI.Infrastructure.DTOS;
using OpenSupportAI.Infrastructure.Integrations.Embeddings;
using OpenSupportAI.Infrastructure.Integrations.Embeddings.Interface;
using OpenSupportAI.Infrastructure.Repositories.Interface;

namespace OpenSupportAI.Application.CQRS;

public class CreateKnowledgeBase
{
  private readonly IEmbedding _embedding;
  private readonly IKnowledgebaseRepositoy _knowledgebase;

  public CreateKnowledgeBase(IEmbedding embedding, IKnowledgebaseRepositoy knowledgebase)
  {
    _embedding = embedding;
    _knowledgebase = knowledgebase;
  }
  public async Task<bool> Add(KnowledgeBaseReq data)
  {
    try
    {
      var embedding = await _embedding.Generate(data.Question);
      if (embedding != null)
      {
        var entity = new CreateKnowledgeBaseDto
        {
          Question = data.Question,
          Answer = data.Answer,
          Embedding = embedding
        };
        await _knowledgebase.CreateAsync(entity);
        return true;
      }
      return false;
    }
    catch (Exception e)
    {
      return false;
    }
  }
}