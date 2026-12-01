using Workshop.Application.Dtos.AgentSettings;
using Workshop.Domain.Entities.AgentSettings;

namespace Workshop.Application.Extensions.AgentSettings
{
  public static class AgentSettingsExtensions
  {
    public static AgentSettingsDto ToDto(this AgentSettingsEntity entity) => new()
    {
      Name = entity.Name,
      SystemPrompt = entity.SystemPrompt,
      UpdatedAt = entity.UpdatedAt
    };
  }
}
