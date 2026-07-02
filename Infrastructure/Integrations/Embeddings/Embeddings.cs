using System.Text.Json;
using OpenSupportAI.Infrastructure.DTOS;
using OpenSupportAI.Infrastructure.Integrations.Embeddings.Interface;

namespace OpenSupportAI.Infrastructure.Integrations.Embeddings;

public class Embedding : IEmbedding
{
  private readonly HttpClient _client;

  public Embedding(HttpClient client)
  {
    _client = client;
  }

  public async Task<float[]> Generate(string text)
  {
    var request = new EmbeddingRequest
    {
      Prompt = text
    };

    var response = await _client.PostAsJsonAsync(
        "api/embeddings",
        request);

    response.EnsureSuccessStatusCode();

    var result = await response.Content.ReadFromJsonAsync<EmbeddingResponse>();

    return result?.Embedding ?? [];
  }

  public async Task<float[][]> Generate(IEnumerable<string> texts)
  {
    var request = new BatchEmbeddingRequest
    {
      Prompt = texts.ToArray()
    };
    var json = JsonSerializer.Serialize(request, new JsonSerializerOptions
    {
      WriteIndented = true
    });

    Console.WriteLine(json);
    var response = await _client.PostAsJsonAsync(
        "api/embed",
        request);



    response.EnsureSuccessStatusCode();

    var result = await response.Content.ReadFromJsonAsync<BatchEmbeddingResponse>();

    return result?.Embeddings ?? [];
  }
}