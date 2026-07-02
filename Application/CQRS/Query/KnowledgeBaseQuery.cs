using OpenSupportAI.Application.DTOS;
using OpenSupportAI.Infrastructure.Integrations.Embeddings.Interface;
using OpenSupportAI.Infrastructure.Repositories.Interface;

namespace OpenSupportAI.Application.CQRS.Query;

public class KnowledgeBaseQuery
{
  private readonly IEmbedding _embedding;
  private readonly IKnowledgebaseRepositoy _knowledgebase;

  public KnowledgeBaseQuery(IEmbedding embedding, IKnowledgebaseRepositoy knowledgebase)
  {
    _embedding = embedding;
    _knowledgebase = knowledgebase;
  }
  public async Task<ResponseKnowledgeBaseDTO> Get(int Id)
  {
    try
    {
      var result = await _knowledgebase.Get(Id);
      if (result == null)
      {
        throw new Exception("Knowledgebase record not found");
      }
      return result;
    }
    catch (Exception e)
    {
      throw new Exception(e.Message);
    }
  }
  public async Task<ResponseKnowledgeBaseDTO> Search(string value)
  {
    try
    {
      var similar = await _knowledgebase.GetSimilar(value);
      if (similar != null)
      {
        return similar;
      }
      var embedding = await _embedding.Generate(value);
      if (embedding != null)
      {
        var result = await _knowledgebase.SearchEmbedding(embedding);
        if (result == null)
        {
          throw new Exception("Error occured while searching");
        }
        return new ResponseKnowledgeBaseDTO
        {
          Id = result.Id,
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
  public async Task<ResponseKnowledgeBaseDTO[]> GetAll()
  {
    try
    {
      return await _knowledgebase.GetAll();
    }
    catch (Exception e)
    {
      throw new Exception(e.Message);
    }
  }

}