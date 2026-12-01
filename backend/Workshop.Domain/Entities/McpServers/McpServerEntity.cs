using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Workshop.Domain.Entities.McpServers
{
  [Table("mcp_servers")]
  public class McpServerEntity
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
    [MaxLength(500)]
    [Column("url")]
    public string Url { get; set; } = string.Empty;

    [Required]
    [Column("active")]
    public bool Active { get; set; }

    /// <summary>JSON: nomes das ferramentas do servidor habilitadas para o agente.</summary>
    [Required]
    [Column("enabled_tools")]
    public string EnabledTools { get; set; } = "[]";
  }
}
