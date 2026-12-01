using Workshop.Application.Dtos.AgentSettings;

namespace Workshop.Application.Services.AgentSettings
{
  public interface IAgentSettingsService
  {
    Task<AgentSettingsDto> GetAsync();
    Task<AgentSettingsDto> UpdateAsync(AgentSettingsDto dto);
    Task<AgentSettingsDto> ResetPromptAsync();
  }
}
