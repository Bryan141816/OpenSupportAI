using Microsoft.Data.SqlTypes;
using Microsoft.EntityFrameworkCore;
using OpenSupportAI.Application.DTOS;
using OpenSupportAI.Application.Exceptions;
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

    return await _context.KnowledgeBased
        .Where(k => EF.Functions.VectorDistance(
            "cosine",
            k.Embedding!,
            vector) < 0.25)
        .OrderBy(k => EF.Functions.VectorDistance(
            "cosine",
            k.Embedding!,
            vector))
        .FirstOrDefaultAsync();
  }
  public async Task<ResponseKnowledgeBaseDTO?> Get(int id)
  {
    return await _context.KnowledgeBased
        .Where(x => x.Id == id)
        .Select(x => new ResponseKnowledgeBaseDTO
        {
          Id = x.Id,
          Question = x.Question,
          Answer = x.Answer
        })
        .FirstOrDefaultAsync();
  }
  public async Task<ResponseKnowledgeBaseDTO?> GetSimilar(string value)
  {
    var results = await _context.KnowledgeBased
    .Where(x => EF.Functions.Like(x.Question, $"%{value}%"))
    .Select(x => new ResponseKnowledgeBaseDTO
    {
      Id = x.Id,
      Question = x.Question,
      Answer = x.Answer
    })
    .FirstOrDefaultAsync();
    return results;
  }
  public async Task<ResponseKnowledgeBaseDTO[]> GetAll()
  {
    return await _context.KnowledgeBased.Select(x => new ResponseKnowledgeBaseDTO
    {
      Id = x.Id,
      Question = x.Question,
      Answer = x.Answer
    }).ToArrayAsync();
  }
  public async Task<bool> DeleteAsync(int id)
  {
    var entity = await _context.KnowledgeBased.FindAsync(id);

    if (entity == null)
    {
      throw new NotFoundException("Knowledgebase record not found");
    }

    _context.KnowledgeBased.Remove(entity);
    await _context.SaveChangesAsync();

    return true;
  }

  public async Task<ResponseKnowledgeBaseDTO> Update(UpdateKnowledgeBaseDto data, float[]? newEmbedding)
  {
    var entity = await _context.KnowledgeBased.FindAsync(data.Id);

    if (entity == null)
    {
      throw new NotFoundException("Knowledgebase record not found");
    }

    if (data.Question != null)
    {
      entity.Question = data.Question;
    }
    if (newEmbedding != null)
    {
      entity.Embedding = new SqlVector<float>(newEmbedding);
    }

    if (data.Answer != null)
    {
      entity.Answer = data.Answer;
    }

    await _context.SaveChangesAsync();

    return new ResponseKnowledgeBaseDTO
    {
      Id = entity.Id,
      Question = entity.Question,
      Answer = entity.Answer
    };
  }
}