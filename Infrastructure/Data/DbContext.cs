using Microsoft.EntityFrameworkCore;
using OpenSupportAI.Domain.Entities;

namespace OpenSupportAI.Infrastructure.Data;

public class AppDbContext : DbContext
{
  public AppDbContext(DbContextOptions<AppDbContext> options)
      : base(options)
  {
  }

  public DbSet<KnowledgeBased> KnowledgeBased => Set<KnowledgeBased>();
  public DbSet<IntentsCategory> IntentsCategory => Set<IntentsCategory>();
  public DbSet<IntentsPatterns> IntentsPatterns => Set<IntentsPatterns>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<KnowledgeBased>(entity =>
    {
      entity.HasKey(e => e.Id);

      entity.Property(e => e.Question)
                .HasMaxLength(2000);
    });
  }
}