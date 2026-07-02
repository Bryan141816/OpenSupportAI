using Microsoft.EntityFrameworkCore;
using OpenSupportAI.Infrastructure.Repositories.Interface;
using OpenSupportAI.Infrastructure.Data;
using OpenSupportAI.Application.Repositories.Implementation;
using OpenSupportAI.Infrastructure.Integrations.Embeddings.Interface;
using OpenSupportAI.Infrastructure.Integrations.Embeddings;
using OpenSupportAI.Infrastructure.Data.Seed;
using OpenSupportAI.Application.CQRS.Command;
using OpenSupportAI.Application.CQRS.Query;

namespace OpenSupportAI.Infrastructure.DependencyInjection;

public static class DepencyInjection
{


  public static IServiceCollection AddInfrastructure(
      this IServiceCollection services,
      IConfiguration configuration)
  {
    services.AddDbContext<AppDbContext>(options =>
        options.UseSqlServer(
            configuration.GetConnectionString("DefaultConnection")));

    services.AddScoped<IKnowledgebaseRepositoy, KnowledgebaseRepository>();
    services.AddScoped<KnowledeBaseCommand>();
    services.AddScoped<KnowledgeBaseQuery>();
    services.AddScoped<IntentSeeder>();
    services.AddHttpClient<IEmbedding, Embedding>((serviceProvider, client) =>
    {
      var configuration = serviceProvider.GetRequiredService<IConfiguration>();

      client.BaseAddress = new Uri(configuration["Embedding:BaseUrl"]!);

      if (int.TryParse(configuration["Embedding:TimeoutSeconds"], out var timeout))
      {
        client.Timeout = TimeSpan.FromSeconds(timeout);
      }
    });

    return services;
  }
}