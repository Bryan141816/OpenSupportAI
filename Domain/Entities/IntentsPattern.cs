using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.Data.SqlTypes;

namespace OpenSupportAI.Domain.Entities;

public class IntentsPatterns
{
  public int Id { get; set; }
  public string Value { get; set; } = string.Empty;
  [Column(TypeName = "vector(768)")]
  public SqlVector<float> Embedding { get; set; } = new SqlVector<float>();

  public int CategoryId { get; set; }

  public IntentsCategory Category { get; set; } = null!;
}