
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.Data.SqlTypes;

namespace OpenSupportAI.Domain.Entities;

public class KnowledgeBased
{
  public int Id { get; set; }
  public string Question { get; set; } = string.Empty;
  public string Answer { get; set; } = string.Empty;
  [Column(TypeName = "vector(768)")]
   public SqlVector<float> Embedding { get; set; } = new SqlVector<float>();
}