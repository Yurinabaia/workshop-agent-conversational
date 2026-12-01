namespace Workshop.Application.Dtos.AgentSettings
{
  public class AgentSettingsDto
  {
    public string Name { get; set; } = string.Empty;

    public string SystemPrompt { get; set; } = string.Empty;

    public DateTime UpdatedAt { get; set; }
  }
}
