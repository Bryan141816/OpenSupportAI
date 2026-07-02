using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlTypes;
using OpenSupportAI.Domain.Entities;
using OpenSupportAI.Infrastructure.Integrations.Embeddings.Interface;

namespace OpenSupportAI.Infrastructure.Data.Seed;

public class IntentSeeder
{
  private readonly AppDbContext _db;
  private readonly IEmbedding _embedding;

  public IntentSeeder(
      AppDbContext db,
      IEmbedding embedding)
  {
    _db = db;
    _embedding = embedding;
  }
  public async Task SeedAsync(string jsonPath)
  {
    var json = await File.ReadAllTextAsync(jsonPath);

    var data = JsonSerializer.Deserialize<IntentSeed>(json);

    Console.WriteLine($"Intent count: {data?.Intents.Count}");

    foreach (var intent in data!.Intents)
    {
      Console.WriteLine($"Category: {intent.Category}");

      foreach (var pattern in intent.Patterns)
      {
        Console.WriteLine($"  - {pattern}");
      }
    }

    var allPatterns = data.Intents
        .SelectMany(x => x.Patterns)
        .ToList();

    Console.WriteLine($"Total patterns: {allPatterns.Count}");

    foreach (var pattern in allPatterns)
    {
      Console.WriteLine(pattern);
    }

    // This is where you're currently calling Generate
    var embeddings = await _embedding.Generate(allPatterns);


    int embeddingIndex = 0;

    foreach (var intent in data.Intents)
    {
      //---------------------------------------
      // Find or create category
      //---------------------------------------

      var category = await _db.IntentsCategory
          .FirstOrDefaultAsync(x => x.Name == intent.Category);

      if (category == null)
      {
        category = new IntentsCategory
        {
          Name = intent.Category
        };

        _db.IntentsCategory.Add(category);
        await _db.SaveChangesAsync();
      }

      //---------------------------------------
      // Add patterns
      //---------------------------------------

      foreach (var pattern in intent.Patterns)
      {
        if (await _db.IntentsPatterns.AnyAsync(x =>
                x.CategoryId == category.Id &&
                x.Value == pattern))
        {
          embeddingIndex++;
          continue;
        }

        _db.IntentsPatterns.Add(new IntentsPatterns
        {
          Value = pattern,
          CategoryId = category.Id,
          Category = category,
          Embedding = new SqlVector<float>(embeddings[embeddingIndex])
        });

        embeddingIndex++;
      }
    }

    await _db.SaveChangesAsync();
  }
}