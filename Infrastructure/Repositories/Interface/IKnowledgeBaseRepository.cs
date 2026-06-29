using OpenSupportAI.Domain.Entities;
using OpenSupportAI.Infrastructure.DTOS;

namespace OpenSupportAI.Infrastructure.Repositories.Interface;

public interface IKnowledgebaseRepositoy
{
  Task CreateAsync(CreateKnowledgeBaseDto dto);
  Task<KnowledgeBased?> SearchEmbedding(float[] embedding);
}