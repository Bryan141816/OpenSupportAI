using Microsoft.EntityFrameworkCore;
using OpenSupportAI.Infrastructure.Repositories.Interface;
using OpenSupportAI.Infrastructure.Data;
using OpenSupportAI.Application.Repositories.Implementation;
using OpenSupportAI.Infrastructure.Integrations.Embeddings.Interface;
using OpenSupportAI.Infrastructure.Integrations.Embeddings;
using OpenSupportAI.Application.CQRS;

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
    services.AddScoped<CreateKnowledgeBase>();
    services.AddScoped<SearcKnowledgeBase>();
    services.AddHttpClient<IEmbedding, Embedding>(client =>
   {
     client.BaseAddress = new Uri("http://localhost:11434/");
     client.Timeout = TimeSpan.FromSeconds(30);
   });

    return services;
  }
}