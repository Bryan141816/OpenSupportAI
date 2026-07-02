using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.Data.SqlTypes;

namespace OpenSupportAI.Domain.Entities;

public class IntentsCategory
{
  public int Id { get; set; }
  public string Name { get; set; } = string.Empty;

  public ICollection<IntentsPatterns> Patterns { get; set; } = new List<IntentsPatterns>();
}