using OpenSupportAI.Application.DTOS;
using OpenSupportAI.Application.Exceptions;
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
    var result = await _knowledgebase.Get(Id);
    if (result == null)
    {
      throw new NotFoundException("Knowledgebase record not found");
    }
    return result;
  }
  public async Task<ResponseKnowledgeBaseDTO> Search(string value)
  {

    if (string.IsNullOrWhiteSpace(value))
      throw new ValidationException("Query is required.");

    var similar = await _knowledgebase.GetSimilar(value);
    if (similar != null)
      return similar;

    var embedding = await _embedding.Generate(value);

    if (embedding == null)
      throw new InvalidOperationException("Embedding generation failed.");

    var result = await _knowledgebase.SearchEmbedding(embedding);

    if (result == null)
      throw new NotFoundException("No similar knowledge found.");

    return new ResponseKnowledgeBaseDTO
    {
      Id = result.Id,
      Question = result.Question,
      Answer = result.Answer
    };

  }
  public async Task<ResponseKnowledgeBaseDTO[]> GetAll()
  {
    return await _knowledgebase.GetAll();
  }
}