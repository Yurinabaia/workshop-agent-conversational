using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Workshop.Domain.Entities.Skills
{
  [Table("skills")]
  public class SkillEntity
  {
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Column("description")]
    public string Description { get; set; } = string.Empty;

    [Required]
    [Column("instructions")]
    public string Instructions { get; set; } = string.Empty;

    [Required]
    [Column("active")]
    public bool Active { get; set; }

    /// <summary>JSON: chaves de recursos aprovados (arquivos .md em Content/resources).</summary>
    [Required]
    [Column("resources")]
    public string Resources { get; set; } = "[]";

    /// <summary>JSON: chaves de scripts aprovados (ScriptCatalog).</summary>
    [Required]
    [Column("scripts")]
    public string Scripts { get; set; } = "[]";
  }
}
