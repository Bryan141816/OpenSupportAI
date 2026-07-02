using OpenSupportAI.Application.DTOS;
using OpenSupportAI.Domain.Entities;
using OpenSupportAI.Infrastructure.DTOS;

namespace OpenSupportAI.Infrastructure.Repositories.Interface;

public interface IKnowledgebaseRepositoy
{
  Task CreateAsync(CreateKnowledgeBaseDto dto);
  Task<ResponseKnowledgeBaseDTO?> Get(int id);
  Task<KnowledgeBased?> SearchEmbedding(float[] embedding);
  Task<ResponseKnowledgeBaseDTO?> GetSimilar(string value);
  Task<ResponseKnowledgeBaseDTO[]> GetAll();
  Task<bool> DeleteAsync(int id);
  Task<ResponseKnowledgeBaseDTO> Update(UpdateKnowledgeBaseDto data, float[]? newEmbedding);
}