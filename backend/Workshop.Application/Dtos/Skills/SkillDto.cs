namespace Workshop.Application.Dtos.Skills
{
  public class SkillDto
  {
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Instructions { get; set; } = string.Empty;

    public bool Active { get; set; }

    /// <summary>Chaves de recursos aprovados (arquivos .md).</summary>
    public List<string> Resources { get; set; } = [];

    /// <summary>Chaves de scripts aprovados.</summary>
    public List<string> Scripts { get; set; } = [];
  }
}
