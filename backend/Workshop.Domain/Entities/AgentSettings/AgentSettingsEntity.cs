using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Workshop.Domain.Entities.AgentSettings
{
  /// <summary>Configuração única do agente (nome e system prompt).</summary>
  [Table("agent_settings")]
  public class AgentSettingsEntity
  {
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("id")]
    public int Id { get; set; } = 1;

    [Required]
    [MaxLength(100)]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Column("system_prompt")]
    public string SystemPrompt { get; set; } = string.Empty;

    [Required]
    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; }
  }
}
