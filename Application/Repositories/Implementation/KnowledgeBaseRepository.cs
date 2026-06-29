using Microsoft.Data.SqlTypes;
using Microsoft.EntityFrameworkCore;
using OpenSupportAI.Domain.Entities;
using OpenSupportAI.Infrastructure.Data;
using OpenSupportAI.Infrastructure.DTOS;
using OpenSupportAI.Infrastructure.Repositories.Interface;

namespace OpenSupportAI.Application.Repositories.Implementation;

public class KnowledgebaseRepository : IKnowledgebaseRepositoy
{
  private readonly AppDbContext _context;

  public KnowledgebaseRepository(AppDbContext context)
  {
    _context = context;
  }
  public async Task CreateAsync(CreateKnowledgeBaseDto dto)
  {
    var entity = new KnowledgeBased
    {
      Question = dto.Question,
      Answer = dto.Answer,
      Embedding = dto.Embedding == null
            ? default
            : new SqlVector<float>(dto.Embedding)
    };
    _context.KnowledgeBased.Add(entity);
    await _context.SaveChangesAsync();
  }
  public async Task<KnowledgeBased?> SearchEmbedding(float[] embedding)
  {
    var vector = new SqlVector<float>(embedding);

    var result = await _context.KnowledgeBased
        .OrderBy(k => EF.Functions.VectorDistance(
            "cosine",
            k.Embedding!,
            vector))
        .FirstOrDefaultAsync();
    
    return result;
  }
}