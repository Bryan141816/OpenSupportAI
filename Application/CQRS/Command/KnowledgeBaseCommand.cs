
using OpenSupportAI.Application.DTOS;
using OpenSupportAI.Infrastructure.DTOS;
using OpenSupportAI.Infrastructure.Integrations.Embeddings.Interface;
using OpenSupportAI.Infrastructure.Repositories.Interface;

namespace OpenSupportAI.Application.CQRS.Command;

public class KnowledeBaseCommand
{
  private readonly IEmbedding _embedding;
  private readonly IKnowledgebaseRepositoy _knowledgebase;

  public KnowledeBaseCommand(IEmbedding embedding, IKnowledgebaseRepositoy knowledgebase)
  {
    _embedding = embedding;
    _knowledgebase = knowledgebase;
  }

  public async Task<bool> Add(CreateKnowledgeBaseDTO data)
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
    throw new InvalidOperationException("Something went wrong while converting to embedding");
  }
  public async Task<bool> Delete(int Id)
  {
    return await _knowledgebase.DeleteAsync(Id);
  }
  public async Task<ResponseKnowledgeBaseDTO> Update(UpdateKnowledgeBaseDto dto)
  {
    float[]? newEmbedding = null;
    if (dto.Question != null)
    {
      newEmbedding = await _embedding.Generate(dto.Question) ?? throw new Exception("Something went wrong while converting to embedding");
    }
    return await _knowledgebase.Update(dto, newEmbedding);
  }
}