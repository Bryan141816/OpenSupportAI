using OpenSupportAI.Infrastructure.DTOS;
using OpenSupportAI.Infrastructure.Integrations.Embeddings.Interface;

namespace OpenSupportAI.Infrastructure.Integrations.Embeddings;

public class Embedding : IEmbedding
{
  private HttpClient _client;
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
}