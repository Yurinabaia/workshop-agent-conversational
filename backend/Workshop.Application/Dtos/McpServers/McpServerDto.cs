namespace Workshop.Application.Dtos.McpServers
{
  public class McpServerDto
  {
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Url { get; set; } = string.Empty;

    public bool Active { get; set; }

    /// <summary>Nomes das ferramentas do servidor liberadas para o agente.</summary>
    public List<string> EnabledTools { get; set; } = [];
  }
}
