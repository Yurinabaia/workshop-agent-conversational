using Microsoft.AspNetCore.Mvc;
using Workshop.Api.Filter;
using Workshop.Application.Dtos.AgentSettings;
using Workshop.Application.Services.AgentSettings;

namespace Workshop.Api.Controllers
{
  [ApiController]
  [ErrorHandlingFilter]
  [Route("api/agent")]
  public class AgentController(IAgentSettingsService agentSettingsService) : ControllerBase
  {
    [HttpGet]
    public async Task<IActionResult> Get() => Ok(await agentSettingsService.GetAsync());

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] AgentSettingsDto dto) =>
      Ok(await agentSettingsService.UpdateAsync(dto));

    [HttpPost("reset-prompt")]
    public async Task<IActionResult> ResetPrompt() => Ok(await agentSettingsService.ResetPromptAsync());
  }
}
