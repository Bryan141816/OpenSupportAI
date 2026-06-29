namespace OpenSupportAI.Infrastructure.Integrations.Embeddings.Interface;

public interface IEmbedding
{
  Task<float[]> Generate(string text);
}