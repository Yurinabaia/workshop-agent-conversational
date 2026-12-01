using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Workshop.Domain.Entities.Tools
{
  /// <summary>Função do catálogo do backend exposta ao agente com uma descrição editável.</summary>
  [Table("tools")]
  public class ToolEntity
  {
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; set; }

    /// <summary>Chave da função no FunctionCatalog; também é o nome da ferramenta para o modelo.</summary>
    [Required]
    [MaxLength(100)]
    [Column("function_key")]
    public string FunctionKey { get; set; } = string.Empty;

    /// <summary>Descrição recebida pelo modelo — é ela que o faz decidir quando chamar a ferramenta.</summary>
    [Required]
    [Column("description")]
    public string Description { get; set; } = string.Empty;

    /// <summary>Texto mostrado no chat enquanto a ferramenta executa.</summary>
    [Required]
    [MaxLength(200)]
    [Column("status_text")]
    public string StatusText { get; set; } = string.Empty;

    [Required]
    [Column("active")]
    public bool Active { get; set; }
  }
}
