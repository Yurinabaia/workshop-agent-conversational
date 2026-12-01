using Workshop.Application.Dtos.Tools;

namespace Workshop.Application.Services.Tools
{
  public interface IToolsService
  {
    Task<List<ToolDto>> GetAllAsync();
    Task<ToolDto> GetByIdAsync(int id);
    Task<ToolDto> CreateAsync(ToolDto dto);
    Task<ToolDto> UpdateAsync(ToolDto dto);
    Task DeleteAsync(int id);
  }
}
