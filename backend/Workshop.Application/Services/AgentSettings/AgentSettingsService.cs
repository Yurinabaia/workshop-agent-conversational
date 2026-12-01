using Workshop.Application.Common.Interfaces.Persistence;
using Workshop.Application.Dtos.AgentSettings;
using Workshop.Application.Extensions.AgentSettings;
using Workshop.Domain.Entities.AgentSettings;
using Workshop.Domain.ValueObjects;

namespace Workshop.Application.Services.AgentSettings
{
  public class AgentSettingsService(IUnitOfWork unitOfWork) : IAgentSettingsService
  {
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<AgentSettingsDto> GetAsync()
    {
      var entity = await GetEntityAsync();
      return entity.ToDto();
    }

    public async Task<AgentSettingsDto> UpdateAsync(AgentSettingsDto dto)
    {
      if (string.IsNullOrWhiteSpace(dto.SystemPrompt))
        throw new Exception("O system prompt não pode ficar vazio. 400");
      if (string.IsNullOrWhiteSpace(dto.Name))
        throw new Exception("O nome do agente é obrigatório. 400");

      var entity = await GetEntityAsync();
      entity.Name = dto.Name.Trim();
      entity.SystemPrompt = dto.SystemPrompt;
      entity.UpdatedAt = DateTime.UtcNow;
      await _unitOfWork.CommitAsync();
      return entity.ToDto();
    }

    public async Task<AgentSettingsDto> ResetPromptAsync()
    {
      var entity = await GetEntityAsync();
      entity.SystemPrompt = DefaultPrompts.SystemPrompt;
      entity.UpdatedAt = DateTime.UtcNow;
      await _unitOfWork.CommitAsync();
      return entity.ToDto();
    }

    private async Task<AgentSettingsEntity> GetEntityAsync()
    {
      var repo = _unitOfWork.Repository<AgentSettingsEntity>();
      return await repo.GetFirstAsync(e => e.Id == 1)
        ?? throw new Exception("Configuração do agente não encontrada. 404");
    }
  }
}
