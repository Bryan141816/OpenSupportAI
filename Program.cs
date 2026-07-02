using Microsoft.EntityFrameworkCore;
using OpenSupportAI.Infrastructure.Data;
using OpenSupportAI.Infrastructure.Data.Seed;
using OpenSupportAI.Infrastructure.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddInfrastructure(builder.Configuration);
var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}
if (args.Length > 0 && args[0].Equals("seed", StringComparison.OrdinalIgnoreCase))
{
    using var scope = app.Services.CreateScope();

    var seeder = scope.ServiceProvider.GetRequiredService<IntentSeeder>();

    await seeder.SeedAsync("Infrastructure\\Data\\Seed\\intents.json");

    Console.WriteLine("Intent seeding completed.");

    return;
}
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
